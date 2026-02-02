namespace AtendeFlux.Application.Interfaces;

/// <summary>
/// Serviço de e-mail. Implementar com SMTP, SendGrid, etc.
/// Para reset de senha: enviar link com token (ex.: {baseUrl}?token=xxx&amp;email=yyy).
/// </summary>
public interface IEmailService
{
    Task EnviarResetSenhaAsync(string email, string linkComToken, CancellationToken ct = default);

    /// <summary>Envia aviso de trial expirando em X dias.</summary>
    Task EnviarAvisoTrialExpirandoAsync(string email, string nomeEmpresa, DateTime trialAte, int diasRestantes, CancellationToken ct = default);
}
