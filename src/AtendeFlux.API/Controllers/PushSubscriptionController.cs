using System.Security.Claims;
using AtendeFlux.API.Common;
using AtendeFlux.Application.DTOs.Push;
using AtendeFlux.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>
/// API para inscrição em notificações push e envio de teste (SOLID: Controller fino, delega para serviços).
/// </summary>
[ApiController]
[Route("api/push")]
[Authorize]
public class PushSubscriptionController : ControllerBase
{
    private readonly IPushSubscriptionService _pushSubscriptionService;
    private readonly IPushNotificationSender _pushNotificationSender;
    private readonly IValidator<PushSubscribeRequestDto> _subscribeValidator;

    public PushSubscriptionController(
        IPushSubscriptionService pushSubscriptionService,
        IPushNotificationSender pushNotificationSender,
        IValidator<PushSubscribeRequestDto> subscribeValidator)
    {
        _pushSubscriptionService = pushSubscriptionService;
        _pushNotificationSender = pushNotificationSender;
        _subscribeValidator = subscribeValidator;
    }

    /// <summary>Retorna a chave pública VAPID para o cliente assinar no browser.</summary>
    [HttpGet("vapid-public-key")]
    [ProducesResponseType(typeof(object), 200)]
    public IActionResult GetVapidPublicKey()
    {
        var key = _pushSubscriptionService.GetVapidPublicKey();
        return Ok(new { vapidPublicKey = key });
    }

    /// <summary>Registra ou atualiza uma inscrição push do usuário autenticado.</summary>
    [HttpPost("subscribe")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> Subscribe([FromBody] PushSubscribeRequestDto dto, CancellationToken ct)
    {
        var validation = await _subscribeValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        var usuarioId = GetUsuarioId();
        if (usuarioId == null)
            return Unauthorized();

        await _pushSubscriptionService.SubscribeAsync(usuarioId.Value, dto, ct);
        return NoContent();
    }

    /// <summary>Remove uma inscrição push pelo endpoint.</summary>
    [HttpDelete("unsubscribe")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> Unsubscribe([FromQuery] string endpoint, CancellationToken ct)
    {
        var usuarioId = GetUsuarioId();
        if (usuarioId == null)
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(endpoint))
            return BadRequest(ApiMessages.EndpointObrigatorio);

        await _pushSubscriptionService.UnsubscribeAsync(usuarioId.Value, endpoint, ct);
        return NoContent();
    }

    /// <summary>Lista inscrições push do usuário autenticado.</summary>
    [HttpGet("subscriptions")]
    [ProducesResponseType(typeof(IReadOnlyList<PushSubscriptionDto>), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> ListSubscriptions(CancellationToken ct)
    {
        var usuarioId = GetUsuarioId();
        if (usuarioId == null)
            return Unauthorized();

        var list = await _pushSubscriptionService.GetByUsuarioAsync(usuarioId.Value, ct);
        return Ok(list);
    }

    /// <summary>Envia uma notificação de teste para o usuário autenticado.</summary>
    [HttpPost("test")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> SendTest(CancellationToken ct)
    {
        var usuarioId = GetUsuarioId();
        if (usuarioId == null)
            return Unauthorized();

        await _pushNotificationSender.SendToUserAsync(usuarioId.Value, new PushPayloadDto
        {
            Title = "AtendeFlux",
            Body = "Notificação de teste. Push está funcionando!",
            Tag = "test"
        }, ct);
        return NoContent();
    }

    private Guid? GetUsuarioId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return string.IsNullOrEmpty(claim) || !Guid.TryParse(claim, out var id) ? null : id;
    }
}
