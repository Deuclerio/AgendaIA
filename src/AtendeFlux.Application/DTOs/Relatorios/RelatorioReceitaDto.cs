namespace AtendeFlux.Application.DTOs.Relatorios;

public class RelatorioReceitaDto
{
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public decimal ReceitaTotal { get; set; }
    public int TotalAtendimentos { get; set; }
    public List<ReceitaPorDiaDto> PorDia { get; set; } = new();
}

public class ReceitaPorDiaDto
{
    public DateTime Data { get; set; }
    public decimal Valor { get; set; }
    public int Quantidade { get; set; }
}
