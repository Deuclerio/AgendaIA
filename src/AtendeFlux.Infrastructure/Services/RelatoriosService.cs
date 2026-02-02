using AtendeFlux.Application.DTOs.Relatorios;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

public class RelatoriosService : IRelatoriosService
{
    private readonly AtendeFluxDbContext _db;

    public RelatoriosService(AtendeFluxDbContext db)
    {
        _db = db;
    }

    public async Task<RelatorioFaltasDto> ObterFaltasAsync(Guid empresaId, DateTime dataInicio, DateTime dataFim, CancellationToken ct = default)
    {
        var itens = await _db.Agendamentos
            .Include(x => x.Cliente)
            .Include(x => x.Servico)
            .Where(x => x.EmpresaId == empresaId &&
                        x.Status == StatusAgendamento.Faltou &&
                        x.DataHoraInicio >= dataInicio &&
                        x.DataHoraInicio < dataFim.AddDays(1))
            .OrderBy(x => x.DataHoraInicio)
            .Select(x => new FaltaItemDto
            {
                AgendamentoId = x.Id,
                DataHora = x.DataHoraInicio,
                ClienteNome = x.Cliente.Nome,
                ServicoNome = x.Servico.Nome
            })
            .ToListAsync(ct);

        return new RelatorioFaltasDto
        {
            DataInicio = dataInicio,
            DataFim = dataFim,
            TotalFaltas = itens.Count,
            Itens = itens
        };
    }

    public async Task<RelatorioCancelamentosDto> ObterCancelamentosAsync(Guid empresaId, DateTime dataInicio, DateTime dataFim, CancellationToken ct = default)
    {
        var itens = await _db.Agendamentos
            .Include(x => x.Cliente)
            .Include(x => x.Servico)
            .Where(x => x.EmpresaId == empresaId &&
                        x.Status == StatusAgendamento.Cancelado &&
                        x.DataHoraInicio >= dataInicio &&
                        x.DataHoraInicio < dataFim.AddDays(1))
            .OrderBy(x => x.DataHoraInicio)
            .Select(x => new CancelamentoItemDto
            {
                AgendamentoId = x.Id,
                DataHora = x.DataHoraInicio,
                ClienteNome = x.Cliente.Nome,
                ServicoNome = x.Servico.Nome
            })
            .ToListAsync(ct);

        return new RelatorioCancelamentosDto
        {
            DataInicio = dataInicio,
            DataFim = dataFim,
            TotalCancelamentos = itens.Count,
            Itens = itens
        };
    }

    public async Task<RelatorioReceitaDto> ObterReceitaPorPeriodoAsync(Guid empresaId, DateTime dataInicio, DateTime dataFim, CancellationToken ct = default)
    {
        var fim = dataFim.Date.AddDays(1);
        var concluidos = await _db.Agendamentos
            .Include(x => x.Financeiro)
            .Where(x => x.EmpresaId == empresaId &&
                        x.Status == StatusAgendamento.Concluido &&
                        x.DataHoraInicio >= dataInicio &&
                        x.DataHoraInicio < fim)
            .ToListAsync(ct);

        var porDia = concluidos
            .Where(x => x.Financeiro != null)
            .GroupBy(x => x.DataHoraInicio.Date)
            .Select(g => new ReceitaPorDiaDto
            {
                Data = g.Key,
                Valor = g.Sum(x => x.Financeiro!.Valor),
                Quantidade = g.Count()
            })
            .OrderBy(x => x.Data)
            .ToList();

        return new RelatorioReceitaDto
        {
            DataInicio = dataInicio,
            DataFim = dataFim,
            ReceitaTotal = porDia.Sum(x => x.Valor),
            TotalAtendimentos = concluidos.Count(x => x.Financeiro != null),
            PorDia = porDia
        };
    }
}
