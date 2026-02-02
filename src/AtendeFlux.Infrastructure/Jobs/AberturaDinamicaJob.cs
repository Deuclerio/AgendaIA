using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AtendeFlux.Infrastructure.Jobs;

/// <summary>Job a cada 30 min: verifica buracos na agenda, sugere encaixes e dispara mensagens para a fila.</summary>
public class AberturaDinamicaJob
{
    private readonly IServiceProvider _services;

    public AberturaDinamicaJob(IServiceProvider services) => _services = services;

    public async Task ProcessarBuracosEEncaixesAsync()
    {
        using var scope = _services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AtendeFluxDbContext>();
        var inteligente = scope.ServiceProvider.GetRequiredService<IAgendamentoInteligenteService>();
        var whatsApp = scope.ServiceProvider.GetRequiredService<IWhatsAppService>();

        var empresas = await db.EmpresaWhatsAppConfigs.Select(x => x.EmpresaId).Distinct().ToListAsync();
        var hoje = DateTime.UtcNow.Date;
        var amanha = hoje.AddDays(1);

        foreach (var empresaId in empresas)
        {
            var config = await db.AgendaConfigs.FirstOrDefaultAsync(x => x.EmpresaId == empresaId);
            if (config == null || !config.PermiteEncaixe) continue;

            foreach (var data in new[] { hoje, amanha })
            {
                var buracos = await inteligente.DetectarBuracosAsync(empresaId, data, 30);
                if (buracos.Count == 0) continue;

                var fila = await db.FilaEncaixes
                    .Include(x => x.Cliente)
                    .Include(x => x.Servico)
                    .Where(x => x.EmpresaId == empresaId)
                    .OrderByDescending(x => x.Prioridade)
                    .ThenBy(x => x.DataSolicitacao)
                    .Take(5)
                    .ToListAsync();

                foreach (var item in fila)
                {
                    if (string.IsNullOrWhiteSpace(item.Cliente.Telefone)) continue;
                    var buraco = buracos.FirstOrDefault(b => b.DuracaoMinutos >= item.Servico.DuracaoMinutos);
                    if (buraco.DuracaoMinutos == 0) continue;
                    var fim = buraco.Inicio.AddMinutes(item.Servico.DuracaoMinutos);
                    await whatsApp.EnviarOfertaEncaixeAsync(empresaId, item.Id, item.Cliente.Telefone, item.Cliente.Nome, buraco.Inicio, fim, item.Servico.Nome);
                }
            }
        }
    }
}
