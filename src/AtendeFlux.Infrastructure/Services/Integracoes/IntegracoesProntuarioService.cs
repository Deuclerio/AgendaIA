using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Application.Interfaces.Integracoes;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services.Integracoes;

public class IntegracoesProntuarioService : IIntegracoesProntuarioService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IMapper _mapper;
    private readonly IEnumerable<IProntuarioProvider> _providers;

    public IntegracoesProntuarioService(
        AtendeFluxDbContext db,
        IMapper mapper,
        IEnumerable<IProntuarioProvider> providers)
    {
        _db = db;
        _mapper = mapper;
        _providers = providers;
    }

    private IProntuarioProvider? ObterProvider(ProvedorProntuario provedor) =>
        _providers.FirstOrDefault(x => x.Provedor == provedor);

    public async Task<IReadOnlyList<IntegracaoProntuarioDto>> ListarPorEmpresaAsync(Guid empresaId, CancellationToken ct = default)
    {
        var list = await _db.IntegracoesProntuario
            .Where(x => x.EmpresaId == empresaId)
            .OrderBy(x => x.Provedor)
            .ToListAsync(ct);
        return list.Select(x =>
        {
            var dto = _mapper.Map<IntegracaoProntuarioDto>(x);
            dto.ProvedorNome = x.Provedor.ToString();
            dto.Conectado = !string.IsNullOrEmpty(x.ApiKey);
            return dto;
        }).ToList();
    }

    public async Task<IntegracaoProntuarioDto?> ObterPorEmpresaEProvedorAsync(Guid empresaId, ProvedorProntuario provedor, CancellationToken ct = default)
    {
        var entity = await _db.IntegracoesProntuario
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Provedor == provedor, ct);
        if (entity == null) return null;
        var dto = _mapper.Map<IntegracaoProntuarioDto>(entity);
        dto.Conectado = !string.IsNullOrEmpty(entity.ApiKey);
        return dto;
    }

    public async Task<IntegracaoProntuarioDto> CriarOuAtualizarAsync(Guid empresaId, IntegracaoProntuarioCreateDto dto, CancellationToken ct = default)
    {
        var entity = await _db.IntegracoesProntuario
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Provedor == dto.Provedor, ct);

        if (entity == null)
        {
            entity = new IntegracaoProntuario
            {
                Id = Guid.NewGuid(),
                EmpresaId = empresaId,
                Provedor = dto.Provedor,
                DataCriacao = DateTime.UtcNow,
                Ativo = true
            };
            _db.IntegracoesProntuario.Add(entity);
        }

        entity.ApiUrl = dto.ApiUrl;
        entity.ApiKey = dto.ApiKey;
        entity.TenantIdOuIdentificador = dto.TenantIdOuIdentificador;
        entity.DataAtualizacao = DateTime.UtcNow;
        entity.Ativo = true;
        await _db.SaveChangesAsync(ct);

        var result = _mapper.Map<IntegracaoProntuarioDto>(entity);
        result.ProvedorNome = entity.Provedor.ToString();
        result.Conectado = !string.IsNullOrEmpty(entity.ApiKey);
        return result;
    }

    public async Task DesativarAsync(Guid empresaId, ProvedorProntuario provedor, CancellationToken ct = default)
    {
        var entity = await _db.IntegracoesProntuario
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Provedor == provedor, ct);
        if (entity == null) return;
        entity.Ativo = false;
        entity.ApiKey = null;
        entity.DataAtualizacao = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> TestarConexaoAsync(Guid empresaId, ProvedorProntuario provedor, CancellationToken ct = default)
    {
        var entity = await _db.IntegracoesProntuario
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Provedor == provedor, ct);
        if (entity == null) return false;
        var provider = ObterProvider(provedor);
        if (provider == null) return false;
        return await provider.ValidarConexaoAsync(entity.ApiUrl, entity.ApiKey, entity.TenantIdOuIdentificador, ct);
    }

    public async Task<ProntuarioPacienteDto?> BuscarPacienteAsync(Guid empresaId, string identificadorOuNome, CancellationToken ct = default)
    {
        var integracoes = await _db.IntegracoesProntuario
            .Where(x => x.EmpresaId == empresaId && x.Ativo && !string.IsNullOrEmpty(x.ApiKey))
            .ToListAsync(ct);
        foreach (var intCal in integracoes)
        {
            var provider = ObterProvider(intCal.Provedor);
            if (provider == null) continue;
            var paciente = await provider.BuscarPacienteAsync(intCal.ApiUrl, intCal.ApiKey, intCal.TenantIdOuIdentificador, identificadorOuNome, ct);
            if (paciente != null) return paciente;
        }
        return null;
    }
}
