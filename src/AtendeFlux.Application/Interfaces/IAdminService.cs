using AtendeFlux.Application.DTOs.Admin;

namespace AtendeFlux.Application.Interfaces;

/// <summary>
/// Serviço do painel administrativo (AdminSistema): tenants, clientes, indicadores e parametrização.
/// </summary>
public interface IAdminService
{
    Task<IReadOnlyList<EmpresaResumoDto>> ListarEmpresasAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ClienteResumoAdminDto>> ListarClientesPorEmpresaAsync(Guid empresaId, CancellationToken ct = default);
    Task<AdminDashboardDto> ObterDashboardAdminAsync(CancellationToken ct = default);
    Task<ConfiguracaoEmailDto> ObterConfiguracaoEmailAsync(CancellationToken ct = default);
    Task SalvarConfiguracaoEmailAsync(ConfiguracaoEmailDto dto, CancellationToken ct = default);
    Task<ConfiguracaoSistemaDto> ObterConfiguracaoSistemaAsync(CancellationToken ct = default);
    Task SalvarConfiguracaoSistemaAsync(ConfiguracaoSistemaDto dto, CancellationToken ct = default);
}
