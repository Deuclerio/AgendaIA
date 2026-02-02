namespace AtendeFlux.Application.Interfaces;

/// <summary>Armazena estado pendente de confirmação/encaixe por telefone (Redis) para associar resposta do webhook.</summary>
public interface IWhatsAppPendingStore
{
    /// <summary>Associa telefone ao agendamento aguardando confirmação (SIM/NAO/REAGENDAR). TTL 24h.</summary>
    Task SetPendenteConfirmacaoAsync(string telefone, Guid empresaId, Guid agendamentoId, TimeSpan? ttl = null, CancellationToken ct = default);

    /// <summary>Obtém agendamento pendente de confirmação para o telefone. Retorna null se não houver ou expirado.</summary>
    Task<(Guid EmpresaId, Guid AgendamentoId)?> GetPendenteConfirmacaoAsync(string telefone, CancellationToken ct = default);

    /// <summary>Remove pendência de confirmação após processar.</summary>
    Task RemoverPendenteConfirmacaoAsync(string telefone, CancellationToken ct = default);

    /// <summary>Registra oferta de encaixe enviada ao cliente. TTL 1h.</summary>
    Task SetPendenteEncaixeAsync(string telefone, Guid empresaId, string slotKey, Guid filaEncaixeId, TimeSpan? ttl = null, CancellationToken ct = default);

    /// <summary>Obtém oferta de encaixe pendente para o telefone.</summary>
    Task<(Guid EmpresaId, string SlotKey, Guid FilaEncaixeId)?> GetPendenteEncaixeAsync(string telefone, CancellationToken ct = default);

    /// <summary>Reserva o slot para o primeiro que aceitar (SETNX). Retorna true se este cliente ganhou.</summary>
    Task<bool> TentarOcuparSlotEncaixeAsync(Guid empresaId, string slotKey, Guid filaEncaixeId, CancellationToken ct = default);

    /// <summary>Remove pendência de encaixe.</summary>
    Task RemoverPendenteEncaixeAsync(string telefone, CancellationToken ct = default);
}
