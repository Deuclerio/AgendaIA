namespace AtendeFlux.Infrastructure.Options;

/// <summary>
/// Opções para Web Push (VAPID). Chaves em formato base64url.
/// </summary>
public class PushOptions
{
    public const string SectionName = "Push";

    /// <summary>Chave pública VAPID (exposta ao cliente para assinar).</summary>
    public string VapidPublicKey { get; set; } = string.Empty;

    /// <summary>Chave privada VAPID (usada apenas no servidor para assinar requisições).</summary>
    public string VapidPrivateKey { get; set; } = string.Empty;

    /// <summary>Subject VAPID: URL ou mailto (ex.: mailto:admin@atendaflux.com).</summary>
    public string VapidSubject { get; set; } = "mailto:admin@atendaflux.com";
}
