using System.Collections.Generic;

namespace AtendeFlux.Application.DTOs.Admin;

/// <summary>
/// Lista de chave-valor para parametrização do sistema.
/// </summary>
public class ConfiguracaoSistemaDto
{
    public List<ConfiguracaoItemDto> Itens { get; set; } = new();
}

public class ConfiguracaoItemDto
{
    public string Chave { get; set; } = string.Empty;
    public string? Valor { get; set; }
}
