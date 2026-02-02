using AtendeFlux.Application.DTOs.Empresa;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

public class EmpresaService : IEmpresaService
{
    private readonly AtendeFluxDbContext _db;

    public EmpresaService(AtendeFluxDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> CriarEmpresaComDonoAsync(EmpresaCreateDto dto, CancellationToken ct = default)
    {
        var empresa = new Empresa
        {
            Id = Guid.NewGuid(),
            Nome = dto.Nome,
            Cnpj = new string(dto.Cnpj.Where(char.IsDigit).ToArray()),
            Plano = "Trial",
            DataCriacao = DateTime.UtcNow,
            TrialAte = DateTime.UtcNow.AddDays(60)
        };

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            EmpresaId = empresa.Id,
            Nome = dto.NomeDono,
            Email = dto.EmailDono.ToLowerInvariant(),
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.SenhaDono),
            Role = RoleUsuario.DonoEmpresa
        };

        var agendaConfig = new AgendaConfig
        {
            EmpresaId = empresa.Id,
            HoraInicio = new TimeOnly(8, 0),
            HoraFim = new TimeOnly(18, 0),
            Intervalo = 30,
            DiasSemana = "1,2,3,4,5",
            PermiteEncaixe = true,
            MaxEncaixesPorDia = 3
        };

        _db.Empresas.Add(empresa);
        _db.Usuarios.Add(usuario);
        _db.AgendaConfigs.Add(agendaConfig);
        await _db.SaveChangesAsync(ct);

        return empresa.Id;
    }
}
