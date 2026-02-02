namespace AtendeFlux.Domain.Entities;

/// <summary>
/// Parâmetros globais do sistema (email, integrações, etc.) editáveis pelo administrador.
/// </summary>
public class ConfiguracaoSistema
{
    public int Id { get; set; }
    public string Chave { get; set; } = string.Empty;
    public string? Valor { get; set; }
}
