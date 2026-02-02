using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Domain.Entities;

/// <summary>Registro de consentimento do titular (LGPD) para documentação e auditoria.</summary>
public class Consentimento
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    /// <summary>Opcional: consentimento antes do cadastro do cliente (ex.: formulário público).</summary>
    public Guid? ClienteId { get; set; }
    public TipoConsentimentoLgpd Tipo { get; set; }
    /// <summary>Versão do documento aceito (ex.: "1.0" para termos/privacidade).</summary>
    public string VersaoDocumento { get; set; } = string.Empty;
    public DateTime AceitoEm { get; set; }
    public string? IpOrigem { get; set; }
    public string? UserAgent { get; set; }
    /// <summary>Quando preenchido, consentimento foi revogado.</summary>
    public DateTime? RevogadoEm { get; set; }

    public Empresa Empresa { get; set; } = null!;
    public Cliente? Cliente { get; set; }
}
