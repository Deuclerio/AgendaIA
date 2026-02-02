using AtendeFlux.Application.DTOs.Encaixe;

namespace AtendeFlux.Application.Interfaces;

public interface IEncaixeService
{
    Task<IReadOnlyList<EncaixeDisponivelDto>> ListarEncaixesDisponiveisAsync(Guid empresaId, DateTime? data = null, CancellationToken ct = default);
    Task<Guid> EntrarNaFilaAsync(Guid empresaId, EntrarFilaEncaixeDto dto, CancellationToken ct = default);
    /// <summary>Remove cliente da fila de encaixe (após ocupar slot).</summary>
    Task<bool> RemoverDaFilaAsync(Guid empresaId, Guid filaEncaixeId, CancellationToken ct = default);
}
