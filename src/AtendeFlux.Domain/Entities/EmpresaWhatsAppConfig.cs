namespace AtendeFlux.Domain.Entities;

/// <summary>Configuração WhatsApp por empresa (Z-API instance ou Twilio number) para resolver EmpresaId no webhook.</summary>
public class EmpresaWhatsAppConfig
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public string Provider { get; set; } = "ZApi";  // ZApi | Twilio
    public string InstanceIdOuNumero { get; set; } = string.Empty;  // instance_id (Z-API) ou número (Twilio)
    public string? ApiToken { get; set; }

    public Empresa Empresa { get; set; } = null!;
}
