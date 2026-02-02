using AtendeFlux.Application.Constants;
using AtendeFlux.Application.DTOs.Auth;
using FluentValidation;

namespace AtendeFlux.Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(ValidationConstants.EmailMaxLength);
        RuleFor(x => x.Senha).NotEmpty().MinimumLength(ValidationConstants.SenhaMinLength);
    }
}
