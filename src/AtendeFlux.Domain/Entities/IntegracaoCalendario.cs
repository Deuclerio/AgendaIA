using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Domain.Entities;

/// <summary>Configuração de integração com calendário externo (Google Calendar, Outlook). Uma por empresa + provedor.</summary>
public class IntegracaoCalendario
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public ProvedorCalendario Provedor { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? TokenExpiraEm { get; set; }
    public string? CalendarioExternoId { get; set; }
    public string? EmailConta { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime DataCriacao { get; set; }
    public DateTime? DataAtualizacao { get; set; }

    public Empresa Empresa { get; set; } = null!;
}
