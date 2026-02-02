using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.Interfaces.Integracoes;

/// <summary>Serviço de aplicação para integrações de prontuário.</summary>
public interface IIntegracoesProntuarioService
{
    Task<IReadOnlyList<IntegracaoProntuarioDto>> ListarPorEmpresaAsync(Guid empresaId, CancellationToken ct = default);
    Task<IntegracaoProntuarioDto?> ObterPorEmpresaEProvedorAsync(Guid empresaId, ProvedorProntuario provedor, CancellationToken ct = default);
    Task<IntegracaoProntuarioDto> CriarOuAtualizarAsync(Guid empresaId, IntegracaoProntuarioCreateDto dto, CancellationToken ct = default);
    Task DesativarAsync(Guid empresaId, ProvedorProntuario provedor, CancellationToken ct = default);
    Task<bool> TestarConexaoAsync(Guid empresaId, ProvedorProntuario provedor, CancellationToken ct = default);
    Task<ProntuarioPacienteDto?> BuscarPacienteAsync(Guid empresaId, string identificadorOuNome, CancellationToken ct = default);
}
