using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Application.Interfaces.Integracoes;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace AtendeFlux.Infrastructure.Services.Integracoes;

/// <summary>Strategy: provedor Google Calendar (OAuth2 + Calendar API v3).</summary>
public class GoogleCalendarProvider : ICalendarProvider
{
    private const string AuthEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";
    private const string TokenEndpoint = "https://oauth2.googleapis.com/token";
    private const string CalendarScope = "https://www.googleapis.com/auth/calendar";
    private const string UserInfoScope = "https://www.googleapis.com/auth/userinfo.email";
    private const string CalendarListUrl = "https://www.googleapis.com/calendar/v3/users/me/calendarList";
    private const string EventsBaseUrl = "https://www.googleapis.com/calendar/v3/calendars";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly GoogleCalendarOptions _options;

    public ProvedorCalendario Provedor => ProvedorCalendario.Google;

    public GoogleCalendarProvider(IHttpClientFactory httpClientFactory, IOptions<GoogleCalendarOptions> options)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    public string ObterUrlAutorizacao(string redirectUri, string state, string? empresaId = null)
    {
        var q = new List<string>
        {
            "client_id=" + Uri.EscapeDataString(_options.ClientId),
            "redirect_uri=" + Uri.EscapeDataString(redirectUri),
            "response_type=code",
            "scope=" + Uri.EscapeDataString($"{CalendarScope} {UserInfoScope}"),
            "access_type=offline",
            "prompt=consent",
            "state=" + Uri.EscapeDataString(state)
        };
        return AuthEndpoint + "?" + string.Join("&", q);
    }

    public async Task<TokensCalendarioResult> TrocarCodePorTokensAsync(string code, string redirectUri, CancellationToken ct = default)
    {
        var client = _httpClientFactory.CreateClient();
        var body = new Dictionary<string, string>
        {
            ["code"] = code,
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["redirect_uri"] = redirectUri,
            ["grant_type"] = "authorization_code"
        };
        var content = new FormUrlEncodedContent(body);
        var response = await client.PostAsync(TokenEndpoint, content, ct);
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
            var userRequest = new HttpRequestMessage(HttpMethod.Get, "https://www.googleapis.com/oauth2/v2/userinfo");
            userRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var userResponse = await client.SendAsync(userRequest, ct);
            if (userResponse.IsSuccessStatusCode)
            {
                var userJson = await userResponse.Content.ReadAsStringAsync(ct);
                var userDoc = JsonDocument.Parse(userJson);
                email = userDoc.RootElement.TryGetProperty("email", out var em) ? em.GetString() : null;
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
        var client = _httpClientFactory.CreateClient();
        var body = new Dictionary<string, string>
        {
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["refresh_token"] = refreshToken,
            ["grant_type"] = "refresh_token"
        };
        var content = new FormUrlEncodedContent(body);
        var response = await client.PostAsync(TokenEndpoint, content, ct);
        if (!response.IsSuccessStatusCode) return null;
        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var accessToken = root.GetProperty("access_token").GetString() ?? "";
        var expiresIn = root.TryGetProperty("expires_in", out var ex) ? ex.GetInt32() : 3600;
        return new TokensCalendarioResult
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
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
        var token = accessToken;

        var client = _httpClientFactory.CreateClient();
        var calendarId = "primary";
        var timeMin = inicio.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
        var timeMax = fim.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
        var url = $"{EventsBaseUrl}/{Uri.EscapeDataString(calendarId)}/events?timeMin={Uri.EscapeDataString(timeMin)}&timeMax={Uri.EscapeDataString(timeMax)}&singleEvents=true&orderBy=startTime";
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode) return Array.Empty<EventoCalendarioExternoDto>();

        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);
        var items = doc.RootElement.TryGetProperty("items", out var arr) ? arr : (JsonElement?)null;
        if (items == null || items.Value.ValueKind != JsonValueKind.Array) return Array.Empty<EventoCalendarioExternoDto>();

        var lista = new List<EventoCalendarioExternoDto>();
        foreach (var ev in items.Value.EnumerateArray())
        {
            var id = ev.TryGetProperty("id", out var idProp) ? idProp.GetString() ?? "" : "";
            var summary = ev.TryGetProperty("summary", out var s) ? s.GetString() ?? "" : "";
            var desc = ev.TryGetProperty("description", out var d) ? d.GetString() : null;
            DateTime startDt = default, endDt = default;
            if (ev.TryGetProperty("start", out var start))
            {
                if (start.TryGetProperty("dateTime", out var dt)) startDt = DateTime.Parse(dt.GetString() ?? "").ToUniversalTime();
                else if (start.TryGetProperty("date", out var dateProp)) startDt = DateTime.Parse(dateProp.GetString() ?? "").ToUniversalTime();
            }
            if (ev.TryGetProperty("end", out var end))
            {
                if (end.TryGetProperty("dateTime", out var dt)) endDt = DateTime.Parse(dt.GetString() ?? "").ToUniversalTime();
                else if (end.TryGetProperty("date", out var dateProp)) endDt = DateTime.Parse(dateProp.GetString() ?? "").ToUniversalTime();
            }
            lista.Add(new EventoCalendarioExternoDto { IdExterno = id, Titulo = summary, Inicio = startDt, Fim = endDt, Descricao = desc });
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
        var token = accessToken;

        var payload = new
        {
            summary = titulo,
            description = descricao,
            start = new { dateTime = inicio.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"), timeZone = "UTC" },
            end = new { dateTime = fim.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"), timeZone = "UTC" }
        };
        var client = _httpClientFactory.CreateClient();
        var url = $"{EventsBaseUrl}/primary/events";
        var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        var response = await client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var id = root.TryGetProperty("id", out var idProp) ? idProp.GetString() ?? "" : "";
        var summary = root.TryGetProperty("summary", out var s) ? s.GetString() ?? "" : titulo;
        var desc = root.TryGetProperty("description", out var d) ? d.GetString() : descricao;
        DateTime startDt = inicio, endDt = fim;
        if (root.TryGetProperty("start", out var start) && start.TryGetProperty("dateTime", out var dt)) startDt = DateTime.Parse(dt.GetString() ?? "");
        if (root.TryGetProperty("end", out var end) && end.TryGetProperty("dateTime", out var edt)) endDt = DateTime.Parse(edt.GetString() ?? "");
        return new EventoCalendarioExternoDto { IdExterno = id, Titulo = summary, Inicio = startDt, Fim = endDt, Descricao = desc };
    }
}
