namespace AtendeFlux.Application.DTOs.Financeiro;

public class FinanceiroDashboardDto
{
    public decimal TotalMes { get; set; }
    public decimal TotalDia { get; set; }
    public int AtendimentosRealizadosMes { get; set; }
    public int AtendimentosRealizadosDia { get; set; }
    public decimal TicketMedioMes { get; set; }
    public decimal TicketMedioDia { get; set; }
}
