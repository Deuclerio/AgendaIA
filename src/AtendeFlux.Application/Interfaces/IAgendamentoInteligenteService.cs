namespace AtendeFlux.Application.Interfaces;

/// <summary>
/// Serviço de agendamento inteligente: probabilidade de falta (desistência), lembretes extras e reagendamento.
/// </summary>
public interface IAgendamentoInteligenteService
{
    /// <summary>
    /// Calcula a probabilidade de falta (0 a 1) com base em histórico do cliente, horário, dia da semana e antecedência.
    /// </summary>
    Task<double> CalcularProbabilidadeFaltaAsync(Guid agendamentoId, CancellationToken ct = default);

    /// <summary>
    /// Se risco &gt; 70%, dispara lembrete extra e oferece reagendamento antecipado. Retorna true se ação foi tomada.
    /// </summary>
    Task<bool> AvaliarRiscoEDispararAcoesAsync(Guid agendamentoId, CancellationToken ct = default);

    /// <summary>
    /// Retorna slots livres para sugerir reagendamento (próximos N dias).
    /// </summary>
    Task<IReadOnlyList<(DateTime Inicio, DateTime Fim)>> ObterProximosSlotsLivresAsync(Guid empresaId, Guid servicoId, DateTime aPartirDe, int quantidade = 3, CancellationToken ct = default);

    /// <summary>
    /// Detecta buracos na agenda (intervalos livres) para sugerir encaixes.
    /// </summary>
    Task<IReadOnlyList<(DateTime Inicio, DateTime Fim, int DuracaoMinutos)>> DetectarBuracosAsync(Guid empresaId, DateTime data, int minutosMinimos = 30, CancellationToken ct = default);
}
