using AtendeFlux.Application.DTOs.Agendamento;

namespace AtendeFlux.Application.Interfaces;

public interface IAgendamentoService
{
    Task<AgendamentoDto?> ObterPorIdAsync(Guid empresaId, Guid id, CancellationToken ct = default);
    Task<AgendamentoDto> CriarAsync(Guid empresaId, AgendamentoCreateDto dto, CancellationToken ct = default);
    Task<bool> ConfirmarAsync(Guid empresaId, Guid id, CancellationToken ct = default);
    Task<bool> CancelarAsync(Guid empresaId, Guid id, CancellationToken ct = default);
    Task<bool> MarcarFaltouAsync(Guid empresaId, Guid id, CancellationToken ct = default);
    Task<bool> MarcarConcluidoAsync(Guid empresaId, Guid id, CancellationToken ct = default);
}
