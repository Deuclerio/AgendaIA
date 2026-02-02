using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.API.Controllers;

/// <summary>
/// Endpoints apenas para desenvolvimento/testes. Não expor em produção.
/// </summary>
[ApiController]
[Route("api/dev")]
[AllowAnonymous]
public class DevController : ControllerBase
{
    private readonly AtendeFluxDbContext _db;
    private readonly IWebHostEnvironment _env;

    public DevController(AtendeFluxDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    /// <summary>Roda as migrations do banco. Só responde em Development.</summary>
    [HttpPost("migrate")]
    public async Task<IActionResult> Migrate(CancellationToken ct)
    {
        if (!_env.IsDevelopment())
            return NotFound();

        try
        {
            await _db.Database.MigrateAsync(ct);
            return Ok(new { message = "Migrations aplicadas com sucesso." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao aplicar migrations.", detail = ex.Message });
        }
    }

    /// <summary>Valida conexão e existência das tabelas. Só responde em Development.</summary>
    [HttpGet("validar-banco")]
    public async Task<IActionResult> ValidarBanco(CancellationToken ct)
    {
        if (!_env.IsDevelopment())
            return NotFound();

        try
        {
            var canConnect = await _db.Database.CanConnectAsync(ct);
            if (!canConnect)
            {
                return Ok(new
                {
                    conexaoOk = false,
                    tabelas = Array.Empty<string>(),
                    tabelaUsuariosExiste = false,
                    totalUsuarios = 0,
                    erros = new[] { "Não foi possível conectar ao banco de dados." }
                });
            }

            var connection = _db.Database.GetDbConnection();
            await using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT TABLE_NAME FROM information_schema.TABLES WHERE TABLE_SCHEMA = DATABASE() ORDER BY TABLE_NAME";
            await connection.OpenAsync(ct);
            var tabelas = new List<string>();
            await using (var reader = await cmd.ExecuteReaderAsync(ct))
            {
                while (await reader.ReadAsync(ct))
                    tabelas.Add(reader.GetString(0));
            }
            await connection.CloseAsync();

            var usuariosExiste = tabelas.Contains("Usuarios", StringComparer.OrdinalIgnoreCase);
            var totalUsuarios = 0;
            if (usuariosExiste)
                totalUsuarios = await _db.Usuarios.CountAsync(ct);

            return Ok(new
            {
                conexaoOk = true,
                tabelas,
                tabelaUsuariosExiste = usuariosExiste,
                totalUsuarios,
                erros = Array.Empty<string>()
            });
        }
        catch (Exception ex)
        {
            return Ok(new
            {
                conexaoOk = false,
                tabelas = Array.Empty<string>(),
                tabelaUsuariosExiste = false,
                totalUsuarios = 0,
                erros = new[] { ex.Message, ex.InnerException?.Message }.Where(x => !string.IsNullOrEmpty(x)).ToList()
            });
        }
    }

    /// <summary>Cria schema e seed quando migrations não aplicam (workaround para desenvolvimento). Só em Development.</summary>
    [HttpPost("setup-banco")]
    public async Task<IActionResult> SetupBanco(CancellationToken ct)
    {
        if (!_env.IsDevelopment())
            return NotFound();

        try
        {
            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync(ct);
            bool usuariosExiste;
            try
            {
                await using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Usuarios'";
                usuariosExiste = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct)) > 0;
            }
            finally
            {
                await conn.CloseAsync();
            }

            if (usuariosExiste)
                return Ok(new { message = "Tabela Usuarios já existe. Nada a fazer." });

            await conn.OpenAsync(ct);
            try
            {
                await using var dropCmd = conn.CreateCommand();
                dropCmd.CommandText = "DROP TABLE IF EXISTS __EFMigrationsHistory";
                await dropCmd.ExecuteNonQueryAsync(ct);
            }
            finally
            {
                await conn.CloseAsync();
            }

            await _db.Database.EnsureCreatedAsync(ct);

            var migrations = new[] { "20250201000000_InitialSchema", "20250202000000_RefreshTokenEResetSenha", "20250202100000_ConfiguracaoSistema", "20250202150000_SolicitacaoCadastroEAlterarSenha" };
            const string productVersion = "8.0.11";
            await conn.OpenAsync(ct);
            try
            {
                await using var createHistoryCmd = conn.CreateCommand();
                createHistoryCmd.CommandText = @"CREATE TABLE IF NOT EXISTS __EFMigrationsHistory (
                    MigrationId varchar(150) NOT NULL,
                    ProductVersion varchar(32) NOT NULL,
                    PRIMARY KEY (MigrationId)
                ) CHARACTER SET=utf8mb4";
                await createHistoryCmd.ExecuteNonQueryAsync(ct);

                foreach (var m in migrations)
                {
                    await using var insertCmd = conn.CreateCommand();
                    insertCmd.CommandText = "INSERT IGNORE INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES (@p0, @p1)";
                    var p0 = insertCmd.CreateParameter();
                    p0.ParameterName = "@p0";
                    p0.Value = m;
                    var p1 = insertCmd.CreateParameter();
                    p1.ParameterName = "@p1";
                    p1.Value = productVersion;
                    insertCmd.Parameters.Add(p0);
                    insertCmd.Parameters.Add(p1);
                    await insertCmd.ExecuteNonQueryAsync(ct);
                }
            }
            finally
            {
                await conn.CloseAsync();
            }

            await SeedData.SeedDefaultUserIfEmptyAsync(_db, ct);
            return Ok(new { message = "Schema criado e seed aplicado. Use admin@atendaflux.com / 123456 para login." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao configurar banco.", detail = ex.Message });
        }
    }

    /// <summary>Promove admin@atendaflux.com para AdminSistema (acesso total). Só em Development.</summary>
    [HttpPost("promover-admin")]
    public async Task<IActionResult> PromoverAdmin(CancellationToken ct)
    {
        if (!_env.IsDevelopment())
            return NotFound();

        try
        {
            var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == SeedData.DefaultEmail, ct);
            if (usuario == null)
                return NotFound(new { message = "Usuário admin@atendaflux.com não encontrado." });

            usuario.Role = RoleUsuario.AdminSistema;
            await _db.SaveChangesAsync(ct);
            return Ok(new { message = "Usuário promovido a AdminSistema. Faça logout e login novamente para atualizar." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro.", detail = ex.Message });
        }
    }
}
