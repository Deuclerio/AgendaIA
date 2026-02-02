using AtendeFlux.API.Constants;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>
/// Controller de páginas do Portal do Cliente Final.
/// </summary>
[Route("portal")]
public class PortalClienteFinalController : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public IActionResult Index()
    {
        ViewData["Title"] = "Início";
        return View();
    }

    [HttpGet("login")]
    public IActionResult Login()
    {
        ViewData["Title"] = "Entrar";
        ViewData["HideNavLogado"] = true;
        return View();
    }

    [HttpGet("cadastro")]
    public IActionResult Cadastro()
    {
        ViewData["Title"] = "Criar Conta";
        ViewData["HideNavLogado"] = true;
        return View();
    }

    [HttpGet("empresas")]
    public IActionResult Empresas()
    {
        ViewData["Title"] = "Buscar Empresas";
        return View();
    }

    [HttpGet("empresa/{id:guid}")]
    public IActionResult EmpresaDetalhe(Guid id)
    {
        ViewData["Title"] = "Detalhes da Empresa";
        ViewData["EmpresaId"] = id;
        return View();
    }

    [HttpGet("agendar/{empresaId:guid}/{servicoId:guid}")]
    public IActionResult Agendar(Guid empresaId, Guid servicoId)
    {
        ViewData["Title"] = "Agendar";
        ViewData["EmpresaId"] = empresaId;
        ViewData["ServicoId"] = servicoId;
        return View();
    }

    [HttpGet("agendamentos")]
    public IActionResult MeusAgendamentos()
    {
        ViewData["Title"] = "Meus Agendamentos";
        return View();
    }

    [HttpGet("perfil")]
    public IActionResult Perfil()
    {
        ViewData["Title"] = "Meu Perfil";
        return View();
    }

    [HttpGet("trocar-senha")]
    public IActionResult TrocarSenha()
    {
        ViewData["Title"] = "Trocar Senha";
        return View();
    }

    [HttpGet("esqueci-senha")]
    public IActionResult EsqueciSenha()
    {
        ViewData["Title"] = "Esqueci minha Senha";
        ViewData["HideNavLogado"] = true;
        return View();
    }

    [HttpGet("resetar-senha")]
    public IActionResult ResetarSenha([FromQuery] string? token, [FromQuery] string? email)
    {
        ViewData["Title"] = "Redefinir Senha";
        ViewData["HideNavLogado"] = true;
        ViewData["Token"] = token;
        ViewData["Email"] = email;
        return View();
    }

    [HttpGet("confirmar-email")]
    public IActionResult ConfirmarEmail([FromQuery] string? token)
    {
        ViewData["Title"] = "Confirmar E-mail";
        ViewData["HideNavLogado"] = true;
        ViewData["Token"] = token;
        return View();
    }
}
