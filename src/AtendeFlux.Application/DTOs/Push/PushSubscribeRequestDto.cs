namespace AtendeFlux.Application.DTOs.Push;

/// <summary>
/// Payload da inscrição Web Push (PushSubscription do browser).
/// Segue o formato do W3C Push API: endpoint + keys.
/// </summary>
public class PushSubscribeRequestDto
{
    /// <summary>URL do endpoint retornada por pushManager.subscribe().</summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>Chaves do cliente (p256dh e auth em base64url).</summary>
    public PushSubscriptionKeysDto? Keys { get; set; }

    /// <summary>Rótulo opcional para identificar o dispositivo.</summary>
    public string? DeviceLabel { get; set; }
}

public class PushSubscriptionKeysDto
{
    public string? P256dh { get; set; }
    public string? Auth { get; set; }
}
