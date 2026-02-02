using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>
/// Controller MVC para páginas do cliente (ex.: Serviços). Rota: /Cliente/...
/// </summary>
public class ClienteController : Controller
{
    [HttpGet]
    public IActionResult Servicos()
    {
        ViewData["Title"] = "Serviços";
        return View();
    }
}
