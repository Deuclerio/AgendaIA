using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Application.Interfaces.Integracoes;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace AtendeFlux.Infrastructure.Services.Integracoes;

/// <summary>Strategy: provedor Microsoft Outlook / Microsoft Graph (OAuth2 + Calendar).</summary>
public class OutlookCalendarProvider : ICalendarProvider
{
    private static string AuthEndpoint(string tenant) => $"https://login.microsoftonline.com/{tenant}/oauth2/v2.0/authorize";
    private static string TokenEndpoint(string tenant) => $"https://login.microsoftonline.com/{tenant}/oauth2/v2.0/token";
    private const string GraphScope = "https://graph.microsoft.com/Calendars.ReadWrite User.Read offline_access";
    private const string GraphMeEvents = "https://graph.microsoft.com/v1.0/me/calendarView";
    private const string GraphMeCreateEvent = "https://graph.microsoft.com/v1.0/me/events";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly OutlookCalendarOptions _options;

    public ProvedorCalendario Provedor => ProvedorCalendario.Outlook;

    public OutlookCalendarProvider(IHttpClientFactory httpClientFactory, IOptions<OutlookCalendarOptions> options)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    public string ObterUrlAutorizacao(string redirectUri, string state, string? empresaId = null)
    {
        var tenant = string.IsNullOrEmpty(_options.TenantId) ? "common" : _options.TenantId;
        var q = new List<string>
        {
            "client_id=" + Uri.EscapeDataString(_options.ClientId),
            "redirect_uri=" + Uri.EscapeDataString(redirectUri),
            "response_type=code",
            "scope=" + Uri.EscapeDataString(GraphScope),
            "response_mode=query",
            "state=" + Uri.EscapeDataString(state)
        };
        return AuthEndpoint(tenant) + "?" + string.Join("&", q);
    }

