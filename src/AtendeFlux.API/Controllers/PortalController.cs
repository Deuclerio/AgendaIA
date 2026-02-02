using AtendeFlux.API.Common;
using AtendeFlux.Application.DTOs.Agendamento;
using AtendeFlux.Application.DTOs.Servico;
using AtendeFlux.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>API pública do portal de agendamento. Cliente agenda sem login na empresa cadastrada.</summary>
[ApiController]
[Route("api/portal")]
[AllowAnonymous]
public class PortalController : ControllerBase
{
    private readonly IPortalAgendamentoService _portalService;
    private readonly IValidator<AgendamentoPortalCreateDto> _validator;

    public PortalController(IPortalAgendamentoService portalService, IValidator<AgendamentoPortalCreateDto> validator)
    {
        _portalService = portalService;
        _validator = validator;
    }

    /// <summary>Dados públicos da empresa (nome). Retorna 404 se não existir ou estiver bloqueada.</summary>
    [HttpGet("empresas/{empresaId:guid}")]
    [ProducesResponseType(typeof(Application.DTOs.Empresa.EmpresaPublicoDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObterEmpresa(Guid empresaId, CancellationToken ct)
    {
        var empresa = await _portalService.ObterEmpresaPublicoAsync(empresaId, ct);
        if (empresa == null) return NotFound();
        return Ok(empresa);
    }

    /// <summary>Lista serviços da empresa para o portal.</summary>
    [HttpGet("empresas/{empresaId:guid}/servicos")]
    [ProducesResponseType(typeof(IReadOnlyList<ServicoDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ListarServicos(Guid empresaId, CancellationToken ct)
    {
        var empresa = await _portalService.ObterEmpresaPublicoAsync(empresaId, ct);
        if (empresa == null) return NotFound();
        var list = await _portalService.ListarServicosAsync(empresaId, ct);
        return Ok(list);
    }

    /// <summary>Slots livres no dia. Query: data (yyyy-MM-dd), duracaoMinutos.</summary>
    [HttpGet("empresas/{empresaId:guid}/slots-livres")]
    [ProducesResponseType(typeof(IReadOnlyList<Application.DTOs.Agenda.SlotLivereDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> SlotsLivres(Guid empresaId, [FromQuery] DateTime? data, [FromQuery] int duracaoMinutos = 30, CancellationToken ct = default)
    {
        var empresa = await _portalService.ObterEmpresaPublicoAsync(empresaId, ct);
        if (empresa == null) return NotFound();
        var d = data?.Date ?? DateTime.UtcNow.Date;
        var list = await _portalService.ObterSlotsLivresAsync(empresaId, d, duracaoMinutos, ct);
        return Ok(list);
    }

    /// <summary>Cria agendamento pelo portal (cliente criado ou encontrado por e-mail).</summary>
    [HttpPost("empresas/{empresaId:guid}/agendamentos")]
    [ProducesResponseType(typeof(AgendamentoDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> CriarAgendamento(Guid empresaId, [FromBody] AgendamentoPortalCreateDto dto, CancellationToken ct)
    {
        var empresa = await _portalService.ObterEmpresaPublicoAsync(empresaId, ct);
        if (empresa == null) return NotFound();

        var validation = await _validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        try
        {
            var result = await _portalService.CriarAgendamentoPortalAsync(empresaId, dto, ct);
            return Created($"/api/portal/empresas/{empresaId}/agendamentos/{result.Id}", result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiMessages.ComMensagem(ex.Message));
        }
    }
}
