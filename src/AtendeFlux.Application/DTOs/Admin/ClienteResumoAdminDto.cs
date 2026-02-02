namespace AtendeFlux.Application.DTOs.Admin;

public class ClienteResumoAdminDto
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public string NomeEmpresa { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public int TotalAgendamentos { get; set; }
    public decimal TotalFaturado { get; set; }
    public decimal TotalPendente { get; set; }
}
