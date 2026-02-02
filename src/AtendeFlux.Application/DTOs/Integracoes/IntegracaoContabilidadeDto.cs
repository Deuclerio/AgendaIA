using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.DTOs.Integracoes;

public class IntegracaoContabilidadeDto
{
    public Guid Id { get; set; }
    public ProvedorContabilidade Provedor { get; set; }
    public string ProvedorNome { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public bool Conectado { get; set; }
    public DateTime DataCriacao { get; set; }
}

public class IntegracaoContabilidadeCreateDto
{
    public ProvedorContabilidade Provedor { get; set; }
    public string? ApiUrl { get; set; }
    public string? ApiKey { get; set; }
    public string? AppKeyOuClientId { get; set; }
    public string? AppSecret { get; set; }
}

public class LancamentoContabilidadeDto
{
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public string? Categoria { get; set; }
}
