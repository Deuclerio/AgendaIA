namespace AtendeFlux.Application.DTOs.Empresa;

public class EmpresaCreateDto
{
    public string Nome { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string NomeDono { get; set; } = string.Empty;
    public string EmailDono { get; set; } = string.Empty;
    public string SenhaDono { get; set; } = string.Empty;
}
