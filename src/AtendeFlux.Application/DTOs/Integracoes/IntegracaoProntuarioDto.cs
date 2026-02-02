using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.DTOs.Integracoes;

public class IntegracaoProntuarioDto
{
    public Guid Id { get; set; }
    public ProvedorProntuario Provedor { get; set; }
    public string ProvedorNome { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public bool Conectado { get; set; }
    public DateTime DataCriacao { get; set; }
}

public class IntegracaoProntuarioCreateDto
{
    public ProvedorProntuario Provedor { get; set; }
    public string? ApiUrl { get; set; }
    public string? ApiKey { get; set; }
    public string? TenantIdOuIdentificador { get; set; }
}

public class ProntuarioPacienteDto
{
    public string IdExterno { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string? Cpf { get; set; }
    public string? Email { get; set; }
    public string? Telefone { get; set; }
}
