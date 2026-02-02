namespace AtendeFlux.Application.DTOs.Juridico;

public class ConsentimentoWhatsAppRegistradoDto
{
    public Guid Id { get; set; }
    public DateTime AceitoEm { get; set; }
    public string VersaoTermo { get; set; } = string.Empty;
}
