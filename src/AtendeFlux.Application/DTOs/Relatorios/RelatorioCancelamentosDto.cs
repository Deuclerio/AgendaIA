namespace AtendeFlux.Application.DTOs.Relatorios;

public class RelatorioCancelamentosDto
{
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public int TotalCancelamentos { get; set; }
    public List<CancelamentoItemDto> Itens { get; set; } = new();
}

public class CancelamentoItemDto
{
    public Guid AgendamentoId { get; set; }
    public DateTime DataHora { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public string ServicoNome { get; set; } = string.Empty;
}
