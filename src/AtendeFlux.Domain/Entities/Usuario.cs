using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Domain.Entities;

public class Usuario
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public RoleUsuario Role { get; set; }
    /// <summary>Token único para reset de senha por e-mail. Limpar após uso.</summary>
    public string? ResetSenhaToken { get; set; }
    public DateTime? ResetSenhaTokenExpira { get; set; }

    public Empresa Empresa { get; set; } = null!;
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<PushSubscription> PushSubscriptions { get; set; } = new List<PushSubscription>();
}
