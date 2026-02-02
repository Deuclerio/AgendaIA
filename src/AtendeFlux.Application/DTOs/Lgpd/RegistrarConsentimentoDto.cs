using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.DTOs.Lgpd;

public class RegistrarConsentimentoDto
{
    public Guid EmpresaId { get; set; }
    public Guid? ClienteId { get; set; }
    public TipoConsentimentoLgpd Tipo { get; set; }
    public string VersaoDocumento { get; set; } = string.Empty;
    public string? IpOrigem { get; set; }
    public string? UserAgent { get; set; }
}
