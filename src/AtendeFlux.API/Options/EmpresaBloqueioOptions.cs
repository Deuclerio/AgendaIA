namespace AtendeFlux.API.Options;

/// <summary>
/// Opções do middleware de bloqueio por inadimplência (Open/Closed: extensível por configuração).
/// Rotas cujo path começa com algum prefixo em PathPrefixesIgnorados não são verificadas.
/// </summary>
public class EmpresaBloqueioOptions
{
    public const string SectionName = "EmpresaBloqueio";

    /// <summary>Prefixos de path que não devem ser bloqueados (ex.: auth, webhook, health).</summary>
    public IReadOnlyList<string> PathPrefixesIgnorados { get; set; } = new[]
    {
        "/auth",
        "/admin",
        "/webhook",
        "/health",
        "/swagger",
        "/hangfire",
        "/favicon",
        "/css",
        "/js"
    };
}
