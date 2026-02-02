namespace AtendeFlux.Domain.Entities;

/// <summary>Versão da Política de Privacidade (vigência por data).</summary>
public class PoliticaPrivacidade
{
    public Guid Id { get; set; }
    public string Versao { get; set; } = string.Empty;
    public string ConteudoHtml { get; set; } = string.Empty;
    public DateTime VigenteDe { get; set; }
    public bool Ativo { get; set; } = true;
}
