using AtendeFlux.Application.DTOs.Lgpd;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

/// <summary>Implementação do serviço LGPD: consentimentos, bases de tratamento e direito ao esquecimento.</summary>
public class LgpdService : ILgpdService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IMapper _mapper;

    public LgpdService(AtendeFluxDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<ConsentimentoRegistradoDto?> RegistrarConsentimentoAsync(RegistrarConsentimentoDto dto, CancellationToken ct = default)
    {
        var entity = new Consentimento
        {
            Id = Guid.NewGuid(),
            EmpresaId = dto.EmpresaId,
            ClienteId = dto.ClienteId,
            Tipo = dto.Tipo,
            VersaoDocumento = dto.VersaoDocumento,
            AceitoEm = DateTime.UtcNow,
            IpOrigem = dto.IpOrigem,
            UserAgent = dto.UserAgent
        };
        _db.Consentimentos.Add(entity);
        await _db.SaveChangesAsync(ct);
        return _mapper.Map<ConsentimentoRegistradoDto>(entity);
    }

    public async Task<IReadOnlyList<BaseTratamentoDto>> ListarBasesTratamentoAsync(Guid empresaId, CancellationToken ct = default)
    {
        var list = await _db.BasesTratamento
            .Where(x => x.EmpresaId == empresaId && x.Ativo)
            .OrderBy(x => x.Nome)
            .ToListAsync(ct);
        return _mapper.Map<List<BaseTratamentoDto>>(list);
    }

    public async Task<SolicitacaoExclusaoDto?> SolicitarDireitoEsquecimentoAsync(SolicitarExclusaoDto dto, CancellationToken ct = default)
    {
        var entity = new SolicitacaoExclusao
        {
            Id = Guid.NewGuid(),
            EmpresaId = dto.EmpresaId,
            ClienteId = dto.ClienteId,
            EmailSolicitante = dto.EmailSolicitante,
            TelefoneSolicitante = dto.TelefoneSolicitante,
            SolicitadoEm = DateTime.UtcNow,
            IpOrigem = dto.IpOrigem,
            Status = "Pendente"
        };
        _db.SolicitacoesExclusao.Add(entity);
        await _db.SaveChangesAsync(ct);
        return _mapper.Map<SolicitacaoExclusaoDto>(entity);
    }

    public async Task<SolicitacaoExclusaoDto?> ObterSolicitacaoExclusaoAsync(Guid id, Guid empresaId, CancellationToken ct = default)
    {
        var entity = await _db.SolicitacoesExclusao
            .Where(x => x.Id == id && x.EmpresaId == empresaId)
            .FirstOrDefaultAsync(ct);
        return entity == null ? null : _mapper.Map<SolicitacaoExclusaoDto>(entity);
    }
}
