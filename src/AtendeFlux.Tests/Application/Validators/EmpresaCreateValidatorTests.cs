using AtendeFlux.Application.DTOs.Empresa;
using AtendeFlux.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace AtendeFlux.Tests.Application.Validators;

public class EmpresaCreateValidatorTests
{
    private readonly EmpresaCreateValidator _validator = new();

    [Fact]
    public void Deve_Falhar_Quando_Nome_Vazio()
    {
        var dto = CriarDtoValido(); dto.Nome = "";
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Deve_Falhar_Quando_Nome_Maior_Que_200()
    {
        var dto = CriarDtoValido(); dto.Nome = new string('A', 201);
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Deve_Falhar_Quando_Cnpj_Vazio()
    {
        var dto = CriarDtoValido(); dto.Cnpj = "";
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Cnpj);
    }

    [Theory]
    [InlineData("123")]       // menor que 14
    [InlineData("12345678901234567890")] // maior que 18
    public void Deve_Falhar_Quando_Cnpj_Tamanho_Invalido(string cnpj)
    {
        var dto = CriarDtoValido(); dto.Cnpj = cnpj;
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Cnpj);
    }

    [Theory]
    [InlineData("12345678901234")]
    [InlineData("12.345.678/0001-90")]
    public void Deve_Aceitar_Cnpj_Tamanho_Valido(string cnpj)
    {
        var dto = CriarDtoValido(); dto.Cnpj = cnpj;
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveValidationErrorFor(x => x.Cnpj);
    }

    [Fact]
    public void Deve_Falhar_Quando_NomeDono_Vazio()
    {
        var dto = CriarDtoValido(); dto.NomeDono = "";
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.NomeDono);
    }

    [Fact]
    public void Deve_Falhar_Quando_EmailDono_Vazio()
    {
        var dto = CriarDtoValido(); dto.EmailDono = "";
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.EmailDono);
    }

    [Fact]
    public void Deve_Falhar_Quando_EmailDono_Invalido()
    {
        var dto = CriarDtoValido(); dto.EmailDono = "nao-e-email";
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.EmailDono);
    }

    [Fact]
    public void Deve_Falhar_Quando_SenhaDono_Vazia()
    {
        var dto = CriarDtoValido(); dto.SenhaDono = "";
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.SenhaDono);
    }

    [Fact]
    public void Deve_Falhar_Quando_SenhaDono_Menor_Que_6()
    {
        var dto = CriarDtoValido(); dto.SenhaDono = "12345";
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.SenhaDono);
    }

    [Fact]
    public void Deve_Falhar_Quando_SenhaDono_Maior_Que_100()
    {
        var dto = CriarDtoValido(); dto.SenhaDono = new string('a', 101);
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.SenhaDono);
    }

    [Fact]
    public void Deve_Passar_Quando_Dto_Valido()
    {
        var dto = CriarDtoValido();
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }

    private static EmpresaCreateDto CriarDtoValido() => new()
    {
        Nome = "Empresa Teste",
        Cnpj = "12345678901234",
        NomeDono = "Dono Silva",
        EmailDono = "dono@empresa.com",
        SenhaDono = "senha123"
    };
}
