using AtendeFlux.Application.DTOs.Push;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Infrastructure.Data;
using AtendeFlux.Infrastructure.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AtendeFlux.Infrastructure.Services;

/// <summary>
/// Serviço de gestão de inscrições push (Single Responsibility).
/// Responsável apenas por persistir e listar subscriptions; envio é delegado a IPushNotificationSender.
/// </summary>
public class PushSubscriptionService : IPushSubscriptionService
{
    private readonly AtendeFluxDbContext _db;
    private readonly PushOptions _options;

    public PushSubscriptionService(AtendeFluxDbContext db, IOptions<PushOptions> options)
    {
        _db = db;
        _options = options.Value;
    }

    public async Task SubscribeAsync(Guid usuarioId, PushSubscribeRequestDto dto, CancellationToken ct = default)
    {
        var endpoint = dto.Endpoint?.Trim() ?? string.Empty;
        var p256dh = dto.Keys?.P256dh?.Trim() ?? string.Empty;
        var auth = dto.Keys?.Auth?.Trim() ?? string.Empty;
        var deviceLabel = dto.DeviceLabel?.Trim();

        var existing = await _db.PushSubscriptions
            .FirstOrDefaultAsync(s => s.UsuarioId == usuarioId && s.Endpoint == endpoint, ct);

        if (existing != null)
        {
            existing.P256dh = p256dh;
            existing.Auth = auth;
            existing.DeviceLabel = deviceLabel;
        }
        else
        {
            var subscription = new PushSubscription
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                Endpoint = endpoint,
                P256dh = p256dh,
                Auth = auth,
                DeviceLabel = deviceLabel,
                CriadoEm = DateTime.UtcNow
            };
            _db.PushSubscriptions.Add(subscription);
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task UnsubscribeAsync(Guid usuarioId, string endpoint, CancellationToken ct = default)
    {
        var sub = await _db.PushSubscriptions
            .FirstOrDefaultAsync(s => s.UsuarioId == usuarioId && s.Endpoint == endpoint.Trim(), ct);
        if (sub != null)
        {
            _db.PushSubscriptions.Remove(sub);
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task<IReadOnlyList<PushSubscriptionDto>> GetByUsuarioAsync(Guid usuarioId, CancellationToken ct = default)
    {
        return await _db.PushSubscriptions
            .AsNoTracking()
            .Where(s => s.UsuarioId == usuarioId)
            .OrderByDescending(s => s.CriadoEm)
            .Select(s => new PushSubscriptionDto
            {
                Id = s.Id,
                DeviceLabel = s.DeviceLabel,
                CriadoEm = s.CriadoEm
            })
            .ToListAsync(ct);
    }

    public string GetVapidPublicKey()
    {
        return _options.VapidPublicKey ?? string.Empty;
    }
}
