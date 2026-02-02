using AtendeFlux.Application.DTOs.Empresa;

namespace AtendeFlux.Application.Interfaces;

public interface IEmpresaService
{
    Task<Guid> CriarEmpresaComDonoAsync(EmpresaCreateDto dto, CancellationToken ct = default);
}
