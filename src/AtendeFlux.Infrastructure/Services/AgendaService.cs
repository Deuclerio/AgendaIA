using AtendeFlux.Application.DTOs.Agenda;
using AtendeFlux.Application.DTOs.Agendamento;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

public class AgendaService : IAgendaService
{
    private readonly AtendeFluxDbContext _db;
    private readonly IMapper _mapper;

    public AgendaService(AtendeFluxDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AgendamentoDto>> ObterAgendaDiaAsync(Guid empresaId, DateTime data, CancellationToken ct = default)
    {
        var inicio = data.Date;
        var fim = inicio.AddDays(1);
        var list = await _db.Agendamentos
            .Include(x => x.Cliente)
            .Include(x => x.Servico)
            .Where(x => x.EmpresaId == empresaId && x.DataHoraInicio >= inicio && x.DataHoraInicio < fim)
            .OrderBy(x => x.DataHoraInicio)
            .ToListAsync(ct);
        return _mapper.Map<List<AgendamentoDto>>(list);
    }

    public async Task<IReadOnlyList<AgendamentoDto>> ObterAgendaSemanaAsync(Guid empresaId, DateTime dataInicioSemana, CancellationToken ct = default)
    {
        var inicio = dataInicioSemana.Date;
        var fim = inicio.AddDays(7);
        var list = await _db.Agendamentos
            .Include(x => x.Cliente)
            .Include(x => x.Servico)
            .Where(x => x.EmpresaId == empresaId && x.DataHoraInicio >= inicio && x.DataHoraInicio < fim)
            .OrderBy(x => x.DataHoraInicio)
            .ToListAsync(ct);
        return _mapper.Map<List<AgendamentoDto>>(list);
    }

    public async Task<IReadOnlyList<SlotLivereDto>> ObterSlotsLivresAsync(Guid empresaId, DateTime data, int duracaoMinutos, CancellationToken ct = default)
    {
        var config = await _db.AgendaConfigs.FirstOrDefaultAsync(x => x.EmpresaId == empresaId, ct);
        if (config == null)
            return Array.Empty<SlotLivereDto>();

        var dias = config.DiasSemana.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToHashSet();
        var diaSemana = (int)data.DayOfWeek; // 0=Dom, 1=Seg, ...
        if (!dias.Contains(diaSemana))
            return Array.Empty<SlotLivereDto>();

        var dataDate = data.Date;
        var horaInicio = config.HoraInicio.ToTimeSpan();
        var horaFim = config.HoraFim.ToTimeSpan();
        var intervalo = TimeSpan.FromMinutes(config.Intervalo);
        var duracao = TimeSpan.FromMinutes(duracaoMinutos);

        var agendados = await _db.Agendamentos
            .Where(x => x.EmpresaId == empresaId &&
                        x.DataHoraInicio >= dataDate &&
                        x.DataHoraInicio < dataDate.AddDays(1) &&
                        x.Status != StatusAgendamento.Cancelado &&
                        x.Status != StatusAgendamento.Faltou)
            .Select(x => new { x.DataHoraInicio, x.DataHoraFim })
            .ToListAsync(ct);

        var slots = new List<SlotLivereDto>();
        var slotInicio = dataDate.Add(horaInicio);
        var fimDoDia = dataDate.Add(horaFim);

        while (slotInicio.Add(duracao) <= fimDoDia)
        {
            var slotFim = slotInicio.Add(duracao);
            var conflito = agendados.Any(a =>
                (slotInicio < a.DataHoraFim && slotFim > a.DataHoraInicio));
            if (!conflito)
                slots.Add(new SlotLivereDto { Inicio = slotInicio, Fim = slotFim, DuracaoMinutos = duracaoMinutos });
            slotInicio = slotInicio.Add(intervalo);
        }

        return slots;
    }
}
