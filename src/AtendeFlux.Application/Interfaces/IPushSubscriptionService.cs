using AtendeFlux.Application.DTOs.Push;

namespace AtendeFlux.Application.Interfaces;

/// <summary>
/// Serviço de gestão de inscrições push (SOLID: Interface Segregation).
/// Responsável por registrar/remover subscriptions e obter chave pública VAPID.
/// </summary>
public interface IPushSubscriptionService
{
    /// <summary>Registra ou atualiza uma inscrição push para o usuário.</summary>
    Task SubscribeAsync(Guid usuarioId, PushSubscribeRequestDto dto, CancellationToken ct = default);

    /// <summary>Remove uma inscrição pelo endpoint.</summary>
    Task UnsubscribeAsync(Guid usuarioId, string endpoint, CancellationToken ct = default);

    /// <summary>Lista inscrições do usuário.</summary>
    Task<IReadOnlyList<PushSubscriptionDto>> GetByUsuarioAsync(Guid usuarioId, CancellationToken ct = default);

    /// <summary>Retorna a chave pública VAPID para o cliente assinar no browser.</summary>
    string GetVapidPublicKey();
}
