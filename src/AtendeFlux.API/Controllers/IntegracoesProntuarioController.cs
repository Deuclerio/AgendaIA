using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Application.Interfaces.Integracoes;
using AtendeFlux.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

[ApiController]
[Route("integracoes/prontuario")]
[Authorize]
public class IntegracoesProntuarioController : ControllerBase
{
    private readonly IIntegracoesProntuarioService _service;
    private readonly ITenantContext _tenant;

    public IntegracoesProntuarioController(IIntegracoesProntuarioService service, ITenantContext tenant)
    {
        _service = service;
        _tenant = tenant;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<IntegracaoProntuarioDto>), 200)]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var list = await _service.ListarPorEmpresaAsync(_tenant.EmpresaId.Value, ct);
        return Ok(list);
    }

    [HttpPost]
    [ProducesResponseType(typeof(IntegracaoProntuarioDto), 200)]
    public async Task<IActionResult> CriarOuAtualizar([FromBody] IntegracaoProntuarioCreateDto dto, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var result = await _service.CriarOuAtualizarAsync(_tenant.EmpresaId.Value, dto, ct);
        return Ok(result);
    }

    [HttpDelete("{provedor:int}")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Desativar(int provedor, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        if (!Enum.IsDefined(typeof(ProvedorProntuario), provedor)) return BadRequest();
        await _service.DesativarAsync(_tenant.EmpresaId.Value, (ProvedorProntuario)provedor, ct);
        return NoContent();
    }

    [HttpPost("testar/{provedor:int}")]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> TestarConexao(int provedor, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        if (!Enum.IsDefined(typeof(ProvedorProntuario), provedor)) return BadRequest();
        var ok = await _service.TestarConexaoAsync(_tenant.EmpresaId.Value, (ProvedorProntuario)provedor, ct);
        return Ok(new { conectado = ok });
    }

    [HttpGet("buscar-paciente")]
    [ProducesResponseType(typeof(ProntuarioPacienteDto), 200)]
    public async Task<IActionResult> BuscarPaciente([FromQuery] string q, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        if (string.IsNullOrWhiteSpace(q)) return BadRequest();
        var paciente = await _service.BuscarPacienteAsync(_tenant.EmpresaId.Value, q.Trim(), ct);
        return paciente == null ? NotFound() : Ok(paciente);
    }
}
