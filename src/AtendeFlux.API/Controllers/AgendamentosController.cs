using AtendeFlux.API.Common;
using AtendeFlux.Application.DTOs.Agendamento;
using AtendeFlux.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

[ApiController]
[Route("agendamentos")]
[Authorize]
public class AgendamentosController : ControllerBase
{
    private readonly IAgendamentoService _agendamentoService;
    private readonly IReencaixeAutomaticoService _reencaixeAutomatico;
    private readonly ITenantContext _tenant;
    private readonly IValidator<AgendamentoCreateDto> _validator;

    public AgendamentosController(
        IAgendamentoService agendamentoService,
        IReencaixeAutomaticoService reencaixeAutomatico,
        ITenantContext tenant,
        IValidator<AgendamentoCreateDto> validator)
    {
        _agendamentoService = agendamentoService;
        _reencaixeAutomatico = reencaixeAutomatico;
        _tenant = tenant;
        _validator = validator;
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AgendamentoDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var dto = await _agendamentoService.ObterPorIdAsync(_tenant.EmpresaId.Value, id, ct);
        if (dto == null) return NotFound();
        return Ok(dto);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AgendamentoDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Criar([FromBody] AgendamentoCreateDto dto, CancellationToken ct)
    {
        Guid empresaId;
        if (string.Equals(_tenant.Role, "AdminSistema", StringComparison.OrdinalIgnoreCase) && dto.EmpresaId.HasValue)
            empresaId = dto.EmpresaId.Value;
        else if (_tenant.EmpresaId.HasValue)
            empresaId = _tenant.EmpresaId.Value;
        else
            return Unauthorized();
        var validation = await _validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        try
        {
            var result = await _agendamentoService.CriarAsync(empresaId, dto, ct);
            return CreatedAtAction(nameof(Obter), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiMessages.ComMensagem(ex.Message));
        }
    }

    [HttpPost("{id:guid}/confirmar")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Confirmar(Guid id, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var ok = await _agendamentoService.ConfirmarAsync(_tenant.EmpresaId.Value, id, ct);
        if (!ok) return NotFound();
        return Ok(ApiMessages.Confirmado("Agendamento"));
    }

    [HttpPost("{id:guid}/cancelar")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Cancelar(Guid id, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var ok = await _agendamentoService.CancelarAsync(_tenant.EmpresaId.Value, id, ct);
        if (!ok) return NotFound();
        await _reencaixeAutomatico.ExecutarReencaixeAsync(_tenant.EmpresaId.Value, id, ct);
        return Ok(ApiMessages.Cancelado("Agendamento"));
    }

    [HttpPost("{id:guid}/marcar-faltou")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> MarcarFaltou(Guid id, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var ok = await _agendamentoService.MarcarFaltouAsync(_tenant.EmpresaId.Value, id, ct);
        if (!ok) return NotFound();
        return Ok(ApiMessages.MarcadoComo("faltou"));
    }

    [HttpPost("{id:guid}/concluir")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Concluir(Guid id, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var ok = await _agendamentoService.MarcarConcluidoAsync(_tenant.EmpresaId.Value, id, ct);
        if (!ok) return NotFound();
        return Ok(ApiMessages.Concluido("Agendamento"));
    }
}
