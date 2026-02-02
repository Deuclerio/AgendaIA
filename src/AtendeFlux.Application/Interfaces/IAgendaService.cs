using AtendeFlux.Application.DTOs.Agenda;
using AtendeFlux.Application.DTOs.Agendamento;

namespace AtendeFlux.Application.Interfaces;

public interface IAgendaService
{
    Task<IReadOnlyList<AgendamentoDto>> ObterAgendaDiaAsync(Guid empresaId, DateTime data, CancellationToken ct = default);
    Task<IReadOnlyList<AgendamentoDto>> ObterAgendaSemanaAsync(Guid empresaId, DateTime dataInicioSemana, CancellationToken ct = default);
    Task<IReadOnlyList<SlotLivereDto>> ObterSlotsLivresAsync(Guid empresaId, DateTime data, int duracaoMinutos, CancellationToken ct = default);
}
