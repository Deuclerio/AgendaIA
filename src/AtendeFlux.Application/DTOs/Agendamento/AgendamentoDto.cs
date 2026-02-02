using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Application.DTOs.Agendamento;

public class AgendamentoDto
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public Guid ServicoId { get; set; }
    public string ServicoNome { get; set; } = string.Empty;
    public DateTime DataHoraInicio { get; set; }
    public DateTime DataHoraFim { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Origem { get; set; } = string.Empty;
}

public class AgendamentoCreateDto
{
    public Guid ClienteId { get; set; }
    public Guid ServicoId { get; set; }
    public DateTime DataHoraInicio { get; set; }
    /// <summary>Valores aceitos: <see cref="OrigemAgendamento.Manual"/> ou <see cref="OrigemAgendamento.WhatsApp"/> (ToString).</summary>
    public string Origem { get; set; } = nameof(OrigemAgendamento.Manual);
}
