namespace AtendeFlux.Application.DTOs.Servico;

public class ServicoDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int DuracaoMinutos { get; set; }
    public decimal Valor { get; set; }
}

public class ServicoCreateDto
{
    public string Nome { get; set; } = string.Empty;
    public int DuracaoMinutos { get; set; }
    public decimal Valor { get; set; }
}

public class ServicoUpdateDto : ServicoCreateDto { }
