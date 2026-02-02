namespace AtendeFlux.Application.Interfaces;

/// <summary>
/// Serviço de consulta ao status da empresa (ex.: bloqueio por pagamento).
/// Interface segregada (ISP) para uso em middleware e regras de acesso.
/// </summary>
public interface IEmpresaStatusService
{
    /// <summary>Verifica se a empresa está bloqueada por inadimplência.</summary>
    Task<bool> EstaBloqueadaPorPagamentoAsync(Guid empresaId, CancellationToken ct = default);
}
