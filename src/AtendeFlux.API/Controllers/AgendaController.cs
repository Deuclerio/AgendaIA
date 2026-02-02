using AtendeFlux.Application.DTOs.Agenda;
using AtendeFlux.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

[ApiController]
[Route("agenda")]
[Authorize]
public class AgendaController : ControllerBase
{
    private readonly IAgendaService _agendaService;
    private readonly ITenantContext _tenant;

    public AgendaController(IAgendaService agendaService, ITenantContext tenant)
    {
        _agendaService = agendaService;
        _tenant = tenant;
    }

    /// <summary>Agenda do dia. Query: data (yyyy-MM-dd). AdminSistema pode passar empresaId e clienteId para filtrar.</summary>
    [HttpGet("dia")]
    [ProducesResponseType(typeof(IReadOnlyList<object>), 200)]
    public async Task<IActionResult> Dia([FromQuery] DateTime? data, [FromQuery] Guid? empresaId, [FromQuery] Guid? clienteId, CancellationToken ct)
    {
        Guid effectiveEmpresaId;
        if (string.Equals(_tenant.Role, "AdminSistema", StringComparison.OrdinalIgnoreCase) && empresaId.HasValue)
            effectiveEmpresaId = empresaId.Value;
        else if (_tenant.EmpresaId.HasValue)
            effectiveEmpresaId = _tenant.EmpresaId.Value;
        else
            return Unauthorized();
        var d = data?.Date ?? DateTime.UtcNow.Date;
        var list = await _agendaService.ObterAgendaDiaAsync(effectiveEmpresaId, d, clienteId, ct);
        return Ok(list);
    }

    /// <summary>Agenda da semana. Query: dataInicio (yyyy-MM-dd).</summary>
    [HttpGet("semana")]
    [ProducesResponseType(typeof(IReadOnlyList<object>), 200)]
    public async Task<IActionResult> Semana([FromQuery] DateTime? dataInicio, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var d = dataInicio?.Date ?? DateTime.UtcNow.Date;
        var list = await _agendaService.ObterAgendaSemanaAsync(_tenant.EmpresaId.Value, d, ct);
        return Ok(list);
    }

    /// <summary>Slots livres para um dia e duração. Query: data, duracaoMinutos.</summary>
    [HttpGet("slots-livres")]
    [ProducesResponseType(typeof(IReadOnlyList<SlotLivereDto>), 200)]
    public async Task<IActionResult> SlotsLivres([FromQuery] DateTime? data, [FromQuery] int duracaoMinutos = 30, CancellationToken ct = default)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var d = data?.Date ?? DateTime.UtcNow.Date;
        var list = await _agendaService.ObterSlotsLivresAsync(_tenant.EmpresaId.Value, d, duracaoMinutos, ct);
        return Ok(list);
    }
}
