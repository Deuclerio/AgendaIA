using AtendeFlux.Application.Constants;
using AtendeFlux.Application.DTOs.Agendamento;
using AtendeFlux.Application.DTOs.WhatsApp;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Constants;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services.WhatsApp;

public class WhatsAppWebhookProcessor : IWhatsAppWebhookProcessor
{
    private readonly IWhatsAppPendingStore _pending;
    private readonly IAgendamentoService _agendamentoService;
    private readonly IAgendamentoInteligenteService _agendamentoInteligente;
    private readonly IWhatsAppService _whatsApp;
    private readonly IReencaixeAutomaticoService _reencaixe;
    private readonly AtendeFluxDbContext _db;

    public WhatsAppWebhookProcessor(
        IWhatsAppPendingStore pending,
        IAgendamentoService agendamentoService,
        IAgendamentoInteligenteService agendamentoInteligente,
        IWhatsAppService whatsApp,
        IReencaixeAutomaticoService reencaixe,
        AtendeFluxDbContext db)
    {
        _pending = pending;
        _agendamentoService = agendamentoService;
        _agendamentoInteligente = agendamentoInteligente;
        _whatsApp = whatsApp;
        _reencaixe = reencaixe;
        _db = db;
    }

    private static RespostaClienteWhatsApp ParseResposta(string body)
    {
        var t = body?.Trim().ToUpperInvariant() ?? "";
        if (t == "SIM" || t == "S") return RespostaClienteWhatsApp.Sim;
        if (t == "NAO" || t == "NÃO" || t == "N") return RespostaClienteWhatsApp.Nao;
        if (t == "REAGENDAR" || t == "REAGENDA") return RespostaClienteWhatsApp.Reagendar;
        return RespostaClienteWhatsApp.Desconhecida;
    }

    private async Task<Guid?> ResolverEmpresaIdAsync(WebhookPayloadDto payload, Guid? empresaId, CancellationToken ct)
    {
        if (empresaId.HasValue) return empresaId.Value;
        var to = new string(payload.To.Where(char.IsDigit).ToArray());
        var config = await _db.EmpresaWhatsAppConfigs
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.InstanceIdOuNumero == to || c.InstanceIdOuNumero == payload.To, ct);
        return config?.EmpresaId;
    }

    public async Task<WebhookProcessamentoResultado> ProcessarAsync(WebhookPayloadDto payload, Guid? empresaId = null, CancellationToken ct = default)
    {
        var empId = await ResolverEmpresaIdAsync(payload, empresaId, ct);
        if (!empId.HasValue)
            return new WebhookProcessamentoResultado { Processado = false, MensagemErro = DomainConstants.MensagensErro.EmpresaNaoIdentificadaWebhook };

        var from = payload.From;
        var resposta = ParseResposta(payload.Body);

        if (resposta == RespostaClienteWhatsApp.Desconhecida)
            return new WebhookProcessamentoResultado { Processado = false };

        // Primeiro verificar se é resposta a oferta de encaixe
        var pendenteEncaixe = await _pending.GetPendenteEncaixeAsync(from, ct);
        if (pendenteEncaixe.HasValue && resposta == RespostaClienteWhatsApp.Sim)
        {
            var ok = await _reencaixe.ProcessarAceiteEncaixeAsync(pendenteEncaixe.Value.EmpresaId, from, ct);
            if (ok)
            {
                await _pending.RemoverPendenteEncaixeAsync(from, ct);
                return new WebhookProcessamentoResultado { Processado = true, Acao = WebhookAcaoConstants.OfertaEncaixeAceita };
            }
            return new WebhookProcessamentoResultado { Processado = true, Acao = WebhookAcaoConstants.EncaixeJaOcupado };
        }

        if (pendenteEncaixe.HasValue)
            await _pending.RemoverPendenteEncaixeAsync(from, ct);

        // Resposta a confirmação de agendamento
        var pendente = await _pending.GetPendenteConfirmacaoAsync(from, ct);
        if (!pendente.HasValue)
            return new WebhookProcessamentoResultado { Processado = false };

        var (empresaIdResolved, agendamentoId) = pendente.Value;
        await _pending.RemoverPendenteConfirmacaoAsync(from, ct);

        if (resposta == RespostaClienteWhatsApp.Sim)
        {
            var ok = await _agendamentoService.ConfirmarAsync(empresaIdResolved, agendamentoId, ct);
            return new WebhookProcessamentoResultado { Processado = true, Acao = ok ? WebhookAcaoConstants.Confirmado : WebhookAcaoConstants.ConfirmacaoFalhou };
        }

        if (resposta == RespostaClienteWhatsApp.Nao)
        {
            var ok = await _agendamentoService.CancelarAsync(empresaIdResolved, agendamentoId, ct);
            if (ok)
                await _reencaixe.ExecutarReencaixeAsync(empresaIdResolved, agendamentoId, ct);
            return new WebhookProcessamentoResultado { Processado = true, Acao = ok ? WebhookAcaoConstants.Cancelado : WebhookAcaoConstants.CancelamentoFalhou };
        }

        if (resposta == RespostaClienteWhatsApp.Reagendar)
        {
            var ag = await _agendamentoService.ObterPorIdAsync(empresaIdResolved, agendamentoId, ct);
            if (ag == null)
                return new WebhookProcessamentoResultado { Processado = true, Acao = WebhookAcaoConstants.AgendamentoNaoEncontrado };

            var slots = await _agendamentoInteligente.ObterProximosSlotsLivresAsync(empresaIdResolved, ag.ServicoId, ag.DataHoraInicio.AddDays(1), DomainConstants.ReagendamentoSlotsSugeridosPadrao, ct);
            var slotsTuples = slots.Select(s => (s.Inicio, s.Fim)).ToList();
            if (slotsTuples.Count > 0)
                await _whatsApp.EnviarSugestaoReagendamentoAsync(empresaIdResolved, agendamentoId, from, ag.ClienteNome, slotsTuples, ag.ServicoNome, ct);
            return new WebhookProcessamentoResultado { Processado = true, Acao = WebhookAcaoConstants.ReagendamentoSolicitado };
        }

        return new WebhookProcessamentoResultado { Processado = false };
    }
}
