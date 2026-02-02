using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using AtendeFlux.Infrastructure.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AtendeFlux.Infrastructure.Services;

/// <summary>
/// Implementação do serviço de expiração de trial.
/// Envia avisos antes do vencimento e bloqueia empresas com trial expirado.
/// </summary>
public sealed class TrialExpiracaoService : ITrialExpiracaoService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IEmailService _emailService;
    private readonly TrialExpiracaoOptions _options;
    private readonly ILogger<TrialExpiracaoService> _logger;

    public TrialExpiracaoService(
        AtendeFluxDbContext db,
        IEmailService emailService,
        IOptions<TrialExpiracaoOptions> options,
        ILogger<TrialExpiracaoService> logger)
    {
        _db = db;
        _emailService = emailService;
        _options = options.Value;
        _logger = logger;
    }

    public async Task ProcessarExpiracaoTrialAsync(CancellationToken ct = default)
    {
        var hoje = DateTime.UtcNow.Date;

        var empresasTrial = await _db.Empresas
            .Include(e => e.Usuarios)
            .Where(e => e.Plano == "Trial" && !e.BloqueadoPorPagamento)
            .ToListAsync(ct);

        foreach (var empresa in empresasTrial)
        {
            var diasRestantes = (empresa.TrialAte.Date - hoje).Days;

            if (diasRestantes < 0)
            {
                if (_options.BloquearAoExpirar)
                {
                    empresa.BloqueadoPorPagamento = true;
                    _logger.LogInformation("Empresa {EmpresaId} ({Nome}) bloqueada por trial expirado em {TrialAte}",
                        empresa.Id, empresa.Nome, empresa.TrialAte);
                }
            }
            else if (_options.DiasAvisoAntecedencia.Contains(diasRestantes))
            {
                var dono = empresa.Usuarios.FirstOrDefault(u => u.Role == RoleUsuario.DonoEmpresa)
                    ?? empresa.Usuarios.FirstOrDefault();
                if (dono != null)
                    await _emailService.EnviarAvisoTrialExpirandoAsync(dono.Email, empresa.Nome, empresa.TrialAte, diasRestantes, ct);
            }
        }

        await _db.SaveChangesAsync(ct);
    }
}
