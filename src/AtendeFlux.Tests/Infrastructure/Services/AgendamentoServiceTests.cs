using AtendeFlux.Application.DTOs.Agendamento;
using AtendeFlux.Application.Mapping;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using AtendeFlux.Infrastructure.Services;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AtendeFlux.Tests.Infrastructure.Services;

public class AgendamentoServiceTests
{
    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<AtendeFluxMappingProfile>());
        return config.CreateMapper();
    }

    private static async Task<(AtendeFluxDbContext Db, Guid EmpresaId, Guid ClienteId, Guid ServicoId)> CreateDbComClienteServicoAsync(string dbName)
    {
        var db = TestDbContextFactory.CreateInMemory(dbName);
        var empresaId = Guid.NewGuid();
        var clienteId = Guid.NewGuid();
        var servicoId = Guid.NewGuid();

        db.Empresas.Add(new Empresa
        {
            Id = empresaId,
            Nome = "E",
            Cnpj = empresaId.ToString("N")[..14],
            DataCriacao = DateTime.UtcNow,
            TrialAte = DateTime.UtcNow.AddDays(30)
        });
        db.Clientes.Add(new Cliente { Id = clienteId, EmpresaId = empresaId, Nome = "Cliente" });
        db.Servicos.Add(new Servico { Id = servicoId, EmpresaId = empresaId, Nome = "Serviço", DuracaoMinutos = 30, Valor = 50 });
        await db.SaveChangesAsync();
        return (db, empresaId, clienteId, servicoId);
    }

    [Fact]
    public async Task ObterPorIdAsync_RetornaNull_QuandoAgendamentoNaoExiste()
    {
        var (db, empresaId, _, _) = await CreateDbComClienteServicoAsync("Agend_Get_NotFound");
        await using (db)
        {
            var service = new AgendamentoService(db, CreateMapper());
            var result = await service.ObterPorIdAsync(empresaId, Guid.NewGuid());
            Assert.Null(result);
        }
    }

    [Fact]
    public async Task CriarAsync_Lanca_QuandoServicoNaoEncontrado()
    {
        var (db, empresaId, clienteId, _) = await CreateDbComClienteServicoAsync("Agend_Create_NoServico");
        await using (db)
        {
            var service = new AgendamentoService(db, CreateMapper());
            var dto = new AgendamentoCreateDto
            {
                ClienteId = clienteId,
                ServicoId = Guid.NewGuid(),
                DataHoraInicio = DateTime.UtcNow.AddDays(1),
                Origem = "Manual"
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CriarAsync(empresaId, dto));
        }
    }

    [Fact]
    public async Task CriarAsync_Lanca_QuandoClienteNaoEncontrado()
    {
        var (db, empresaId, _, servicoId) = await CreateDbComClienteServicoAsync("Agend_Create_NoCliente");
        await using (db)
        {
            var service = new AgendamentoService(db, CreateMapper());
            var dto = new AgendamentoCreateDto
            {
                ClienteId = Guid.NewGuid(),
                ServicoId = servicoId,
                DataHoraInicio = DateTime.UtcNow.AddDays(1),
                Origem = "Manual"
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CriarAsync(empresaId, dto));
        }
    }

    [Fact]
    public async Task CriarAsync_RetornaDto_QuandoDadosValidos()
    {
        var (db, empresaId, clienteId, servicoId) = await CreateDbComClienteServicoAsync("Agend_Create_Ok");
        await using (db)
        {
            var service = new AgendamentoService(db, CreateMapper());
            var inicio = DateTime.UtcNow.AddDays(1).Date.AddHours(10);
            var dto = new AgendamentoCreateDto
            {
                ClienteId = clienteId,
                ServicoId = servicoId,
                DataHoraInicio = inicio,
                Origem = "Manual"
            };

            var result = await service.CriarAsync(empresaId, dto);

            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.Equal(clienteId, result.ClienteId);
            Assert.Equal(servicoId, result.ServicoId);
            Assert.Equal(inicio, result.DataHoraInicio);
            Assert.Equal(inicio.AddMinutes(30), result.DataHoraFim);
            Assert.Equal("Agendado", result.Status);
            Assert.Equal("Manual", result.Origem);
        }
    }

    [Fact]
    public async Task CriarAsync_Lanca_QuandoConflitoHorario()
    {
        var (db, empresaId, clienteId, servicoId) = await CreateDbComClienteServicoAsync("Agend_Create_Conflito");
        await using (db)
        {
            var inicio = DateTime.UtcNow.AddDays(1).Date.AddHours(10);
            db.Agendamentos.Add(new Agendamento
            {
                Id = Guid.NewGuid(),
                EmpresaId = empresaId,
                ClienteId = clienteId,
                ServicoId = servicoId,
                DataHoraInicio = inicio,
                DataHoraFim = inicio.AddMinutes(30),
                Status = StatusAgendamento.Agendado,
                Origem = OrigemAgendamento.Manual
            });
            await db.SaveChangesAsync();

            var service = new AgendamentoService(db, CreateMapper());
            var dto = new AgendamentoCreateDto
            {
                ClienteId = clienteId,
                ServicoId = servicoId,
                DataHoraInicio = inicio.AddMinutes(10),
                Origem = "Manual"
            };

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => service.CriarAsync(empresaId, dto));
            Assert.Contains("horário", ex.Message, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task ConfirmarAsync_RetornaFalse_QuandoNaoExiste()
    {
        var (db, empresaId, _, _) = await CreateDbComClienteServicoAsync("Agend_Confirm_NotFound");
        await using (db)
        {
            var service = new AgendamentoService(db, CreateMapper());
            var result = await service.ConfirmarAsync(empresaId, Guid.NewGuid());
            Assert.False(result);
        }
    }

    [Fact]
    public async Task ConfirmarAsync_AtualizaStatus_QuandoExiste()
    {
        var (db, empresaId, clienteId, servicoId) = await CreateDbComClienteServicoAsync("Agend_Confirm_Ok");
        await using (db)
        {
            var ag = new Agendamento
            {
                Id = Guid.NewGuid(),
                EmpresaId = empresaId,
                ClienteId = clienteId,
                ServicoId = servicoId,
                DataHoraInicio = DateTime.UtcNow.AddDays(1),
                DataHoraFim = DateTime.UtcNow.AddDays(1).AddMinutes(30),
                Status = StatusAgendamento.Agendado,
                Origem = OrigemAgendamento.Manual
            };
            db.Agendamentos.Add(ag);
            await db.SaveChangesAsync();

            var service = new AgendamentoService(db, CreateMapper());
            var result = await service.ConfirmarAsync(empresaId, ag.Id);

            Assert.True(result);
            await db.Entry(ag).ReloadAsync();
            Assert.Equal(StatusAgendamento.Confirmado, ag.Status);
        }
    }

    [Fact]
    public async Task CancelarAsync_RetornaFalse_QuandoNaoExiste()
    {
        var (db, empresaId, _, _) = await CreateDbComClienteServicoAsync("Agend_Cancel_NotFound");
        await using (db)
        {
            var service = new AgendamentoService(db, CreateMapper());
            var result = await service.CancelarAsync(empresaId, Guid.NewGuid());
            Assert.False(result);
        }
    }

    [Fact]
    public async Task CancelarAsync_AtualizaStatus_QuandoExiste()
    {
        var (db, empresaId, clienteId, servicoId) = await CreateDbComClienteServicoAsync("Agend_Cancel_Ok");
        await using (db)
        {
            var ag = new Agendamento
            {
                Id = Guid.NewGuid(),
                EmpresaId = empresaId,
                ClienteId = clienteId,
                ServicoId = servicoId,
                DataHoraInicio = DateTime.UtcNow.AddDays(1),
                DataHoraFim = DateTime.UtcNow.AddDays(1).AddMinutes(30),
                Status = StatusAgendamento.Agendado,
                Origem = OrigemAgendamento.Manual
            };
            db.Agendamentos.Add(ag);
            await db.SaveChangesAsync();

            var service = new AgendamentoService(db, CreateMapper());
            var result = await service.CancelarAsync(empresaId, ag.Id);

            Assert.True(result);
            await db.Entry(ag).ReloadAsync();
            Assert.Equal(StatusAgendamento.Cancelado, ag.Status);
        }
    }

    [Fact]
    public async Task MarcarFaltouAsync_RetornaFalse_QuandoNaoExiste()
    {
        var (db, empresaId, _, _) = await CreateDbComClienteServicoAsync("Agend_Faltou_NotFound");
        await using (db)
        {
            var service = new AgendamentoService(db, CreateMapper());
            var result = await service.MarcarFaltouAsync(empresaId, Guid.NewGuid());
            Assert.False(result);
        }
    }

    [Fact]
    public async Task MarcarConcluidoAsync_RetornaFalse_QuandoNaoExiste()
    {
        var (db, empresaId, _, _) = await CreateDbComClienteServicoAsync("Agend_Concluir_NotFound");
        await using (db)
        {
            var service = new AgendamentoService(db, CreateMapper());
            var result = await service.MarcarConcluidoAsync(empresaId, Guid.NewGuid());
            Assert.False(result);
        }
    }
}
