using AtendeFlux.API.Options;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Constants;
using Microsoft.Extensions.Options;

namespace AtendeFlux.API.Middleware;

/// <summary>
/// Middleware que bloqueia acesso quando a empresa está com flag BloqueadoPorPagamento (Chain of Responsibility).
/// Depende de ITenantContext (preenchido após autenticação) e IEmpresaStatusService (DIP).
/// Deve ser registrado após TenantContextMiddleware e preferencialmente após UseAuthentication.
/// </summary>
public class EmpresaBloqueioMiddleware
{
    private readonly RequestDelegate _next;
    private readonly EmpresaBloqueioOptions _options;

    public EmpresaBloqueioMiddleware(RequestDelegate next, IOptions<EmpresaBloqueioOptions> options)
    {
        _next = next;
        _options = options?.Value ?? new EmpresaBloqueioOptions();
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext, IEmpresaStatusService statusService)
    {
        if (!tenantContext.EmpresaId.HasValue)
        {
            await _next(context);
            return;
        }

        if (string.Equals(tenantContext.Role, "AdminSistema", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        if (DeveIgnorarRota(context.Request.Path))
        {
            await _next(context);
            return;
        }

        var bloqueada = await statusService.EstaBloqueadaPorPagamentoAsync(tenantContext.EmpresaId.Value, context.RequestAborted);
        if (bloqueada)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                message = DomainConstants.MensagensErro.EmpresaBloqueadaPorPagamento,
                code = "EMPRESA_BLOQUEADA_POR_PAGAMENTO"
            });
            return;
        }

        await _next(context);
    }

    private bool DeveIgnorarRota(PathString path)
    {
        var value = path.Value ?? string.Empty;
        foreach (var prefix in _options.PathPrefixesIgnorados)
        {
            if (!string.IsNullOrEmpty(prefix) && value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }
}
