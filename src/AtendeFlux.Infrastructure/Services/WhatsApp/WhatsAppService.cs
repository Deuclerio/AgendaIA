using AtendeFlux.Application.Interfaces;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services.WhatsApp;

public class WhatsAppService : IWhatsAppService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IEnumerable<IWhatsAppProvider> _providers;
    private readonly IWhatsAppPendingStore _pending;
    private readonly WhatsAppOptions _options;

    public WhatsAppService(
        AtendeFluxDbContext db,
        IEnumerable<IWhatsAppProvider> providers,
        IWhatsAppPendingStore pending,
        Microsoft.Extensions.Options.IOptions<WhatsAppOptions> options)
    {
        _db = db;
        _providers = providers;
        _pending = pending;
        _options = options.Value;
    }

    private async Task<(IWhatsAppProvider provider, string? instanceId, string? token)> GetProviderAsync(Guid empresaId, CancellationToken ct)
    {
        var config = await _db.EmpresaWhatsAppConfigs
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.EmpresaId == empresaId, ct);

        string? instanceId = config?.InstanceIdOuNumero ?? _options.ZApiInstanceId;
        string? token = config?.ApiToken ?? _options.ZApiToken;
        var providerName = config?.Provider ?? _options.Provider;

        var provider = _providers.FirstOrDefault(p => p.Nome.Equals(providerName, StringComparison.OrdinalIgnoreCase))
            ?? _providers.First();
        return (provider, instanceId, token);
    }

    private static string NormalizarTelefone(string tel)
    {
        var d = new string(tel.Where(char.IsDigit).ToArray());
        return d.StartsWith("55") ? d : "55" + d;
    }

    private async Task EnviarAsync(Guid empresaId, string telefone, string mensagem, CancellationToken ct)
    {
        var (provider, instanceId, token) = await GetProviderAsync(empresaId, ct);
        var to = NormalizarTelefone(telefone);
        await provider.EnviarTextoAsync(to, mensagem, instanceId, token, ct);
    }

    public async Task EnviarConfirmacaoAgendamentoAsync(Guid empresaId, Guid agendamentoId, string telefone, string clienteNome, DateTime dataHora, string servicoNome, CancellationToken ct = default)
    {
        var msg = $"Olá {clienteNome}! Confirme seu agendamento: {servicoNome} em {dataHora:dd/MM/yyyy} às {dataHora:HH:mm}. Responda SIM para confirmar, NAO para cancelar ou REAGENDAR para outro horário.";
        await EnviarAsync(empresaId, telefone, msg, ct);
        await _pending.SetPendenteConfirmacaoAsync(telefone, empresaId, agendamentoId, null, ct);
    }

    public async Task EnviarLembrete24hAsync(Guid empresaId, Guid agendamentoId, string telefone, string clienteNome, DateTime dataHora, string servicoNome, CancellationToken ct = default)
    {
        var msg = $"Lembrete: {clienteNome}, seu horário é amanhã às {dataHora:HH:mm} - {servicoNome}. Responda SIM para confirmar, NAO para cancelar ou REAGENDAR.";
        await EnviarAsync(empresaId, telefone, msg, ct);
        await _pending.SetPendenteConfirmacaoAsync(telefone, empresaId, agendamentoId, null, ct);
    }

    public async Task EnviarLembrete2hAsync(Guid empresaId, Guid agendamentoId, string telefone, string clienteNome, DateTime dataHora, string servicoNome, CancellationToken ct = default)
    {
        var msg = $"Lembrete: {clienteNome}, seu horário é em 2 horas - {dataHora:HH:mm} - {servicoNome}. Responda SIM para confirmar ou NAO para cancelar.";
        await EnviarAsync(empresaId, telefone, msg, ct);
        await _pending.SetPendenteConfirmacaoAsync(telefone, empresaId, agendamentoId, null, ct);
    }

    public Task EnviarLembreteExtraAsync(Guid empresaId, Guid agendamentoId, string telefone, string clienteNome, DateTime dataHora, string servicoNome, CancellationToken ct = default)
    {
        var msg = $"Lembrete importante: {clienteNome}, confirmamos seu horário para {dataHora:dd/MM} às {dataHora:HH:mm} - {servicoNome}. Deseja confirmar (SIM), cancelar (NAO) ou REAGENDAR?";
        return EnviarAsync(empresaId, telefone, msg, ct);
    }

    public async Task EnviarSugestaoReagendamentoAsync(Guid empresaId, Guid agendamentoId, string telefone, string clienteNome, IReadOnlyList<(DateTime Inicio, DateTime Fim)> slots, string servicoNome, CancellationToken ct = default)
    {
        var linhas = slots.Select((s, i) => $"{i + 1}. {s.Inicio:dd/MM} às {s.Inicio:HH:mm}").ToList();
        var msg = $"Olá {clienteNome}! Próximos horários disponíveis para {servicoNome}:\n" + string.Join("\n", linhas) + "\nResponda com o número da opção ou SIM para manter o horário atual.";
        await EnviarAsync(empresaId, telefone, msg, ct);
        await _pending.SetPendenteConfirmacaoAsync(telefone, empresaId, agendamentoId, null, ct);
    }

    public async Task EnviarOfertaEncaixeAsync(Guid empresaId, Guid filaEncaixeId, string telefone, string clienteNome, DateTime dataHoraInicio, DateTime dataHoraFim, string servicoNome, CancellationToken ct = default)
    {
        var slotKey = $"{dataHoraInicio:yyyyMMdd}_{dataHoraInicio:HHmm}";
        var msg = $"Olá {clienteNome}! Temos um horário de encaixe para você: {servicoNome} em {dataHoraInicio:dd/MM/yyyy} às {dataHoraInicio:HH:mm}. Responda SIM para aceitar (primeiro a responder garante o horário).";
        await EnviarAsync(empresaId, telefone, msg, ct);
        await _pending.SetPendenteEncaixeAsync(telefone, empresaId, slotKey, filaEncaixeId, null, ct);
    }
}
