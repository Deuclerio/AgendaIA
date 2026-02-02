using AtendeFlux.Application.DTOs.Servico;
using AtendeFlux.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

[ApiController]
[Route("servicos")]
[Authorize]
public class ServicosController : ControllerBase
{
    private readonly IServicoService _servicoService;
    private readonly ITenantContext _tenant;
    private readonly IValidator<ServicoCreateDto> _createValidator;
    private readonly IValidator<ServicoUpdateDto> _updateValidator;

    public ServicosController(
        IServicoService servicoService,
        ITenantContext tenant,
        IValidator<ServicoCreateDto> createValidator,
        IValidator<ServicoUpdateDto> updateValidator)
    {
        _servicoService = servicoService;
        _tenant = tenant;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ServicoDto>), 200)]
    public async Task<IActionResult> Listar([FromQuery] string? q, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var list = await _servicoService.ListarAsync(_tenant.EmpresaId.Value, q, ct);
        return Ok(list);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ServicoDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var dto = await _servicoService.ObterPorIdAsync(_tenant.EmpresaId.Value, id, ct);
        if (dto == null) return NotFound();
        return Ok(dto);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ServicoDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Criar([FromBody] ServicoCreateDto dto, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        var result = await _servicoService.CriarAsync(_tenant.EmpresaId.Value, dto, ct);
        return CreatedAtAction(nameof(Obter), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ServicoDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] ServicoUpdateDto dto, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        var result = await _servicoService.AtualizarAsync(_tenant.EmpresaId.Value, id, dto, ct);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var ok = await _servicoService.ExcluirAsync(_tenant.EmpresaId.Value, id, ct);
        if (!ok) return NotFound();
        return NoContent();
    }
}
