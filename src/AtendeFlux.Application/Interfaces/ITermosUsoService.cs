using AtendeFlux.Application.DTOs.Juridico;

namespace AtendeFlux.Application.Interfaces;

/// <summary>Serviço de Termos de Uso (versões vigentes).</summary>
public interface ITermosUsoService
{
    Task<TermoUsoDto?> ObterVigenteAsync(DateTime? naData = null, CancellationToken ct = default);
    Task<TermoUsoDto?> ObterPorVersaoAsync(string versao, CancellationToken ct = default);
    Task<IReadOnlyList<TermoUsoResumoDto>> ListarVersoesAsync(CancellationToken ct = default);
}
