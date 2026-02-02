using AtendeFlux.Application.DTOs.Empresa;
using AtendeFlux.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

[ApiController]
[Route("empresas")]
public class EmpresasController : ControllerBase
{
    private readonly IEmpresaService _empresaService;
    private readonly IValidator<EmpresaCreateDto> _validator;

    public EmpresasController(IEmpresaService empresaService, IValidator<EmpresaCreateDto> validator)
    {
        _empresaService = empresaService;
        _validator = validator;
    }

    /// <summary>Cria nova empresa com dono (trial 60 dias).</summary>
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Guid), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Criar([FromBody] EmpresaCreateDto dto, CancellationToken ct)
    {
        var validation = await _validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        var id = await _empresaService.CriarEmpresaComDonoAsync(dto, ct);
        return CreatedAtAction(nameof(Criar), new { id }, new { id });
    }
}
