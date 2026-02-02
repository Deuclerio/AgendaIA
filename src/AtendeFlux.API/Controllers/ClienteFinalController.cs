using System.Security.Claims;
using AtendeFlux.Application.DTOs.ClienteFinal;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>
/// Controller de operações do Cliente Final (perfil, empresas, agendamentos).
/// </summary>
[ApiController]
[Route("api/cliente-final")]
[Authorize(Roles = "ClienteFinal")]
public class ClienteFinalController : ControllerBase
{
    private readonly IClienteFinalService _service;

    public ClienteFinalController(IClienteFinalService service)
    {
        _service = service;
    }

    // ===== PERFIL =====

    /// <summary>
    /// Obtém o perfil do cliente final autenticado.
    /// </summary>
    [HttpGet("perfil")]
    public async Task<IActionResult> ObterPerfil(CancellationToken ct)
    {
        var clienteId = ObterClienteId();
        if (clienteId == null) return Unauthorized();

        var perfil = await _service.ObterPerfilAsync(clienteId.Value, ct);
        if (perfil == null) return NotFound();

        return Ok(perfil);
    }

    /// <summary>
    /// Atualiza o perfil do cliente final autenticado.
    /// </summary>
    [HttpPut("perfil")]
    public async Task<IActionResult> AtualizarPerfil([FromBody] ClienteFinalAtualizarPerfilDto dto, CancellationToken ct)
    {
        var clienteId = ObterClienteId();
        if (clienteId == null) return Unauthorized();

        var sucesso = await _service.AtualizarPerfilAsync(clienteId.Value, dto, ct);
        if (!sucesso) return BadRequest(new { erro = "Erro ao atualizar perfil." });

        return Ok(new { mensagem = "Perfil atualizado com sucesso." });
    }

    // ===== SEGMENTOS =====

    /// <summary>
    /// Lista todos os segmentos disponíveis.
    /// </summary>
    [HttpGet("segmentos")]
    [AllowAnonymous]
    public IActionResult ListarSegmentos()
    {
        var segmentos = _service.ListarSegmentos()
            .Select(s => new { valor = (int)s.Segmento, descricao = s.Descricao })
            .ToList();

        return Ok(segmentos);
    }

    // ===== EMPRESAS =====

    /// <summary>
    /// Lista empresas disponíveis com paginação e filtros por segmento e busca.
    /// </summary>
    [HttpGet("empresas")]
    [AllowAnonymous]
    public async Task<IActionResult> ListarEmpresas(
        [FromQuery] int? segmento,
        [FromQuery] string? busca,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
    {
        SegmentoEmpresa? seg = segmento.HasValue && Enum.IsDefined(typeof(SegmentoEmpresa), segmento.Value)
            ? (SegmentoEmpresa)segmento.Value
            : null;
        var result = await _service.ListarEmpresasAsync(seg, busca, page, pageSize, ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtém detalhes de uma empresa.
    /// </summary>
    [HttpGet("empresas/{empresaId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> ObterEmpresa(Guid empresaId, CancellationToken ct)
    {
        var empresa = await _service.ObterEmpresaAsync(empresaId, ct);
        if (empresa == null) return NotFound();

        return Ok(empresa);
    }

    /// <summary>
    /// Lista serviços de uma empresa.
    /// </summary>
    [HttpGet("empresas/{empresaId:guid}/servicos")]
    [AllowAnonymous]
    public async Task<IActionResult> ListarServicosEmpresa(Guid empresaId, CancellationToken ct)
    {
        var servicos = await _service.ListarServicosEmpresaAsync(empresaId, ct);
        return Ok(servicos);
    }

    /// <summary>
    /// Obtém horários disponíveis para agendamento.
    /// </summary>
    [HttpGet("empresas/{empresaId:guid}/servicos/{servicoId:guid}/horarios")]
    [AllowAnonymous]
    public async Task<IActionResult> ObterHorariosDisponiveis(Guid empresaId, Guid servicoId, [FromQuery] DateTime data, CancellationToken ct)
    {
        var horarios = await _service.ObterHorariosDisponiveisAsync(empresaId, servicoId, data, ct);
        return Ok(horarios);
    }

    // ===== AGENDAMENTOS =====

    /// <summary>
    /// Lista agendamentos do cliente final.
    /// </summary>
    [HttpGet("agendamentos")]
    public async Task<IActionResult> ListarMeusAgendamentos([FromQuery] bool apenasProximos = false, CancellationToken ct = default)
    {
        var clienteId = ObterClienteId();
        if (clienteId == null) return Unauthorized();

        var agendamentos = await _service.ListarMeusAgendamentosAsync(clienteId.Value, apenasProximos, ct);
        return Ok(agendamentos);
    }

    /// <summary>
    /// Obtém detalhes de um agendamento.
    /// </summary>
    [HttpGet("agendamentos/{agendamentoId:guid}")]
    public async Task<IActionResult> ObterAgendamento(Guid agendamentoId, CancellationToken ct)
    {
        var clienteId = ObterClienteId();
        if (clienteId == null) return Unauthorized();

        var agendamento = await _service.ObterAgendamentoAsync(clienteId.Value, agendamentoId, ct);
        if (agendamento == null) return NotFound();

        return Ok(agendamento);
    }

    /// <summary>
    /// Cria um novo agendamento.
    /// </summary>
    [HttpPost("agendamentos")]
    public async Task<IActionResult> CriarAgendamento([FromBody] CriarAgendamentoClienteFinalDto dto, CancellationToken ct)
    {
        var clienteId = ObterClienteId();
        if (clienteId == null) return Unauthorized();

        var (sucesso, erro, agendamentoId) = await _service.CriarAgendamentoAsync(clienteId.Value, dto, ct);
        if (!sucesso)
            return BadRequest(new { erro });

        return CreatedAtAction(nameof(ObterAgendamento), new { agendamentoId }, new { mensagem = "Agendamento criado com sucesso!", agendamentoId });
    }

    /// <summary>
    /// Reagenda um agendamento existente.
    /// </summary>
    [HttpPut("agendamentos/reagendar")]
    public async Task<IActionResult> Reagendar([FromBody] ReagendarClienteFinalDto dto, CancellationToken ct)
    {
        var clienteId = ObterClienteId();
        if (clienteId == null) return Unauthorized();

        var (sucesso, erro) = await _service.ReagendarAsync(clienteId.Value, dto, ct);
        if (!sucesso)
            return BadRequest(new { erro });

        return Ok(new { mensagem = "Agendamento reagendado com sucesso!" });
    }

    /// <summary>
    /// Cancela um agendamento.
    /// </summary>
    [HttpDelete("agendamentos/{agendamentoId:guid}")]
    public async Task<IActionResult> CancelarAgendamento(Guid agendamentoId, CancellationToken ct)
    {
        var clienteId = ObterClienteId();
        if (clienteId == null) return Unauthorized();

        var (sucesso, erro) = await _service.CancelarAgendamentoAsync(clienteId.Value, agendamentoId, ct);
        if (!sucesso)
            return BadRequest(new { erro });

        return Ok(new { mensagem = "Agendamento cancelado com sucesso." });
    }

    private Guid? ObterClienteId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
