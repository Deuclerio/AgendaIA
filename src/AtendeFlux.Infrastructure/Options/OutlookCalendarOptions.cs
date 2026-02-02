namespace AtendeFlux.Infrastructure.Options;

public class OutlookCalendarOptions
{
    public const string SectionName = "Integracoes:OutlookCalendar";
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string TenantId { get; set; } = "common";
}
