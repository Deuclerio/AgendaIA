using AtendeFlux.Application.Constants;
using AtendeFlux.Application.DTOs.Admin;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Constants;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly AtendeFluxDbContext _db;

    public AdminService(AtendeFluxDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<EmpresaResumoDto>> ListarEmpresasAsync(CancellationToken ct = default)
    {
        var empresas = await _db.Empresas
            .Where(e => e.Nome != DomainConstants.NomeEmpresaSistema)
            .Select(e => new
            {
                e.Id,
                e.Nome,
                e.Cnpj,
                e.Plano,
                e.DataCriacao,
                e.TrialAte,
                e.BloqueadoPorPagamento,
                Usuarios = e.Usuarios.Count,
                Clientes = e.Clientes.Count,
                Agendamentos = e.Agendamentos.Count
            })
            .ToListAsync(ct);

        var ids = empresas.Select(x => x.Id).ToList();
        var hoje = DateTime.UtcNow.Date;
        var inicioMes = new DateTime(hoje.Year, hoje.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var fimMes = inicioMes.AddMonths(1);

        var receitasMes = await _db.Financeiros
            .Where(f => ids.Contains(f.EmpresaId))
            .Where(f => f.Agendamento != null && f.Agendamento.Status == StatusAgendamento.Concluido &&
                        f.Agendamento.DataHoraInicio >= inicioMes && f.Agendamento.DataHoraInicio < fimMes)
            .GroupBy(f => f.EmpresaId)
            .Select(g => new { EmpresaId = g.Key, Total = g.Sum(f => f.Valor) })
            .ToListAsync(ct);

        var pendentes = await _db.Financeiros
            .Where(f => ids.Contains(f.EmpresaId) && !f.Pago)
            .GroupBy(f => f.EmpresaId)
            .Select(g => new { EmpresaId = g.Key, Total = g.Sum(f => f.Valor) })
            .ToListAsync(ct);

        var dictMes = receitasMes.ToDictionary(x => x.EmpresaId, x => x.Total);
        var dictPend = pendentes.ToDictionary(x => x.EmpresaId, x => x.Total);

        return empresas.Select(e => new EmpresaResumoDto
        {
            Id = e.Id,
            Nome = e.Nome,
            Cnpj = e.Cnpj,
            Plano = e.Plano ?? "Trial",
            DataCriacao = e.DataCriacao,
            TrialAte = e.TrialAte,
            BloqueadoPorPagamento = e.BloqueadoPorPagamento,
            TotalUsuarios = e.Usuarios,
            TotalClientes = e.Clientes,
            TotalAgendamentos = e.Agendamentos,
            ReceitaMes = dictMes.GetValueOrDefault(e.Id),
            ReceitaPendente = dictPend.GetValueOrDefault(e.Id)
        }).ToList();
    }

    public async Task<IReadOnlyList<ClienteResumoAdminDto>> ListarClientesPorEmpresaAsync(Guid empresaId, CancellationToken ct = default)
    {
        var empresa = await _db.Empresas.Where(e => e.Id == empresaId).Select(e => e.Nome).FirstOrDefaultAsync(ct);
        if (empresa == null) return Array.Empty<ClienteResumoAdminDto>();

        var clientes = await _db.Clientes
            .Where(c => c.EmpresaId == empresaId)
            .Select(c => new { c.Id, c.Nome, c.Email, c.Telefone, Agendamentos = c.Agendamentos.Count })
            .ToListAsync(ct);

        var clienteIds = clientes.Select(c => c.Id).ToList();
        var faturado = await _db.Financeiros
            .Where(f => f.EmpresaId == empresaId && f.Pago && f.Agendamento != null && clienteIds.Contains(f.Agendamento.ClienteId))
            .GroupBy(f => f.Agendamento!.ClienteId)
            .Select(g => new { ClienteId = g.Key, Total = g.Sum(f => f.Valor) })
            .ToListAsync(ct);
        var pendente = await _db.Financeiros
            .Where(f => f.EmpresaId == empresaId && !f.Pago && f.Agendamento != null && clienteIds.Contains(f.Agendamento.ClienteId))
            .GroupBy(f => f.Agendamento!.ClienteId)
            .Select(g => new { ClienteId = g.Key, Total = g.Sum(f => f.Valor) })
            .ToListAsync(ct);

        var dictFaturado = faturado.ToDictionary(x => x.ClienteId, x => x.Total);
        var dictPendente = pendente.ToDictionary(x => x.ClienteId, x => x.Total);

        return clientes.Select(c => new ClienteResumoAdminDto
        {
            Id = c.Id,
            EmpresaId = empresaId,
            NomeEmpresa = empresa,
            Nome = c.Nome,
            Email = c.Email,
            Telefone = c.Telefone,
            TotalAgendamentos = c.Agendamentos,
            TotalFaturado = dictFaturado.GetValueOrDefault(c.Id),
            TotalPendente = dictPendente.GetValueOrDefault(c.Id)
        }).ToList();
    }

    public async Task<AdminDashboardDto> ObterDashboardAdminAsync(CancellationToken ct = default)
    {
        var empresasIds = await _db.Empresas
            .Where(e => e.Nome != DomainConstants.NomeEmpresaSistema)
            .Select(e => e.Id)
            .ToListAsync(ct);

        var totalEmpresas = empresasIds.Count;
        var totalClientes = await _db.Clientes.CountAsync(c => empresasIds.Contains(c.EmpresaId), ct);

        var hoje = DateTime.UtcNow.Date;
        var inicioMes = new DateTime(hoje.Year, hoje.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var fimMes = inicioMes.AddMonths(1);

        var agendamentosMes = await _db.Agendamentos
            .CountAsync(a => empresasIds.Contains(a.EmpresaId) && a.Status == StatusAgendamento.Concluido &&
                            a.DataHoraInicio >= inicioMes && a.DataHoraInicio < fimMes, ct);

        var receitaMes = await _db.Financeiros
            .Where(f => empresasIds.Contains(f.EmpresaId))
            .Where(f => f.Agendamento != null && f.Agendamento.Status == StatusAgendamento.Concluido &&
                        f.Agendamento.DataHoraInicio >= inicioMes && f.Agendamento.DataHoraInicio < fimMes)
            .SumAsync(f => f.Valor, ct);

        var receitaPendente = await _db.Financeiros
            .Where(f => empresasIds.Contains(f.EmpresaId) && !f.Pago)
            .SumAsync(f => f.Valor, ct);

        var topEmpresas = await _db.Financeiros
            .Where(f => empresasIds.Contains(f.EmpresaId))
            .Where(f => f.Agendamento != null && f.Agendamento.Status == StatusAgendamento.Concluido &&
                        f.Agendamento.DataHoraInicio >= inicioMes && f.Agendamento.DataHoraInicio < fimMes)
            .GroupBy(f => f.EmpresaId)
            .OrderByDescending(g => g.Sum(f => f.Valor))
            .Take(10)
            .Select(g => g.Key)
            .ToListAsync(ct);

        var empresasPendentes = await _db.Financeiros
            .Where(f => empresasIds.Contains(f.EmpresaId) && !f.Pago)
            .Select(f => f.EmpresaId)
            .Distinct()
            .ToListAsync(ct);

        var listagemEmpresas = await ListarEmpresasAsync(ct);
        var topEmpresasDtos = listagemEmpresas.Where(e => topEmpresas.Contains(e.Id)).OrderByDescending(e => e.ReceitaMes).ToList();
        var pendentesDtos = listagemEmpresas.Where(e => empresasPendentes.Contains(e.Id) && e.ReceitaPendente > 0).OrderByDescending(e => e.ReceitaPendente).ToList();

        var topClientesGrupo = await _db.Financeiros
            .Where(f => empresasIds.Contains(f.EmpresaId) && f.Pago)
            .Where(f => f.Agendamento != null)
            .GroupBy(f => f.Agendamento!.ClienteId)
            .Select(g => new { ClienteId = g.Key, Total = g.Sum(f => f.Valor) })
            .OrderByDescending(x => x.Total)
            .Take(15)
            .ToListAsync(ct);

        var topClienteIds = topClientesGrupo.Select(x => x.ClienteId).ToList();
        var topClientesDados = await _db.Clientes
            .Where(c => topClienteIds.Contains(c.Id))
            .Select(c => new { c.Id, c.Nome, c.Email, c.Telefone, c.EmpresaId, NomeEmpresa = c.Empresa.Nome })
            .ToListAsync(ct);
        var dictTopTotal = topClientesGrupo.ToDictionary(x => x.ClienteId, x => x.Total);
        var topClientesDtos = topClientesDados.Select(c => new ClienteResumoAdminDto
        {
            Id = c.Id,
            EmpresaId = c.EmpresaId,
            NomeEmpresa = c.NomeEmpresa ?? "",
            Nome = c.Nome,
            Email = c.Email,
            Telefone = c.Telefone,
            TotalFaturado = dictTopTotal.GetValueOrDefault(c.Id),
            TotalAgendamentos = 0,
            TotalPendente = 0
        }).ToList();

        var clientesPendentesGrupo = await _db.Financeiros
            .Where(f => empresasIds.Contains(f.EmpresaId) && !f.Pago)
            .Where(f => f.Agendamento != null)
            .GroupBy(f => f.Agendamento!.ClienteId)
            .Select(g => new { ClienteId = g.Key, TotalPendente = g.Sum(f => f.Valor), TotalAgendamentos = g.Count() })
            .OrderByDescending(x => x.TotalPendente)
            .Take(20)
            .ToListAsync(ct);

        var pendenteClienteIds = clientesPendentesGrupo.Select(x => x.ClienteId).ToList();
        var clientesPendentesDados = await _db.Clientes
            .Where(c => pendenteClienteIds.Contains(c.Id))
            .Select(c => new { c.Id, c.Nome, c.Email, c.Telefone, c.EmpresaId, NomeEmpresa = c.Empresa.Nome })
            .ToListAsync(ct);
        var dictPendenteTotal = clientesPendentesGrupo.ToDictionary(x => x.ClienteId, x => (x.TotalPendente, x.TotalAgendamentos));
        var clientesPendentesDtos = clientesPendentesDados.Select(c =>
        {
            var (totalPendente, totalAgendamentos) = dictPendenteTotal.GetValueOrDefault(c.Id, (0m, 0));
            return new ClienteResumoAdminDto
            {
                Id = c.Id,
                EmpresaId = c.EmpresaId,
                NomeEmpresa = c.NomeEmpresa ?? "",
                Nome = c.Nome,
                Email = c.Email,
                Telefone = c.Telefone,
                TotalAgendamentos = totalAgendamentos,
                TotalFaturado = 0,
                TotalPendente = totalPendente
            };
        }).ToList();

        return new AdminDashboardDto
        {
            TotalEmpresas = totalEmpresas,
            TotalClientes = totalClientes,
            TotalAgendamentosMes = agendamentosMes,
            ReceitaGlobalMes = receitaMes,
            ReceitaPendenteGlobal = receitaPendente,
            TopEmpresasPorFaturamento = topEmpresasDtos,
            EmpresasPendentes = pendentesDtos,
            TopClientesPorFaturamento = topClientesDtos,
            ClientesComPendencia = clientesPendentesDtos
        };
    }

    public async Task<ConfiguracaoEmailDto> ObterConfiguracaoEmailAsync(CancellationToken ct = default)
    {
        var itens = await _db.ConfiguracoesSistema
            .Where(c => c.Chave.StartsWith("Email:"))
            .ToDictionaryAsync(c => c.Chave, c => c.Valor, ct);

        int.TryParse(itens.GetValueOrDefault(ConfiguracaoSistemaKeys.EmailPorta), out var porta);
        bool.TryParse(itens.GetValueOrDefault(ConfiguracaoSistemaKeys.EmailUsarSsl), out var usarSsl);

        return new ConfiguracaoEmailDto
        {
            Host = itens.GetValueOrDefault(ConfiguracaoSistemaKeys.EmailHost) ?? "",
            Porta = porta > 0 ? porta : 25,
            UsarSsl = usarSsl,
            Usuario = itens.GetValueOrDefault(ConfiguracaoSistemaKeys.EmailUsuario),
            Senha = itens.GetValueOrDefault(ConfiguracaoSistemaKeys.EmailSenha),
            RemetenteNome = itens.GetValueOrDefault(ConfiguracaoSistemaKeys.EmailRemetenteNome),
            RemetenteEmail = itens.GetValueOrDefault(ConfiguracaoSistemaKeys.EmailRemetenteEmail)
        };
    }

    public async Task SalvarConfiguracaoEmailAsync(ConfiguracaoEmailDto dto, CancellationToken ct = default)
    {
        await SalvarItemAsync(ConfiguracaoSistemaKeys.EmailHost, dto.Host, ct);
        await SalvarItemAsync(ConfiguracaoSistemaKeys.EmailPorta, dto.Porta.ToString(), ct);
        await SalvarItemAsync(ConfiguracaoSistemaKeys.EmailUsarSsl, dto.UsarSsl.ToString(), ct);
        await SalvarItemAsync(ConfiguracaoSistemaKeys.EmailUsuario, dto.Usuario ?? "", ct);
        await SalvarItemAsync(ConfiguracaoSistemaKeys.EmailSenha, dto.Senha ?? "", ct);
        await SalvarItemAsync(ConfiguracaoSistemaKeys.EmailRemetenteNome, dto.RemetenteNome ?? "", ct);
        await SalvarItemAsync(ConfiguracaoSistemaKeys.EmailRemetenteEmail, dto.RemetenteEmail ?? "", ct);
    }

    public async Task<ConfiguracaoSistemaDto> ObterConfiguracaoSistemaAsync(CancellationToken ct = default)
    {
        var itens = await _db.ConfiguracoesSistema
            .OrderBy(c => c.Chave)
            .Select(c => new ConfiguracaoItemDto { Chave = c.Chave, Valor = c.Valor })
            .ToListAsync(ct);
        return new ConfiguracaoSistemaDto { Itens = itens };
    }

    public async Task SalvarConfiguracaoSistemaAsync(ConfiguracaoSistemaDto dto, CancellationToken ct = default)
    {
        foreach (var item in dto.Itens.Where(i => !string.IsNullOrWhiteSpace(i.Chave)))
        {
            await SalvarItemAsync(item.Chave, item.Valor ?? "", ct);
        }
    }

    private async Task SalvarItemAsync(string chave, string valor, CancellationToken ct)
    {
        var existente = await _db.ConfiguracoesSistema.FirstOrDefaultAsync(c => c.Chave == chave, ct);
        if (existente != null)
        {
            existente.Valor = valor;
        }
        else
        {
            _db.ConfiguracoesSistema.Add(new ConfiguracaoSistema { Chave = chave, Valor = valor });
        }
        await _db.SaveChangesAsync(ct);
    }
}
