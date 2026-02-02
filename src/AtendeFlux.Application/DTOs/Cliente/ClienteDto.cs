namespace AtendeFlux.Application.DTOs.Cliente;

public class ClienteDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string? Email { get; set; }
}

public class ClienteCreateDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string? Email { get; set; }
}

public class ClienteUpdateDto : ClienteCreateDto { }
