namespace AtendeFlux.Application.Interfaces;

/// <summary>
/// Ao cancelar um agendamento: busca FilaEncaixe, oferece horário via WhatsApp; primeiro que aceitar ocupa o slot.
/// </summary>
public interface IReencaixeAutomaticoService
{
    /// <summary>
    /// Executado após cancelamento: obtém o slot liberado, busca clientes na FilaEncaixe (por serviço/prioridade),
    /// envia oferta de encaixe via WhatsApp; primeiro cliente que responder SIM ocupa o slot.
    /// </summary>
    Task ExecutarReencaixeAsync(Guid empresaId, Guid agendamentoCanceladoId, CancellationToken ct = default);

    /// <summary>
    /// Processa resposta SIM para oferta de encaixe (chamado pelo webhook). Retorna true se o cliente ocupou o slot.
    /// </summary>
    Task<bool> ProcessarAceiteEncaixeAsync(Guid empresaId, string telefone, CancellationToken ct = default);
}
