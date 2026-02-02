using AtendeFlux.Application.Constants;
using AtendeFlux.Application.DTOs.Push;
using FluentValidation;

namespace AtendeFlux.Application.Validators;

public class PushSubscribeRequestValidator : AbstractValidator<PushSubscribeRequestDto>
{
    public PushSubscribeRequestValidator()
    {
        RuleFor(x => x.Endpoint)
            .NotEmpty()
            .MaximumLength(ValidationConstants.PushEndpointMaxLength)
            .Must(BeValidEndpoint).WithMessage("Endpoint deve ser uma URL válida de push.");

        RuleFor(x => x.Keys).NotNull().WithMessage("Chaves da inscrição são obrigatórias.");
        RuleFor(x => x.Keys!.P256dh).NotEmpty().MaximumLength(ValidationConstants.PushP256dhMaxLength).When(x => x.Keys != null);
        RuleFor(x => x.Keys!.Auth).NotEmpty().MaximumLength(ValidationConstants.PushAuthMaxLength).When(x => x.Keys != null);

        RuleFor(x => x.DeviceLabel).MaximumLength(ValidationConstants.PushDeviceLabelMaxLength);
    }

    private static bool BeValidEndpoint(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return false;
        return Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == "https");
    }
}
