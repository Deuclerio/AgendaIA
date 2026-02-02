using System.Security.Claims;
using AtendeFlux.Application.DTOs.Admin;
using AtendeFlux.Application.DTOs.Servico;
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
    private readonly IServicoService _servicoService;

    public AdminApiController(IAdminService adminService, IServicoService servicoService)
    {
        _adminService = adminService;
        _servicoService = servicoService;
    }

    /// <summary>Dashboard com indicadores globais, top empresas/clientes e pendências.</summary>
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(AdminDashboardDto), 200)]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
    {
        var dto = await _adminService.ObterDashboardAdminAsync(ct);
        return Ok(dto);
    }

    /// <summary>Lista todas as empresas (tenants), exceto a empresa sistema. Query q para autocomplete.</summary>
    [HttpGet("empresas")]
    [ProducesResponseType(typeof(IReadOnlyList<EmpresaResumoDto>), 200)]
    public async Task<IActionResult> ListarEmpresas([FromQuery] string? q, CancellationToken ct)
    {
        var list = await _adminService.ListarEmpresasAsync(q, ct);
        return Ok(list);
    }

    /// <summary>Lista clientes de uma empresa com totais faturado/pendente. Query q para autocomplete.</summary>
    [HttpGet("empresas/{empresaId:guid}/clientes")]
    [ProducesResponseType(typeof(IReadOnlyList<ClienteResumoAdminDto>), 200)]
    public async Task<IActionResult> ListarClientesPorEmpresa(Guid empresaId, [FromQuery] string? q, CancellationToken ct)
    {
        var list = await _adminService.ListarClientesPorEmpresaAsync(empresaId, q, ct);
        return Ok(list);
    }

    /// <summary>Lista serviços de uma empresa (para dropdown de novo agendamento no contexto admin).</summary>
    [HttpGet("empresas/{empresaId:guid}/servicos")]
    [ProducesResponseType(typeof(IReadOnlyList<ServicoDto>), 200)]
    public async Task<IActionResult> ListarServicosPorEmpresa(Guid empresaId, CancellationToken ct)
    {
        var list = await _servicoService.ListarAsync(empresaId, null, ct);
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

    /// <summary>Lista solicitações de cadastro (pendentes, aprovadas, rejeitadas). Filtros: status (0=Pendente,1=Aprovado,2=Rejeitado), tipo (0=Cliente Final, 1=Empresa), q=busca.</summary>
    [HttpGet("solicitacoes-cadastro")]
    [ProducesResponseType(typeof(IReadOnlyList<SolicitacaoCadastroDto>), 200)]
    public async Task<IActionResult> ListarSolicitacoesCadastro([FromQuery] int? status, [FromQuery] int? tipo, [FromQuery] string? q, CancellationToken ct)
    {
        var list = await _adminService.ListarSolicitacoesCadastroAsync(status, tipo, q, ct);
        return Ok(list);
    }

    /// <summary>Obtém detalhes completos de uma solicitação de cadastro.</summary>
    [HttpGet("solicitacoes-cadastro/{id:guid}")]
    [ProducesResponseType(typeof(SolicitacaoCadastroDetalheDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObterSolicitacaoCadastro(Guid id, CancellationToken ct)
    {
        var dto = await _adminService.ObterSolicitacaoCadastroAsync(id, ct);
        if (dto == null) return NotFound();
        return Ok(dto);
    }

    /// <summary>Aprova uma solicitação de cadastro. Cria empresa e usuário, envia email de boas-vindas.</summary>
    [HttpPost("solicitacoes-cadastro/{solicitacaoId:guid}/aprovar")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> AprovarSolicitacaoCadastro(Guid solicitacaoId, CancellationToken ct)
    {
        var (sucesso, erro) = await _adminService.AprovarSolicitacaoCadastroAsync(solicitacaoId, ct);
        if (!sucesso)
            return BadRequest(new { message = erro });
        return NoContent();
    }

    /// <summary>Rejeita uma solicitação de cadastro. Justificativa é obrigatória e será enviada ao solicitante por e-mail.</summary>
    [HttpPost("solicitacoes-cadastro/{solicitacaoId:guid}/rejeitar")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> RejeitarSolicitacaoCadastro(Guid solicitacaoId, [FromBody] RejeitarSolicitacaoDto? dto, CancellationToken ct)
    {
        var justificativa = dto?.Observacao?.Trim();
        if (string.IsNullOrEmpty(justificativa))
            return BadRequest(new { message = "Justificativa é obrigatória. Ela será enviada ao solicitante por e-mail." });
        var ok = await _adminService.RejeitarSolicitacaoCadastroAsync(solicitacaoId, justificativa, ct);
        if (!ok)
            return BadRequest(new { message = "Solicitação não encontrada ou já processada." });
        return NoContent();
    }

    /// <summary>Lista todos os usuários cadastrados (todas as empresas).</summary>
    [HttpGet("usuarios")]
    [ProducesResponseType(typeof(IReadOnlyList<UsuarioAdminDto>), 200)]
    public async Task<IActionResult> ListarUsuarios(CancellationToken ct)
    {
        var list = await _adminService.ListarUsuariosAsync(ct);
        return Ok(list);
    }

    /// <summary>Obtém detalhe de um usuário para edição.</summary>
    [HttpGet("usuarios/{usuarioId:guid}")]
    [ProducesResponseType(typeof(UsuarioAdminDetalheDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObterUsuario(Guid usuarioId, CancellationToken ct)
    {
        var dto = await _adminService.ObterUsuarioAsync(usuarioId, ct);
        if (dto == null)
            return NotFound();
        return Ok(dto);
    }

    /// <summary>Atualiza dados do usuário (admin). Registra histórico de edição.</summary>
    [HttpPut("usuarios/{usuarioId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> AtualizarUsuario(Guid usuarioId, [FromBody] AtualizarUsuarioAdminDto dto, CancellationToken ct)
    {
        var adminIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(adminIdClaim) || !Guid.TryParse(adminIdClaim, out var adminGuid))
            return Unauthorized();
        var (sucesso, erro) = await _adminService.AtualizarUsuarioAsync(usuarioId, dto, adminGuid, ct);
        if (!sucesso)
            return string.IsNullOrEmpty(erro) ? NotFound() : BadRequest(new { message = erro });
        return NoContent();
    }

    /// <summary>Altera a senha do usuário manualmente (admin). Remove flag de alterar no próximo login.</summary>
    [HttpPut("usuarios/{usuarioId:guid}/alterar-senha")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> AlterarSenhaUsuario(Guid usuarioId, [FromBody] AdminAlterarSenhaDto dto, CancellationToken ct)
    {
        if (dto == null || string.IsNullOrWhiteSpace(dto.NovaSenha))
            return BadRequest(new { message = "A nova senha é obrigatória." });
        var (sucesso, erro) = await _adminService.AlterarSenhaUsuarioAsync(usuarioId, dto.NovaSenha, ct);
        if (!sucesso)
            return string.IsNullOrEmpty(erro) ? NotFound() : BadRequest(new { message = erro });
        return NoContent();
    }

    /// <summary>Lista histórico de edições do usuário.</summary>
    [HttpGet("usuarios/{usuarioId:guid}/historico")]
    [ProducesResponseType(typeof(IReadOnlyList<UsuarioHistoricoEdicaoDto>), 200)]
    public async Task<IActionResult> ListarHistoricoUsuario(Guid usuarioId, CancellationToken ct)
    {
        var list = await _adminService.ListarHistoricoEdicaoUsuarioAsync(usuarioId, ct);
        return Ok(list);
    }

    /// <summary>Lista migrations aplicadas e pendentes.</summary>
    [HttpGet("migrations")]
    [ProducesResponseType(typeof(MigrationsInfoDto), 200)]
    public async Task<IActionResult> ObterMigrations(CancellationToken ct)
    {
        var dto = await _adminService.ObterMigrationsAsync(ct);
        return Ok(dto);
    }

    /// <summary>Executa todas as migrations pendentes.</summary>
    [HttpPost("migrations/aplicar")]
    [ProducesResponseType(typeof(IReadOnlyList<string>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> AplicarMigrations(CancellationToken ct)
    {
        var aplicadas = await _adminService.AplicarMigrationsPendentesAsync(ct);
        return Ok(aplicadas);
    }

    /// <summary>Lista serviços pendentes de aprovação (cadastrados pelo tenant; só aparecem no portal após aprovação).</summary>
    [HttpGet("servicos/pendentes")]
    [ProducesResponseType(typeof(IReadOnlyList<ServicoPendenteAdminDto>), 200)]
    public async Task<IActionResult> ListarServicosPendentes(CancellationToken ct)
    {
        var list = await _adminService.ListarServicosPendentesAsync(ct);
        return Ok(list);
    }

    /// <summary>Aprova um serviço; passa a ser exibido no portal e para o cliente final.</summary>
    [HttpPost("servicos/{servicoId:guid}/aprovar")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> AprovarServico(Guid servicoId, CancellationToken ct)
    {
        var ok = await _adminService.AprovarServicoAsync(servicoId, ct);
        if (!ok) return NotFound();
        return NoContent();
    }

    /// <summary>Rejeita um serviço (não aparece no portal).</summary>
    [HttpPost("servicos/{servicoId:guid}/rejeitar")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> RejeitarServico(Guid servicoId, CancellationToken ct)
    {
        var ok = await _adminService.RejeitarServicoAsync(servicoId, ct);
        if (!ok) return NotFound();
        return NoContent();
    }
}
