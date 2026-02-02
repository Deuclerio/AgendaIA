using System.Text.Json;
using AtendeFlux.Application.DTOs.Push;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Infrastructure.Data;
using AtendeFlux.Infrastructure.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WebPush;

namespace AtendeFlux.Infrastructure.Services;

/// <summary>
/// Enviador de notificações Web Push (Adapter para a biblioteca WebPush).
/// Single Responsibility: apenas envia payload para subscriptions; falhas em um dispositivo não impedem os demais.
/// </summary>
public class WebPushNotificationSender : IPushNotificationSender
{
    private readonly AtendeFluxDbContext _db;
    private readonly PushOptions _options;
    private readonly ILogger<WebPushNotificationSender> _logger;

    public WebPushNotificationSender(
        AtendeFluxDbContext db,
        IOptions<PushOptions> options,
        ILogger<WebPushNotificationSender> logger)
    {
        _db = db;
        _options = options.Value;
        _logger = logger;
    }

    public async Task SendToUserAsync(Guid usuarioId, PushPayloadDto payload, CancellationToken ct = default)
    {
        var subscriptions = await _db.PushSubscriptions
            .AsNoTracking()
            .Where(s => s.UsuarioId == usuarioId)
            .ToListAsync(ct);

        foreach (var sub in subscriptions)
        {
            try
            {
                await SendToEndpointAsync(sub.Endpoint, sub.P256dh, sub.Auth, payload, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao enviar push para endpoint {Endpoint} (usuario {UsuarioId})", sub.Endpoint, usuarioId);
                // Subscription pode estar expirada; o job de limpeza ou o cliente pode remover depois
            }
        }
    }

    public async Task SendToEndpointAsync(string endpoint, string p256dh, string auth, PushPayloadDto payload, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_options.VapidPublicKey) || string.IsNullOrWhiteSpace(_options.VapidPrivateKey))
        {
            _logger.LogWarning("VAPID não configurado; push não enviado.");
            return;
        }

        var subscription = new PushSubscription(endpoint, p256dh, auth);
        var vapidDetails = new VapidDetails(
            _options.VapidSubject,
            _options.VapidPublicKey,
            _options.VapidPrivateKey);

        var payloadJson = SerializePayload(payload);

        using var client = new WebPushClient();
        client.SetVapidDetails(vapidDetails);
        await client.SendNotificationAsync(subscription, payloadJson, vapidDetails, ct);
    }

    private static string SerializePayload(PushPayloadDto payload)
    {
        var obj = new Dictionary<string, string?>
        {
            ["title"] = payload.Title,
            ["body"] = payload.Body,
            ["url"] = payload.Url,
            ["tag"] = payload.Tag
        };
        return JsonSerializer.Serialize(obj);
    }
}
