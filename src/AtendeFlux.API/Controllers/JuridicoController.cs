using AtendeFlux.Application.DTOs.Juridico;
using AtendeFlux.Application.DTOs.Lgpd;
using AtendeFlux.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>API para documentos jurídicos, LGPD e consentimentos.</summary>
[ApiController]
[Route("api/juridico")]
public class JuridicoController : ControllerBase
{
    private readonly ITermosUsoService _termosUsoService;
    private readonly IPoliticaPrivacidadeService _politicaPrivacidadeService;
    private readonly ILgpdService _lgpdService;
    private readonly IConsentimentoWhatsAppService _consentimentoWhatsAppService;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<RegistrarConsentimentoDto> _registrarConsentimentoValidator;
    private readonly IValidator<SolicitarExclusaoDto> _solicitarExclusaoValidator;
    private readonly IValidator<RegistrarConsentimentoWhatsAppDto> _consentimentoWhatsAppValidator;

    public JuridicoController(
        ITermosUsoService termosUsoService,
        IPoliticaPrivacidadeService politicaPrivacidadeService,
        ILgpdService lgpdService,
        IConsentimentoWhatsAppService consentimentoWhatsAppService,
        ITenantContext tenantContext,
        IValidator<RegistrarConsentimentoDto> registrarConsentimentoValidator,
        IValidator<SolicitarExclusaoDto> solicitarExclusaoValidator,
        IValidator<RegistrarConsentimentoWhatsAppDto> consentimentoWhatsAppValidator)
    {
        _termosUsoService = termosUsoService;
        _politicaPrivacidadeService = politicaPrivacidadeService;
        _lgpdService = lgpdService;
        _consentimentoWhatsAppService = consentimentoWhatsAppService;
        _tenantContext = tenantContext;
        _registrarConsentimentoValidator = registrarConsentimentoValidator;
        _solicitarExclusaoValidator = solicitarExclusaoValidator;
        _consentimentoWhatsAppValidator = consentimentoWhatsAppValidator;
    }

    /// <summary>Retorna os Termos de Uso vigentes.</summary>
    [HttpGet("termos")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TermoUsoDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObterTermosVigentes(CancellationToken ct)
    {
        var termos = await _termosUsoService.ObterVigenteAsync(null, ct);
        if (termos == null) return NotFound();
        return Ok(termos);
    }

    /// <summary>Retorna os Termos de Uso por versão.</summary>
    [HttpGet("termos/{versao}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TermoUsoDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObterTermosPorVersao(string versao, CancellationToken ct)
    {
        var termos = await _termosUsoService.ObterPorVersaoAsync(versao, ct);
        if (termos == null) return NotFound();
        return Ok(termos);
    }

    /// <summary>Retorna a Política de Privacidade vigente.</summary>
    [HttpGet("privacidade")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PoliticaPrivacidadeDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObterPoliticaVigente(CancellationToken ct)
    {
        var politica = await _politicaPrivacidadeService.ObterVigenteAsync(null, ct);
        if (politica == null) return NotFound();
        return Ok(politica);
    }

    /// <summary>Retorna a Política de Privacidade por versão.</summary>
    [HttpGet("privacidade/{versao}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PoliticaPrivacidadeDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObterPoliticaPorVersao(string versao, CancellationToken ct)
    {
        var politica = await _politicaPrivacidadeService.ObterPorVersaoAsync(versao, ct);
        if (politica == null) return NotFound();
        return Ok(politica);
    }

    /// <summary>Lista as bases legais de tratamento (LGPD) da empresa.</summary>
    [HttpGet("lgpd/bases-tratamento")]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<BaseTratamentoDto>), 200)]
    public async Task<IActionResult> ListarBasesTratamento(CancellationToken ct)
    {
        var empresaId = _tenantContext.EmpresaId;
        if (!empresaId.HasValue) return Unauthorized();
        var list = await _lgpdService.ListarBasesTratamentoAsync(empresaId.Value, ct);
        return Ok(list);
    }

    /// <summary>Registra consentimento do titular (LGPD).</summary>
    [HttpPost("lgpd/consentimento")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ConsentimentoRegistradoDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> RegistrarConsentimento([FromBody] RegistrarConsentimentoDto dto, CancellationToken ct)
    {
        var validation = await _registrarConsentimentoValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        dto.IpOrigem ??= HttpContext.Connection.RemoteIpAddress?.ToString();
        dto.UserAgent = Request.Headers.UserAgent.FirstOrDefault();

        var result = await _lgpdService.RegistrarConsentimentoAsync(dto, ct);
        if (result == null) return BadRequest();
        return CreatedAtAction(nameof(RegistrarConsentimento), new { id = result.Id }, result);
    }

    /// <summary>Solicita direito ao esquecimento (exclusão de dados - Art. 18 LGPD).</summary>
    [HttpPost("lgpd/solicitar-exclusao")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(SolicitacaoExclusaoDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> SolicitarExclusao([FromBody] SolicitarExclusaoDto dto, CancellationToken ct)
    {
        var validation = await _solicitarExclusaoValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        dto.IpOrigem ??= HttpContext.Connection.RemoteIpAddress?.ToString();

        var result = await _lgpdService.SolicitarDireitoEsquecimentoAsync(dto, ct);
        if (result == null) return BadRequest();
        return CreatedAtAction(nameof(SolicitarExclusao), new { id = result.Id }, result);
    }

    /// <summary>Registra opt-in documentado para WhatsApp.</summary>
    [HttpPost("whatsapp/consentimento")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ConsentimentoWhatsAppRegistradoDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> RegistrarConsentimentoWhatsApp([FromBody] RegistrarConsentimentoWhatsAppDto dto, CancellationToken ct)
    {
        var validation = await _consentimentoWhatsAppValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        dto.IpOrigem ??= HttpContext.Connection.RemoteIpAddress?.ToString();

        var result = await _consentimentoWhatsAppService.RegistrarOptInAsync(dto, ct);
        if (result == null) return BadRequest();
        return CreatedAtAction(nameof(RegistrarConsentimentoWhatsApp), new { id = result.Id }, result);
    }

    /// <summary>Verifica se o telefone possui consentimento ativo para WhatsApp.</summary>
    [HttpGet("whatsapp/consentimento")]
    [Authorize]
    [ProducesResponseType(typeof(bool), 200)]
    public async Task<IActionResult> VerificarConsentimentoWhatsApp([FromQuery] string telefone, CancellationToken ct)
    {
        var empresaId = _tenantContext.EmpresaId;
        if (!empresaId.HasValue || string.IsNullOrWhiteSpace(telefone)) return BadRequest();
        var temConsentimento = await _consentimentoWhatsAppService.ClienteTemConsentimentoAsync(empresaId.Value, telefone, ct);
        return Ok(new { temConsentimento });
    }
}
