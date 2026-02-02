using System.Security.Claims;
using AtendeFlux.Application.DTOs.Auth;
using AtendeFlux.Application.DTOs.ClienteFinal;
using AtendeFlux.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>
/// Controller de autenticação do Cliente Final.
/// </summary>
[ApiController]
[Route("api/cliente-final/auth")]
public class ClienteFinalAuthController : ControllerBase
{
    private readonly IClienteFinalAuthService _authService;

    public ClienteFinalAuthController(IClienteFinalAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registra um novo cliente final (auto-cadastro).
    /// </summary>
    [HttpPost("registrar")]
    [AllowAnonymous]
    public async Task<IActionResult> Registrar([FromBody] ClienteFinalRegistroDto dto, CancellationToken ct)
    {
        var (sucesso, erro, clienteId) = await _authService.RegistrarAsync(dto, ct);
        if (!sucesso)
            return BadRequest(new { erro });
        
        return Ok(new { mensagem = "Cadastro realizado com sucesso! Verifique seu e-mail para confirmar sua conta.", clienteId });
    }

    /// <summary>
    /// Login do cliente final.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto, CancellationToken ct)
    {
        var result = await _authService.LoginAsync(dto, ct);
        if (result == null)
            return Unauthorized(new { erro = "E-mail ou senha inválidos." });
        
        return Ok(result);
    }

    /// <summary>
    /// Renova o token de acesso usando o refresh token.
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto dto, CancellationToken ct)
    {
        var result = await _authService.RefreshTokenAsync(dto, ct);
        if (result == null)
            return Unauthorized(new { erro = "Refresh token inválido ou expirado." });
        
        return Ok(result);
    }

    /// <summary>
    /// Troca a senha do cliente final autenticado.
    /// </summary>
    [HttpPost("troca-senha")]
    [Authorize(Roles = "ClienteFinal")]
    public async Task<IActionResult> TrocaSenha([FromBody] TrocaSenhaDto dto, CancellationToken ct)
    {
        var clienteId = ObterClienteId();
        if (clienteId == null)
            return Unauthorized();

        var sucesso = await _authService.TrocaSenhaAsync(clienteId.Value, dto, ct);
        if (!sucesso)
            return BadRequest(new { erro = "Senha atual inválida." });
        
        return Ok(new { mensagem = "Senha alterada com sucesso." });
    }

    /// <summary>
    /// Solicita reset de senha por email.
    /// </summary>
    [HttpPost("solicitar-reset-senha")]
    [AllowAnonymous]
    public async Task<IActionResult> SolicitarResetSenha([FromBody] SolicitarResetSenhaDto dto, CancellationToken ct)
    {
        await _authService.SolicitarResetSenhaAsync(dto, ct);
        return Ok(new { mensagem = "Se o e-mail estiver cadastrado, você receberá instruções para redefinir sua senha." });
    }

    /// <summary>
    /// Reseta a senha usando o token enviado por email.
    /// </summary>
    [HttpPost("resetar-senha")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetarSenha([FromBody] ResetarSenhaDto dto, CancellationToken ct)
    {
        var sucesso = await _authService.ResetarSenhaAsync(dto, ct);
        if (!sucesso)
            return BadRequest(new { erro = "Token inválido ou expirado." });
        
        return Ok(new { mensagem = "Senha redefinida com sucesso." });
    }

    /// <summary>
    /// Confirma o email do cliente final.
    /// </summary>
    [HttpGet("confirmar-email")]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmarEmail([FromQuery] string token, CancellationToken ct)
    {
        var sucesso = await _authService.ConfirmarEmailAsync(token, ct);
        if (!sucesso)
            return BadRequest(new { erro = "Token inválido ou já utilizado." });
        
        return Ok(new { mensagem = "E-mail confirmado com sucesso!" });
    }

    /// <summary>
    /// Reenvia o email de confirmação.
    /// </summary>
    [HttpPost("reenviar-confirmacao")]
    [Authorize(Roles = "ClienteFinal")]
    public async Task<IActionResult> ReenviarConfirmacao(CancellationToken ct)
    {
        var clienteId = ObterClienteId();
        if (clienteId == null)
            return Unauthorized();

        var sucesso = await _authService.ReenviarConfirmacaoEmailAsync(clienteId.Value, ct);
        if (!sucesso)
            return BadRequest(new { erro = "E-mail já confirmado ou erro ao enviar." });
        
        return Ok(new { mensagem = "E-mail de confirmação reenviado com sucesso." });
    }

    private Guid? ObterClienteId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
