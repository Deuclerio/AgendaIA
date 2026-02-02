using AtendeFlux.Application.DTOs.Cliente;

namespace AtendeFlux.Application.Interfaces;

public interface IClienteService
{
    Task<ClienteDto?> ObterPorIdAsync(Guid empresaId, Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ClienteDto>> ListarAsync(Guid empresaId, CancellationToken ct = default);
    Task<ClienteDto> CriarAsync(Guid empresaId, ClienteCreateDto dto, CancellationToken ct = default);
    Task<ClienteDto?> AtualizarAsync(Guid empresaId, Guid id, ClienteUpdateDto dto, CancellationToken ct = default);
    Task<bool> ExcluirAsync(Guid empresaId, Guid id, CancellationToken ct = default);
}
