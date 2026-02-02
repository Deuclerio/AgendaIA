using AtendeFlux.Application.Constants;
using AtendeFlux.Application.DTOs.Servico;
using FluentValidation;

namespace AtendeFlux.Application.Validators;

public class ServicoCreateValidator : AbstractValidator<ServicoCreateDto>
{
    public ServicoCreateValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(ValidationConstants.NomeMaxLength);
        RuleFor(x => x.DuracaoMinutos).GreaterThan(0).LessThanOrEqualTo(ValidationConstants.ServicoDuracaoMaximaMinutos);
        RuleFor(x => x.Valor).GreaterThanOrEqualTo(0);
    }
}

public class ServicoUpdateValidator : AbstractValidator<ServicoUpdateDto>
{
    public ServicoUpdateValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(ValidationConstants.NomeMaxLength);
        RuleFor(x => x.DuracaoMinutos).GreaterThan(0).LessThanOrEqualTo(ValidationConstants.ServicoDuracaoMaximaMinutos);
        RuleFor(x => x.Valor).GreaterThanOrEqualTo(0);
    }
}