    public async Task<TokensCalendarioResult> TrocarCodePorTokensAsync(string code, string redirectUri, CancellationToken ct = default)
    {
        var tenant = string.IsNullOrEmpty(_options.TenantId) ? "common" : _options.TenantId;
        var client = _httpClientFactory.CreateClient();
        var body = new Dictionary<string, string>
        {
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["code"] = code,
            ["redirect_uri"] = redirectUri,
            ["grant_type"] = "authorization_code"
        };
        var content = new FormUrlEncodedContent(body);
        var response = await client.PostAsync(TokenEndpoint(tenant), content, ct);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var accessToken = root.GetProperty("access_token").GetString() ?? "";
        var refreshToken = root.TryGetProperty("refresh_token", out var rt) ? rt.GetString() : null;
        var expiresIn = root.TryGetProperty("expires_in", out var ex) ? ex.GetInt32() : 3600;
        var expiraEm = DateTime.UtcNow.AddSeconds(expiresIn);

        string? email = null;
        try
        {
            var userRequest = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/me");
            userRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var userResponse = await client.SendAsync(userRequest, ct);
            if (userResponse.IsSuccessStatusCode)
            {
                var userJson = await userResponse.Content.ReadAsStringAsync(ct);
                var userDoc = JsonDocument.Parse(userJson);
                email = userDoc.RootElement.TryGetProperty("mail", out var m) ? m.GetString() : userDoc.RootElement.TryGetProperty("userPrincipalName", out var u) ? u.GetString() : null;
            }
        }
        catch { /* opcional */ }

        return new TokensCalendarioResult
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiraEm = expiraEm,
            EmailConta = email
        };
    }

    public async Task<TokensCalendarioResult?> RefreshTokensAsync(string? refreshToken, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(refreshToken)) return null;
        var tenant = string.IsNullOrEmpty(_options.TenantId) ? "common" : _options.TenantId;
        var client = _httpClientFactory.CreateClient();
        var body = new Dictionary<string, string>
        {
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["refresh_token"] = refreshToken,
            ["grant_type"] = "refresh_token"
        };
        var content = new FormUrlEncodedContent(body);
        var response = await client.PostAsync(TokenEndpoint(tenant), content, ct);
        if (!response.IsSuccessStatusCode) return null;
        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var accessToken = root.GetProperty("access_token").GetString() ?? "";
        var newRefresh = root.TryGetProperty("refresh_token", out var rt) ? rt.GetString() : refreshToken;
        var expiresIn = root.TryGetProperty("expires_in", out var ex) ? ex.GetInt32() : 3600;
        return new TokensCalendarioResult
        {
            AccessToken = accessToken,
            RefreshToken = newRefresh,
            ExpiraEm = DateTime.UtcNow.AddSeconds(expiresIn)
        };
    }

    public async Task<IReadOnlyList<EventoCalendarioExternoDto>> ListarEventosAsync(
        DateTime inicio,
        DateTime fim,
        string? accessToken,
        CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(accessToken)) return Array.Empty<EventoCalendarioExternoDto>();
        var client = _httpClientFactory.CreateClient();
        var start = inicio.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
        var end = fim.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
        var url = $"{GraphMeEvents}?startDateTime={Uri.EscapeDataString(start)}&endDateTime={Uri.EscapeDataString(end)}";
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var response = await client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode) return Array.Empty<EventoCalendarioExternoDto>();

        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);
        var value = doc.RootElement.TryGetProperty("value", out var v) ? v : (JsonElement?)null;
        if (value == null || value.Value.ValueKind != JsonValueKind.Array) return Array.Empty<EventoCalendarioExternoDto>();

        var lista = new List<EventoCalendarioExternoDto>();
        foreach (var ev in value.Value.EnumerateArray())
        {
            var id = ev.TryGetProperty("id", out var idProp) ? idProp.GetString() ?? "" : "";
            var subject = ev.TryGetProperty("subject", out var s) ? s.GetString() ?? "" : "";
            var body = ev.TryGetProperty("body", out var b) && b.TryGetProperty("content", out var c) ? c.GetString() : null;
            DateTime startDt = default, endDt = default;
            if (ev.TryGetProperty("start", out var startProp) && startProp.TryGetProperty("dateTime", out var st))
            {
                var tz = startProp.TryGetProperty("timeZone", out var z) ? z.GetString() : "UTC";
                startDt = DateTime.Parse(st.GetString() ?? "").ToUniversalTime();
            }
            if (ev.TryGetProperty("end", out var endProp) && endProp.TryGetProperty("dateTime", out var et))
                endDt = DateTime.Parse(et.GetString() ?? "").ToUniversalTime();
            lista.Add(new EventoCalendarioExternoDto { IdExterno = id, Titulo = subject, Inicio = startDt, Fim = endDt, Descricao = body });
        }
        return lista;
    }

    public async Task<EventoCalendarioExternoDto?> CriarEventoAsync(
        string titulo,
        DateTime inicio,
        DateTime fim,
        string? descricao,
        string? accessToken,
        CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(accessToken)) return null;
        var client = _httpClientFactory.CreateClient();
        var payload = new
        {
            subject = titulo,
            body = descricao != null ? new { contentType = "Text", content = descricao } : (object?)null,
            start = new { dateTime = inicio.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"), timeZone = "UTC" },
            end = new { dateTime = fim.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"), timeZone = "UTC" }
        };
        var request = new HttpRequestMessage(HttpMethod.Post, GraphMeCreateEvent);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        var response = await client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var id = root.TryGetProperty("id", out var idProp) ? idProp.GetString() ?? "" : "";
        var subject = root.TryGetProperty("subject", out var s) ? s.GetString() ?? "" : titulo;
        var body = root.TryGetProperty("body", out var b) && b.TryGetProperty("content", out var c) ? c.GetString() : descricao;
        DateTime startDt = inicio, endDt = fim;
        if (root.TryGetProperty("start", out var start) && start.TryGetProperty("dateTime", out var st)) startDt = DateTime.Parse(st.GetString() ?? "");
        if (root.TryGetProperty("end", out var end) && end.TryGetProperty("dateTime", out var et)) endDt = DateTime.Parse(et.GetString() ?? "");
        return new EventoCalendarioExternoDto { IdExterno = id, Titulo = subject, Inicio = startDt, Fim = endDt, Descricao = body };
    }
}
