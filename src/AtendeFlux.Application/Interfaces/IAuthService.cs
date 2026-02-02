using AtendeFlux.Application.DTOs.Auth;

namespace AtendeFlux.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto, CancellationToken ct = default);
    Task<LoginResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto dto, CancellationToken ct = default);
    Task<bool> TrocaSenhaAsync(Guid usuarioId, TrocaSenhaDto dto, CancellationToken ct = default);
    Task<bool> SolicitarResetSenhaAsync(SolicitarResetSenhaDto dto, CancellationToken ct = default);
    Task<bool> ResetarSenhaAsync(ResetarSenhaDto dto, CancellationToken ct = default);
}
