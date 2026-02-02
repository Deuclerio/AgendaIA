using AtendeFlux.Application.DTOs.Financeiro;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

public class FinanceiroService : IFinanceiroService
{
    private readonly AtendeFluxDbContext _db;

    public FinanceiroService(AtendeFluxDbContext db)
    {
        _db = db;
    }

    public async Task<FinanceiroDashboardDto> ObterDashboardAsync(Guid empresaId, CancellationToken ct = default)
    {
        var hoje = DateTime.UtcNow.Date;
        var inicioMes = new DateTime(hoje.Year, hoje.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var fimMes = inicioMes.AddMonths(1);
        var fimHoje = hoje.AddDays(1);

        var financeirosMes = await _db.Financeiros
            .Include(f => f.Agendamento)
            .Where(f => f.EmpresaId == empresaId &&
                        f.Agendamento != null &&
                        f.Agendamento.Status == AtendeFlux.Domain.Enums.StatusAgendamento.Concluido &&
                        f.Agendamento.DataHoraInicio >= inicioMes &&
                        f.Agendamento.DataHoraInicio < fimMes)
            .Select(f => f.Valor)
            .ToListAsync(ct);

        var financeirosDia = await _db.Financeiros
            .Include(f => f.Agendamento)
            .Where(f => f.EmpresaId == empresaId &&
                        f.Agendamento != null &&
                        f.Agendamento.Status == AtendeFlux.Domain.Enums.StatusAgendamento.Concluido &&
                        f.Agendamento.DataHoraInicio >= hoje &&
                        f.Agendamento.DataHoraInicio < fimHoje)
            .Select(f => f.Valor)
            .ToListAsync(ct);

        var totalMes = financeirosMes.Sum();
        var totalDia = financeirosDia.Sum();
        var qtdMes = financeirosMes.Count;
        var qtdDia = financeirosDia.Count;

        return new FinanceiroDashboardDto
        {
            TotalMes = totalMes,
            TotalDia = totalDia,
            AtendimentosRealizadosMes = qtdMes,
            AtendimentosRealizadosDia = qtdDia,
            TicketMedioMes = qtdMes > 0 ? totalMes / qtdMes : 0,
            TicketMedioDia = qtdDia > 0 ? totalDia / qtdDia : 0
        };
    }

    public async Task RegistrarPagamentoAsync(Guid empresaId, Guid agendamentoId, decimal valor, bool pago, CancellationToken ct = default)
    {
        var fin = await _db.Financeiros
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.AgendamentoId == agendamentoId, ct);
        if (fin == null) return;
        fin.Valor = valor;
        fin.Pago = pago;
        fin.DataPagamento = pago ? DateTime.UtcNow : null;
        await _db.SaveChangesAsync(ct);
    }
}
