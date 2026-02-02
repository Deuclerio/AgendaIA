using System.Security.Claims;
using AtendeFlux.API.Common;
using AtendeFlux.Application.DTOs.Auth;
using AtendeFlux.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<LoginRequestDto> _loginValidator;
    private readonly IValidator<TrocaSenhaDto> _trocaSenhaValidator;
    private readonly IValidator<SolicitarResetSenhaDto> _solicitarResetValidator;
    private readonly IValidator<ResetarSenhaDto> _resetarSenhaValidator;
    private readonly IValidator<RegistrarCadastroDto> _registrarCadastroValidator;

    public AuthController(
        IAuthService authService,
        IValidator<LoginRequestDto> loginValidator,
        IValidator<TrocaSenhaDto> trocaSenhaValidator,
        IValidator<SolicitarResetSenhaDto> solicitarResetValidator,
        IValidator<ResetarSenhaDto> resetarSenhaValidator,
        IValidator<RegistrarCadastroDto> registrarCadastroValidator)
    {
        _authService = authService;
        _loginValidator = loginValidator;
        _trocaSenhaValidator = trocaSenhaValidator;
        _solicitarResetValidator = solicitarResetValidator;
        _resetarSenhaValidator = resetarSenhaValidator;
        _registrarCadastroValidator = registrarCadastroValidator;
    }

    /// <summary>Registra solicitação de cadastro. Aguarda aprovação do administrador.</summary>
    [HttpPost("registrar")]
    [AllowAnonymous]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> RegistrarCadastro([FromBody] RegistrarCadastroDto dto, CancellationToken ct)
    {
        var validation = await _registrarCadastroValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        var (sucesso, erro) = await _authService.RegistrarSolicitacaoCadastroAsync(dto, ct);
        if (!sucesso)
            return BadRequest(new { message = erro });
        return NoContent();
    }

    /// <summary>Login com email e senha. Retorna JWT e refresh token.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponseDto), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto, CancellationToken ct)
    {
        var validation = await _loginValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        var result = await _authService.LoginAsync(dto, ct);
        if (result == null)
            return Unauthorized(ApiMessages.EmailOuSenhaInvalidos);

        return Ok(result);
    }

    /// <summary>Renova access token usando refresh token.</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponseDto), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto dto, CancellationToken ct)
    {
        var result = await _authService.RefreshTokenAsync(dto, ct);
        if (result == null)
            return Unauthorized(ApiMessages.RefreshTokenInvalidoOuExpirado);
        return Ok(result);
    }

    /// <summary>Troca a senha do usuário autenticado (senha atual + nova).</summary>
    [HttpPost("troca-senha")]
    [Authorize]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> TrocaSenha([FromBody] TrocaSenhaDto dto, CancellationToken ct)
    {
        var validation = await _trocaSenhaValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var usuarioId))
            return Unauthorized();

        var ok = await _authService.TrocaSenhaAsync(usuarioId, dto, ct);
        if (!ok)
            return BadRequest(ApiMessages.SenhaAtualIncorreta);
        return NoContent();
    }

    /// <summary>Solicita reset de senha por e-mail. Sempre retorna 204 (não revelar se e-mail existe).</summary>
    [HttpPost("solicitar-reset-senha")]
    [AllowAnonymous]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> SolicitarResetSenha([FromBody] SolicitarResetSenhaDto dto, CancellationToken ct)
    {
        var validation = await _solicitarResetValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        await _authService.SolicitarResetSenhaAsync(dto, ct);
        return NoContent();
    }

    /// <summary>Redefine a senha usando token recebido por e-mail.</summary>
    [HttpPost("resetar-senha")]
    [AllowAnonymous]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> ResetarSenha([FromBody] ResetarSenhaDto dto, CancellationToken ct)
    {
        var validation = await _resetarSenhaValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        var ok = await _authService.ResetarSenhaAsync(dto, ct);
        if (!ok)
            return BadRequest(ApiMessages.TokenInvalidoOuExpirado);
        return NoContent();
    }
}
