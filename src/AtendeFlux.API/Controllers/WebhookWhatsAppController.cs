using AtendeFlux.Application.DTOs.WhatsApp;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Infrastructure.Constants;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AtendeFlux.API.Controllers;

[ApiController]
[Route("webhook")]
public class WebhookWhatsAppController : ControllerBase
{
    private readonly IWhatsAppWebhookProcessor _processor;
    private readonly ILogger<WebhookWhatsAppController> _logger;

    public WebhookWhatsAppController(IWhatsAppWebhookProcessor processor, ILogger<WebhookWhatsAppController> logger)
    {
        _processor = processor;
        _logger = logger;
    }

    /// <summary>Recebe callbacks do Z-API ou Twilio e processa respostas do cliente (SIM/NAO/REAGENDAR).</summary>
    [HttpPost("whatsapp")]
    public async Task<IActionResult> WhatsApp([FromBody] JsonElement body, [FromQuery] Guid? empresaId, CancellationToken ct)
    {
        WebhookPayloadDto payload;
        try
        {
            payload = NormalizarPayload(body);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Webhook WhatsApp: payload inválido");
            return BadRequest();
        }

        if (string.IsNullOrWhiteSpace(payload.From) || string.IsNullOrWhiteSpace(payload.Body))
        {
            return Ok();
        }

        var resultado = await _processor.ProcessarAsync(payload, empresaId, ct);
        if (!resultado.Processado && !string.IsNullOrEmpty(resultado.MensagemErro))
            return BadRequest(resultado.MensagemErro);

        return Ok(new { Acao = resultado.Acao });
    }

    private static WebhookPayloadDto NormalizarPayload(JsonElement body)
    {
        string? from = null;
        if (body.TryGetProperty("phone", out var phoneZ)) from = phoneZ.GetString();
        else if (body.TryGetProperty("from", out var fromZ)) from = fromZ.GetString();
        if (from != null)
        {
            var to = body.TryGetProperty("instanceId", out var inst) ? inst.GetString() : "";
            var text = body.TryGetProperty("text", out var t) ? t.GetString() : (body.TryGetProperty("body", out var b) ? b.GetString() : "");
            return new WebhookPayloadDto { From = from, To = to ?? "", Body = text ?? "", Provider = "ZApi" };
        }

        if (body.TryGetProperty("From", out var fromTw) && body.TryGetProperty("To", out var toTw))
        {
            var fromVal = fromTw.GetString()?.Replace("whatsapp:", "") ?? "";
            var toVal = toTw.GetString()?.Replace("whatsapp:", "") ?? "";
            var text = body.TryGetProperty("Body", out var b) ? b.GetString() : "";
            return new WebhookPayloadDto { From = fromVal, To = toVal, Body = text ?? "", Provider = "Twilio" };
        }

        throw new InvalidOperationException(InfrastructureConstants.MensagensErro.FormatoPayloadWebhookNaoReconhecido);
    }
}
