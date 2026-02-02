using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AtendeFlux.Application.DTOs.Auth;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Infrastructure.Data;
using AtendeFlux.Infrastructure.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AtendeFlux.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AtendeFluxDbContext _db;
    private readonly JwtOptions _jwtOptions;
    private readonly IEmailService _emailService;

    public AuthService(AtendeFluxDbContext db, IOptions<JwtOptions> jwtOptions, IEmailService emailService)
    {
        _db = db;
        _jwtOptions = jwtOptions.Value;
        _emailService = emailService;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto, CancellationToken ct = default)
    {
        var usuario = await _db.Usuarios
            .Include(u => u.Empresa)
            .FirstOrDefaultAsync(u => u.Email == dto.Email.Trim().ToLowerInvariant(), ct);
        if (usuario == null)
            return null;

        if (!BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
            return null;

        var token = GerarToken(usuario);
        var expiraEm = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationMinutes);
        var (refreshToken, refreshExpira) = await CriarRefreshTokenAsync(usuario.Id, ct);

        return new LoginResponseDto
        {
            Token = token,
            ExpiraEm = expiraEm,
            RefreshToken = refreshToken,
            RefreshTokenExpiraEm = refreshExpira,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Role = usuario.Role.ToString(),
            EmpresaId = usuario.EmpresaId,
            NomeEmpresa = usuario.Empresa.Nome
        };
    }

    public async Task<LoginResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto dto, CancellationToken ct = default)
    {
        var token = dto.RefreshToken?.Trim();
        if (string.IsNullOrEmpty(token))
            return null;

        var refresh = await _db.RefreshTokens
            .Include(x => x.Usuario).ThenInclude(u => u!.Empresa)
            .FirstOrDefaultAsync(x => x.Token == token && !x.Revogado && x.ExpiraEm > DateTime.UtcNow, ct);
        if (refresh?.Usuario == null)
            return null;

        refresh.Revogado = true;
        await _db.SaveChangesAsync(ct);

        var usuario = refresh.Usuario;
        var accessToken = GerarToken(usuario);
        var expiraEm = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationMinutes);
        var (newRefreshToken, refreshExpira) = await CriarRefreshTokenAsync(usuario.Id, ct);

        return new LoginResponseDto
        {
            Token = accessToken,
            ExpiraEm = expiraEm,
            RefreshToken = newRefreshToken,
            RefreshTokenExpiraEm = refreshExpira,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Role = usuario.Role.ToString(),
            EmpresaId = usuario.EmpresaId,
            NomeEmpresa = usuario.Empresa.Nome
        };
    }

    public async Task<bool> TrocaSenhaAsync(Guid usuarioId, TrocaSenhaDto dto, CancellationToken ct = default)
    {
        var usuario = await _db.Usuarios.FindAsync([usuarioId], ct);
        if (usuario == null)
            return false;
        if (!BCrypt.Net.BCrypt.Verify(dto.SenhaAtual, usuario.SenhaHash))
            return false;

        usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> SolicitarResetSenhaAsync(SolicitarResetSenhaDto dto, CancellationToken ct = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);
        if (usuario == null)
            return true; // Não revelar se o e-mail existe

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        usuario.ResetSenhaToken = BCrypt.Net.BCrypt.HashPassword(token);
        usuario.ResetSenhaTokenExpira = DateTime.UtcNow.AddHours(1);
        await _db.SaveChangesAsync(ct);

        var baseUrl = _jwtOptions.ResetSenhaBaseUrl.TrimEnd('/');
        var link = string.IsNullOrEmpty(baseUrl)
            ? $"?token={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(email)}"
            : $"{baseUrl}?token={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(email)}";
        await _emailService.EnviarResetSenhaAsync(email, link, ct);
        return true;
    }

    public async Task<bool> ResetarSenhaAsync(ResetarSenhaDto dto, CancellationToken ct = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);
        if (usuario == null || string.IsNullOrEmpty(usuario.ResetSenhaToken) || usuario.ResetSenhaTokenExpira == null || usuario.ResetSenhaTokenExpira < DateTime.UtcNow)
            return false;
        if (!BCrypt.Net.BCrypt.Verify(dto.Token, usuario.ResetSenhaToken))
            return false;

        usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);
        usuario.ResetSenhaToken = null;
        usuario.ResetSenhaTokenExpira = null;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private async Task<(string Token, DateTime ExpiraEm)> CriarRefreshTokenAsync(Guid usuarioId, CancellationToken ct)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)).Replace("+", "-").Replace("/", "_").TrimEnd('=');
        var expiraEm = DateTime.UtcNow.AddMinutes(_jwtOptions.RefreshExpirationMinutes);
        _db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            Token = token,
            ExpiraEm = expiraEm,
            CriadoEm = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
        return (token, expiraEm);
    }

    private string GerarToken(Usuario usuario)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Name, usuario.Nome),
            new("EmpresaId", usuario.EmpresaId.ToString()),
            new(ClaimTypes.Role, usuario.Role.ToString())
        };

        var token = new JwtSecurityToken(
            _jwtOptions.Issuer,
            _jwtOptions.Audience,
            claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
