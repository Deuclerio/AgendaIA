using AtendeFlux.Application.DTOs.Juridico;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

/// <summary>Implementação do serviço de opt-in documentado para WhatsApp.</summary>
public class ConsentimentoWhatsAppService : IConsentimentoWhatsAppService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IMapper _mapper;

    public ConsentimentoWhatsAppService(AtendeFluxDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    private static string NormalizarTelefone(string telefone)
    {
        var digits = new string(telefone.Where(char.IsDigit).ToArray());
        return digits.Length >= 10 ? digits : telefone;
    }

    public async Task<ConsentimentoWhatsAppRegistradoDto?> RegistrarOptInAsync(RegistrarConsentimentoWhatsAppDto dto, CancellationToken ct = default)
    {
        var telefoneNorm = NormalizarTelefone(dto.Telefone);
        var entity = new ConsentimentoWhatsApp
        {
            Id = Guid.NewGuid(),
            EmpresaId = dto.EmpresaId,
            ClienteId = dto.ClienteId,
            Telefone = telefoneNorm,
            AceitoEm = DateTime.UtcNow,
            IpOrigem = dto.IpOrigem,
            Canal = dto.Canal,
            VersaoTermo = dto.VersaoTermo,
            Revogado = false
        };
        _db.ConsentimentosWhatsApp.Add(entity);
        await _db.SaveChangesAsync(ct);
        return _mapper.Map<ConsentimentoWhatsAppRegistradoDto>(entity);
    }

    public async Task<bool> ClienteTemConsentimentoAsync(Guid empresaId, string telefoneNormalizado, CancellationToken ct = default)
    {
        var norm = NormalizarTelefone(telefoneNormalizado);
        return await _db.ConsentimentosWhatsApp
            .AnyAsync(x => x.EmpresaId == empresaId && x.Telefone == norm && !x.Revogado, ct);
    }

    public async Task<bool> RevogarConsentimentoAsync(Guid empresaId, string telefoneNormalizado, CancellationToken ct = default)
    {
        var norm = NormalizarTelefone(telefoneNormalizado);
        var registros = await _db.ConsentimentosWhatsApp
            .Where(x => x.EmpresaId == empresaId && x.Telefone == norm && !x.Revogado)
            .ToListAsync(ct);
        foreach (var r in registros)
        {
            r.Revogado = true;
            r.RevogadoEm = DateTime.UtcNow;
        }
        if (registros.Count > 0)
            await _db.SaveChangesAsync(ct);
        return registros.Count > 0;
    }
}
