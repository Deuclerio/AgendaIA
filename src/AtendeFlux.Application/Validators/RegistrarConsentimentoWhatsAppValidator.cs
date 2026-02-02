using AtendeFlux.Application.DTOs.Juridico;
using FluentValidation;

namespace AtendeFlux.Application.Validators;

public class RegistrarConsentimentoWhatsAppValidator : AbstractValidator<RegistrarConsentimentoWhatsAppDto>
{
    public RegistrarConsentimentoWhatsAppValidator()
    {
        RuleFor(x => x.EmpresaId).NotEmpty();
        RuleFor(x => x.Telefone).NotEmpty().MaximumLength(20);
        RuleFor(x => x.VersaoTermo).NotEmpty().MaximumLength(20);
    }
}
