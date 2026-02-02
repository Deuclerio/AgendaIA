using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Areas.Admin.Controllers;

/// <summary>
/// Controller MVC que serve as páginas do painel administrativo.
/// A autorização (role AdminSistema) é validada nas chamadas à API /admin/* e no script da página (redirect se não for admin).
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
}
