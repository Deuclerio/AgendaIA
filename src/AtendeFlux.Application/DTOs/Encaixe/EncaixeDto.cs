namespace AtendeFlux.Application.DTOs.Encaixe;

public class EncaixeDisponivelDto
{
    public DateTime DataHoraInicio { get; set; }
    public DateTime DataHoraFim { get; set; }
    public Guid ServicoId { get; set; }
    public string ServicoNome { get; set; } = string.Empty;
    public int DuracaoMinutos { get; set; }
}

public class EntrarFilaEncaixeDto
{
    public Guid ClienteId { get; set; }
    public Guid ServicoId { get; set; }
    public int Prioridade { get; set; } = 0;
}
