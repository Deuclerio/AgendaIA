namespace AtendeFlux.Application.DTOs.Push;

public class PushSubscriptionDto
{
    public Guid Id { get; set; }
    public string? DeviceLabel { get; set; }
    public DateTime CriadoEm { get; set; }
}
