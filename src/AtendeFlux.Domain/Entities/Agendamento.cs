using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Domain.Entities;

public class Agendamento
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public Guid ClienteId { get; set; }
    public Guid ServicoId { get; set; }
    public DateTime DataHoraInicio { get; set; }
    public DateTime DataHoraFim { get; set; }
    public StatusAgendamento Status { get; set; }
    public OrigemAgendamento Origem { get; set; }

    public Empresa Empresa { get; set; } = null!;
    public Cliente Cliente { get; set; } = null!;
    public Servico Servico { get; set; } = null!;
    public Financeiro? Financeiro { get; set; }
}
