using AspNetCoreRateLimit;
using AtendeFlux.API;
using AtendeFlux.API.Middleware;
using AtendeFlux.API.Options;
using AtendeFlux.Application;
using AtendeFlux.Infrastructure;
using AtendeFlux.Infrastructure.Data;
using AtendeFlux.Infrastructure.Jobs;
using Hangfire;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.Configure<IpRateLimitPolicies>(builder.Configuration.GetSection("IpRateLimitPolicies"));
builder.Services.Configure<ClientRateLimitOptions>(builder.Configuration.GetSection("ClientRateLimiting"));
builder.Services.Configure<ClientRateLimitPolicies>(builder.Configuration.GetSection("ClientRateLimitPolicies"));
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "AtendeFlux API", Version = "v1" });
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHangfireServer();

var conn = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrEmpty(conn))
    builder.Services.AddHealthChecks().AddMySql(conn, name: "MariaDB");

var app = builder.Build();

app.UseIpRateLimiting();
app.UseClientRateLimiting();
app.UseMiddleware<TenantContextMiddleware>();
app.UseMiddleware<EmpresaBloqueioMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "AtendeFlux API v1"));
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller=Admin}/{action=Dashboard}/{id?}");
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => true });

app.UseHangfireDashboard("/hangfire", new DashboardOptions { Authorization = new[] { new HangfireAuthorizationFilter() } });
RecurringJob.AddOrUpdate<LembretesAgendamentoJob>("lembretes-24h", j => j.EnviarLembretes24hAsync(), Cron.Hourly);
RecurringJob.AddOrUpdate<LembretesAgendamentoJob>("lembretes-2h", j => j.EnviarLembretes2hAsync(), "*/15 * * * *");
RecurringJob.AddOrUpdate<RiscoDesistenciaJob>("risco-desistencia", j => j.AvaliarRiscoAgendamentosProximosAsync(), Cron.Hourly);
RecurringJob.AddOrUpdate<AberturaDinamicaJob>("abertura-dinamica", j => j.ProcessarBuracosEEncaixesAsync(), "*/30 * * * *");
RecurringJob.AddOrUpdate<TrialExpiracaoJob>("trial-expiracao", j => j.ProcessarExpiracaoTrialAsync(), Cron.Daily);

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AtendeFluxDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    const int maxRetries = 30;
    const int delayMs = 2000;
    for (var i = 0; i < maxRetries; i++)
    {
        try
        {
            await db.Database.MigrateAsync();
            logger.LogInformation("Migrations aplicadas com sucesso.");
            break;
        }
        catch (Exception ex) when (i < maxRetries - 1)
        {
            logger.LogWarning(ex, "Aguardando banco (tentativa {Attempt}/{Max}). Repetindo em {Delay}ms.", i + 1, maxRetries, delayMs);
            await Task.Delay(delayMs);
        }
    }

    var ipPolicyStore = scope.ServiceProvider.GetRequiredService<IIpPolicyStore>();
    await ipPolicyStore.SeedAsync();
    var clientPolicyStore = scope.ServiceProvider.GetRequiredService<IClientPolicyStore>();
    await clientPolicyStore.SeedAsync();
}

app.Run();
