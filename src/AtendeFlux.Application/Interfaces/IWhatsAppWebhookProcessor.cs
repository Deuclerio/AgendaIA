using AtendeFlux.Application.DTOs.WhatsApp;

namespace AtendeFlux.Application.Interfaces;

/// <summary>
/// Processa mensagens recebidas no webhook WhatsApp: SIM → confirmar, NAO → cancelar e fila encaixe, REAGENDAR → sugerir horários.
/// </summary>
public interface IWhatsAppWebhookProcessor
{
    /// <summary>Processa o payload do webhook e executa a ação correspondente (confirmar, cancelar, sugerir reagendamento).</summary>
    Task<WebhookProcessamentoResultado> ProcessarAsync(WebhookPayloadDto payload, Guid? empresaId = null, CancellationToken ct = default);
}

public class WebhookProcessamentoResultado
{
    public bool Processado { get; set; }
    /// <summary>Valores em <see cref="AtendeFlux.Application.Constants.WebhookAcaoConstants"/>.</summary>
    public string? Acao { get; set; }
    public string? MensagemErro { get; set; }
}
