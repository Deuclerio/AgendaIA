using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Infrastructure.Templates;

/// <summary>Strategy: cada segmento tem um provider que retorna o template (Open/Closed Principle).</summary>
internal interface ISegmentoTemplateProvider
{
    SegmentoEmpresa Segmento { get; }
    SegmentoTemplateData ObterTemplate();
}
