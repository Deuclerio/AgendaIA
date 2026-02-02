using AtendeFlux.Application.DTOs.Push;

namespace AtendeFlux.Application.Interfaces;

/// <summary>
/// Enviador de notificações push (Strategy/Adapter: abstração do protocolo Web Push).
/// Uma única responsabilidade: enviar payload para uma ou mais subscriptions.
/// </summary>
public interface IPushNotificationSender
{
    /// <summary>Envia notificação para todas as inscrições do usuário.</summary>
    Task SendToUserAsync(Guid usuarioId, PushPayloadDto payload, CancellationToken ct = default);

    /// <summary>Envia notificação para uma inscrição específica (por endpoint).</summary>
    Task SendToEndpointAsync(string endpoint, string p256dh, string auth, PushPayloadDto payload, CancellationToken ct = default);
}
