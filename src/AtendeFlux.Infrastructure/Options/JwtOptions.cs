namespace AtendeFlux.Infrastructure.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "AtendeFlux";
    public string Audience { get; set; } = "AtendeFlux";
    public int ExpirationMinutes { get; set; } = 60;
    /// <summary>Validade do refresh token em minutos (ex.: 10080 = 7 dias).</summary>
    public int RefreshExpirationMinutes { get; set; } = 10080;
    /// <summary>Base URL para link de reset de senha (ex.: https://app.atendaflux.com/reset-senha). O token e email são anexados como query.</summary>
    public string ResetSenhaBaseUrl { get; set; } = string.Empty;
}
