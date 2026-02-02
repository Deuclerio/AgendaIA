namespace AtendeFlux.Application.Interfaces;

/// <summary>
/// Contexto do tenant (empresa) atual na requisição. Preenchido pelo middleware a partir do JWT.
/// </summary>
public interface ITenantContext
{
    Guid? EmpresaId { get; }
    Guid? UsuarioId { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
}
