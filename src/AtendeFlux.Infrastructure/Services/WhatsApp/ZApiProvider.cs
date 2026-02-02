using System.Net.Http.Json;
using System.Text.Json;

namespace AtendeFlux.Infrastructure.Services.WhatsApp;

public class ZApiProvider : IWhatsAppProvider
{
    public string Nome => "ZApi";
    private readonly HttpClient _http;
    private readonly WhatsAppOptions _options;

    public ZApiProvider(HttpClient http, Microsoft.Extensions.Options.IOptions<WhatsAppOptions> options)
    {
        _http = http;
        _options = options.Value;
        if (!string.IsNullOrEmpty(_options.ZApiBaseUrl))
            _http.BaseAddress = new Uri(_options.ZApiBaseUrl.TrimEnd('/') + "/");
    }

    public async Task EnviarTextoAsync(string to, string text, string? instanceIdOrFrom = null, string? token = null, CancellationToken ct = default)
    {
        var instanceId = instanceIdOrFrom ?? _options.ZApiInstanceId;
        var apiToken = token ?? _options.ZApiToken;
        if (string.IsNullOrEmpty(instanceId) || string.IsNullOrEmpty(apiToken))
            return;

        var phone = NormalizarTelefone(to);
        var url = $"instances/{instanceId}/token/{apiToken}/send-text";
        var body = new { phone = phone, message = text };
        var res = await _http.PostAsJsonAsync(url, body, ct);
        res.EnsureSuccessStatusCode();
    }

    private static string NormalizarTelefone(string tel)
    {
        var d = new string(tel.Where(char.IsDigit).ToArray());
        return d.StartsWith("55") ? d : "55" + d;
    }
}
