using AtendeFlux.Application.Constants;
using AtendeFlux.Application.DTOs.Agendamento;
using AtendeFlux.Domain.Enums;
using FluentValidation;

namespace AtendeFlux.Application.Validators;

public class AgendamentoCreateValidator : AbstractValidator<AgendamentoCreateDto>
{
    public AgendamentoCreateValidator()
    {
        RuleFor(x => x.ClienteId).NotEmpty();
        RuleFor(x => x.ServicoId).NotEmpty();
        RuleFor(x => x.DataHoraInicio)
            .NotEmpty()
            .GreaterThan(DateTime.UtcNow.AddHours(-ValidationConstants.AgendamentoDataMinimaHorasAtras));
        RuleFor(x => x.Origem)
            .Must(o => Enum.GetNames<OrigemAgendamento>().Contains(o, StringComparer.OrdinalIgnoreCase))
            .When(x => !string.IsNullOrEmpty(x.Origem));
    }
}
