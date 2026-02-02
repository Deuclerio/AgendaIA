namespace AtendeFlux.Domain.Entities;

/// <summary>Versão dos Termos de Uso do serviço (vigência por data).</summary>
public class TermoUso
{
    public Guid Id { get; set; }
    public string Versao { get; set; } = string.Empty;
    public string ConteudoHtml { get; set; } = string.Empty;
    public DateTime VigenteDe { get; set; }
    public bool Ativo { get; set; } = true;

    /// <summary>Termos são globais (sem EmpresaId). Empresas referenciam pela versão vigente na data do consentimento.</summary>
}
