using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.Interfaces.Integracoes;

/// <summary>Serviço de aplicação para integrações de contabilidade.</summary>
public interface IIntegracoesContabilidadeService
{
    Task<IReadOnlyList<IntegracaoContabilidadeDto>> ListarPorEmpresaAsync(Guid empresaId, CancellationToken ct = default);
    Task<IntegracaoContabilidadeDto?> ObterPorEmpresaEProvedorAsync(Guid empresaId, ProvedorContabilidade provedor, CancellationToken ct = default);
    Task<IntegracaoContabilidadeDto> CriarOuAtualizarAsync(Guid empresaId, IntegracaoContabilidadeCreateDto dto, CancellationToken ct = default);
    Task DesativarAsync(Guid empresaId, ProvedorContabilidade provedor, CancellationToken ct = default);
    Task<bool> TestarConexaoAsync(Guid empresaId, ProvedorContabilidade provedor, CancellationToken ct = default);
    Task<bool> EnviarLancamentoAsync(Guid empresaId, LancamentoContabilidadeDto lancamento, CancellationToken ct = default);
}
