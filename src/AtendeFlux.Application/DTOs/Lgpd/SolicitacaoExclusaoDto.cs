namespace AtendeFlux.Application.DTOs.Lgpd;

public class SolicitacaoExclusaoDto
{
    public Guid Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime SolicitadoEm { get; set; }
    public DateTime? ProcessadoEm { get; set; }
    public string? Observacao { get; set; }
}
