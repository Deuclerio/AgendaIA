using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.DTOs.Template;

/// <summary>Request para aplicar um template de segmento à empresa.</summary>
public class AplicarTemplateDto
{
    public SegmentoEmpresa Segmento { get; set; }
}
