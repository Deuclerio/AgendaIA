using AtendeFlux.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AtendeFlux.Infrastructure.Jobs;

/// <summary>
/// Job Hangfire que processa expiração de trial (aviso + bloqueio).
/// Delega a lógica ao ITrialExpiracaoService (SRP).
/// </summary>
public class TrialExpiracaoJob
{
    private readonly IServiceProvider _services;

    public TrialExpiracaoJob(IServiceProvider services) => _services = services;

    public async Task ProcessarExpiracaoTrialAsync()
    {
        using var scope = _services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ITrialExpiracaoService>();
        await service.ProcessarExpiracaoTrialAsync();
    }
}
