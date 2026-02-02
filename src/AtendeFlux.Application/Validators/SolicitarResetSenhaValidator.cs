using AtendeFlux.Application.Constants;
using AtendeFlux.Application.DTOs.Auth;
using FluentValidation;

namespace AtendeFlux.Application.Validators;

public class SolicitarResetSenhaValidator : AbstractValidator<SolicitarResetSenhaDto>
{
    public SolicitarResetSenhaValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(ValidationConstants.EmailMaxLength);
    }
}
