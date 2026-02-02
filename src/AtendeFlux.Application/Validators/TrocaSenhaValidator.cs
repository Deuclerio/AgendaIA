using AtendeFlux.Application.Constants;
using AtendeFlux.Application.DTOs.Auth;
using FluentValidation;

namespace AtendeFlux.Application.Validators;

public class TrocaSenhaValidator : AbstractValidator<TrocaSenhaDto>
{
    public TrocaSenhaValidator()
    {
        RuleFor(x => x.SenhaAtual).NotEmpty().WithMessage("Senha atual é obrigatória.");
        RuleFor(x => x.NovaSenha)
            .NotEmpty()
            .MinimumLength(ValidationConstants.SenhaMinLength)
            .MaximumLength(ValidationConstants.SenhaMaxLength)
            .WithMessage($"Nova senha deve ter entre {ValidationConstants.SenhaMinLength} e {ValidationConstants.SenhaMaxLength} caracteres.");
        RuleFor(x => x.NovaSenha)
            .NotEqual(x => x.SenhaAtual)
            .When(x => !string.IsNullOrEmpty(x.NovaSenha))
            .WithMessage("Nova senha deve ser diferente da senha atual.");
    }
}
