using AtendeFlux.API.Common;
using AtendeFlux.Application.DTOs.Financeiro;
using AtendeFlux.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

[ApiController]
[Route("financeiro")]
[Authorize]
public class FinanceiroController : ControllerBase
{
    private readonly IFinanceiroService _financeiroService;
    private readonly ITenantContext _tenant;

    public FinanceiroController(IFinanceiroService financeiroService, ITenantContext tenant)
    {
        _financeiroService = financeiroService;
        _tenant = tenant;
    }

    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(FinanceiroDashboardDto), 200)]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var dto = await _financeiroService.ObterDashboardAsync(_tenant.EmpresaId.Value, ct);
        return Ok(dto);
    }

    [HttpPost("registrar-pagamento")]
    [ProducesResponseType(200)]
    public async Task<IActionResult> RegistrarPagamento(
        [FromQuery] Guid agendamentoId,
        [FromQuery] decimal valor,
        [FromQuery] bool pago,
        CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        await _financeiroService.RegistrarPagamentoAsync(_tenant.EmpresaId.Value, agendamentoId, valor, pago, ct);
        return Ok(ApiMessages.Registrado("Pagamento"));
    }
}
