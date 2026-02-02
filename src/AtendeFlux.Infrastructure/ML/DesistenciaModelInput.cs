namespace AtendeFlux.Infrastructure.Scoring;

/// <summary>Features para scoring de probabilidade de falta (desistência).</summary>
public class DesistenciaModelInput
{
    public float DiaSemana { get; set; }       // 0=Dom .. 6=Sab
    public float HoraDoDia { get; set; }      // 0-23
    public float AntecedenciaDias { get; set; } // dias entre agendamento e data do agendamento
    public float TaxaFaltasCliente { get; set; } // histórico: faltas / total agendamentos
    public float TotalAgendamentosCliente { get; set; }
}
