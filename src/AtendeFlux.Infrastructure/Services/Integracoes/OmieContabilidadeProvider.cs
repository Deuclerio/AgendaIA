using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Application.Interfaces.Integracoes;
using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Infrastructure.Services.Integracoes;

/// <summary>Adapter: integração Omie (contabilidade). Implementação stub; conectar à API real quando disponível.</summary>
public class OmieContabilidadeProvider : IContabilidadeProvider
{
    public ProvedorContabilidade Provedor => ProvedorContabilidade.Omie;

    public Task<bool> ValidarConexaoAsync(string? apiUrl, string? apiKey, string? appKey, string? appSecret, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(appKey) || string.IsNullOrWhiteSpace(appSecret)) return Task.FromResult(false);
        return Task.FromResult(true);
    }

    public Task<bool> EnviarLancamentoAsync(string? apiUrl, string? apiKey, string? appKey, string? appSecret, LancamentoContabilidadeDto lancamento, CancellationToken ct = default)
    {
        return Task.FromResult(false);
    }

    public Task<IReadOnlyList<string>> ListarCategoriasAsync(string? apiUrl, string? apiKey, string? appKey, string? appSecret, CancellationToken ct = default)
    {
        return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());
    }
}
