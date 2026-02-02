namespace AtendeFlux.Infrastructure.Options;

public class GoogleCalendarOptions
{
    public const string SectionName = "Integracoes:GoogleCalendar";
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
}
