namespace AtendeFlux.Application.DTOs.Juridico;

public class RegistrarConsentimentoWhatsAppDto
{
    public Guid EmpresaId { get; set; }
    public Guid? ClienteId { get; set; }
    public string Telefone { get; set; } = string.Empty;
    public string? IpOrigem { get; set; }
    public string? Canal { get; set; }
    public string VersaoTermo { get; set; } = string.Empty;
}
