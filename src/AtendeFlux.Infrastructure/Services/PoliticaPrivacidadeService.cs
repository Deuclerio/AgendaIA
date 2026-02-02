using AtendeFlux.Application.DTOs.Juridico;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

/// <summary>Implementação do serviço de Política de Privacidade (versões vigentes).</summary>
public class PoliticaPrivacidadeService : IPoliticaPrivacidadeService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IMapper _mapper;

    public PoliticaPrivacidadeService(AtendeFluxDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PoliticaPrivacidadeDto?> ObterVigenteAsync(DateTime? naData = null, CancellationToken ct = default)
    {
        var data = naData ?? DateTime.UtcNow;
        var entity = await _db.PoliticasPrivacidade
            .Where(x => x.Ativo && x.VigenteDe <= data)
            .OrderByDescending(x => x.VigenteDe)
            .FirstOrDefaultAsync(ct);
        return entity == null ? null : _mapper.Map<PoliticaPrivacidadeDto>(entity);
    }

    public async Task<PoliticaPrivacidadeDto?> ObterPorVersaoAsync(string versao, CancellationToken ct = default)
    {
        var entity = await _db.PoliticasPrivacidade
            .Where(x => x.Versao == versao)
            .FirstOrDefaultAsync(ct);
        return entity == null ? null : _mapper.Map<PoliticaPrivacidadeDto>(entity);
    }

    public async Task<IReadOnlyList<PoliticaPrivacidadeResumoDto>> ListarVersoesAsync(CancellationToken ct = default)
    {
        var list = await _db.PoliticasPrivacidade
            .OrderByDescending(x => x.VigenteDe)
            .ToListAsync(ct);
        return _mapper.Map<List<PoliticaPrivacidadeResumoDto>>(list);
    }
}
