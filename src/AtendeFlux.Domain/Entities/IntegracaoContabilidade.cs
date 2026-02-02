using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Domain.Entities;

/// <summary>Configuração de integração com sistema de contabilidade. Uma por empresa + provedor.</summary>
public class IntegracaoContabilidade
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public ProvedorContabilidade Provedor { get; set; }
    public string? ApiUrl { get; set; }
    public string? ApiKey { get; set; }
    public string? AppKeyOuClientId { get; set; }
    public string? AppSecret { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime DataCriacao { get; set; }
    public DateTime? DataAtualizacao { get; set; }

    public Empresa Empresa { get; set; } = null!;
}
