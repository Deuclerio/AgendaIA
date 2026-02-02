using AtendeFlux.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AtendeFlux.Infrastructure.Services;

/// <summary>
/// Implementação de e-mail que apenas registra em log (desenvolvimento).
/// Substituir por SMTP/SendGrid em produção.
/// </summary>
public class LogEmailService : IEmailService
{
    private readonly ILogger<LogEmailService> _logger;

    public LogEmailService(ILogger<LogEmailService> logger)
    {
        _logger = logger;
    }

    public Task EnviarResetSenhaAsync(string email, string linkComToken, CancellationToken ct = default)
    {
        _logger.LogWarning("[EMAIL] Reset de senha para {Email}. Link: {Link}", email, linkComToken);
        return Task.CompletedTask;
    }

    public Task EnviarAvisoTrialExpirandoAsync(string email, string nomeEmpresa, DateTime trialAte, int diasRestantes, CancellationToken ct = default)
    {
        _logger.LogWarning("[EMAIL] Aviso trial expirando para {Email} | Empresa: {NomeEmpresa} | Vence em: {TrialAte:yyyy-MM-dd} | Dias restantes: {DiasRestantes}",
            email, nomeEmpresa, trialAte, diasRestantes);
        return Task.CompletedTask;
    }
}
