namespace AtendeFlux.Domain.Entities;

public class FilaEncaixe
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public Guid ClienteId { get; set; }
    public Guid ServicoId { get; set; }
    public int Prioridade { get; set; }
    public DateTime DataSolicitacao { get; set; }

    public Empresa Empresa { get; set; } = null!;
    public Cliente Cliente { get; set; } = null!;
    public Servico Servico { get; set; } = null!;
}
