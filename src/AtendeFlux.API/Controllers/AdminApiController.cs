using AtendeFlux.Application.DTOs.Admin;
using AtendeFlux.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>
/// API do painel administrativo. Apenas usuários com role AdminSistema.
/// </summary>
[ApiController]
[Route("admin")]
[Authorize(Roles = "AdminSistema")]
public class AdminApiController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminApiController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    /// <summary>Dashboard com indicadores globais, top empresas/clientes e pendências.</summary>
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(AdminDashboardDto), 200)]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
    {
        var dto = await _adminService.ObterDashboardAdminAsync(ct);
        return Ok(dto);
    }

    /// <summary>Lista todas as empresas (tenants), exceto a empresa sistema.</summary>
    [HttpGet("empresas")]
    [ProducesResponseType(typeof(IReadOnlyList<EmpresaResumoDto>), 200)]
    public async Task<IActionResult> ListarEmpresas(CancellationToken ct)
    {
        var list = await _adminService.ListarEmpresasAsync(ct);
        return Ok(list);
    }

    /// <summary>Lista clientes de uma empresa com totais faturado/pendente.</summary>
    [HttpGet("empresas/{empresaId:guid}/clientes")]
    [ProducesResponseType(typeof(IReadOnlyList<ClienteResumoAdminDto>), 200)]
    public async Task<IActionResult> ListarClientesPorEmpresa(Guid empresaId, CancellationToken ct)
    {
        var list = await _adminService.ListarClientesPorEmpresaAsync(empresaId, ct);
        return Ok(list);
    }

    /// <summary>Obtém configuração de e-mail (host, porta, etc.).</summary>
    [HttpGet("configuracoes/email")]
    [ProducesResponseType(typeof(ConfiguracaoEmailDto), 200)]
    public async Task<IActionResult> ObterConfiguracaoEmail(CancellationToken ct)
    {
        var dto = await _adminService.ObterConfiguracaoEmailAsync(ct);
        return Ok(dto);
    }

    /// <summary>Salva configuração de e-mail.</summary>
    [HttpPut("configuracoes/email")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> SalvarConfiguracaoEmail([FromBody] ConfiguracaoEmailDto dto, CancellationToken ct)
    {
        await _adminService.SalvarConfiguracaoEmailAsync(dto, ct);
        return NoContent();
    }

    /// <summary>Obtém todas as configurações do sistema (chave-valor).</summary>
    [HttpGet("configuracoes")]
    [ProducesResponseType(typeof(ConfiguracaoSistemaDto), 200)]
    public async Task<IActionResult> ObterConfiguracaoSistema(CancellationToken ct)
    {
        var dto = await _adminService.ObterConfiguracaoSistemaAsync(ct);
        return Ok(dto);
    }

    /// <summary>Salva configurações do sistema.</summary>
    [HttpPut("configuracoes")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> SalvarConfiguracaoSistema([FromBody] ConfiguracaoSistemaDto dto, CancellationToken ct)
    {
        await _adminService.SalvarConfiguracaoSistemaAsync(dto, ct);
        return NoContent();
    }
}
