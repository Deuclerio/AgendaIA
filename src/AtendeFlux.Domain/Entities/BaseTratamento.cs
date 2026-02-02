using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Domain.Entities;

/// <summary>Base legal de tratamento de dados (Art. 7º LGPD) utilizada pela empresa.</summary>
public class BaseTratamento
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public BaseLegalLgpd BaseLegal { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Ativo { get; set; } = true;

    public Empresa Empresa { get; set; } = null!;
}
