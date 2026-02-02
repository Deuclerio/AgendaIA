namespace AtendeFlux.Domain.Entities;

public class AgendaConfig
{
    public Guid EmpresaId { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFim { get; set; }
    public int Intervalo { get; set; } // minutos entre slots
    public string DiasSemana { get; set; } = "1,2,3,4,5"; // 0=Dom, 1=Seg, ... 6=Sab
    public bool PermiteEncaixe { get; set; }
    public int MaxEncaixesPorDia { get; set; }

    public Empresa Empresa { get; set; } = null!;
}
