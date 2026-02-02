namespace AtendeFlux.Domain.Entities;

public class Financeiro
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public Guid AgendamentoId { get; set; }
    public decimal Valor { get; set; }
    public bool Pago { get; set; }
    public DateTime? DataPagamento { get; set; }

    public Empresa Empresa { get; set; } = null!;
    public Agendamento Agendamento { get; set; } = null!;
}
