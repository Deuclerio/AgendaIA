using AtendeFlux.Application.DTOs.Template;
using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.Interfaces;

/// <summary>Serviço de onboarding: listar e aplicar templates por segmento (SRP, Dependency Inversion).</summary>
public interface ITemplateOnboardingService
{
    /// <summary>Lista todos os templates disponíveis por segmento.</summary>
    Task<IReadOnlyList<TemplateSegmentoDto>> ListarTemplatesAsync(CancellationToken ct = default);

    /// <summary>Obtém o preview de um template pelo segmento.</summary>
    Task<TemplateSegmentoDto?> ObterTemplatePorSegmentoAsync(SegmentoEmpresa segmento, CancellationToken ct = default);

    /// <summary>Aplica o template ao contexto da empresa: atualiza AgendaConfig e cria serviços sugeridos.</summary>
    Task<ResultadoAplicarTemplateDto> AplicarTemplateAsync(Guid empresaId, SegmentoEmpresa segmento, CancellationToken ct = default);
}

/// <summary>Resultado da aplicação do template (SRP: DTO de saída).</summary>
public class ResultadoAplicarTemplateDto
{
    public int ServicosCriados { get; set; }
    public bool AgendaAtualizada { get; set; }
}
