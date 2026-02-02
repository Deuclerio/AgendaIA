using AtendeFlux.Application.DTOs.Servico;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

public class ServicoService : IServicoService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IMapper _mapper;

    public ServicoService(AtendeFluxDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<ServicoDto?> ObterPorIdAsync(Guid empresaId, Guid id, CancellationToken ct = default)
    {
        var s = await _db.Servicos.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == id, ct);
        return s == null ? null : _mapper.Map<ServicoDto>(s);
    }

    public async Task<IReadOnlyList<ServicoDto>> ListarAsync(Guid empresaId, CancellationToken ct = default)
    {
        var list = await _db.Servicos.Where(x => x.EmpresaId == empresaId).OrderBy(x => x.Nome).ToListAsync(ct);
        return _mapper.Map<List<ServicoDto>>(list);
    }

    public async Task<ServicoDto> CriarAsync(Guid empresaId, ServicoCreateDto dto, CancellationToken ct = default)
    {
        var entity = _mapper.Map<Servico>(dto);
        entity.Id = Guid.NewGuid();
        entity.EmpresaId = empresaId;
        _db.Servicos.Add(entity);
        await _db.SaveChangesAsync(ct);
        return _mapper.Map<ServicoDto>(entity);
    }

    public async Task<ServicoDto?> AtualizarAsync(Guid empresaId, Guid id, ServicoUpdateDto dto, CancellationToken ct = default)
    {
        var entity = await _db.Servicos.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == id, ct);
        if (entity == null) return null;
        _mapper.Map(dto, entity);
        await _db.SaveChangesAsync(ct);
        return _mapper.Map<ServicoDto>(entity);
    }

    public async Task<bool> ExcluirAsync(Guid empresaId, Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Servicos.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == id, ct);
        if (entity == null) return false;
        _db.Servicos.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
