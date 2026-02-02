using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Application.Interfaces.Integracoes;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services.Integracoes;

public class IntegracoesContabilidadeService : IIntegracoesContabilidadeService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IMapper _mapper;
    private readonly IEnumerable<IContabilidadeProvider> _providers;

    public IntegracoesContabilidadeService(
        AtendeFluxDbContext db,
        IMapper mapper,
        IEnumerable<IContabilidadeProvider> providers)
    {
        _db = db;
        _mapper = mapper;
        _providers = providers;
    }

    private IContabilidadeProvider? ObterProvider(ProvedorContabilidade provedor) =>
        _providers.FirstOrDefault(x => x.Provedor == provedor);

    public async Task<IReadOnlyList<IntegracaoContabilidadeDto>> ListarPorEmpresaAsync(Guid empresaId, CancellationToken ct = default)
    {
        var list = await _db.IntegracoesContabilidade
            .Where(x => x.EmpresaId == empresaId)
            .OrderBy(x => x.Provedor)
            .ToListAsync(ct);
        return list.Select(x =>
        {
            var dto = _mapper.Map<IntegracaoContabilidadeDto>(x);
            dto.ProvedorNome = x.Provedor.ToString();
            dto.Conectado = !string.IsNullOrEmpty(x.ApiKey);
            return dto;
        }).ToList();
    }

    public async Task<IntegracaoContabilidadeDto?> ObterPorEmpresaEProvedorAsync(Guid empresaId, ProvedorContabilidade provedor, CancellationToken ct = default)
    {
        var entity = await _db.IntegracoesContabilidade
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Provedor == provedor, ct);
        if (entity == null) return null;
        var dto = _mapper.Map<IntegracaoContabilidadeDto>(entity);
        dto.Conectado = !string.IsNullOrEmpty(entity.ApiKey);
        return dto;
    }

    public async Task<IntegracaoContabilidadeDto> CriarOuAtualizarAsync(Guid empresaId, IntegracaoContabilidadeCreateDto dto, CancellationToken ct = default)
    {
        var entity = await _db.IntegracoesContabilidade
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Provedor == dto.Provedor, ct);

        if (entity == null)
        {
            entity = new IntegracaoContabilidade
            {
                Id = Guid.NewGuid(),
                EmpresaId = empresaId,
                Provedor = dto.Provedor,
                DataCriacao = DateTime.UtcNow,
                Ativo = true
            };
            _db.IntegracoesContabilidade.Add(entity);
        }

        entity.ApiUrl = dto.ApiUrl;
        entity.ApiKey = dto.ApiKey;
        entity.AppKeyOuClientId = dto.AppKeyOuClientId;
        entity.AppSecret = dto.AppSecret;
        entity.DataAtualizacao = DateTime.UtcNow;
        entity.Ativo = true;
        await _db.SaveChangesAsync(ct);

        var result = _mapper.Map<IntegracaoContabilidadeDto>(entity);
        result.ProvedorNome = entity.Provedor.ToString();
        result.Conectado = !string.IsNullOrEmpty(entity.ApiKey);
        return result;
    }

    public async Task DesativarAsync(Guid empresaId, ProvedorContabilidade provedor, CancellationToken ct = default)
    {
        var entity = await _db.IntegracoesContabilidade
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Provedor == provedor, ct);
        if (entity == null) return;
        entity.Ativo = false;
        entity.ApiKey = null;
        entity.AppSecret = null;
        entity.DataAtualizacao = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> TestarConexaoAsync(Guid empresaId, ProvedorContabilidade provedor, CancellationToken ct = default)
    {
        var entity = await _db.IntegracoesContabilidade
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Provedor == provedor, ct);
        if (entity == null) return false;
        var provider = ObterProvider(provedor);
        if (provider == null) return false;
        return await provider.ValidarConexaoAsync(entity.ApiUrl, entity.ApiKey, entity.AppKeyOuClientId, entity.AppSecret, ct);
    }

    public async Task<bool> EnviarLancamentoAsync(Guid empresaId, LancamentoContabilidadeDto lancamento, CancellationToken ct = default)
    {
        var integracoes = await _db.IntegracoesContabilidade
            .Where(x => x.EmpresaId == empresaId && x.Ativo && !string.IsNullOrEmpty(x.ApiKey))
            .ToListAsync(ct);
        foreach (var intCal in integracoes)
        {
            var provider = ObterProvider(intCal.Provedor);
            if (provider == null) continue;
            var ok = await provider.EnviarLancamentoAsync(intCal.ApiUrl, intCal.ApiKey, intCal.AppKeyOuClientId, intCal.AppSecret, lancamento, ct);
            if (ok) return true;
        }
        return false;
    }
}
