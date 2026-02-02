using AtendeFlux.Application.DTOs.Financeiro;

namespace AtendeFlux.Application.Interfaces;

public interface IFinanceiroService
{
    Task<FinanceiroDashboardDto> ObterDashboardAsync(Guid empresaId, CancellationToken ct = default);
    Task RegistrarPagamentoAsync(Guid empresaId, Guid agendamentoId, decimal valor, bool pago, CancellationToken ct = default);
}
