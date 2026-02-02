namespace AtendeFlux.Application.DTOs.Admin;

public class EmpresaResumoDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Plano { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public DateTime TrialAte { get; set; }
    public bool BloqueadoPorPagamento { get; set; }
    public int TotalUsuarios { get; set; }
    public int TotalClientes { get; set; }
    public int TotalAgendamentos { get; set; }
    public decimal ReceitaMes { get; set; }
    public decimal ReceitaPendente { get; set; }
}
