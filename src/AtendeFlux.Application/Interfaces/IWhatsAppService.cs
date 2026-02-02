namespace AtendeFlux.Application.Interfaces;

/// <summary>
/// Serviço de integração com WhatsApp (Z-API ou Twilio) para confirmações, lembretes e respostas.
/// </summary>
public interface IWhatsAppService
{
    /// <summary>Envia confirmação de agendamento ao cliente.</summary>
    Task EnviarConfirmacaoAgendamentoAsync(Guid empresaId, Guid agendamentoId, string telefone, string clienteNome, DateTime dataHora, string servicoNome, CancellationToken ct = default);

    /// <summary>Envia lembrete 24 horas antes do agendamento.</summary>
    Task EnviarLembrete24hAsync(Guid empresaId, Guid agendamentoId, string telefone, string clienteNome, DateTime dataHora, string servicoNome, CancellationToken ct = default);

    /// <summary>Envia lembrete 2 horas antes do agendamento.</summary>
    Task EnviarLembrete2hAsync(Guid empresaId, Guid agendamentoId, string telefone, string clienteNome, DateTime dataHora, string servicoNome, CancellationToken ct = default);

    /// <summary>Envia lembrete extra (para clientes de alto risco de falta).</summary>
    Task EnviarLembreteExtraAsync(Guid empresaId, Guid agendamentoId, string telefone, string clienteNome, DateTime dataHora, string servicoNome, CancellationToken ct = default);

    /// <summary>Envia oferta de reagendamento com próximos horários livres.</summary>
    Task EnviarSugestaoReagendamentoAsync(Guid empresaId, Guid agendamentoId, string telefone, string clienteNome, IReadOnlyList<(DateTime Inicio, DateTime Fim)> slots, string servicoNome, CancellationToken ct = default);

    /// <summary>Envia oferta de encaixe para cliente na fila (primeiro a aceitar ocupa o slot).</summary>
    Task EnviarOfertaEncaixeAsync(Guid empresaId, Guid filaEncaixeId, string telefone, string clienteNome, DateTime dataHoraInicio, DateTime dataHoraFim, string servicoNome, CancellationToken ct = default);
}
