namespace AtendeFlux.Application.DTOs.Admin;

public class AdminDashboardDto
{
    public int TotalEmpresas { get; set; }
    public int TotalClientes { get; set; }
    public int TotalAgendamentosMes { get; set; }
    public decimal ReceitaGlobalMes { get; set; }
    public decimal ReceitaPendenteGlobal { get; set; }
    public List<EmpresaResumoDto> TopEmpresasPorFaturamento { get; set; } = new();
    public List<EmpresaResumoDto> EmpresasPendentes { get; set; } = new();
    public List<ClienteResumoAdminDto> TopClientesPorFaturamento { get; set; } = new();
    public List<ClienteResumoAdminDto> ClientesComPendencia { get; set; } = new();
}
