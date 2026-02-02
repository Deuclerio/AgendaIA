namespace AtendeFlux.Application.DTOs.Admin;

/// <summary>
/// Parâmetros de e-mail para o sistema (SMTP, SendGrid, etc.).
/// </summary>
public class ConfiguracaoEmailDto
{
    public string Host { get; set; } = string.Empty;
    public int Porta { get; set; } = 25;
    public bool UsarSsl { get; set; }
    public string? Usuario { get; set; }
    public string? Senha { get; set; }
    public string? RemetenteNome { get; set; }
    public string? RemetenteEmail { get; set; }
}
