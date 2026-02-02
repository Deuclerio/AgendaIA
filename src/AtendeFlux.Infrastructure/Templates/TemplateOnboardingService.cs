using AtendeFlux.Application.DTOs.Template;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Templates;

/// <summary>Serviço de onboarding: delega aos providers (Strategy) e persiste na empresa (SRP).</summary>
internal sealed class TemplateOnboardingService : ITemplateOnboardingService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IReadOnlyList<ISegmentoTemplateProvider> _providers;

    public TemplateOnboardingService(
        AtendeFluxDbContext db,
        IEnumerable<ISegmentoTemplateProvider> providers)
    {
        _db = db;
        _providers = providers.ToList();
    }

    public Task<IReadOnlyList<TemplateSegmentoDto>> ListarTemplatesAsync(CancellationToken ct = default)
    {
        var list = _providers
            .Select(p => MapToDto(p.ObterTemplate()))
            .ToList();
        return Task.FromResult<IReadOnlyList<TemplateSegmentoDto>>(list);
    }

    public Task<TemplateSegmentoDto?> ObterTemplatePorSegmentoAsync(SegmentoEmpresa segmento, CancellationToken ct = default)
    {
        var provider = _providers.FirstOrDefault(p => p.Segmento == segmento);
        if (provider == null)
            return Task.FromResult<TemplateSegmentoDto?>(null);
        return Task.FromResult<TemplateSegmentoDto?>(MapToDto(provider.ObterTemplate()));
    }

    public async Task<ResultadoAplicarTemplateDto> AplicarTemplateAsync(Guid empresaId, SegmentoEmpresa segmento, CancellationToken ct = default)
    {
        var provider = _providers.FirstOrDefault(p => p.Segmento == segmento)
            ?? throw new ArgumentException($"Segmento não suportado: {segmento}", nameof(segmento));

        var empresa = await _db.Empresas.FindAsync(new object[] { empresaId }, ct)
            ?? throw new InvalidOperationException("Empresa não encontrada.");

        var template = provider.ObterTemplate();
        var resultado = new ResultadoAplicarTemplateDto();

        var config = await _db.AgendaConfigs.FirstOrDefaultAsync(x => x.EmpresaId == empresaId, ct);
        if (config != null)
        {
            config.HoraInicio = template.Agenda.HoraInicio;
            config.HoraFim = template.Agenda.HoraFim;
            config.Intervalo = template.Agenda.IntervaloMinutos;
            config.DiasSemana = template.Agenda.DiasSemana;
            config.PermiteEncaixe = template.Agenda.PermiteEncaixe;
            config.MaxEncaixesPorDia = template.Agenda.MaxEncaixesPorDia;
            resultado.AgendaAtualizada = true;
        }
        else
        {
            _db.AgendaConfigs.Add(new AgendaConfig
            {
                EmpresaId = empresaId,
                HoraInicio = template.Agenda.HoraInicio,
                HoraFim = template.Agenda.HoraFim,
                Intervalo = template.Agenda.IntervaloMinutos,
                DiasSemana = template.Agenda.DiasSemana,
                PermiteEncaixe = template.Agenda.PermiteEncaixe,
                MaxEncaixesPorDia = template.Agenda.MaxEncaixesPorDia
            });
            resultado.AgendaAtualizada = true;
        }

        foreach (var item in template.Servicos)
        {
            _db.Servicos.Add(new Servico
            {
                Id = Guid.NewGuid(),
                EmpresaId = empresaId,
                Nome = item.Nome,
                DuracaoMinutos = item.DuracaoMinutos,
                Valor = item.Valor
            });
            resultado.ServicosCriados++;
        }

        await _db.SaveChangesAsync(ct);
        return resultado;
    }

    private static TemplateSegmentoDto MapToDto(SegmentoTemplateData data) => new()
    {
        Segmento = data.Segmento,
        Nome = data.Nome,
        Descricao = data.Descricao,
        Icone = data.Icone,
        Servicos = data.Servicos.Select(s => new ItemServicoTemplateDto
        {
            Nome = s.Nome,
            DuracaoMinutos = s.DuracaoMinutos,
            ValorSugerido = s.Valor
        }).ToList(),
        Agenda = new AgendaTemplateResumoDto
        {
            Horario = $"{data.Agenda.HoraInicio:HH:mm} - {data.Agenda.HoraFim:HH:mm}",
            DiasSemana = FormatDiasSemana(data.Agenda.DiasSemana),
            IntervaloMinutos = data.Agenda.IntervaloMinutos,
            PermiteEncaixe = data.Agenda.PermiteEncaixe
        }
    };

    private static string FormatDiasSemana(string dias)
    {
        var nomes = new[] { "Dom", "Seg", "Ter", "Qua", "Qui", "Sex", "Sáb" };
        var indices = dias.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => int.Parse(s.Trim())).ToList();
        return string.Join(", ", indices.Where(i => i >= 0 && i <= 6).Select(i => nomes[i]));
    }
}
