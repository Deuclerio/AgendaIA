using AtendeFlux.Application.DTOs.Auth;
using AtendeFlux.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace AtendeFlux.Tests.Application.Validators;

public class LoginRequestValidatorTests
{
    private readonly LoginRequestValidator _validator = new();

    [Fact]
    public void Deve_Falhar_Quando_Email_Vazio()
    {
        var dto = new LoginRequestDto { Email = "", Senha = "senha123" };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Deve_Falhar_Quando_Email_Invalido()
    {
        var dto = new LoginRequestDto { Email = "nao-e-email", Senha = "senha123" };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Deve_Falhar_Quando_Email_Maior_Que_256()
    {
        // Formato válido mas com mais de 256 caracteres
        var dto = new LoginRequestDto { Email = new string('a', 252) + "@b.co", Senha = "senha123" };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Deve_Falhar_Quando_Senha_Vazia()
    {
        var dto = new LoginRequestDto { Email = "user@test.com", Senha = "" };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Senha);
    }

    [Fact]
    public void Deve_Falhar_Quando_Senha_Menor_Que_6()
    {
        var dto = new LoginRequestDto { Email = "user@test.com", Senha = "12345" };
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Senha);
    }

    [Fact]
    public void Deve_Passar_Quando_Email_E_Senha_Validos()
    {
        var dto = new LoginRequestDto { Email = "user@empresa.com", Senha = "senha123" };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("a@b.co")]
    [InlineData("usuario+tag@dominio.com.br")]
    public void Deve_Aceitar_Emails_Validos(string email)
    {
        var dto = new LoginRequestDto { Email = email, Senha = "senha12345" };
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveValidationErrorFor(x => x.Email);
    }
}
