namespace AtendeFlux.Infrastructure.Services.WhatsApp;

public class WhatsAppOptions
{
    public const string SectionName = "WhatsApp";

    public string Provider { get; set; } = "ZApi";  // ZApi | Twilio
    public string? ZApiBaseUrl { get; set; }  // https://api.z-api.io
    public string? ZApiInstanceId { get; set; }
    public string? ZApiToken { get; set; }
    public string? TwilioAccountSid { get; set; }
    public string? TwilioAuthToken { get; set; }
    public string? TwilioWhatsAppFrom { get; set; }  // ex: whatsapp:+5511999999999
}
