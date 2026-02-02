using AtendeFlux.Application.Constants;
using AtendeFlux.Application.DTOs.Empresa;
using FluentValidation;

namespace AtendeFlux.Application.Validators;

public class EmpresaCreateValidator : AbstractValidator<EmpresaCreateDto>
{
    public EmpresaCreateValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(ValidationConstants.NomeMaxLength);
        RuleFor(x => x.Cnpj).NotEmpty().Length(ValidationConstants.CnpjLength, ValidationConstants.CnpjMaxLength);
        RuleFor(x => x.NomeDono).NotEmpty().MaximumLength(ValidationConstants.NomeMaxLength);
        RuleFor(x => x.EmailDono).NotEmpty().EmailAddress().MaximumLength(ValidationConstants.EmailMaxLength);
        RuleFor(x => x.SenhaDono)
            .NotEmpty()
            .MinimumLength(ValidationConstants.SenhaMinLength)
            .MaximumLength(ValidationConstants.SenhaMaxLength);
    }
}
