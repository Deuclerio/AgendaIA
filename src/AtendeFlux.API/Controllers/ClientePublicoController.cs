using AtendeFlux.Application.DTOs.Lgpd;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>Controller público para interações do cliente (sem autenticação).</summary>
[Route("cliente")]
[AllowAnonymous]
public class ClientePublicoController : Controller
{
    private readonly ITermosUsoService _termosUsoService;
    private readonly IPoliticaPrivacidadeService _politicaPrivacidadeService;
    private readonly ILgpdService _lgpdService;
    private readonly IClienteService _clienteService;

    public ClientePublicoController(
        ITermosUsoService termosUsoService,
        IPoliticaPrivacidadeService politicaPrivacidadeService,
        ILgpdService lgpdService,
        IClienteService clienteService)
    {
        _termosUsoService = termosUsoService;
        _politicaPrivacidadeService = politicaPrivacidadeService;
        _lgpdService = lgpdService;
        _clienteService = clienteService;
    }

    /// <summary>Exibe a página de aceitação de termos para o cliente.</summary>
    [HttpGet("aceitar-termos")]
    public async Task<IActionResult> AceitarTermos([FromQuery] Guid? empresaId, [FromQuery] Guid? clienteId, CancellationToken ct)
    {
        if (!empresaId.HasValue)
        {
            return BadRequest("EmpresaId é obrigatório");
        }

        var termos = await _termosUsoService.ObterVigenteAsync(null, ct);
        var politica = await _politicaPrivacidadeService.ObterVigenteAsync(null, ct);

        var model = new AceitacaoTermosViewModel
        {
            EmpresaId = empresaId.Value,
            ClienteId = clienteId,
            TermosUso = termos,
            PoliticaPrivacidade = politica
        };

        return View(model);
    }

    /// <summary>Processa a aceitação dos termos pelo cliente.</summary>
    [HttpPost("aceitar-termos")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcessarAceitacao([FromForm] AceitacaoTermosFormModel form, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (!form.AceitouTermosUso || !form.AceitouPoliticaPrivacidade)
        {
            ModelState.AddModelError("", "Você deve aceitar os Termos de Uso e a Política de Privacidade para continuar.");
            return RedirectToAction(nameof(AceitarTermos), new { empresaId = form.EmpresaId, clienteId = form.ClienteId });
        }

        var ipOrigem = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.FirstOrDefault();

        // Registra consentimento de Termos de Uso
        if (!string.IsNullOrEmpty(form.VersaoTermosUso))
        {
            await _lgpdService.RegistrarConsentimentoAsync(new RegistrarConsentimentoDto
            {
                EmpresaId = form.EmpresaId,
                ClienteId = form.ClienteId,
                Tipo = TipoConsentimentoLgpd.TermosUso,
                VersaoDocumento = form.VersaoTermosUso,
                IpOrigem = ipOrigem,
                UserAgent = userAgent
            }, ct);
        }

        // Registra consentimento de Política de Privacidade
        if (!string.IsNullOrEmpty(form.VersaoPoliticaPrivacidade))
        {
            await _lgpdService.RegistrarConsentimentoAsync(new RegistrarConsentimentoDto
            {
                EmpresaId = form.EmpresaId,
                ClienteId = form.ClienteId,
                Tipo = TipoConsentimentoLgpd.PoliticaPrivacidade,
                VersaoDocumento = form.VersaoPoliticaPrivacidade,
                IpOrigem = ipOrigem,
                UserAgent = userAgent
            }, ct);
        }

        // Atualiza o cliente se existir
        if (form.ClienteId.HasValue)
        {
            await _clienteService.AtualizarAceitacaoTermosAsync(
                form.EmpresaId,
                form.ClienteId.Value,
                form.VersaoTermosUso ?? "1.0",
                form.VersaoPoliticaPrivacidade ?? "1.0",
                ct);
        }

        return View("TermosAceitos");
    }
}

public class AceitacaoTermosViewModel
{
    public Guid EmpresaId { get; set; }
    public Guid? ClienteId { get; set; }
    public Application.DTOs.Juridico.TermoUsoDto? TermosUso { get; set; }
    public Application.DTOs.Juridico.PoliticaPrivacidadeDto? PoliticaPrivacidade { get; set; }
}

public class AceitacaoTermosFormModel
{
    public Guid EmpresaId { get; set; }
    public Guid? ClienteId { get; set; }
    public bool AceitouTermosUso { get; set; }
    public bool AceitouPoliticaPrivacidade { get; set; }
    public string? VersaoTermosUso { get; set; }
    public string? VersaoPoliticaPrivacidade { get; set; }
}
