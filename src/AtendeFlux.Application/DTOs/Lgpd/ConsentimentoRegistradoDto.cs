namespace AtendeFlux.Application.DTOs.Lgpd;

public class ConsentimentoRegistradoDto
{
    public Guid Id { get; set; }
    public DateTime AceitoEm { get; set; }
    public string VersaoDocumento { get; set; } = string.Empty;
}
