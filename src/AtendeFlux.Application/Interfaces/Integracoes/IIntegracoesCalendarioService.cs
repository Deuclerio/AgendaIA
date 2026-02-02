using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.Interfaces.Integracoes;

/// <summary>Serviço de aplicação para integrações de calendário (orquestra providers e persistência).</summary>
public interface IIntegracoesCalendarioService
{
    Task<IReadOnlyList<IntegracaoCalendarioDto>> ListarPorEmpresaAsync(Guid empresaId, CancellationToken ct = default);
    Task<IntegracaoCalendarioDto?> ObterPorEmpresaEProvedorAsync(Guid empresaId, ProvedorCalendario provedor, CancellationToken ct = default);
    Task<string> IniciarOAuthAsync(Guid empresaId, ProvedorCalendario provedor, string redirectUri, CancellationToken ct = default);
    Task<bool> ConcluirOAuthAsync(Guid empresaId, ProvedorCalendario provedor, string code, string redirectUri, CancellationToken ct = default);
    Task DesativarAsync(Guid empresaId, ProvedorCalendario provedor, CancellationToken ct = default);
    Task<IReadOnlyList<EventoCalendarioExternoDto>> ListarEventosExternosAsync(Guid empresaId, DateTime inicio, DateTime fim, CancellationToken ct = default);
    Task SincronizarAgendamentoParaCalendariosAsync(Guid agendamentoId, CancellationToken ct = default);
}
