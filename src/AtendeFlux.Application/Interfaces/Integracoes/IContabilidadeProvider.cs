using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.Interfaces.Integracoes;

/// <summary>Adapter: provedor de contabilidade/fiscal. Cada sistema (ContaAzul, Omie, etc.) tem implementação própria.</summary>
public interface IContabilidadeProvider
{
    ProvedorContabilidade Provedor { get; }

    /// <summary>Valida credenciais e retorna se a integração está conectada.</summary>
    Task<bool> ValidarConexaoAsync(string? apiUrl, string? apiKey, string? appKey, string? appSecret, CancellationToken ct = default);

    /// <summary>Envia lançamento financeiro para o sistema de contabilidade.</summary>
    Task<bool> EnviarLancamentoAsync(string? apiUrl, string? apiKey, string? appKey, string? appSecret, LancamentoContabilidadeDto lancamento, CancellationToken ct = default);

    /// <summary>Lista categorias disponíveis (se a API do provedor permitir).</summary>
    Task<IReadOnlyList<string>> ListarCategoriasAsync(string? apiUrl, string? apiKey, string? appKey, string? appSecret, CancellationToken ct = default);
}
