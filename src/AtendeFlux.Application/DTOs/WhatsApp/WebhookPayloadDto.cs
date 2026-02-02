namespace AtendeFlux.Application.DTOs.WhatsApp;

/// <summary>Payload normalizado do webhook WhatsApp (Z-API ou Twilio).</summary>
public class WebhookPayloadDto
{
    public string From { get; set; } = string.Empty;  // telefone do cliente (ex: 5511999999999)
    public string To { get; set; } = string.Empty;     // número da empresa/instância
    public string Body { get; set; } = string.Empty;  // texto da mensagem
    public string Provider { get; set; } = "ZApi";    // ZApi | Twilio
}

/// <summary>Resposta do cliente: SIM, NAO ou REAGENDAR.</summary>
public enum RespostaClienteWhatsApp
{
    Desconhecida,
    Sim,
    Nao,
    Reagendar
}
