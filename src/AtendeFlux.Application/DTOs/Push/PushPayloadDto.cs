namespace AtendeFlux.Application.DTOs.Push;

/// <summary>
/// Payload enviado na notificação push (título, corpo, opcionalmente dados).
/// </summary>
public class PushPayloadDto
{
    public string Title { get; set; } = string.Empty;
    public string? Body { get; set; }
    public string? Url { get; set; }
    public string? Tag { get; set; }
}
