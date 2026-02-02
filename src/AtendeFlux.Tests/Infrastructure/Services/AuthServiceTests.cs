using AtendeFlux.Application.DTOs.Auth;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using AtendeFlux.Infrastructure.Options;
using AtendeFlux.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace AtendeFlux.Tests.Infrastructure.Services;

public class AuthServiceTests
{
    private static IOptions<JwtOptions> CreateJwtOptions()
    {
        return Options.Create(new JwtOptions
        {
            Secret = new string('x', 32),
            Issuer = "Test",
            Audience = "Test",
            ExpirationMinutes = 60,
            RefreshExpirationMinutes = 10080,
            ResetSenhaBaseUrl = "https://test.com/reset"
        });
    }

    [Fact]
    public async Task LoginAsync_RetornaNull_QuandoUsuarioNaoExiste()
    {
        var options = new DbContextOptionsBuilder<AtendeFluxDbContext>()
            .UseInMemoryDatabase("Auth_Login_NotFound")
            .Options;
        await using var db = new AtendeFluxDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var emailMock = new Mock<IEmailService>();
        var auth = new AuthService(db, CreateJwtOptions(), emailMock.Object);

        var result = await auth.LoginAsync(new LoginRequestDto { Email = "nao@existe.com", Senha = "qualquer" });

        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_RetornaNull_QuandoSenhaIncorreta()
    {
        var options = new DbContextOptionsBuilder<AtendeFluxDbContext>()
            .UseInMemoryDatabase("Auth_Login_BadPass")
            .Options;
        await using var db = new AtendeFluxDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var empresa = new Empresa { Id = Guid.NewGuid(), Nome = "E", Cnpj = "11111111111111", DataCriacao = DateTime.UtcNow, TrialAte = DateTime.UtcNow.AddDays(30) };
        db.Empresas.Add(empresa);
        db.Usuarios.Add(new Usuario
        {
            Id = Guid.NewGuid(),
            EmpresaId = empresa.Id,
            Nome = "U",
            Email = "user@test.com",
            SenhaHash = BCrypt.Net.BCrypt.HashPassword("senhaCorreta"),
            Role = RoleUsuario.DonoEmpresa
        });
        await db.SaveChangesAsync();

        var emailMock = new Mock<IEmailService>();
        var auth = new AuthService(db, CreateJwtOptions(), emailMock.Object);

        var result = await auth.LoginAsync(new LoginRequestDto { Email = "user@test.com", Senha = "senhaErrada" });

        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_RetornaToken_QuandoCredenciaisValidas()
    {
        var db = await TestDbContextFactory.CreateWithEmpresaUsuarioAsync("Auth_Login_Ok");
        await using (db)
        {
            var emailMock = new Mock<IEmailService>();
            var auth = new AuthService(db, CreateJwtOptions(), emailMock.Object);

            var result = await auth.LoginAsync(new LoginRequestDto { Email = "user@test.com", Senha = "senha123" });

            Assert.NotNull(result);
            Assert.NotEmpty(result.Token);
            Assert.NotEmpty(result.RefreshToken);
            Assert.Equal("Usuario Teste", result.Nome);
            Assert.Equal("user@test.com", result.Email);
            Assert.Equal("DonoEmpresa", result.Role);
        }
    }

    [Fact]
    public async Task LoginAsync_NormalizaEmail_TrimELowerCase()
    {
        var db = await TestDbContextFactory.CreateWithEmpresaUsuarioAsync("Auth_Login_Trim");
        await using (db)
        {
            var emailMock = new Mock<IEmailService>();
            var auth = new AuthService(db, CreateJwtOptions(), emailMock.Object);

            var result = await auth.LoginAsync(new LoginRequestDto { Email = "  USER@TEST.COM  ", Senha = "senha123" });

            Assert.NotNull(result);
            Assert.Equal("user@test.com", result.Email);
        }
    }

    [Fact]
    public async Task RefreshTokenAsync_RetornaNull_QuandoTokenVazio()
    {
        await using var db = TestDbContextFactory.CreateInMemory("Auth_Refresh_Empty");
        var emailMock = new Mock<IEmailService>();
        var auth = new AuthService(db, CreateJwtOptions(), emailMock.Object);

        var result = await auth.RefreshTokenAsync(new RefreshTokenRequestDto { RefreshToken = "" });

        Assert.Null(result);
    }

    [Fact]
    public async Task RefreshTokenAsync_RetornaNull_QuandoTokenInvalido()
    {
        await using var db = TestDbContextFactory.CreateInMemory("Auth_Refresh_Invalid");
        var emailMock = new Mock<IEmailService>();
        var auth = new AuthService(db, CreateJwtOptions(), emailMock.Object);

        var result = await auth.RefreshTokenAsync(new RefreshTokenRequestDto { RefreshToken = "token-inexistente" });

        Assert.Null(result);
    }

    [Fact]
    public async Task TrocaSenhaAsync_RetornaFalse_QuandoUsuarioNaoExiste()
    {
        await using var db = TestDbContextFactory.CreateInMemory("Auth_Troca_NotFound");
        var emailMock = new Mock<IEmailService>();
        var auth = new AuthService(db, CreateJwtOptions(), emailMock.Object);

        var result = await auth.TrocaSenhaAsync(Guid.NewGuid(), new TrocaSenhaDto { SenhaAtual = "x", NovaSenha = "y" });

        Assert.False(result);
    }

    [Fact]
    public async Task TrocaSenhaAsync_RetornaFalse_QuandoSenhaAtualIncorreta()
    {
        var db = await TestDbContextFactory.CreateWithEmpresaUsuarioAsync("Auth_Troca_BadCurrent");
        await using (db)
        {
            var usuario = await db.Usuarios.FirstAsync();
            var emailMock = new Mock<IEmailService>();
            var auth = new AuthService(db, CreateJwtOptions(), emailMock.Object);

            var result = await auth.TrocaSenhaAsync(usuario.Id, new TrocaSenhaDto { SenhaAtual = "errada", NovaSenha = "nova123" });

            Assert.False(result);
        }
    }

    [Fact]
    public async Task TrocaSenhaAsync_RetornaTrue_E_AtualizaSenha()
    {
        var db = await TestDbContextFactory.CreateWithEmpresaUsuarioAsync("Auth_Troca_Ok");
        await using (db)
        {
            var usuario = await db.Usuarios.FirstAsync();
            var emailMock = new Mock<IEmailService>();
            var auth = new AuthService(db, CreateJwtOptions(), emailMock.Object);

            var result = await auth.TrocaSenhaAsync(usuario.Id, new TrocaSenhaDto { SenhaAtual = "senha123", NovaSenha = "novaSenha123" });

            Assert.True(result);
            await db.Entry(usuario).ReloadAsync();
            Assert.True(BCrypt.Net.BCrypt.Verify("novaSenha123", usuario.SenhaHash));
        }
    }

    [Fact]
    public async Task SolicitarResetSenhaAsync_RetornaTrue_MesmoQuandoEmailNaoExiste()
    {
        await using var db = TestDbContextFactory.CreateInMemory("Auth_Solicitar_NoReveal");
        var emailMock = new Mock<IEmailService>();
        var auth = new AuthService(db, CreateJwtOptions(), emailMock.Object);

        var result = await auth.SolicitarResetSenhaAsync(new SolicitarResetSenhaDto { Email = "nao@existe.com" });

        Assert.True(result);
        emailMock.Verify(x => x.EnviarResetSenhaAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SolicitarResetSenhaAsync_EnviaEmail_QuandoUsuarioExiste()
    {
        var db = await TestDbContextFactory.CreateWithEmpresaUsuarioAsync("Auth_Solicitar_Ok");
        await using (db)
        {
            var emailMock = new Mock<IEmailService>();
            var auth = new AuthService(db, CreateJwtOptions(), emailMock.Object);

            var result = await auth.SolicitarResetSenhaAsync(new SolicitarResetSenhaDto { Email = "user@test.com" });

            Assert.True(result);
            emailMock.Verify(x => x.EnviarResetSenhaAsync("user@test.com", It.Is<string>(s => s.Contains("token=")), It.IsAny<CancellationToken>()), Times.Once);
        }
    }

    [Fact]
    public async Task ResetarSenhaAsync_RetornaFalse_QuandoUsuarioNaoExiste()
    {
        await using var db = TestDbContextFactory.CreateInMemory("Auth_Reset_NotFound");
        var emailMock = new Mock<IEmailService>();
        var auth = new AuthService(db, CreateJwtOptions(), emailMock.Object);

        var result = await auth.ResetarSenhaAsync(new ResetarSenhaDto { Email = "nao@existe.com", Token = "x", NovaSenha = "nova123" });

        Assert.False(result);
    }
}
