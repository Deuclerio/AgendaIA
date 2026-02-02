using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using AtendeFlux.Infrastructure.Scoring;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

public class AgendamentoInteligenteService : IAgendamentoInteligenteService
{
    private readonly AtendeFluxDbContext _db;
    private readonly DesistenciaScorer _scorer;
    private readonly IWhatsAppService _whatsApp;

    public AgendamentoInteligenteService(AtendeFluxDbContext db, DesistenciaScorer scorer, IWhatsAppService whatsApp)
    {
        _db = db;
        _scorer = scorer;
        _whatsApp = whatsApp;
    }

    public async Task<double> CalcularProbabilidadeFaltaAsync(Guid agendamentoId, CancellationToken ct = default)
    {
        var ag = await _db.Agendamentos
            .Include(x => x.Cliente)
            .Include(x => x.Servico)
            .FirstOrDefaultAsync(x => x.Id == agendamentoId, ct);
        if (ag == null) return 0;

        var input = await MontarInputAsync(ag.ClienteId, ag.EmpresaId, ag.DataHoraInicio, ct);
        return _scorer.Predict(input);
    }

    private async Task<DesistenciaModelInput> MontarInputAsync(Guid clienteId, Guid empresaId, DateTime dataHoraAgendamento, CancellationToken ct)
    {
        var historico = await _db.Agendamentos
            .Where(x => x.EmpresaId == empresaId && x.ClienteId == clienteId)
            .Select(x => new { x.Status })
            .ToListAsync(ct);

        var total = historico.Count;
        var faltas = historico.Count(x => x.Status == StatusAgendamento.Faltou);
        var taxaFaltas = total > 0 ? (float)faltas / total : 0f;

        var antecedencia = (dataHoraAgendamento.Date - DateTime.UtcNow.Date).TotalDays;
        if (antecedencia < 0) antecedencia = 0;

        return new DesistenciaModelInput
        {
            DiaSemana = (float)(int)dataHoraAgendamento.DayOfWeek,
            HoraDoDia = dataHoraAgendamento.Hour + dataHoraAgendamento.Minute / 60f,
            AntecedenciaDias = (float)antecedencia,
            TaxaFaltasCliente = taxaFaltas,
            TotalAgendamentosCliente = total
        };
    }

    public async Task<bool> AvaliarRiscoEDispararAcoesAsync(Guid agendamentoId, CancellationToken ct = default)
    {
        var prob = await CalcularProbabilidadeFaltaAsync(agendamentoId, ct);
        if (prob < 0.7) return false;

        var ag = await _db.Agendamentos
            .Include(x => x.Cliente)
            .Include(x => x.Servico)
            .FirstOrDefaultAsync(x => x.Id == agendamentoId, ct);
        if (ag == null) return false;

        var telefone = ag.Cliente.Telefone;
        if (string.IsNullOrWhiteSpace(telefone)) return false;

        await _whatsApp.EnviarLembreteExtraAsync(ag.EmpresaId, agendamentoId, telefone, ag.Cliente.Nome, ag.DataHoraInicio, ag.Servico.Nome, ct);

        var slots = await ObterProximosSlotsLivresAsync(ag.EmpresaId, ag.ServicoId, ag.DataHoraInicio.AddDays(1), 3, ct);
        if (slots.Count > 0)
            await _whatsApp.EnviarSugestaoReagendamentoAsync(ag.EmpresaId, agendamentoId, telefone, ag.Cliente.Nome, slots, ag.Servico.Nome, ct);

        return true;
    }

    public async Task<IReadOnlyList<(DateTime Inicio, DateTime Fim)>> ObterProximosSlotsLivresAsync(Guid empresaId, Guid servicoId, DateTime aPartirDe, int quantidade = 3, CancellationToken ct = default)
    {
        var servico = await _db.Servicos.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == servicoId, ct);
        if (servico == null) return Array.Empty<(DateTime, DateTime)>();

        var config = await _db.AgendaConfigs.FirstOrDefaultAsync(x => x.EmpresaId == empresaId, ct);
        if (config == null) return Array.Empty<(DateTime, DateTime)>();

        var dias = config.DiasSemana.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToHashSet();
        var resultado = new List<(DateTime Inicio, DateTime Fim)>();
        var data = aPartirDe.Date;
        var maxDias = 14;

        for (var d = 0; d < maxDias && resultado.Count < quantidade; d++)
        {
            var diaAtual = data.AddDays(d);
            if (!dias.Contains((int)diaAtual.DayOfWeek)) continue;

            var agendados = await _db.Agendamentos
                .Where(x => x.EmpresaId == empresaId &&
                            x.DataHoraInicio >= diaAtual &&
                            x.DataHoraInicio < diaAtual.AddDays(1) &&
                            x.Status != StatusAgendamento.Cancelado &&
                            x.Status != StatusAgendamento.Faltou)
                .Select(x => new { x.DataHoraInicio, x.DataHoraFim })
                .ToListAsync(ct);

            var tsInicio = new TimeSpan(config.HoraInicio.Hour, config.HoraInicio.Minute, 0);
            var tsFim = new TimeSpan(config.HoraFim.Hour, config.HoraFim.Minute, 0);
            var intervalo = TimeSpan.FromMinutes(config.Intervalo);
            var duracao = TimeSpan.FromMinutes(servico.DuracaoMinutos);

            var slotInicio = diaAtual.Add(tsInicio);
            var fimDoDia = diaAtual.Add(tsFim);

            while (slotInicio.Add(duracao) <= fimDoDia && resultado.Count < quantidade)
            {
                var slotFim = slotInicio.Add(duracao);
                if (slotInicio < aPartirDe) { slotInicio = slotInicio.Add(intervalo); continue; }
                var conflito = agendados.Any(a => slotInicio < a.DataHoraFim && slotFim > a.DataHoraInicio);
                if (!conflito)
                    resultado.Add((slotInicio, slotFim));
                slotInicio = slotInicio.Add(intervalo);
            }
        }

        return resultado;
    }

    public async Task<IReadOnlyList<(DateTime Inicio, DateTime Fim, int DuracaoMinutos)>> DetectarBuracosAsync(Guid empresaId, DateTime data, int minutosMinimos = 30, CancellationToken ct = default)
    {
        var agendados = await _db.Agendamentos
            .Where(x => x.EmpresaId == empresaId &&
                        x.DataHoraInicio >= data.Date &&
                        x.DataHoraInicio < data.Date.AddDays(1) &&
                        x.Status != StatusAgendamento.Cancelado &&
                        x.Status != StatusAgendamento.Faltou)
            .OrderBy(x => x.DataHoraInicio)
            .Select(x => new { x.DataHoraInicio, x.DataHoraFim })
            .ToListAsync(ct);

        var config = await _db.AgendaConfigs.FirstOrDefaultAsync(x => x.EmpresaId == empresaId, ct);
        if (config == null) return Array.Empty<(DateTime, DateTime, int)>();

        var resultado = new List<(DateTime Inicio, DateTime Fim, int DuracaoMinutos)>();
        for (var i = 0; i < agendados.Count - 1; i++)
        {
            var fimAtual = agendados[i].DataHoraFim;
            var inicioProx = agendados[i + 1].DataHoraInicio;
            var minutos = (int)(inicioProx - fimAtual).TotalMinutes;
            if (minutos >= minutosMinimos)
                resultado.Add((fimAtual, inicioProx, minutos));
        }
        return resultado;
    }
}
