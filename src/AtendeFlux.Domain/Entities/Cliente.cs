namespace AtendeFlux.Domain.Entities;

public class Cliente
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string? Email { get; set; }

    public Empresa Empresa { get; set; } = null!;
    public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
    public ICollection<FilaEncaixe> FilaEncaixes { get; set; } = new List<FilaEncaixe>();
    public ICollection<Consentimento> Consentimentos { get; set; } = new List<Consentimento>();
    public ICollection<ConsentimentoWhatsApp> ConsentimentosWhatsApp { get; set; } = new List<ConsentimentoWhatsApp>();
    public ICollection<SolicitacaoExclusao> SolicitacoesExclusao { get; set; } = new List<SolicitacaoExclusao>();
}
