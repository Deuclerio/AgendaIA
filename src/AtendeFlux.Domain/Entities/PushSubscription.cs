namespace AtendeFlux.Domain.Entities;

/// <summary>
/// Inscrição Web Push de um usuário (um dispositivo/navegador).
/// Segue o padrão do W3C Push API: endpoint + chaves p256dh e auth.
/// </summary>
public class PushSubscription
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    /// <summary>URL do endpoint do browser (única por subscription).</summary>
    public string Endpoint { get; set; } = string.Empty;
    /// <summary>Chave pública do cliente (p256dh).</summary>
    public string P256dh { get; set; } = string.Empty;
    /// <summary>Secret de autenticação (auth).</summary>
    public string Auth { get; set; } = string.Empty;
    /// <summary>Rótulo opcional do dispositivo para o usuário.</summary>
    public string? DeviceLabel { get; set; }
    public DateTime CriadoEm { get; set; }

    public Usuario Usuario { get; set; } = null!;
}
