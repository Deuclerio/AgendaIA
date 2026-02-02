using System.Security.Claims;
using AtendeFlux.Infrastructure.Services;
using Microsoft.AspNetCore.Http;

namespace AtendeFlux.API.Middleware;

public class TenantContextMiddleware
{
    private readonly RequestDelegate _next;

    public TenantContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, TenantContext tenantContext)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var empresaIdClaim = context.User.FindFirst("EmpresaId")?.Value;
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var roleClaim = context.User.FindFirst(ClaimTypes.Role)?.Value;

            if (Guid.TryParse(empresaIdClaim, out var empresaId))
                tenantContext.EmpresaId = empresaId;
            if (Guid.TryParse(userIdClaim, out var usuarioId))
                tenantContext.UsuarioId = usuarioId;
            tenantContext.Role = roleClaim;
        }

        await _next(context);
    }
}
