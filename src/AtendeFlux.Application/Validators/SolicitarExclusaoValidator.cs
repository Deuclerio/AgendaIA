using AtendeFlux.Application.DTOs.Lgpd;
using FluentValidation;

namespace AtendeFlux.Application.Validators;

public class SolicitarExclusaoValidator : AbstractValidator<SolicitarExclusaoDto>
{
    public SolicitarExclusaoValidator()
    {
        RuleFor(x => x.EmpresaId).NotEmpty();
        RuleFor(x => x)
            .Must(x => x.ClienteId.HasValue || !string.IsNullOrWhiteSpace(x.EmailSolicitante) || !string.IsNullOrWhiteSpace(x.TelefoneSolicitante))
            .WithMessage("Informe ClienteId, Email ou Telefone do solicitante.");
    }
}
