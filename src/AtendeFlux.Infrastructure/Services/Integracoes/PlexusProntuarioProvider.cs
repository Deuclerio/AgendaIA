using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Application.Interfaces.Integracoes;
using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Infrastructure.Services.Integracoes;

/// <summary>Adapter: integração com Plexus (prontuário). Implementação stub; conectar à API real quando disponível.</summary>
public class PlexusProntuarioProvider : IProntuarioProvider
{
    public ProvedorProntuario Provedor => ProvedorProntuario.Plexus;

    public Task<bool> ValidarConexaoAsync(string? apiUrl, string? apiKey, string? tenantId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(apiUrl) || string.IsNullOrWhiteSpace(apiKey)) return Task.FromResult(false);
        return Task.FromResult(true);
    }

    public Task<ProntuarioPacienteDto?> BuscarPacienteAsync(string? apiUrl, string? apiKey, string? tenantId, string identificadorOuNome, CancellationToken ct = default)
    {
        return Task.FromResult<ProntuarioPacienteDto?>(null);
    }

    public Task<bool> RegistrarAtendimentoAsync(string? apiUrl, string? apiKey, string? tenantId, Guid clienteId, string? idExternoPaciente, string? resumo, CancellationToken ct = default)
    {
        return Task.FromResult(false);
    }
}
