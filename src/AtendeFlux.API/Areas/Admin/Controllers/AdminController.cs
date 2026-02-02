using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Areas.Admin.Controllers;

/// <summary>
/// Controller MVC que serve as páginas do painel administrativo.
/// Acesso à área /Admin é restrito a usuários com role AdminSistema (via AdminAreaAuthorizationMiddleware e script da página).
/// </summary>
[Area("Admin")]
public class AdminController : Controller
{
    [HttpGet]
    public IActionResult Dashboard()
    {
        ViewData["Title"] = "Admin - Dashboard";
        return View();
    }

    [HttpGet]
    public IActionResult Tenants()
    {
        ViewData["Title"] = "Admin - Tenants";
        return View();
    }

    [HttpGet]
    public IActionResult Parametros()
    {
        ViewData["Title"] = "Admin - Parametrização";
        return View();
    }

    [HttpGet]
    public IActionResult SolicitacoesCadastro()
    {
        ViewData["Title"] = "Admin - Solicitações de cadastro";
        return View();
    }

    [HttpGet]
    public IActionResult Usuarios()
    {
        ViewData["Title"] = "Admin - Usuários";
        return View();
    }

    [HttpGet]
    public IActionResult UsuarioDetalhe(Guid id, [FromQuery] string? modo = "editar")
    {
        ViewData["Title"] = modo == "ver" ? "Admin - Ver usuário" : "Admin - Editar usuário";
        ViewData["UsuarioId"] = id;
        ViewData["Modo"] = modo == "ver" ? "ver" : "editar";
        return View();
    }

    [HttpGet]
    public IActionResult Migrations()
    {
        ViewData["Title"] = "Admin - Migrations";
        return View();
    }

    /// <summary>Serviços cadastrados pelos tenants aguardando aprovação; só aparecem no portal após aprovação.</summary>
    [HttpGet]
    public IActionResult ServicosPendentes()
    {
        ViewData["Title"] = "Admin - Serviços pendentes";
        return View();
    }
}
