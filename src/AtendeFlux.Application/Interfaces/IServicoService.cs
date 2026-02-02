using AtendeFlux.Application.DTOs.Servico;

namespace AtendeFlux.Application.Interfaces;

public interface IServicoService
{
    Task<ServicoDto?> ObterPorIdAsync(Guid empresaId, Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ServicoDto>> ListarAsync(Guid empresaId, CancellationToken ct = default);
    Task<ServicoDto> CriarAsync(Guid empresaId, ServicoCreateDto dto, CancellationToken ct = default);
    Task<ServicoDto?> AtualizarAsync(Guid empresaId, Guid id, ServicoUpdateDto dto, CancellationToken ct = default);
    Task<bool> ExcluirAsync(Guid empresaId, Guid id, CancellationToken ct = default);
}
