using AtendeFlux.Application.DTOs.Empresa;
using AtendeFlux.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendeFlux.API.Controllers;

/// <summary>API do perfil da empresa do tenant logado (dados, logomarca).</summary>
[ApiController]
[Route("empresa")]
[Authorize]
public class EmpresaPerfilController : ControllerBase
{
    private static readonly string[] LogoExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private static readonly int MaxLogoSizeBytes = 2 * 1024 * 1024; // 2 MB

    private readonly IEmpresaService _empresaService;
    private readonly ITenantContext _tenant;
    private readonly IWebHostEnvironment _env;

    public EmpresaPerfilController(IEmpresaService empresaService, ITenantContext tenant, IWebHostEnvironment env)
    {
        _empresaService = empresaService;
        _tenant = tenant;
        _env = env;
    }

    /// <summary>Obtém os dados do perfil da empresa do tenant.</summary>
    [HttpGet("perfil")]
    [ProducesResponseType(typeof(EmpresaPerfilDto), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> ObterPerfil(CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var perfil = await _empresaService.ObterPerfilAsync(_tenant.EmpresaId.Value, ct);
        if (perfil == null) return NotFound();
        return Ok(perfil);
    }

    /// <summary>Atualiza os dados do perfil da empresa (nome, descrição, endereço, telefone, logo URL, segmento, visível no portal).</summary>
    [HttpPut("perfil")]
    [ProducesResponseType(typeof(EmpresaPerfilDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> AtualizarPerfil([FromBody] EmpresaPerfilUpdateDto dto, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        var perfil = await _empresaService.AtualizarPerfilAsync(_tenant.EmpresaId.Value, dto, ct);
        if (perfil == null) return NotFound();
        return Ok(perfil);
    }

    /// <summary>Faz upload da logomarca da empresa. Aceita imagem (jpg, png, gif, webp) até 2 MB.</summary>
    [HttpPost("logo")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> UploadLogo(IFormFile? file, CancellationToken ct)
    {
        if (!_tenant.EmpresaId.HasValue) return Unauthorized();
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "Selecione uma imagem para a logomarca." });
        if (file.Length > MaxLogoSizeBytes)
            return BadRequest(new { message = "A imagem deve ter no máximo 2 MB." });

        var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
        if (string.IsNullOrEmpty(ext) || !LogoExtensions.Contains(ext))
            return BadRequest(new { message = "Formato não permitido. Use JPG, PNG, GIF ou WebP." });

        var empresaId = _tenant.EmpresaId.Value;
        var relativeDir = Path.Combine("uploads", "empresas", empresaId.ToString("N"));
        var dir = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), relativeDir);
        Directory.CreateDirectory(dir);

        var fileName = "logo" + ext;
        var fullPath = Path.Combine(dir, fileName);
        await using (var stream = new FileStream(fullPath, FileMode.Create))
            await file.CopyToAsync(stream, ct);

        var logoUrl = "/" + relativeDir.Replace('\\', '/') + "/" + fileName;
        await _empresaService.AtualizarPerfilAsync(empresaId, new EmpresaPerfilUpdateDto { LogoUrl = logoUrl }, ct);

        return Ok(new { logoUrl });
    }
}
