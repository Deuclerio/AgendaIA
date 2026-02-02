using AtendeFlux.Application.DTOs.Juridico;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

public class TermosUsoService : ITermosUsoService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IMapper _mapper;

    public TermosUsoService(AtendeFluxDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<TermoUsoDto?> ObterVigenteAsync(DateTime? naData = null, CancellationToken ct = default)
    {
        var data = naData ?? DateTime.UtcNow;
        var entity = await _db.TermosUso
            .Where(x => x.Ativo && x.VigenteDe <= data)
            .OrderByDescending(x => x.VigenteDe)
            .FirstOrDefaultAsync(ct);
        return entity == null ? null : _mapper.Map<TermoUsoDto>(entity);
    }

    public async Task<TermoUsoDto?> ObterPorVersaoAsync(string versao, CancellationToken ct = default)
    {
        var entity = await _db.TermosUso
            .Where(x => x.Versao == versao)
            .FirstOrDefaultAsync(ct);
        return entity == null ? null : _mapper.Map<TermoUsoDto>(entity);
    }

    public async Task<IReadOnlyList<TermoUsoResumoDto>> ListarVersoesAsync(CancellationToken ct = default)
    {
        var list = await _db.TermosUso
            .OrderByDescending(x => x.VigenteDe)
            .ToListAsync(ct);
        return _mapper.Map<List<TermoUsoResumoDto>>(list);
    }
}
