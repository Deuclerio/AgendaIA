using AtendeFlux.Application.DTOs.Agendamento;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

public class ReencaixeAutomaticoService : IReencaixeAutomaticoService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IWhatsAppService _whatsApp;
    private readonly IWhatsAppPendingStore _pending;
    private readonly IAgendamentoService _agendamentoService;
    private readonly IEncaixeService _encaixeService;

    public ReencaixeAutomaticoService(
        AtendeFluxDbContext db,
        IWhatsAppService whatsApp,
        IWhatsAppPendingStore pending,
        IAgendamentoService agendamentoService,
        IEncaixeService encaixeService)
    {
        _db = db;
        _whatsApp = whatsApp;
        _pending = pending;
        _agendamentoService = agendamentoService;
        _encaixeService = encaixeService;
    }

    public async Task ExecutarReencaixeAsync(Guid empresaId, Guid agendamentoCanceladoId, CancellationToken ct = default)
    {
        var ag = await _db.Agendamentos
            .Include(x => x.Servico)
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == agendamentoCanceladoId && x.Status == StatusAgendamento.Cancelado, ct);
        if (ag == null) return;

        var dataInicio = ag.DataHoraInicio;
        var dataFim = ag.DataHoraFim;
        var servicoId = ag.ServicoId;
        var slotKey = $"{dataInicio:yyyyMMdd}_{dataInicio:HHmm}";

        var fila = await _db.FilaEncaixes
            .Include(x => x.Cliente)
            .Include(x => x.Servico)
            .Where(x => x.EmpresaId == empresaId && x.ServicoId == servicoId)
            .OrderByDescending(x => x.Prioridade)
            .ThenBy(x => x.DataSolicitacao)
            .Take(AtendeFlux.Domain.Constants.DomainConstants.ReencaixeFilaMaxItens)
            .ToListAsync(ct);

        foreach (var item in fila)
        {
            var tel = item.Cliente.Telefone;
            if (string.IsNullOrWhiteSpace(tel)) continue;
            await _whatsApp.EnviarOfertaEncaixeAsync(empresaId, item.Id, tel, item.Cliente.Nome, dataInicio, dataFim, item.Servico.Nome, ct);
        }
    }

    public async Task<bool> ProcessarAceiteEncaixeAsync(Guid empresaId, string telefone, CancellationToken ct = default)
    {
        var pendente = await _pending.GetPendenteEncaixeAsync(telefone, ct);
        if (!pendente.HasValue) return false;

        var (empId, slotKey, filaEncaixeId) = pendente.Value;
        if (empId != empresaId) return false;

        var ocupou = await _pending.TentarOcuparSlotEncaixeAsync(empresaId, slotKey, filaEncaixeId, ct);
        if (!ocupou) return false;

        var item = await _db.FilaEncaixes
            .Include(x => x.Cliente)
            .Include(x => x.Servico)
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == filaEncaixeId, ct);
        if (item == null) return false;

        var dataInicio = ParseSlotKeyInicio(slotKey);
        if (!dataInicio.HasValue) return false;
        var dataFim = dataInicio.Value.AddMinutes(item.Servico.DuracaoMinutos);

        var createDto = new AgendamentoCreateDto
        {
            ClienteId = item.ClienteId,
            ServicoId = item.ServicoId,
            DataHoraInicio = dataInicio.Value,
            Origem = nameof(OrigemAgendamento.WhatsApp)
        };

        await _agendamentoService.CriarAsync(empresaId, createDto, ct);
        await _encaixeService.RemoverDaFilaAsync(empresaId, filaEncaixeId, ct);
        await _pending.RemoverPendenteEncaixeAsync(telefone, ct);
        return true;
    }

    private static DateTime? ParseSlotKeyInicio(string slotKey)
    {
        var parts = slotKey.Split('_');
        if (parts.Length < 2) return null;
        if (!int.TryParse(parts[0], out var yyyyMMdd) || !int.TryParse(parts[1], out var hhmm)) return null;
        var day = yyyyMMdd % 100;
        var month = (yyyyMMdd / 100) % 100;
        var year = yyyyMMdd / 10000;
        var hour = hhmm / 100;
        var min = hhmm % 100;
        try { return new DateTime(year, month, day, hour, min, 0); } catch { return null; }
    }
}
