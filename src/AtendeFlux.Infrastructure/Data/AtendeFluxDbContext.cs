using AtendeFlux.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Data;

public class AtendeFluxDbContext : DbContext
{
    public AtendeFluxDbContext(DbContextOptions<AtendeFluxDbContext> options) : base(options) { }

    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Servico> Servicos => Set<Servico>();
    public DbSet<AgendaConfig> AgendaConfigs => Set<AgendaConfig>();
    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();
    public DbSet<Financeiro> Financeiros => Set<Financeiro>();
    public DbSet<FilaEncaixe> FilaEncaixes => Set<FilaEncaixe>();
    public DbSet<EmpresaWhatsAppConfig> EmpresaWhatsAppConfigs => Set<EmpresaWhatsAppConfig>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<IntegracaoCalendario> IntegracoesCalendario => Set<IntegracaoCalendario>();
    public DbSet<IntegracaoProntuario> IntegracoesProntuario => Set<IntegracaoProntuario>();
    public DbSet<IntegracaoContabilidade> IntegracoesContabilidade => Set<IntegracaoContabilidade>();
    public DbSet<PushSubscription> PushSubscriptions => Set<PushSubscription>();
    public DbSet<Consentimento> Consentimentos => Set<Consentimento>();
    public DbSet<BaseTratamento> BasesTratamento => Set<BaseTratamento>();
    public DbSet<TermoUso> TermosUso => Set<TermoUso>();
    public DbSet<PoliticaPrivacidade> PoliticasPrivacidade => Set<PoliticaPrivacidade>();
    public DbSet<ConsentimentoWhatsApp> ConsentimentosWhatsApp => Set<ConsentimentoWhatsApp>();
    public DbSet<SolicitacaoExclusao> SolicitacoesExclusao => Set<SolicitacaoExclusao>();
    public DbSet<ConfiguracaoSistema> ConfiguracoesSistema => Set<ConfiguracaoSistema>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Empresa>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).HasMaxLength(200).IsRequired();
            e.Property(x => x.Cnpj).HasMaxLength(18).IsRequired();
            e.Property(x => x.Plano).HasMaxLength(50);
            e.Property(x => x.BloqueadoPorPagamento).HasDefaultValue(false);
            e.HasIndex(x => x.Cnpj).IsUnique();
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).HasMaxLength(200).IsRequired();
            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.Property(x => x.SenhaHash).HasMaxLength(500).IsRequired();
            e.Property(x => x.ResetSenhaToken).HasMaxLength(500);
            e.HasIndex(x => new { x.EmpresaId, x.Email }).IsUnique();
            e.HasIndex(x => x.EmpresaId);
            e.HasOne(x => x.Empresa).WithMany(y => y.Usuarios).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Token).HasMaxLength(500).IsRequired();
            e.HasIndex(x => x.Token).IsUnique();
            e.HasIndex(x => x.UsuarioId);
            e.HasOne(x => x.Usuario).WithMany(y => y.RefreshTokens).HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Cliente>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).HasMaxLength(200).IsRequired();
            e.Property(x => x.Telefone).HasMaxLength(512); // Suporta valor criptografado (LGPD)
            e.Property(x => x.Email).HasMaxLength(256);
            e.HasIndex(x => x.EmpresaId);
            e.HasOne(x => x.Empresa).WithMany(y => y.Clientes).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Servico>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).HasMaxLength(200).IsRequired();
            e.Property(x => x.Valor).HasPrecision(18, 2);
            e.HasIndex(x => x.EmpresaId);
            e.HasOne(x => x.Empresa).WithMany(y => y.Servicos).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AgendaConfig>(e =>
        {
            e.HasKey(x => x.EmpresaId);
            e.Property(x => x.DiasSemana).HasMaxLength(50);
            e.HasOne(x => x.Empresa).WithOne(y => y.AgendaConfig).HasForeignKey<AgendaConfig>(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Agendamento>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.EmpresaId);
            e.HasIndex(x => x.DataHoraInicio);
            e.HasIndex(x => new { x.EmpresaId, x.DataHoraInicio });
            e.HasOne(x => x.Empresa).WithMany(y => y.Agendamentos).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Cliente).WithMany(y => y.Agendamentos).HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Servico).WithMany(y => y.Agendamentos).HasForeignKey(x => x.ServicoId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Financeiro>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Valor).HasPrecision(18, 2);
            e.HasIndex(x => x.EmpresaId);
            e.HasOne(x => x.Empresa).WithMany().HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Agendamento).WithOne(y => y.Financeiro).HasForeignKey<Financeiro>(x => x.AgendamentoId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FilaEncaixe>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.EmpresaId);
            e.HasOne(x => x.Empresa).WithMany(y => y.FilaEncaixes).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Cliente).WithMany(y => y.FilaEncaixes).HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Servico).WithMany(y => y.FilaEncaixes).HasForeignKey(x => x.ServicoId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EmpresaWhatsAppConfig>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Provider).HasMaxLength(20);
            e.Property(x => x.InstanceIdOuNumero).HasMaxLength(50).IsRequired();
            e.Property(x => x.ApiToken).HasMaxLength(500);
            e.HasIndex(x => new { x.EmpresaId, x.Provider }).IsUnique();
            e.HasOne(x => x.Empresa).WithMany().HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<IntegracaoCalendario>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.AccessToken).HasMaxLength(2000);
            e.Property(x => x.RefreshToken).HasMaxLength(500);
            e.Property(x => x.CalendarioExternoId).HasMaxLength(200);
            e.Property(x => x.EmailConta).HasMaxLength(256);
            e.HasIndex(x => new { x.EmpresaId, x.Provedor }).IsUnique();
            e.HasOne(x => x.Empresa).WithMany(y => y.IntegracoesCalendario).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<IntegracaoProntuario>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.ApiUrl).HasMaxLength(500);
            e.Property(x => x.ApiKey).HasMaxLength(500);
            e.Property(x => x.TenantIdOuIdentificador).HasMaxLength(200);
            e.HasIndex(x => new { x.EmpresaId, x.Provedor }).IsUnique();
            e.HasOne(x => x.Empresa).WithMany(y => y.IntegracoesProntuario).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<IntegracaoContabilidade>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.ApiUrl).HasMaxLength(500);
            e.Property(x => x.ApiKey).HasMaxLength(500);
            e.Property(x => x.AppKeyOuClientId).HasMaxLength(200);
            e.Property(x => x.AppSecret).HasMaxLength(500);
            e.HasIndex(x => new { x.EmpresaId, x.Provedor }).IsUnique();
            e.HasOne(x => x.Empresa).WithMany(y => y.IntegracoesContabilidade).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PushSubscription>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Endpoint).HasMaxLength(2000).IsRequired();
            e.Property(x => x.P256dh).HasMaxLength(500).IsRequired();
            e.Property(x => x.Auth).HasMaxLength(200).IsRequired();
            e.Property(x => x.DeviceLabel).HasMaxLength(100);
            e.HasIndex(x => new { x.UsuarioId, x.Endpoint }).IsUnique();
            e.HasIndex(x => x.UsuarioId);
            e.HasOne(x => x.Usuario).WithMany(y => y.PushSubscriptions).HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Consentimento>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.VersaoDocumento).HasMaxLength(20);
            e.Property(x => x.IpOrigem).HasMaxLength(45);
            e.Property(x => x.UserAgent).HasMaxLength(500);
            e.HasIndex(x => x.EmpresaId);
            e.HasIndex(x => x.ClienteId);
            e.HasOne(x => x.Empresa).WithMany(y => y.Consentimentos).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Cliente).WithMany(y => y.Consentimentos).HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BaseTratamento>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).HasMaxLength(200);
            e.Property(x => x.Descricao).HasMaxLength(1000);
            e.HasIndex(x => x.EmpresaId);
            e.HasOne(x => x.Empresa).WithMany(y => y.BasesTratamento).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TermoUso>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Versao).HasMaxLength(20);
            e.HasIndex(x => x.VigenteDe);
        });

        modelBuilder.Entity<PoliticaPrivacidade>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Versao).HasMaxLength(20);
            e.HasIndex(x => x.VigenteDe);
        });

        modelBuilder.Entity<ConsentimentoWhatsApp>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Telefone).HasMaxLength(20);
            e.Property(x => x.IpOrigem).HasMaxLength(45);
            e.Property(x => x.Canal).HasMaxLength(100);
            e.Property(x => x.VersaoTermo).HasMaxLength(20);
            e.HasIndex(x => new { x.EmpresaId, x.Telefone });
            e.HasOne(x => x.Empresa).WithMany(y => y.ConsentimentosWhatsApp).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Cliente).WithMany(y => y.ConsentimentosWhatsApp).HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SolicitacaoExclusao>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.EmailSolicitante).HasMaxLength(256);
            e.Property(x => x.TelefoneSolicitante).HasMaxLength(20);
            e.Property(x => x.IpOrigem).HasMaxLength(45);
            e.Property(x => x.Status).HasMaxLength(30);
            e.Property(x => x.Observacao).HasMaxLength(1000);
            e.HasIndex(x => x.EmpresaId);
            e.HasOne(x => x.Empresa).WithMany(y => y.SolicitacoesExclusao).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Cliente).WithMany(y => y.SolicitacoesExclusao).HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ConfiguracaoSistema>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedOnAdd();
            e.Property(x => x.Chave).HasMaxLength(200).IsRequired();
            e.Property(x => x.Valor).HasMaxLength(2000);
            e.HasIndex(x => x.Chave).IsUnique();
        });
    }
}
