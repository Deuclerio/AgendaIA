using AtendeFlux.Application.DTOs.Relatorios;

namespace AtendeFlux.Application.Interfaces;

public interface IRelatoriosService
{
    Task<RelatorioFaltasDto> ObterFaltasAsync(Guid empresaId, DateTime dataInicio, DateTime dataFim, CancellationToken ct = default);
    Task<RelatorioCancelamentosDto> ObterCancelamentosAsync(Guid empresaId, DateTime dataInicio, DateTime dataFim, CancellationToken ct = default);
    Task<RelatorioReceitaDto> ObterReceitaPorPeriodoAsync(Guid empresaId, DateTime dataInicio, DateTime dataFim, CancellationToken ct = default);
}
