using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Application.Interfaces.Integracoes;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services.Integracoes;

/// <summary>Orquestra integrações de calendário: persistência + Strategy (providers).</summary>
public class IntegracoesCalendarioService : IIntegracoesCalendarioService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IMapper _mapper;
    private readonly IEnumerable<ICalendarProvider> _providers;

    public IntegracoesCalendarioService(
        AtendeFluxDbContext db,
        IMapper mapper,
        IEnumerable<ICalendarProvider> providers)
    {
        _db = db;
        _mapper = mapper;
        _providers = providers;
    }

    private ICalendarProvider ObterProvider(ProvedorCalendario provedor)
    {
        var p = _providers.FirstOrDefault(x => x.Provedor == provedor);
        if (p == null) throw new InvalidOperationException($"Provedor de calendário não registrado: {provedor}");
        return p;
    }

    public async Task<IReadOnlyList<IntegracaoCalendarioDto>> ListarPorEmpresaAsync(Guid empresaId, CancellationToken ct = default)
    {
        var list = await _db.IntegracoesCalendario
            .Where(x => x.EmpresaId == empresaId)
            .OrderBy(x => x.Provedor)
            .ToListAsync(ct);
        return list.Select(x =>
        {
            var dto = _mapper.Map<IntegracaoCalendarioDto>(x);
            dto.ProvedorNome = x.Provedor.ToString();
            dto.Conectado = !string.IsNullOrEmpty(x.AccessToken);
            return dto;
        }).ToList();
    }

    public async Task<IntegracaoCalendarioDto?> ObterPorEmpresaEProvedorAsync(Guid empresaId, ProvedorCalendario provedor, CancellationToken ct = default)
    {
        var entity = await _db.IntegracoesCalendario
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Provedor == provedor, ct);
        if (entity == null) return null;
        var dto = _mapper.Map<IntegracaoCalendarioDto>(entity);
        dto.Conectado = !string.IsNullOrEmpty(entity.AccessToken);
        return dto;
    }

    public Task<string> IniciarOAuthAsync(Guid empresaId, ProvedorCalendario provedor, string redirectUri, CancellationToken ct = default)
    {
        var provider = ObterProvider(provedor);
        var state = $"{empresaId:N}|{provedor}";
        var url = provider.ObterUrlAutorizacao(redirectUri, state, empresaId.ToString());
        return Task.FromResult(url);
    }

    public async Task<bool> ConcluirOAuthAsync(Guid empresaId, ProvedorCalendario provedor, string code, string redirectUri, CancellationToken ct = default)
    {
        var provider = ObterProvider(provedor);
        var tokens = await provider.TrocarCodePorTokensAsync(code, redirectUri, ct);

        var entity = await _db.IntegracoesCalendario
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Provedor == provedor, ct);

        if (entity == null)
        {
            entity = new IntegracaoCalendario
            {
                Id = Guid.NewGuid(),
                EmpresaId = empresaId,
                Provedor = provedor,
                DataCriacao = DateTime.UtcNow,
                Ativo = true
            };
            _db.IntegracoesCalendario.Add(entity);
        }

        entity.AccessToken = tokens.AccessToken;
        entity.RefreshToken = tokens.RefreshToken;
        entity.TokenExpiraEm = tokens.ExpiraEm;
        entity.EmailConta = tokens.EmailConta;
        entity.DataAtualizacao = DateTime.UtcNow;
        entity.Ativo = true;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task DesativarAsync(Guid empresaId, ProvedorCalendario provedor, CancellationToken ct = default)
    {
        var entity = await _db.IntegracoesCalendario
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Provedor == provedor, ct);
        if (entity == null) return;
        entity.Ativo = false;
        entity.AccessToken = null;
        entity.RefreshToken = null;
        entity.TokenExpiraEm = null;
        entity.DataAtualizacao = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    private async Task<string?> ObterAccessTokenValidoAsync(IntegracaoCalendario integracao, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(integracao.AccessToken)) return null;
        var expira = integracao.TokenExpiraEm ?? DateTime.MinValue;
        if (expira > DateTime.UtcNow.AddMinutes(5)) return integracao.AccessToken;
        if (string.IsNullOrEmpty(integracao.RefreshToken)) return null;
        var provider = ObterProvider(integracao.Provedor);
        var refreshed = await provider.RefreshTokensAsync(integracao.RefreshToken, ct);
        if (refreshed == null) return null;
        integracao.AccessToken = refreshed.AccessToken;
        integracao.RefreshToken = refreshed.RefreshToken ?? integracao.RefreshToken;
        integracao.TokenExpiraEm = refreshed.ExpiraEm;
        integracao.DataAtualizacao = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return integracao.AccessToken;
    }

    public async Task<IReadOnlyList<EventoCalendarioExternoDto>> ListarEventosExternosAsync(Guid empresaId, DateTime inicio, DateTime fim, CancellationToken ct = default)
    {
        var integracoes = await _db.IntegracoesCalendario
            .Where(x => x.EmpresaId == empresaId && x.Ativo && !string.IsNullOrEmpty(x.AccessToken))
            .ToListAsync(ct);
        var todos = new List<EventoCalendarioExternoDto>();
        foreach (var intCal in integracoes)
        {
            var token = await ObterAccessTokenValidoAsync(intCal, ct);
            if (string.IsNullOrEmpty(token)) continue;
            var provider = ObterProvider(intCal.Provedor);
            var eventos = await provider.ListarEventosAsync(inicio, fim, token, ct);
            todos.AddRange(eventos);
        }
        return todos.OrderBy(x => x.Inicio).ToList();
    }

    public async Task SincronizarAgendamentoParaCalendariosAsync(Guid agendamentoId, CancellationToken ct = default)
    {
        var agendamento = await _db.Agendamentos
            .Include(x => x.Cliente)
            .Include(x => x.Servico)
            .FirstOrDefaultAsync(x => x.Id == agendamentoId, ct);
        if (agendamento == null) return;

        var integracoes = await _db.IntegracoesCalendario
            .Where(x => x.EmpresaId == agendamento.EmpresaId && x.Ativo)
            .ToListAsync(ct);
        var titulo = $"{agendamento.Servico.Nome} - {agendamento.Cliente.Nome}";
        var descricao = $"AtendeFlux - Agendamento {agendamentoId:N}";

        foreach (var intCal in integracoes)
        {
            var token = await ObterAccessTokenValidoAsync(intCal, ct);
            if (string.IsNullOrEmpty(token)) continue;
            var provider = ObterProvider(intCal.Provedor);
            await provider.CriarEventoAsync(titulo, agendamento.DataHoraInicio, agendamento.DataHoraFim, descricao, token, ct);
        }
    }
}
