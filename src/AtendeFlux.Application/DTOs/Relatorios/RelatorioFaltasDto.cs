namespace AtendeFlux.Application.DTOs.Relatorios;

public class RelatorioFaltasDto
{
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public int TotalFaltas { get; set; }
    public List<FaltaItemDto> Itens { get; set; } = new();
}

public class FaltaItemDto
{
    public Guid AgendamentoId { get; set; }
    public DateTime DataHora { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public string ServicoNome { get; set; } = string.Empty;
}
