namespace AtendeFlux.Application.DTOs.Lgpd;

public class SolicitarExclusaoDto
{
    public Guid EmpresaId { get; set; }
    public Guid? ClienteId { get; set; }
    public string? EmailSolicitante { get; set; }
    public string? TelefoneSolicitante { get; set; }
    public string? IpOrigem { get; set; }
}
