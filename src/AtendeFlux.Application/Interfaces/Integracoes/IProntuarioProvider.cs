using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.Interfaces.Integracoes;

/// <summary>Adapter: provedor de prontuário eletrônico. Cada sistema (Plexus, iClinic, etc.) tem implementação própria.</summary>
public interface IProntuarioProvider
{
    ProvedorProntuario Provedor { get; }

    /// <summary>Valida credenciais e retorna se a integração está conectada.</summary>
    Task<bool> ValidarConexaoAsync(string? apiUrl, string? apiKey, string? tenantId, CancellationToken ct = default);

    /// <summary>Busca paciente no sistema de prontuário por identificador externo ou nome.</summary>
    Task<ProntuarioPacienteDto?> BuscarPacienteAsync(string? apiUrl, string? apiKey, string? tenantId, string identificadorOuNome, CancellationToken ct = default);

    /// <summary>Envia ou atualiza dados de atendimento (opcional; depende da API do provedor).</summary>
    Task<bool> RegistrarAtendimentoAsync(string? apiUrl, string? apiKey, string? tenantId, Guid clienteId, string? idExternoPaciente, string? resumo, CancellationToken ct = default);
}
