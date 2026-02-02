using AtendeFlux.Application.DTOs.Encaixe;
using AtendeFlux.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

[ApiController]
[Route("encaixes")]
[Authorize]
public class EncaixesController : ControllerBase
{
    private readonly IEncaixeService _encaixeService;
    private readonly ITenantContext _tenant;

    public EncaixesController(IEncaixeService encaixeService, ITenantContext tenant)
    {
        _encaixeService = encaixeService;
        _tenant = tenant;
    }

    /// <summary>Lista encaixes disponíveis (buracos na agenda). Query opcional: data.</summary>
    [HttpGet("disponiveis")]
    [ProducesResponseType(typeof(IReadOnlyList<EncaixeDisponivelDto>), 200)]
    public async Task<IActionResult> Disponiveis([FromQuery] DateTime? data, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var list = await _encaixeService.ListarEncaixesDisponiveisAsync(_tenant.EmpresaId.Value, data, ct);
        return Ok(list);
    }

    /// <summary>Cliente entra na fila de encaixe.</summary>
    [HttpPost("entrar")]
    [ProducesResponseType(typeof(Guid), 201)]
    public async Task<IActionResult> Entrar([FromBody] EntrarFilaEncaixeDto dto, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var id = await _encaixeService.EntrarNaFilaAsync(_tenant.EmpresaId.Value, dto, ct);
        return CreatedAtAction(nameof(Disponiveis), new { id }, new { id });
    }
}
