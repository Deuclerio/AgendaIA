using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AtendeFlux.Infrastructure.Jobs;

/// <summary>Job que dispara lembretes 24h e 2h antes dos agendamentos.</summary>
public class LembretesAgendamentoJob
{
    private readonly IServiceProvider _services;

    public LembretesAgendamentoJob(IServiceProvider services) => _services = services;

    public async Task EnviarLembretes24hAsync()
    {
        using var scope = _services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AtendeFluxDbContext>();
        var whatsApp = scope.ServiceProvider.GetRequiredService<IWhatsAppService>();

        var daqui24hInicio = DateTime.UtcNow.AddHours(23);
        var daqui24hFim = DateTime.UtcNow.AddHours(25);

        var agendamentos = await db.Agendamentos
            .Include(x => x.Cliente)
            .Include(x => x.Servico)
            .Where(x => x.Status == StatusAgendamento.Agendado &&
                        x.DataHoraInicio >= daqui24hInicio &&
                        x.DataHoraInicio < daqui24hFim &&
                        x.Cliente.Telefone != null)
            .ToListAsync();

        foreach (var ag in agendamentos)
            await whatsApp.EnviarLembrete24hAsync(ag.EmpresaId, ag.Id, ag.Cliente.Telefone!, ag.Cliente.Nome, ag.DataHoraInicio, ag.Servico.Nome);
    }

    public async Task EnviarLembretes2hAsync()
    {
        using var scope = _services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AtendeFluxDbContext>();
        var whatsApp = scope.ServiceProvider.GetRequiredService<IWhatsAppService>();

        var daqui2hInicio = DateTime.UtcNow.AddMinutes(110);
        var daqui2hFim = DateTime.UtcNow.AddMinutes(130);

        var agendamentos = await db.Agendamentos
            .Include(x => x.Cliente)
            .Include(x => x.Servico)
            .Where(x => x.Status == StatusAgendamento.Agendado &&
                        x.DataHoraInicio >= daqui2hInicio &&
                        x.DataHoraInicio < daqui2hFim &&
                        x.Cliente.Telefone != null)
            .ToListAsync();

        foreach (var ag in agendamentos)
            await whatsApp.EnviarLembrete2hAsync(ag.EmpresaId, ag.Id, ag.Cliente.Telefone!, ag.Cliente.Nome, ag.DataHoraInicio, ag.Servico.Nome);
    }
}
