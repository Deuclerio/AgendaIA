using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.DTOs.Lgpd;

public class BaseTratamentoDto
{
    public Guid Id { get; set; }
    public BaseLegalLgpd BaseLegal { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
}
