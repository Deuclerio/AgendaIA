namespace AtendeFlux.Application.DTOs.Juridico;

public class TermoUsoDto
{
    public Guid Id { get; set; }
    public string Versao { get; set; } = string.Empty;
    public string ConteudoHtml { get; set; } = string.Empty;
    public DateTime VigenteDe { get; set; }
}

public class TermoUsoResumoDto
{
    public Guid Id { get; set; }
    public string Versao { get; set; } = string.Empty;
    public DateTime VigenteDe { get; set; }
}
