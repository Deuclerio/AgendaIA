using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.DTOs.Integracoes;

public class IntegracaoCalendarioDto
{
    public Guid Id { get; set; }
    public ProvedorCalendario Provedor { get; set; }
    public string ProvedorNome { get; set; } = string.Empty;
    public string? EmailConta { get; set; }
    public bool Ativo { get; set; }
    public bool Conectado { get; set; }
    public DateTime DataCriacao { get; set; }
}

public class IntegracaoCalendarioCreateDto
{
    public ProvedorCalendario Provedor { get; set; }
}

public class EventoCalendarioExternoDto
{
    public string IdExterno { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public DateTime Inicio { get; set; }
    public DateTime Fim { get; set; }
    public string? Descricao { get; set; }
}
