using AtendeFlux.API.Common;
using AtendeFlux.API.Constants;
using AtendeFlux.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>Controller MVC que serve as páginas HTML dos documentos jurídicos (termos, privacidade, LGPD, consentimento WhatsApp). Acesso público.</summary>
[Route("")]
[AllowAnonymous]
public class DocumentosController : Controller
{
    private readonly ITermosUsoService _termosUsoService;
    private readonly IPoliticaPrivacidadeService _politicaPrivacidadeService;
    private readonly IWebHostEnvironment _env;

    public DocumentosController(
        ITermosUsoService termosUsoService,
        IPoliticaPrivacidadeService politicaPrivacidadeService,
        IWebHostEnvironment env)
    {
        _termosUsoService = termosUsoService;
        _politicaPrivacidadeService = politicaPrivacidadeService;
        _env = env;
    }

    [HttpGet("termos-de-uso")]
    public async Task<IActionResult> TermosDeUso(CancellationToken ct)
    {
        ViewData["Title"] = PageTitle.TermosDeUso.GetDisplayName();
        ViewData["HideNav"] = true;
        var termos = await _termosUsoService.ObterVigenteAsync(null, ct);
        if (termos != null)
            return View("Documento", new DocumentoViewModel { Titulo = "Termos de Uso", ConteudoHtml = termos.ConteudoHtml, Versao = termos.Versao });
        var fallback = await LerTemplateFallbackAsync(DocumentoTemplate.TermosDeUso, ct);
        return View("Documento", new DocumentoViewModel { Titulo = "Termos de Uso", ConteudoHtml = fallback, Versao = "1.0" });
    }

    [HttpGet("politica-de-privacidade")]
    public async Task<IActionResult> PoliticaDePrivacidade(CancellationToken ct)
    {
        ViewData["Title"] = PageTitle.PoliticaDePrivacidade.GetDisplayName();
        ViewData["HideNav"] = true;
        var politica = await _politicaPrivacidadeService.ObterVigenteAsync(null, ct);
        if (politica != null)
            return View("Documento", new DocumentoViewModel { Titulo = "Política de Privacidade", ConteudoHtml = politica.ConteudoHtml, Versao = politica.Versao });
        var fallback = await LerTemplateFallbackAsync(DocumentoTemplate.PoliticaPrivacidade, ct);
        return View("Documento", new DocumentoViewModel { Titulo = "Política de Privacidade", ConteudoHtml = fallback, Versao = "1.0" });
    }

    [HttpGet("lgpd")]
    public async Task<IActionResult> Lgpd(CancellationToken ct)
    {
        ViewData["Title"] = PageTitle.Lgpd.GetDisplayName();
        ViewData["HideNav"] = true;
        var fallback = await LerTemplateFallbackAsync(DocumentoTemplate.Lgpd, ct);
        return View("Documento", new DocumentoViewModel { Titulo = "LGPD - Tratamento de Dados", ConteudoHtml = fallback, Versao = "1.0" });
    }

    [HttpGet("consentimento-whatsapp")]
    public async Task<IActionResult> ConsentimentoWhatsApp(CancellationToken ct)
    {
        ViewData["Title"] = PageTitle.ConsentimentoWhatsApp.GetDisplayName();
        ViewData["HideNav"] = true;
        var fallback = await LerTemplateFallbackAsync(DocumentoTemplate.ConsentimentoWhatsApp, ct);
        return View("ConsentimentoWhatsApp", new DocumentoViewModel { Titulo = "Consentimento WhatsApp", ConteudoHtml = fallback, Versao = "1.0" });
    }

    private async Task<string> LerTemplateFallbackAsync(string nomeArquivo, CancellationToken ct)
    {
        var path = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, "templates", nomeArquivo);
        if (System.IO.File.Exists(path))
            return await System.IO.File.ReadAllTextAsync(path, ct);
        return $"<p>Documento não disponível. Arquivo de template: {nomeArquivo}</p>";
    }
}
