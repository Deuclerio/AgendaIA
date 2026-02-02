using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Infrastructure.Templates;

/// <summary>Dados internos do template (Implementação detalhe - não exposto na Application).</summary>
internal sealed class SegmentoTemplateData
{
    public SegmentoEmpresa Segmento { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Descricao { get; init; } = string.Empty;
    public string Icone { get; init; } = string.Empty;
    public IReadOnlyList<ItemServicoTemplate> Servicos { get; init; } = Array.Empty<ItemServicoTemplate>();
    public AgendaTemplateConfig Agenda { get; init; } = new();
}

internal sealed class ItemServicoTemplate
{
    public string Nome { get; init; } = string.Empty;
    public int DuracaoMinutos { get; init; }
    public decimal Valor { get; init; }
}

internal sealed class AgendaTemplateConfig
{
    public TimeOnly HoraInicio { get; init; }
    public TimeOnly HoraFim { get; init; }
    public int IntervaloMinutos { get; init; }
    public string DiasSemana { get; init; } = "1,2,3,4,5";
    public bool PermiteEncaixe { get; init; }
    public int MaxEncaixesPorDia { get; init; }
}
