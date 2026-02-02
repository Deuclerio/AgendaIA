using AtendeFlux.Application.DTOs.Lgpd;
using FluentValidation;

namespace AtendeFlux.Application.Validators;

public class RegistrarConsentimentoValidator : AbstractValidator<RegistrarConsentimentoDto>
{
    public RegistrarConsentimentoValidator()
    {
        RuleFor(x => x.EmpresaId).NotEmpty();
        RuleFor(x => x.VersaoDocumento).NotEmpty().MaximumLength(20);
    }
}
