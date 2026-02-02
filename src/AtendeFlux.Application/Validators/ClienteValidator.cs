using AtendeFlux.Application.Constants;
using AtendeFlux.Application.DTOs.Cliente;
using FluentValidation;

namespace AtendeFlux.Application.Validators;

public class ClienteCreateValidator : AbstractValidator<ClienteCreateDto>
{
    public ClienteCreateValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(ValidationConstants.NomeMaxLength);
        RuleFor(x => x.Telefone).MaximumLength(ValidationConstants.TelefoneMaxLength).When(x => !string.IsNullOrEmpty(x.Telefone));
        RuleFor(x => x.Email).EmailAddress().MaximumLength(ValidationConstants.EmailMaxLength).When(x => !string.IsNullOrEmpty(x.Email));
    }
}

public class ClienteUpdateValidator : AbstractValidator<ClienteUpdateDto>
{
    public ClienteUpdateValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(ValidationConstants.NomeMaxLength);
        RuleFor(x => x.Telefone).MaximumLength(ValidationConstants.TelefoneMaxLength).When(x => !string.IsNullOrEmpty(x.Telefone));
        RuleFor(x => x.Email).EmailAddress().MaximumLength(ValidationConstants.EmailMaxLength).When(x => !string.IsNullOrEmpty(x.Email));
    }
}
