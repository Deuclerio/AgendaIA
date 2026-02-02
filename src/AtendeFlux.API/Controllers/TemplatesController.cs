using AtendeFlux.API.Common;
using AtendeFlux.Application.DTOs.Template;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>API de templates por segmento para onboarding (estética, clínica, consultório).</summary>
[ApiController]
[Route("templates")]
public class TemplatesController : ControllerBase
{
    private readonly ITemplateOnboardingService _templateService;
    private readonly ITenantContext _tenant;

    public TemplatesController(ITemplateOnboardingService templateService, ITenantContext tenant)
    {
        _templateService = templateService;
        _tenant = tenant;
    }

    /// <summary>Lista todos os templates disponíveis (público para landing/onboarding).</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<TemplateSegmentoDto>), 200)]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        var list = await _templateService.ListarTemplatesAsync(ct);
        return Ok(list);
    }

    /// <summary>Obtém o preview de um template pelo segmento (0=Estética, 1=Clínica, 2=Consultório).</summary>
    [HttpGet("{segmento:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TemplateSegmentoDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObterPorSegmento(int segmento, CancellationToken ct)
    {
        if (!Enum.IsDefined(typeof(SegmentoEmpresa), segmento))
            return BadRequest("Segmento inválido. Use 0=Estética, 1=Clínica, 2=Consultório.");
        var dto = await _templateService.ObterTemplatePorSegmentoAsync((SegmentoEmpresa)segmento, ct);
        if (dto == null) return NotFound();
        return Ok(dto);
    }

    /// <summary>Aplica o template à empresa do usuário autenticado (atualiza agenda e cria serviços).</summary>
    [HttpPost("aplicar")]
    [Authorize]
    [ProducesResponseType(typeof(ResultadoAplicarTemplateDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> Aplicar([FromBody] AplicarTemplateDto dto, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        if (!Enum.IsDefined(typeof(SegmentoEmpresa), (int)dto.Segmento))
            return BadRequest("Segmento inválido. Use 0=Estética, 1=Clínica, 2=Consultório.");
        try
        {
            var resultado = await _templateService.AplicarTemplateAsync(_tenant.EmpresaId.Value, dto.Segmento, ct);
            return Ok(resultado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiMessages.ComMensagem(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiMessages.ComMensagem(ex.Message));
        }
    }
}
