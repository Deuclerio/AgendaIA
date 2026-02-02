using AtendeFlux.Application.DTOs.Juridico;

namespace AtendeFlux.Application.Interfaces;

/// <summary>Serviço de Política de Privacidade (versões vigentes).</summary>
public interface IPoliticaPrivacidadeService
{
    Task<PoliticaPrivacidadeDto?> ObterVigenteAsync(DateTime? naData = null, CancellationToken ct = default);
    Task<PoliticaPrivacidadeDto?> ObterPorVersaoAsync(string versao, CancellationToken ct = default);
    Task<IReadOnlyList<PoliticaPrivacidadeResumoDto>> ListarVersoesAsync(CancellationToken ct = default);
}
