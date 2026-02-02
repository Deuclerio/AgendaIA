using AtendeFlux.API.Constants;
using AtendeFlux.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>
/// Controller MVC que serve as páginas (CSHTML). O frontend usa AJAX para chamar a API (auth, agendamentos, clientes, servicos).
/// </summary>
public class HomeController : Controller
{
    private readonly ITenantContext? _tenantContext;

    public HomeController(ITenantContext? tenantContext = null)
    {
        _tenantContext = tenantContext;
    }
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = PageTitle.Login.GetDisplayName();
        ViewData["HideNav"] = true;
        return View();
    }

    [HttpGet]
    public IActionResult Dashboard()
    {
        ViewData["Title"] = PageTitle.Dashboard.GetDisplayName();
        return View();
    }

    [HttpGet]
    public IActionResult Clientes()
    {
        ViewData["Title"] = PageTitle.Clientes.GetDisplayName();
        return View();
    }

    [HttpGet]
    public IActionResult Servicos()
    {
        ViewData["Title"] = "Serviços";
        return View();
    }

    [HttpGet]
    public IActionResult Agendamentos()
    {
        ViewData["Title"] = PageTitle.Agendamentos.GetDisplayName();
        return View();
    }

    [HttpGet]
    public IActionResult Templates()
    {
        ViewData["Title"] = PageTitle.TemplatesPorSegmento.GetDisplayName();
        return View();
    }

    [HttpGet]
    public IActionResult Integracoes()
    {
        ViewData["Title"] = PageTitle.Integracoes.GetDisplayName();
        return View();
    }

    [HttpGet]
    public IActionResult DireitoEsquecimento()
    {
        ViewData["Title"] = "Solicitar exclusão de dados (LGPD)";
        ViewBag.EmpresaId = _tenantContext?.EmpresaId;
        return View();
    }

    [HttpGet]
    public IActionResult Financeiro()
    {
        ViewData["Title"] = "Financeiro";
        return View();
    }

    [HttpGet]
    public IActionResult Relatorios()
    {
        ViewData["Title"] = "Relatórios";
        return View();
    }

    [HttpGet]
    public IActionResult Encaixes()
    {
        ViewData["Title"] = "Encaixes";
        return View();
    }

    [HttpGet]
    public IActionResult Configuracoes()
    {
        ViewData["Title"] = "Configurações";
        return View();
    }
}
