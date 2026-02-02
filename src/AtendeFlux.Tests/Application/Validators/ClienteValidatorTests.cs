using AtendeFlux.Application.DTOs.Cliente;
using AtendeFlux.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace AtendeFlux.Tests.Application.Validators;

public class ClienteCreateValidatorTests
{
    private readonly ClienteCreateValidator _validator = new();

    [Fact]
    public void Deve_Falhar_Quando_Nome_Vazio()
    {
        var dto = new ClienteCreateDto { Nome = "", Telefone = null, Email = null };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Deve_Falhar_Quando_Nome_Nulo()
    {
        var dto = new ClienteCreateDto { Nome = null!, Telefone = null, Email = null };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Deve_Falhar_Quando_Nome_Maior_Que_200()
    {
        var dto = new ClienteCreateDto { Nome = new string('A', 201), Telefone = null, Email = null };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Deve_Falhar_Quando_Telefone_Maior_Que_20()
    {
        var dto = new ClienteCreateDto { Nome = "João", Telefone = new string('1', 21), Email = null };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Telefone);
    }

    [Fact]
    public void Deve_Falhar_Quando_Email_Invalido()
    {
        var dto = new ClienteCreateDto { Nome = "João", Telefone = null, Email = "email-invalido" };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Deve_Falhar_Quando_Email_Maior_Que_256()
    {
        // Formato válido (local@dominio) mas com mais de 256 caracteres
        var dto = new ClienteCreateDto { Nome = "João", Telefone = null, Email = new string('a', 252) + "@b.co" };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("João Silva")]
    [InlineData("Maria")]
    [InlineData("A")]
    public void Deve_Passar_Quando_Nome_Valido(string nome)
    {
        var dto = new ClienteCreateDto { Nome = nome, Telefone = null, Email = null };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Deve_Passar_Quando_Telefone_E_Email_Opcionais_Nulos()
    {
        var dto = new ClienteCreateDto { Nome = "João", Telefone = null, Email = null };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Deve_Passar_Quando_Email_Valido()
    {
        var dto = new ClienteCreateDto { Nome = "João", Telefone = null, Email = "joao@email.com" };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Deve_Passar_Quando_Telefone_Valido()
    {
        var dto = new ClienteCreateDto { Nome = "João", Telefone = "11999999999", Email = null };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }
}

public class ClienteUpdateValidatorTests
{
    private readonly ClienteUpdateValidator _validator = new();

    [Fact]
    public void Deve_Falhar_Quando_Nome_Vazio()
    {
        var dto = new ClienteUpdateDto { Nome = "", Telefone = null, Email = null };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Deve_Passar_Quando_Dto_Valido()
    {
        var dto = new ClienteUpdateDto { Nome = "João Atualizado", Telefone = "11988887777", Email = "joao@test.com" };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
