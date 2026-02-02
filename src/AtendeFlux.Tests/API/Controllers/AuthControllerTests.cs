using System.Security.Claims;
using AtendeFlux.API.Controllers;
using AtendeFlux.Application.DTOs.Auth;
using AtendeFlux.Application.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace AtendeFlux.Tests.API.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _authServiceMock = new();
    private readonly Mock<IValidator<LoginRequestDto>> _loginValidatorMock = new();
    private readonly Mock<IValidator<TrocaSenhaDto>> _trocaSenhaValidatorMock = new();
    private readonly Mock<IValidator<SolicitarResetSenhaDto>> _solicitarResetValidatorMock = new();
    private readonly Mock<IValidator<ResetarSenhaDto>> _resetarSenhaValidatorMock = new();

    private AuthController CreateController(ClaimsPrincipal? user = null)
    {
        _trocaSenhaValidatorMock.Setup(x => x.ValidateAsync(It.IsAny<TrocaSenhaDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _solicitarResetValidatorMock.Setup(x => x.ValidateAsync(It.IsAny<SolicitarResetSenhaDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _resetarSenhaValidatorMock.Setup(x => x.ValidateAsync(It.IsAny<ResetarSenhaDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        var controller = new AuthController(
            _authServiceMock.Object,
            _loginValidatorMock.Object,
            _trocaSenhaValidatorMock.Object,
            _solicitarResetValidatorMock.Object,
            _resetarSenhaValidatorMock.Object);
        if (user != null)
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }
        return controller;
    }

    [Fact]
    public async Task Login_RetornaBadRequest_QuandoValidacaoFalha()
    {
        _loginValidatorMock
            .Setup(x => x.ValidateAsync(It.IsAny<LoginRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] { new ValidationFailure("Email", "Email invalido") }));

        var controller = CreateController();
        var dto = new LoginRequestDto { Email = "invalido", Senha = "123" };

        var result = await controller.Login(dto, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        _authServiceMock.Verify(x => x.LoginAsync(It.IsAny<LoginRequestDto>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Login_RetornaUnauthorized_QuandoAuthRetornaNull()
    {
        _loginValidatorMock
            .Setup(x => x.ValidateAsync(It.IsAny<LoginRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _authServiceMock
            .Setup(x => x.LoginAsync(It.IsAny<LoginRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((LoginResponseDto?)null);

        var controller = CreateController();
        var dto = new LoginRequestDto { Email = "user@test.com", Senha = "errada" };

        var result = await controller.Login(dto, CancellationToken.None);

        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.NotNull(unauthorized.Value);
    }

    [Fact]
    public async Task Login_RetornaOk_QuandoAuthRetornaDto()
    {
        _loginValidatorMock
            .Setup(x => x.ValidateAsync(It.IsAny<LoginRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        var response = new LoginResponseDto
        {
            Token = "jwt",
            ExpiraEm = DateTime.UtcNow.AddHours(1),
            RefreshToken = "refresh",
            RefreshTokenExpiraEm = DateTime.UtcNow.AddDays(7),
            Nome = "User",
            Email = "user@test.com",
            Role = "DonoEmpresa",
            EmpresaId = Guid.NewGuid(),
            NomeEmpresa = "Empresa"
        };
        _authServiceMock
            .Setup(x => x.LoginAsync(It.IsAny<LoginRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var controller = CreateController();
        var dto = new LoginRequestDto { Email = "user@test.com", Senha = "senha123" };

        var result = await controller.Login(dto, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(response, ok.Value);
    }

    [Fact]
    public async Task Refresh_RetornaUnauthorized_QuandoTokenInvalido()
    {
        _authServiceMock
            .Setup(x => x.RefreshTokenAsync(It.IsAny<RefreshTokenRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((LoginResponseDto?)null);

        var controller = CreateController();
        var dto = new RefreshTokenRequestDto { RefreshToken = "invalido" };

        var result = await controller.Refresh(dto, CancellationToken.None);

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task TrocaSenha_RetornaUnauthorized_QuandoUsuarioNaoAutenticado()
    {
        var controller = CreateController(user: new ClaimsPrincipal());
        var dto = new TrocaSenhaDto { SenhaAtual = "atual", NovaSenha = "nova" };

        var result = await controller.TrocaSenha(dto, CancellationToken.None);

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task TrocaSenha_RetornaNoContent_QuandoSucesso()
    {
        var userId = Guid.NewGuid();
        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) });
        var controller = CreateController(user: new ClaimsPrincipal(identity));
        _authServiceMock
            .Setup(x => x.TrocaSenhaAsync(userId, It.IsAny<TrocaSenhaDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var dto = new TrocaSenhaDto { SenhaAtual = "atual", NovaSenha = "nova123" };
        var result = await controller.TrocaSenha(dto, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task SolicitarResetSenha_RetornaNoContent_Sempre()
    {
        var controller = CreateController();
        var dto = new SolicitarResetSenhaDto { Email = "user@test.com" };

        var result = await controller.SolicitarResetSenha(dto, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task ResetarSenha_RetornaNoContent_QuandoSucesso()
    {
        _authServiceMock
            .Setup(x => x.ResetarSenhaAsync(It.IsAny<ResetarSenhaDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var controller = CreateController();
        var dto = new ResetarSenhaDto { Email = "user@test.com", Token = "token", NovaSenha = "nova123" };

        var result = await controller.ResetarSenha(dto, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }
}
