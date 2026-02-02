namespace AtendeFlux.API.Common;

/// <summary>
/// Nomes dos arquivos de template HTML usados como fallback nos documentos jurídicos.
/// Centraliza os nomes para evitar strings mágicas e facilitar manutenção.
/// </summary>
public static class DocumentoTemplate
{
    public const string TermosDeUso = "termos-de-uso.html";
    public const string PoliticaPrivacidade = "politica-privacidade.html";
    public const string Lgpd = "lgpd.html";
    public const string ConsentimentoWhatsApp = "consentimento-whatsapp.html";
}
