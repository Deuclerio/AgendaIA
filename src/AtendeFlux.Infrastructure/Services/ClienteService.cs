using AtendeFlux.Application.DTOs.Cliente;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

public class ClienteService : IClienteService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IMapper _mapper;
    private readonly ISensitiveDataProtection _dataProtection;

    public ClienteService(AtendeFluxDbContext db, IMapper mapper, ISensitiveDataProtection dataProtection)
    {
        _db = db;
        _mapper = mapper;
        _dataProtection = dataProtection;
    }

    public async Task<ClienteDto?> ObterPorIdAsync(Guid empresaId, Guid id, CancellationToken ct = default)
    {
        var cliente = await _db.Clientes
            .Where(x => x.EmpresaId == empresaId && x.Id == id)
            .FirstOrDefaultAsync(ct);
        if (cliente == null) return null;
        var dto = _mapper.Map<ClienteDto>(cliente);
        dto.Telefone = _dataProtection.Decrypt(cliente.Telefone) ?? cliente.Telefone;
        return dto;
    }

    public async Task<IReadOnlyList<ClienteDto>> ListarAsync(Guid empresaId, CancellationToken ct = default)
    {
        var list = await _db.Clientes
            .Where(x => x.EmpresaId == empresaId)
            .OrderBy(x => x.Nome)
            .ToListAsync(ct);
        var dtos = _mapper.Map<List<ClienteDto>>(list);
        for (var i = 0; i < list.Count; i++)
            dtos[i].Telefone = _dataProtection.Decrypt(list[i].Telefone) ?? list[i].Telefone;
        return dtos;
    }

    public async Task<ClienteDto> CriarAsync(Guid empresaId, ClienteCreateDto dto, CancellationToken ct = default)
    {
        var entity = _mapper.Map<Cliente>(dto);
        entity.Id = Guid.NewGuid();
        entity.EmpresaId = empresaId;
        entity.Telefone = _dataProtection.Encrypt(dto.Telefone) ?? dto.Telefone;
        _db.Clientes.Add(entity);
        await _db.SaveChangesAsync(ct);
        var result = _mapper.Map<ClienteDto>(entity);
        result.Telefone = dto.Telefone;
        return result;
    }

    public async Task<ClienteDto?> AtualizarAsync(Guid empresaId, Guid id, ClienteUpdateDto dto, CancellationToken ct = default)
    {
        var entity = await _db.Clientes.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == id, ct);
        if (entity == null) return null;
        _mapper.Map(dto, entity);
        entity.Telefone = _dataProtection.Encrypt(dto.Telefone) ?? dto.Telefone;
        await _db.SaveChangesAsync(ct);
        var result = _mapper.Map<ClienteDto>(entity);
        result.Telefone = dto.Telefone;
        return result;
    }

    public async Task<bool> ExcluirAsync(Guid empresaId, Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Clientes.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == id, ct);
        if (entity == null) return false;
        _db.Clientes.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
