namespace AtendeFlux.Domain.Entities;

/// <summary>Opt-in documentado para comunicação via WhatsApp (exigência da plataforma e LGPD).</summary>
public class ConsentimentoWhatsApp
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public Guid? ClienteId { get; set; }
    public string Telefone { get; set; } = string.Empty;
    public DateTime AceitoEm { get; set; }
    public string? IpOrigem { get; set; }
    public string? Canal { get; set; }
    public string VersaoTermo { get; set; } = string.Empty;
    public bool Revogado { get; set; }
    public DateTime? RevogadoEm { get; set; }

    public Empresa Empresa { get; set; } = null!;
    public Cliente? Cliente { get; set; }
}
