namespace AtendeFlux.Domain.Entities;

public class Servico
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int DuracaoMinutos { get; set; }
    public decimal Valor { get; set; }

    public Empresa Empresa { get; set; } = null!;
    public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
    public ICollection<FilaEncaixe> FilaEncaixes { get; set; } = new List<FilaEncaixe>();
}
