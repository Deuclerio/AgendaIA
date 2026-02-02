namespace AtendeFlux.Domain.Entities;

public class Empresa
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Plano { get; set; } = "Trial";
    public DateTime DataCriacao { get; set; }
    public DateTime TrialAte { get; set; }

    /// <summary>Quando true, impede uso do sistema por inadimplência (middleware retorna 403).</summary>
    public bool BloqueadoPorPagamento { get; set; }

    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
    public ICollection<Servico> Servicos { get; set; } = new List<Servico>();
    public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
    public ICollection<FilaEncaixe> FilaEncaixes { get; set; } = new List<FilaEncaixe>();
    public AgendaConfig? AgendaConfig { get; set; }
    public ICollection<IntegracaoCalendario> IntegracoesCalendario { get; set; } = new List<IntegracaoCalendario>();
    public ICollection<IntegracaoProntuario> IntegracoesProntuario { get; set; } = new List<IntegracaoProntuario>();
    public ICollection<IntegracaoContabilidade> IntegracoesContabilidade { get; set; } = new List<IntegracaoContabilidade>();
    public ICollection<Consentimento> Consentimentos { get; set; } = new List<Consentimento>();
    public ICollection<BaseTratamento> BasesTratamento { get; set; } = new List<BaseTratamento>();
    public ICollection<ConsentimentoWhatsApp> ConsentimentosWhatsApp { get; set; } = new List<ConsentimentoWhatsApp>();
    public ICollection<SolicitacaoExclusao> SolicitacoesExclusao { get; set; } = new List<SolicitacaoExclusao>();
}
