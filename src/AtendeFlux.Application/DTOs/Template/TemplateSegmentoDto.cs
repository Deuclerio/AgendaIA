using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.DTOs.Template;

/// <summary>Preview de template por segmento para exibição e escolha no onboarding.</summary>
public class TemplateSegmentoDto
{
    public SegmentoEmpresa Segmento { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Icone { get; set; } = string.Empty;
    public IReadOnlyList<ItemServicoTemplateDto> Servicos { get; set; } = Array.Empty<ItemServicoTemplateDto>();
    public AgendaTemplateResumoDto Agenda { get; set; } = new();
}

public class ItemServicoTemplateDto
{
    public string Nome { get; set; } = string.Empty;
    public int DuracaoMinutos { get; set; }
    public decimal ValorSugerido { get; set; }
}

public class AgendaTemplateResumoDto
{
    public string Horario { get; set; } = string.Empty;
    public string DiasSemana { get; set; } = string.Empty;
    public int IntervaloMinutos { get; set; }
    public bool PermiteEncaixe { get; set; }
}
