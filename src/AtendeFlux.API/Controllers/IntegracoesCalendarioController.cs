using AtendeFlux.API.Common;
using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Application.Interfaces.Integracoes;
using AtendeFlux.Domain.Constants;
using AtendeFlux.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

[ApiController]
[Route("integracoes/calendario")]
[Authorize]
public class IntegracoesCalendarioController : ControllerBase
{
    private readonly IIntegracoesCalendarioService _service;
    private readonly ITenantContext _tenant;

    public IntegracoesCalendarioController(IIntegracoesCalendarioService service, ITenantContext tenant)
    {
        _service = service;
        _tenant = tenant;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<IntegracaoCalendarioDto>), 200)]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var list = await _service.ListarPorEmpresaAsync(_tenant.EmpresaId.Value, ct);
        return Ok(list);
    }

    [HttpGet("oauth/url")]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> ObterUrlOAuth([FromQuery] int provedor, [FromQuery] string redirectUri, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        if (!Enum.IsDefined(typeof(ProvedorCalendario), provedor)) return BadRequest("Provedor inválido.");
        var url = await _service.IniciarOAuthAsync(_tenant.EmpresaId.Value, (ProvedorCalendario)provedor, redirectUri, ct);
        return Ok(new { url });
    }

    [HttpPost("oauth/callback")]
    [ProducesResponseType(200)]
    public async Task<IActionResult> ConcluirOAuth([FromQuery] string state, [FromQuery] string code, [FromQuery] string redirectUri, CancellationToken ct)
    {
        var parts = state?.Split('|');
        if (parts == null || parts.Length < 2 || !Guid.TryParse(parts[0].Replace("-", ""), out var empresaId))
            return BadRequest("State inválido.");
        if (!int.TryParse(parts[1], out var provedorNum) || !Enum.IsDefined(typeof(ProvedorCalendario), provedorNum))
            return BadRequest("Provedor inválido.");
        var ok = await _service.ConcluirOAuthAsync(empresaId, (ProvedorCalendario)provedorNum, code, redirectUri, ct);
        return ok ? Ok(ApiMessages.Conectado(NomesIntegracao.Calendario)) : BadRequest();
    }

    [HttpDelete("{provedor:int}")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Desativar(int provedor, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        if (!Enum.IsDefined(typeof(ProvedorCalendario), provedor)) return BadRequest();
        await _service.DesativarAsync(_tenant.EmpresaId.Value, (ProvedorCalendario)provedor, ct);
        return NoContent();
    }

    [HttpGet("eventos-externos")]
    [ProducesResponseType(typeof(IReadOnlyList<EventoCalendarioExternoDto>), 200)]
    public async Task<IActionResult> EventosExternos([FromQuery] DateTime? inicio, [FromQuery] DateTime? fim, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var i = inicio ?? DateTime.UtcNow.Date;
        var f = fim ?? i.AddDays(7);
        var list = await _service.ListarEventosExternosAsync(_tenant.EmpresaId.Value, i, f, ct);
        return Ok(list);
    }
}
