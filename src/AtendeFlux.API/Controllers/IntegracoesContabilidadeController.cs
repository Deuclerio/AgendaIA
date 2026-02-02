using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Application.Interfaces.Integracoes;
using AtendeFlux.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

[ApiController]
[Route("integracoes/contabilidade")]
[Authorize]
public class IntegracoesContabilidadeController : ControllerBase
{
    private readonly IIntegracoesContabilidadeService _service;
    private readonly ITenantContext _tenant;

    public IntegracoesContabilidadeController(IIntegracoesContabilidadeService service, ITenantContext tenant)
    {
        _service = service;
        _tenant = tenant;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<IntegracaoContabilidadeDto>), 200)]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var list = await _service.ListarPorEmpresaAsync(_tenant.EmpresaId.Value, ct);
        return Ok(list);
    }

    [HttpPost]
    [ProducesResponseType(typeof(IntegracaoContabilidadeDto), 200)]
    public async Task<IActionResult> CriarOuAtualizar([FromBody] IntegracaoContabilidadeCreateDto dto, CancellationToken ct)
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
        if (!Enum.IsDefined(typeof(ProvedorContabilidade), provedor)) return BadRequest();
        await _service.DesativarAsync(_tenant.EmpresaId.Value, (ProvedorContabilidade)provedor, ct);
        return NoContent();
    }

    [HttpPost("testar/{provedor:int}")]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> TestarConexao(int provedor, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        if (!Enum.IsDefined(typeof(ProvedorContabilidade), provedor)) return BadRequest();
        var ok = await _service.TestarConexaoAsync(_tenant.EmpresaId.Value, (ProvedorContabilidade)provedor, ct);
        return Ok(new { conectado = ok });
    }

    [HttpPost("lancamento")]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> EnviarLancamento([FromBody] LancamentoContabilidadeDto dto, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var ok = await _service.EnviarLancamentoAsync(_tenant.EmpresaId.Value, dto, ct);
        return Ok(new { enviado = ok });
    }
}
