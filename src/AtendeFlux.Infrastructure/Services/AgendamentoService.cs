using AtendeFlux.Application.DTOs.Agendamento;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Constants;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

public class AgendamentoService : IAgendamentoService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IMapper _mapper;

    public AgendamentoService(AtendeFluxDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<AgendamentoDto?> ObterPorIdAsync(Guid empresaId, Guid id, CancellationToken ct = default)
    {
        var agendamento = await _db.Agendamentos
            .Include(x => x.Cliente)
            .Include(x => x.Servico)
            .FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == id, ct);
        return agendamento == null ? null : _mapper.Map<AgendamentoDto>(agendamento);
    }

    public async Task<AgendamentoDto> CriarAsync(Guid empresaId, AgendamentoCreateDto dto, CancellationToken ct = default)
    {
        var servico = await _db.Servicos.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == dto.ServicoId, ct)
            ?? throw new InvalidOperationException(DomainConstants.MensagensErro.ServicoNaoEncontrado);
        var cliente = await _db.Clientes.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == dto.ClienteId, ct)
            ?? throw new InvalidOperationException(DomainConstants.MensagensErro.ClienteNaoEncontrado);

        var dataHoraFim = dto.DataHoraInicio.AddMinutes(servico.DuracaoMinutos);

        var conflito = await ExisteConflitoHorarioAsync(empresaId, dto.DataHoraInicio, dataHoraFim, ct);
        if (conflito)
            throw new InvalidOperationException(DomainConstants.MensagensErro.ConflitoHorarioAgendamento);

        var entity = new Agendamento
        {
            Id = Guid.NewGuid(),
            EmpresaId = empresaId,
            ClienteId = dto.ClienteId,
            ServicoId = dto.ServicoId,
            DataHoraInicio = dto.DataHoraInicio,
            DataHoraFim = dataHoraFim,
            Status = StatusAgendamento.Agendado,
            Origem = Enum.Parse<OrigemAgendamento>(dto.Origem)
        };
        _db.Agendamentos.Add(entity);

        var financeiro = new Financeiro
        {
            Id = Guid.NewGuid(),
            EmpresaId = empresaId,
            AgendamentoId = entity.Id,
            Valor = servico.Valor,
            Pago = false
        };
        _db.Financeiros.Add(financeiro);

        await _db.SaveChangesAsync(ct);

        await _db.Entry(entity).Reference(x => x.Cliente).LoadAsync(ct);
        await _db.Entry(entity).Reference(x => x.Servico).LoadAsync(ct);
        return _mapper.Map<AgendamentoDto>(entity);
    }

    public async Task<bool> ConfirmarAsync(Guid empresaId, Guid id, CancellationToken ct = default)
    {
        var agendamento = await _db.Agendamentos.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == id, ct);
        if (agendamento == null) return false;
        agendamento.Status = StatusAgendamento.Confirmado;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> CancelarAsync(Guid empresaId, Guid id, CancellationToken ct = default)
    {
        var agendamento = await _db.Agendamentos.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == id, ct);
        if (agendamento == null) return false;
        agendamento.Status = StatusAgendamento.Cancelado;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> MarcarFaltouAsync(Guid empresaId, Guid id, CancellationToken ct = default)
    {
        var agendamento = await _db.Agendamentos.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == id, ct);
        if (agendamento == null) return false;
        agendamento.Status = StatusAgendamento.Faltou;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> MarcarConcluidoAsync(Guid empresaId, Guid id, CancellationToken ct = default)
    {
        var agendamento = await _db.Agendamentos.FirstOrDefaultAsync(x => x.EmpresaId == empresaId && x.Id == id, ct);
        if (agendamento == null) return false;
        agendamento.Status = StatusAgendamento.Concluido;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    /// <summary>Verifica se já existe agendamento ativo no intervalo (SRP: lógica de conflito isolada).</summary>
    private async Task<bool> ExisteConflitoHorarioAsync(Guid empresaId, DateTime inicio, DateTime fim, CancellationToken ct)
    {
        return await _db.Agendamentos.AnyAsync(x =>
            x.EmpresaId == empresaId &&
            !x.Status.ConsideradoInativoParaConflito() &&
            ((inicio >= x.DataHoraInicio && inicio < x.DataHoraFim) ||
             (fim > x.DataHoraInicio && fim <= x.DataHoraFim) ||
             (inicio <= x.DataHoraInicio && fim >= x.DataHoraFim)), ct);
    }
}
