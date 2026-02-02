using AtendeFlux.Application.Interfaces;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

/// <summary>
/// Implementação de consulta ao status da empresa (SRP: apenas verificação de bloqueio).
/// Usado pelo middleware de bloqueio por inadimplência (DIP: depende da interface).
/// </summary>
public class EmpresaStatusService : IEmpresaStatusService
{
    private readonly AtendeFluxDbContext _db;

    public EmpresaStatusService(AtendeFluxDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<bool> EstaBloqueadaPorPagamentoAsync(Guid empresaId, CancellationToken ct = default)
    {
        return await _db.Empresas
            .AsNoTracking()
            .Where(e => e.Id == empresaId)
            .Select(e => e.BloqueadoPorPagamento)
            .FirstOrDefaultAsync(ct);
    }
}
