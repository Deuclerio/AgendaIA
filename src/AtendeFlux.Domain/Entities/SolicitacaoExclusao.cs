namespace AtendeFlux.Domain.Entities;

/// <summary>Solicitação de direito ao esquecimento / exclusão de dados (Art. 18 LGPD).</summary>
public class SolicitacaoExclusao
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public Guid? ClienteId { get; set; }
    public string? EmailSolicitante { get; set; }
    public string? TelefoneSolicitante { get; set; }
    public DateTime SolicitadoEm { get; set; }
    public string? IpOrigem { get; set; }
    /// <summary>Pendente, EmProcessamento, Concluido, Rejeitado.</summary>
    public string Status { get; set; } = "Pendente";
    public DateTime? ProcessadoEm { get; set; }
    public string? Observacao { get; set; }

    public Empresa Empresa { get; set; } = null!;
    public Cliente? Cliente { get; set; }
}
