namespace AtendeFlux.Domain.Enums;

/// <summary>
/// Extensões de StatusAgendamento para regras de negócio. Mantém lógica de domínio em um único lugar (SRP, Clean Code).
/// </summary>
public static class StatusAgendamentoExtensions
{
    /// <summary>
    /// Status que não ocupam vaga na agenda (cancelado ou faltou). Usado na detecção de conflito de horário.
    /// </summary>
    public static bool ConsideradoInativoParaConflito(this StatusAgendamento status) =>
        status == StatusAgendamento.Cancelado || status == StatusAgendamento.Faltou;
}
