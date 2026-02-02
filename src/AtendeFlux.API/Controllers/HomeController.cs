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
    private readonly IWebHostEnvironment _env;

    public HomeController(IWebHostEnvironment env, ITenantContext? tenantContext = null)
    {
        _tenantContext = tenantContext;
        _env = env;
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
    public IActionResult Agendamentos()
    {
        ViewData["Title"] = PageTitle.Agendamentos.GetDisplayName();
        return View();
    }

    /// <summary>Página para o cliente definir seu template (agenda e serviços). A autenticação é validada via site.requireAuth() no frontend.</summary>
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

    /// <summary>Perfil da empresa do tenant: dados e logomarca.</summary>
    [HttpGet]
    public IActionResult Perfil()
    {
        ViewData["Title"] = PageTitle.Perfil.GetDisplayName();
        return View();
    }

    [HttpGet]
    public IActionResult Configuracoes()
    {
        ViewData["Title"] = "Configurações";
        return View();
    }

    [HttpGet]
    public IActionResult Cadastro()
    {
        ViewData["Title"] = PageTitle.Cadastro.GetDisplayName();
        ViewData["HideNav"] = true;
        return View();
    }

    [HttpGet]
    public IActionResult EsqueciSenha()
    {
        ViewData["Title"] = PageTitle.EsqueciSenha.GetDisplayName();
        ViewData["HideNav"] = true;
        return View();
    }

    [HttpGet]
    public IActionResult RedefinirSenha()
    {
        ViewData["Title"] = PageTitle.RedefinirSenha.GetDisplayName();
        ViewData["HideNav"] = true;
        return View();
    }

    [HttpGet]
    public IActionResult AlterarSenha()
    {
        ViewData["Title"] = PageTitle.AlterarSenha.GetDisplayName();
        ViewData["HideNav"] = true;
        return View();
    }

    /// <summary>Portal público de agendamento. Rota: /Home/Agendar/{empresaId}. O estabelecimento divulga o link com o Guid da empresa.</summary>
    [HttpGet]
    public IActionResult Agendar(Guid? id)
    {
        ViewData["Title"] = "Agendar";
        ViewData["HideNav"] = true;
        ViewBag.EmpresaId = id;
        return View();
    }
}
