using System.Text;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Application.Interfaces.Integracoes;
using AtendeFlux.Infrastructure.Constants;
using AtendeFlux.Infrastructure.Data;
using AtendeFlux.Infrastructure.Jobs;
using AtendeFlux.Infrastructure.Options;
using AtendeFlux.Infrastructure.Scoring;
using AtendeFlux.Infrastructure.Services;
using AtendeFlux.Infrastructure.Services.Integracoes;
using AtendeFlux.Infrastructure.Services.WhatsApp;
using AtendeFlux.Infrastructure.Templates;
using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

namespace AtendeFlux.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(InfrastructureConstants.MensagensErro.ConnectionStringNaoConfigurada);

        // MariaDB (protocolo MySQL; Pomelo.EntityFrameworkCore.MySql compatível)
        services.AddDbContext<AtendeFluxDbContext>(options =>
        {
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString), mySqlOptions =>
            {
                mySqlOptions.EnableRetryOnFailure(3);
                mySqlOptions.MigrationsAssembly(typeof(AtendeFluxDbContext).Assembly.FullName);
            });
        });

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException(InfrastructureConstants.MensagensErro.JwtNaoConfigurado);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        var redisConn = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(sp => ConnectionMultiplexer.Connect(redisConn));
        services.AddSingleton<IWhatsAppPendingStore, RedisWhatsAppPendingStore>();

        services.Configure<WhatsAppOptions>(configuration.GetSection(WhatsAppOptions.SectionName));
        services.AddHttpClient<ZApiProvider>();
        services.AddSingleton<TwilioProvider>();
        services.AddSingleton<IWhatsAppProvider>(sp => sp.GetRequiredService<ZApiProvider>());
        services.AddSingleton<IWhatsAppProvider>(sp => sp.GetRequiredService<TwilioProvider>());
        services.AddScoped<IWhatsAppService, WhatsAppService>();
        services.AddScoped<IWhatsAppWebhookProcessor, WhatsAppWebhookProcessor>();

        services.AddSingleton<DesistenciaScorer>();
        services.AddScoped<IAgendamentoInteligenteService, AgendamentoInteligenteService>();
        services.AddScoped<IReencaixeAutomaticoService, ReencaixeAutomaticoService>();

        services.Configure<EncryptionOptions>(configuration.GetSection(EncryptionOptions.SectionName));
        var encryptionKey = configuration.GetSection(EncryptionOptions.SectionName).Get<EncryptionOptions>()?.KeyBase64;
        if (!string.IsNullOrWhiteSpace(encryptionKey) && encryptionKey.Length >= 32)
            services.AddSingleton<ISensitiveDataProtection, SensitiveDataProtectionService>();
        else
            services.AddSingleton<ISensitiveDataProtection, NoOpSensitiveDataProtection>();

        services.AddScoped<ITenantContext, TenantContext>();
        services.AddScoped<IEmailService, LogEmailService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmpresaService, EmpresaService>();
        services.AddScoped<IEmpresaStatusService, EmpresaStatusService>();
        services.Configure<TrialExpiracaoOptions>(configuration.GetSection(TrialExpiracaoOptions.SectionName));
        services.AddScoped<ITrialExpiracaoService, TrialExpiracaoService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IServicoService, ServicoService>();
        services.AddScoped<IAgendamentoService, AgendamentoService>();
        services.AddScoped<IAgendaService, AgendaService>();
        services.AddScoped<IEncaixeService, EncaixeService>();
        services.AddScoped<IFinanceiroService, FinanceiroService>();
        services.AddScoped<IRelatoriosService, RelatoriosService>();
        services.AddScoped<ILgpdService, LgpdService>();
        services.AddScoped<ITermosUsoService, TermosUsoService>();
        services.AddScoped<IPoliticaPrivacidadeService, PoliticaPrivacidadeService>();
        services.AddScoped<IConsentimentoWhatsAppService, ConsentimentoWhatsAppService>();

        services.Configure<GoogleCalendarOptions>(configuration.GetSection(GoogleCalendarOptions.SectionName));
        services.Configure<OutlookCalendarOptions>(configuration.GetSection(OutlookCalendarOptions.SectionName));
        services.AddHttpClient();
        services.AddSingleton<ICalendarProvider, GoogleCalendarProvider>();
        services.AddSingleton<ICalendarProvider, OutlookCalendarProvider>();
        services.AddScoped<IIntegracoesCalendarioService, IntegracoesCalendarioService>();

        services.AddSingleton<IProntuarioProvider, PlexusProntuarioProvider>();
        services.AddSingleton<IProntuarioProvider, IClinicProntuarioProvider>();
        services.AddScoped<IIntegracoesProntuarioService, IntegracoesProntuarioService>();

        services.AddSingleton<IContabilidadeProvider, ContaAzulContabilidadeProvider>();
        services.AddSingleton<IContabilidadeProvider, OmieContabilidadeProvider>();
        services.AddSingleton<IContabilidadeProvider, BlingContabilidadeProvider>();
        services.AddScoped<IIntegracoesContabilidadeService, IntegracoesContabilidadeService>();

        services.Configure<PushOptions>(configuration.GetSection(PushOptions.SectionName));
        services.AddScoped<IPushSubscriptionService, PushSubscriptionService>();
        services.AddScoped<IPushNotificationSender, WebPushNotificationSender>();

        services.AddSingleton<ISegmentoTemplateProvider, EsteticaTemplateProvider>();
        services.AddSingleton<ISegmentoTemplateProvider, ClinicaTemplateProvider>();
        services.AddSingleton<ISegmentoTemplateProvider, ConsultorioTemplateProvider>();
        services.AddScoped<ITemplateOnboardingService, TemplateOnboardingService>();
        services.AddScoped<IAdminService, AdminService>();

        services.AddHangfire(c => c.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseMemoryStorage());
        services.AddScoped<LembretesAgendamentoJob>();
        services.AddScoped<RiscoDesistenciaJob>();
        services.AddScoped<AberturaDinamicaJob>();
        services.AddScoped<TrialExpiracaoJob>();

        return services;
    }
}
