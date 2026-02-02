using AtendeFlux.Application.DTOs.Encaixe;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

public class EncaixeService : IEncaixeService
{
    private readonly AtendeFluxDbContext _db;

    public EncaixeService(AtendeFluxDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<EncaixeDisponivelDto>> ListarEncaixesDisponiveisAsync(Guid empresaId, DateTime? data = null, CancellationToken ct = default)
    {
        var dataRef = (data ?? DateTime.UtcNow).Date;
        var config = await _db.AgendaConfigs.FirstOrDefaultAsync(x => x.EmpresaId == empresaId, ct);
        if (config == null || !config.PermiteEncaixe)
            return Array.Empty<EncaixeDisponivelDto>();

        var agendamentosDoDia = await _db.Agendamentos
            .Include(x => x.Servico)
            .Where(x => x.EmpresaId == empresaId &&
                        x.DataHoraInicio >= dataRef &&
                        x.DataHoraInicio < dataRef.AddDays(1) &&
                        x.Status != AtendeFlux.Domain.Enums.StatusAgendamento.Cancelado &&
                        x.Status != AtendeFlux.Domain.Enums.StatusAgendamento.Faltou)
            .OrderBy(x => x.DataHoraInicio)
            .ToListAsync(ct);

        var servicos = await _db.Servicos.Where(x => x.EmpresaId == empresaId).ToListAsync(ct);
        var resultado = new List<EncaixeDisponivelDto>();

        for (var i = 0; i < agendamentosDoDia.Count - 1; i++)
        {
            var fimAtual = agendamentosDoDia[i].DataHoraFim;
            var inicioProximo = agendamentosDoDia[i + 1].DataHoraInicio;
            var buracoMinutos = (int)(inicioProximo - fimAtual).TotalMinutes;

            foreach (var servico in servicos.Where(s => s.DuracaoMinutos <= buracoMinutos))
            {
                resultado.Add(new EncaixeDisponivelDto
                {
                    DataHoraInicio = fimAtual,
                    DataHoraFim = fimAtual.AddMinutes(servico.DuracaoMinutos),
                    ServicoId = servico.Id,
                    ServicoNome = servico.Nome,
                    DuracaoMinutos = servico.DuracaoMinutos
                });
            }
        }

        return resultado;
    }

    public async Task<Guid> EntrarNaFilaAsync(Guid empresaId, EntrarFilaEncaixeDto dto, CancellationToken ct = default)
    {
        var entity = new FilaEncaixe
        {
            Id = Guid.NewGuid(),
            EmpresaId = empresaId,
            ClienteId = dto.ClienteId,
            ServicoId = dto.ServicoId,
            Prioridade = dto.Prioridade,
            DataSolicitacao = DateTime.UtcNow
        };
        _db.FilaEncaixes.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity.Id;
    }

    public async Task<bool> RemoverDaFilaAsync(Guid empresaId, Guid filaEncaixeId, CancellationToken ct = default)
    {
        var item = await _db.FilaEncaixes.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == filaEncaixeId, ct);
        if (item == null) return false;
        _db.FilaEncaixes.Remove(item);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
