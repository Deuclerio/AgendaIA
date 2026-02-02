namespace AtendeFlux.Application.Interfaces;

/// <summary>
/// Serviço de expiração de trial: avisos prévios e bloqueio (SRP, DIP).
/// Usado pelo TrialExpiracaoJob para cumprir a lógica de negócio de trial automático.
/// </summary>
public interface ITrialExpiracaoService
{
    /// <summary>Envia avisos de trial expirando em breve e bloqueia empresas com trial já expirado.</summary>
    Task ProcessarExpiracaoTrialAsync(CancellationToken ct = default);
}
