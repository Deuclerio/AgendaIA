using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.Interfaces.Integracoes;

/// <summary>Strategy: provedor de calendário externo (Google, Outlook). Cada implementação encapsula a API do provedor.</summary>
public interface ICalendarProvider
{
    ProvedorCalendario Provedor { get; }

    /// <summary>Gera URL de autorização OAuth para o usuário conectar a conta.</summary>
    string ObterUrlAutorizacao(string redirectUri, string state, string? empresaId = null);

    /// <summary>Troca o code por tokens e retorna dados para persistir.</summary>
    Task<TokensCalendarioResult> TrocarCodePorTokensAsync(string code, string redirectUri, CancellationToken ct = default);

    /// <summary>Renova access token usando refresh token.</summary>
    Task<TokensCalendarioResult?> RefreshTokensAsync(string? refreshToken, CancellationToken ct = default);

    /// <summary>Lista eventos em um intervalo (usa tokens da integração).</summary>
    Task<IReadOnlyList<EventoCalendarioExternoDto>> ListarEventosAsync(
        DateTime inicio,
        DateTime fim,
        string? accessToken,
        CancellationToken ct = default);

    /// <summary>Cria evento no calendário externo.</summary>
    Task<EventoCalendarioExternoDto?> CriarEventoAsync(
        string titulo,
        DateTime inicio,
        DateTime fim,
        string? descricao,
        string? accessToken,
        CancellationToken ct = default);
}

/// <summary>Resultado do fluxo OAuth (access + refresh + expiração).</summary>
public class TokensCalendarioResult
{
    public string AccessToken { get; set; } = string.Empty;
    public string? RefreshToken { get; set; }
    public DateTime ExpiraEm { get; set; }
    public string? EmailConta { get; set; }
}
