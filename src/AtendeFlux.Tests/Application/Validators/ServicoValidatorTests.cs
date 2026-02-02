using AtendeFlux.Application.DTOs.Servico;
using AtendeFlux.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace AtendeFlux.Tests.Application.Validators;

public class ServicoCreateValidatorTests
{
    private readonly ServicoCreateValidator _validator = new();

    [Fact]
    public void Deve_Falhar_Quando_Nome_Vazio()
    {
        var dto = new ServicoCreateDto { Nome = "", DuracaoMinutos = 30, Valor = 50 };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Deve_Falhar_Quando_Nome_Maior_Que_200()
    {
        var dto = new ServicoCreateDto { Nome = new string('A', 201), DuracaoMinutos = 30, Valor = 50 };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Deve_Falhar_Quando_DuracaoMinutos_Zero()
    {
        var dto = new ServicoCreateDto { Nome = "Corte", DuracaoMinutos = 0, Valor = 50 };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.DuracaoMinutos);
    }

    [Fact]
    public void Deve_Falhar_Quando_DuracaoMinutos_Negativa()
    {
        var dto = new ServicoCreateDto { Nome = "Corte", DuracaoMinutos = -1, Valor = 50 };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.DuracaoMinutos);
    }

    [Fact]
    public void Deve_Falhar_Quando_DuracaoMinutos_Maior_Que_480()
    {
        var dto = new ServicoCreateDto { Nome = "Corte", DuracaoMinutos = 481, Valor = 50 };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.DuracaoMinutos);
    }

    [Fact]
    public void Deve_Aceitar_DuracaoMinutos_480()
    {
        var dto = new ServicoCreateDto { Nome = "Corte", DuracaoMinutos = 480, Valor = 50 };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveValidationErrorFor(x => x.DuracaoMinutos);
    }

    [Fact]
    public void Deve_Falhar_Quando_Valor_Negativo()
    {
        var dto = new ServicoCreateDto { Nome = "Corte", DuracaoMinutos = 30, Valor = -1 };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Valor);
    }

    [Fact]
    public void Deve_Aceitar_Valor_Zero()
    {
        var dto = new ServicoCreateDto { Nome = "Corte Grátis", DuracaoMinutos = 30, Valor = 0 };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveValidationErrorFor(x => x.Valor);
    }

    [Fact]
    public void Deve_Passar_Quando_Dto_Valido()
    {
        var dto = new ServicoCreateDto { Nome = "Corte de Cabelo", DuracaoMinutos = 45, Valor = 80.50m };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }
}

public class ServicoUpdateValidatorTests
{
    private readonly ServicoUpdateValidator _validator = new();

    [Fact]
    public void Deve_Falhar_Quando_Nome_Vazio()
    {
        var dto = new ServicoUpdateDto { Nome = "", DuracaoMinutos = 30, Valor = 50 };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Deve_Passar_Quando_Dto_Valido()
    {
        var dto = new ServicoUpdateDto { Nome = "Corte Atualizado", DuracaoMinutos = 60, Valor = 100 };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
