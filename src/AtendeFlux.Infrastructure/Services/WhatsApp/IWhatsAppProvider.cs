namespace AtendeFlux.Infrastructure.Services.WhatsApp;

/// <summary>Provedor de envio de mensagens (Z-API ou Twilio).</summary>
public interface IWhatsAppProvider
{
    string Nome { get; }
    Task EnviarTextoAsync(string to, string text, string? instanceIdOrFrom = null, string? token = null, CancellationToken ct = default);
}
