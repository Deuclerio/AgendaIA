using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace AtendeFlux.Infrastructure.Services.WhatsApp;

public class TwilioProvider : IWhatsAppProvider
{
    public string Nome => "Twilio";
    private readonly WhatsAppOptions _options;

    public TwilioProvider(Microsoft.Extensions.Options.IOptions<WhatsAppOptions> options)
    {
        _options = options.Value;
        if (!string.IsNullOrEmpty(_options.TwilioAccountSid) && !string.IsNullOrEmpty(_options.TwilioAuthToken))
            TwilioClient.Init(_options.TwilioAccountSid, _options.TwilioAuthToken);
    }

    public async Task EnviarTextoAsync(string to, string text, string? instanceIdOrFrom = null, string? token = null, CancellationToken ct = default)
    {
        var from = instanceIdOrFrom ?? _options.TwilioWhatsAppFrom;
        if (string.IsNullOrEmpty(from))
            return;

        var toPhone = to.StartsWith("whatsapp:") ? to : "whatsapp:" + NormalizarTelefone(to);
        var fromPhone = from.StartsWith("whatsapp:") ? from : "whatsapp:" + NormalizarTelefone(from);

        await MessageResource.CreateAsync(
            to: new PhoneNumber(toPhone),
            from: new PhoneNumber(fromPhone),
            body: text
        );
    }

    private static string NormalizarTelefone(string tel)
    {
        var d = new string(tel.Where(char.IsDigit).ToArray());
        return d.StartsWith("55") ? d : "55" + d;
    }
}
