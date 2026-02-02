using System.Security.Claims;
using AtendeFlux.API.Controllers;
using AtendeFlux.Application.DTOs.Agendamento;
using AtendeFlux.Application.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace AtendeFlux.Tests.API.Controllers;

public class AgendamentosControllerTests
{
    private readonly Mock<IAgendamentoService> _agendamentoServiceMock = new();
    private readonly Mock<ITenantContext> _tenantMock = new();
    private readonly Mock<IValidator<AgendamentoCreateDto>> _validatorMock = new();

    private static AgendamentosController CreateController(
        Mock<IAgendamentoService>? agendamentoMock = null,
        Mock<ITenantContext>? tenantMock = null,
        Mock<IValidator<AgendamentoCreateDto>>? validatorMock = null,
        Guid? empresaId = null,
        Guid? userId = null)
    {
        var ag = agendamentoMock ?? new Mock<IAgendamentoService>();
        var tn = tenantMock ?? new Mock<ITenantContext>();
        var val = validatorMock ?? new Mock<IValidator<AgendamentoCreateDto>>();
        tn.Setup(x => x.EmpresaId).Returns(empresaId);

        var controller = new AgendamentosController(ag.Object, tn.Object, val.Object);
        if (userId.HasValue)
        {
            var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()) });
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
            };
        }
        return controller;
    }

    [Fact]
    public async Task Obter_RetornaUnauthorized_QuandoTenantSemEmpresaId()
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(x => x.EmpresaId).Returns((Guid?)null);
        var controller = CreateController(tenantMock: tenantMock, empresaId: null);

        var result = await controller.Obter(Guid.NewGuid(), CancellationToken.None);

        Assert.IsType<UnauthorizedResult>(result);
        _agendamentoServiceMock.Verify(x => x.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Obter_RetornaNotFound_QuandoAgendamentoNaoExiste()
    {
        var empresaId = Guid.NewGuid();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(x => x.EmpresaId).Returns(empresaId);
        var serviceMock = new Mock<IAgendamentoService>();
        serviceMock.Setup(x => x.ObterPorIdAsync(empresaId, It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AgendamentoDto?)null);

        var controller = CreateController(agendamentoMock: serviceMock, tenantMock: tenantMock, empresaId: empresaId);

        var result = await controller.Obter(Guid.NewGuid(), CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Obter_RetornaOk_QuandoAgendamentoExiste()
    {
        var empresaId = Guid.NewGuid();
        var agendamentoId = Guid.NewGuid();
        var dto = new AgendamentoDto
        {
            Id = agendamentoId,
            ClienteId = Guid.NewGuid(),
            ClienteNome = "Cliente",
            ServicoId = Guid.NewGuid(),
            ServicoNome = "Serviço",
            DataHoraInicio = DateTime.UtcNow,
            DataHoraFim = DateTime.UtcNow.AddMinutes(30),
            Status = "Agendado",
            Origem = "Manual"
        };
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(x => x.EmpresaId).Returns(empresaId);
        var serviceMock = new Mock<IAgendamentoService>();
        serviceMock.Setup(x => x.ObterPorIdAsync(empresaId, agendamentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var controller = CreateController(agendamentoMock: serviceMock, tenantMock: tenantMock, empresaId: empresaId);

        var result = await controller.Obter(agendamentoId, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(dto, ok.Value);
    }

    [Fact]
    public async Task Criar_RetornaUnauthorized_QuandoTenantSemEmpresaId()
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(x => x.EmpresaId).Returns((Guid?)null);
        var controller = CreateController(tenantMock: tenantMock, empresaId: null);
        var dto = new AgendamentoCreateDto
        {
            ClienteId = Guid.NewGuid(),
            ServicoId = Guid.NewGuid(),
            DataHoraInicio = DateTime.UtcNow.AddDays(1),
            Origem = "Manual"
        };

        var result = await controller.Criar(dto, CancellationToken.None);

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task Criar_RetornaBadRequest_QuandoValidacaoFalha()
    {
        var empresaId = Guid.NewGuid();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(x => x.EmpresaId).Returns(empresaId);
        var validatorMock = new Mock<IValidator<AgendamentoCreateDto>>();
        validatorMock.Setup(x => x.ValidateAsync(It.IsAny<AgendamentoCreateDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] { new ValidationFailure("DataHoraInicio", "Data inválida") }));

        var controller = CreateController(tenantMock: tenantMock, validatorMock: validatorMock, empresaId: empresaId);
        var dto = new AgendamentoCreateDto
        {
            ClienteId = Guid.NewGuid(),
            ServicoId = Guid.NewGuid(),
            DataHoraInicio = default,
            Origem = "Manual"
        };

        var result = await controller.Criar(dto, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequest.Value);
    }

    [Fact]
    public async Task Criar_RetornaBadRequest_QuandoServiceLancaInvalidOperationException()
    {
        var empresaId = Guid.NewGuid();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(x => x.EmpresaId).Returns(empresaId);
        var validatorMock = new Mock<IValidator<AgendamentoCreateDto>>();
        validatorMock.Setup(x => x.ValidateAsync(It.IsAny<AgendamentoCreateDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        var serviceMock = new Mock<IAgendamentoService>();
        serviceMock.Setup(x => x.CriarAsync(empresaId, It.IsAny<AgendamentoCreateDto>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Serviço não encontrado."));

        var controller = CreateController(agendamentoMock: serviceMock, tenantMock: tenantMock, validatorMock: validatorMock, empresaId: empresaId);
        var dto = new AgendamentoCreateDto
        {
            ClienteId = Guid.NewGuid(),
            ServicoId = Guid.NewGuid(),
            DataHoraInicio = DateTime.UtcNow.AddDays(1),
            Origem = "Manual"
        };

        var result = await controller.Criar(dto, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequest.Value);
    }

    [Fact]
    public async Task Criar_RetornaCreatedAtAction_QuandoSucesso()
    {
        var empresaId = Guid.NewGuid();
        var createdId = Guid.NewGuid();
        var createdDto = new AgendamentoDto
        {
            Id = createdId,
            ClienteId = Guid.NewGuid(),
            ClienteNome = "C",
            ServicoId = Guid.NewGuid(),
            ServicoNome = "S",
            DataHoraInicio = DateTime.UtcNow.AddDays(1),
            DataHoraFim = DateTime.UtcNow.AddDays(1).AddMinutes(30),
            Status = "Agendado",
            Origem = "Manual"
        };
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(x => x.EmpresaId).Returns(empresaId);
        var validatorMock = new Mock<IValidator<AgendamentoCreateDto>>();
        validatorMock.Setup(x => x.ValidateAsync(It.IsAny<AgendamentoCreateDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        var serviceMock = new Mock<IAgendamentoService>();
        serviceMock.Setup(x => x.CriarAsync(empresaId, It.IsAny<AgendamentoCreateDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdDto);

        var controller = CreateController(agendamentoMock: serviceMock, tenantMock: tenantMock, validatorMock: validatorMock, empresaId: empresaId);
        var dto = new AgendamentoCreateDto
        {
            ClienteId = Guid.NewGuid(),
            ServicoId = Guid.NewGuid(),
            DataHoraInicio = DateTime.UtcNow.AddDays(1),
            Origem = "Manual"
        };

        var result = await controller.Criar(dto, CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(AgendamentosController.Obter), created.ActionName);
        Assert.Equal(createdId, (created.RouteValues?["id"] as Guid?));
        Assert.Same(createdDto, created.Value);
    }

    [Fact]
    public async Task Confirmar_RetornaNotFound_QuandoServiceRetornaFalse()
    {
        var empresaId = Guid.NewGuid();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(x => x.EmpresaId).Returns(empresaId);
        var serviceMock = new Mock<IAgendamentoService>();
        serviceMock.Setup(x => x.ConfirmarAsync(empresaId, It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var controller = CreateController(agendamentoMock: serviceMock, tenantMock: tenantMock, empresaId: empresaId);

        var result = await controller.Confirmar(Guid.NewGuid(), CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Confirmar_RetornaOk_QuandoSucesso()
    {
        var empresaId = Guid.NewGuid();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(x => x.EmpresaId).Returns(empresaId);
        var serviceMock = new Mock<IAgendamentoService>();
        serviceMock.Setup(x => x.ConfirmarAsync(empresaId, It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var controller = CreateController(agendamentoMock: serviceMock, tenantMock: tenantMock, empresaId: empresaId);

        var result = await controller.Confirmar(Guid.NewGuid(), CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }
}
