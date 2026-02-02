using AtendeFlux.Application.Interfaces;
using StackExchange.Redis;
using System.Text.Json;

namespace AtendeFlux.Infrastructure.Services.WhatsApp;

public class RedisWhatsAppPendingStore : IWhatsAppPendingStore
{
    private const string PrefixConfirmacao = "whatsapp:confirmacao:";
    private const string PrefixEncaixe = "whatsapp:encaixe:";
    private const string PrefixSlot = "encaixe:slot:";
    private static readonly TimeSpan DefaultConfirmacaoTtl = TimeSpan.FromHours(24);
    private static readonly TimeSpan DefaultEncaixeTtl = TimeSpan.FromHours(1);
    private static readonly TimeSpan SlotTtl = TimeSpan.FromHours(2);

    private readonly IConnectionMultiplexer _redis;
    private readonly IDatabase _db;

    public RedisWhatsAppPendingStore(IConnectionMultiplexer redis)
    {
        _redis = redis;
        _db = redis.GetDatabase();
    }

    private static string KeyConfirmacao(string telefone) => PrefixConfirmacao + Normalizar(telefone);
    private static string KeyEncaixe(string telefone) => PrefixEncaixe + Normalizar(telefone);
    private static string KeySlot(Guid empresaId, string slotKey) => PrefixSlot + empresaId + ":" + slotKey;
    private static string Normalizar(string tel) => new string(tel.Where(char.IsDigit).ToArray());

    public async Task SetPendenteConfirmacaoAsync(string telefone, Guid empresaId, Guid agendamentoId, TimeSpan? ttl = null, CancellationToken ct = default)
    {
        var key = KeyConfirmacao(telefone);
        var val = JsonSerializer.Serialize(new { EmpresaId = empresaId, AgendamentoId = agendamentoId });
        await _db.StringSetAsync(key, val, ttl ?? DefaultConfirmacaoTtl);
    }

    public async Task<(Guid EmpresaId, Guid AgendamentoId)?> GetPendenteConfirmacaoAsync(string telefone, CancellationToken ct = default)
    {
        var key = KeyConfirmacao(telefone);
        var val = await _db.StringGetAsync(key);
        if (val.IsNullOrEmpty) return null;
        var o = JsonSerializer.Deserialize<JsonElement>(val!);
        return (o.GetProperty("EmpresaId").GetGuid(), o.GetProperty("AgendamentoId").GetGuid());
    }

    public Task RemoverPendenteConfirmacaoAsync(string telefone, CancellationToken ct = default)
        => _db.KeyDeleteAsync(KeyConfirmacao(telefone));

    public async Task SetPendenteEncaixeAsync(string telefone, Guid empresaId, string slotKey, Guid filaEncaixeId, TimeSpan? ttl = null, CancellationToken ct = default)
    {
        var key = KeyEncaixe(telefone);
        var val = JsonSerializer.Serialize(new { EmpresaId = empresaId, SlotKey = slotKey, FilaEncaixeId = filaEncaixeId });
        await _db.StringSetAsync(key, val, ttl ?? DefaultEncaixeTtl);
    }

    public async Task<(Guid EmpresaId, string SlotKey, Guid FilaEncaixeId)?> GetPendenteEncaixeAsync(string telefone, CancellationToken ct = default)
    {
        var key = KeyEncaixe(telefone);
        var val = await _db.StringGetAsync(key);
        if (val.IsNullOrEmpty) return null;
        var o = JsonSerializer.Deserialize<JsonElement>(val!);
        return (o.GetProperty("EmpresaId").GetGuid(), o.GetProperty("SlotKey").GetString()!, o.GetProperty("FilaEncaixeId").GetGuid());
    }

    public async Task<bool> TentarOcuparSlotEncaixeAsync(Guid empresaId, string slotKey, Guid filaEncaixeId, CancellationToken ct = default)
    {
        var key = KeySlot(empresaId, slotKey);
        var val = filaEncaixeId.ToString();
        return await _db.StringSetAsync(key, val, SlotTtl, when: When.NotExists);
    }

    public Task RemoverPendenteEncaixeAsync(string telefone, CancellationToken ct = default)
        => _db.KeyDeleteAsync(KeyEncaixe(telefone));
}
