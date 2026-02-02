using AtendeFlux.Application.Interfaces;

namespace AtendeFlux.Infrastructure.Services;

public class TenantContext : ITenantContext
{
    public Guid? EmpresaId { get; set; }
    public Guid? UsuarioId { get; set; }
    public string? Role { get; set; }
    public bool IsAuthenticated => EmpresaId.HasValue && UsuarioId.HasValue;
}
