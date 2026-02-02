using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AtendeFlux.Infrastructure.Jobs;

/// <summary>Job que avalia risco de falta e dispara lembrete extra + oferta de reagendamento se risco > 70%.</summary>
public class RiscoDesistenciaJob
{
    private readonly IServiceProvider _services;

    public RiscoDesistenciaJob(IServiceProvider services) => _services = services;

    public async Task AvaliarRiscoAgendamentosProximosAsync()
    {
        using var scope = _services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AtendeFluxDbContext>();
        var inteligente = scope.ServiceProvider.GetRequiredService<IAgendamentoInteligenteService>();

        var de = DateTime.UtcNow.AddHours(12);
        var ate = DateTime.UtcNow.AddHours(48);

        var agendamentos = await db.Agendamentos
            .Where(x => x.Status == StatusAgendamento.Agendado &&
                        x.DataHoraInicio >= de &&
                        x.DataHoraInicio < ate)
            .Select(x => x.Id)
            .ToListAsync();

        foreach (var id in agendamentos)
            await inteligente.AvaliarRiscoEDispararAcoesAsync(id);
    }
}
