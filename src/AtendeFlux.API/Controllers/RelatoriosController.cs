using AtendeFlux.Application.DTOs.Relatorios;
using AtendeFlux.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

[ApiController]
[Route("relatorios")]
[Authorize]
public class RelatoriosController : ControllerBase
{
    private readonly IRelatoriosService _relatoriosService;
    private readonly ITenantContext _tenant;

    public RelatoriosController(IRelatoriosService relatoriosService, ITenantContext tenant)
    {
        _relatoriosService = relatoriosService;
        _tenant = tenant;
    }

    [HttpGet("faltas")]
    [ProducesResponseType(typeof(RelatorioFaltasDto), 200)]
    public async Task<IActionResult> Faltas([FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim, [FromQuery] Guid? clienteId, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var dto = await _relatoriosService.ObterFaltasAsync(_tenant.EmpresaId.Value, dataInicio.Date, dataFim.Date, clienteId: clienteId, ct: ct);
        return Ok(dto);
    }

    [HttpGet("cancelamentos")]
    [ProducesResponseType(typeof(RelatorioCancelamentosDto), 200)]
    public async Task<IActionResult> Cancelamentos([FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim, [FromQuery] Guid? clienteId, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var dto = await _relatoriosService.ObterCancelamentosAsync(_tenant.EmpresaId.Value, dataInicio.Date, dataFim.Date, clienteId: clienteId, ct: ct);
        return Ok(dto);
    }

    [HttpGet("receita")]
    [ProducesResponseType(typeof(RelatorioReceitaDto), 200)]
    public async Task<IActionResult> Receita([FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim, [FromQuery] Guid? clienteId, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var dto = await _relatoriosService.ObterReceitaPorPeriodoAsync(_tenant.EmpresaId.Value, dataInicio.Date, dataFim.Date, clienteId: clienteId, ct: ct);
        return Ok(dto);
    }
}
