using AtendeFlux.Application.DTOs.Agendamento;
using AtendeFlux.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace AtendeFlux.Tests.Application.Validators;

public class AgendamentoCreateValidatorTests
{
    private readonly AgendamentoCreateValidator _validator = new();

    [Fact]
    public void Deve_Falhar_Quando_ClienteId_Vazio()
    {
        var dto = new AgendamentoCreateDto
        {
            ClienteId = Guid.Empty,
            ServicoId = Guid.NewGuid(),
            DataHoraInicio = DateTime.UtcNow.AddDays(1),
            Origem = "Manual"
        };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.ClienteId);
    }

    [Fact]
    public void Deve_Falhar_Quando_ServicoId_Vazio()
    {
        var dto = new AgendamentoCreateDto
        {
            ClienteId = Guid.NewGuid(),
            ServicoId = Guid.Empty,
            DataHoraInicio = DateTime.UtcNow.AddDays(1),
            Origem = "Manual"
        };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.ServicoId);
    }

    [Fact]
    public void Deve_Falhar_Quando_DataHoraInicio_Vazia()
    {
        var dto = new AgendamentoCreateDto
        {
            ClienteId = Guid.NewGuid(),
            ServicoId = Guid.NewGuid(),
            DataHoraInicio = default,
            Origem = "Manual"
        };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.DataHoraInicio);
    }

    [Fact]
    public void Deve_Falhar_Quando_DataHoraInicio_No_Passado()
    {
        var dto = new AgendamentoCreateDto
        {
            ClienteId = Guid.NewGuid(),
            ServicoId = Guid.NewGuid(),
            DataHoraInicio = DateTime.UtcNow.AddHours(-2),
            Origem = "Manual"
        };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.DataHoraInicio);
    }

    [Theory]
    [InlineData("Manual")]
    [InlineData("WhatsApp")]
    public void Deve_Aceitar_Origem_Valida(string origem)
    {
        var dto = new AgendamentoCreateDto
        {
            ClienteId = Guid.NewGuid(),
            ServicoId = Guid.NewGuid(),
            DataHoraInicio = DateTime.UtcNow.AddDays(1),
            Origem = origem
        };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveValidationErrorFor(x => x.Origem);
    }

    [Theory]
    [InlineData("Invalido")]
    [InlineData("Sistema")]
    public void Deve_Falhar_Quando_Origem_Invalida(string origem)
    {
        var dto = new AgendamentoCreateDto
        {
            ClienteId = Guid.NewGuid(),
            ServicoId = Guid.NewGuid(),
            DataHoraInicio = DateTime.UtcNow.AddDays(1),
            Origem = origem
        };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Origem);
    }

    [Fact]
    public void Deve_Passar_Quando_Dto_Valido()
    {
        var dto = new AgendamentoCreateDto
        {
            ClienteId = Guid.NewGuid(),
            ServicoId = Guid.NewGuid(),
            DataHoraInicio = DateTime.UtcNow.AddHours(2),
            Origem = "Manual"
        };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Deve_Nao_Validar_Origem_Quando_Nula_Ou_Vazia()
    {
        var dto = new AgendamentoCreateDto
        {
            ClienteId = Guid.NewGuid(),
            ServicoId = Guid.NewGuid(),
            DataHoraInicio = DateTime.UtcNow.AddDays(1),
            Origem = ""
        };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveValidationErrorFor(x => x.Origem);
    }
}
