using AtendeFlux.Application.Constants;
using AtendeFlux.Application.DTOs.Auth;
using FluentValidation;

namespace AtendeFlux.Application.Validators;

public class ResetarSenhaValidator : AbstractValidator<ResetarSenhaDto>
{
    public ResetarSenhaValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(ValidationConstants.EmailMaxLength);
        RuleFor(x => x.Token).NotEmpty().WithMessage("Token de reset é obrigatório.");
        RuleFor(x => x.NovaSenha)
            .NotEmpty()
            .MinimumLength(ValidationConstants.SenhaMinLength)
            .MaximumLength(ValidationConstants.SenhaMaxLength);
    }
}
