using AtendeFlux.Application.DTOs.Lgpd;

namespace AtendeFlux.Application.Interfaces;

/// <summary>Serviço de LGPD: consentimentos, bases de tratamento e direito ao esquecimento (ISP).</summary>
public interface ILgpdService
{
    Task<ConsentimentoRegistradoDto?> RegistrarConsentimentoAsync(RegistrarConsentimentoDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<BaseTratamentoDto>> ListarBasesTratamentoAsync(Guid empresaId, CancellationToken ct = default);
    Task<SolicitacaoExclusaoDto?> SolicitarDireitoEsquecimentoAsync(SolicitarExclusaoDto dto, CancellationToken ct = default);
    Task<SolicitacaoExclusaoDto?> ObterSolicitacaoExclusaoAsync(Guid id, Guid empresaId, CancellationToken ct = default);
}
