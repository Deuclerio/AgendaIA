using AtendeFlux.Application.DTOs.Servico;
using AtendeFlux.Application.Mapping;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Infrastructure.Data;
using AtendeFlux.Infrastructure.Services;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AtendeFlux.Tests.Infrastructure.Services;

public class ServicoServiceTests
{
    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<AtendeFluxMappingProfile>());
        return config.CreateMapper();
    }

    private static async Task<(AtendeFluxDbContext Db, Guid EmpresaId)> CreateDbComEmpresaAsync(string dbName)
    {
        var db = TestDbContextFactory.CreateInMemory(dbName);
        var empresa = new Empresa
        {
            Id = Guid.NewGuid(),
            Nome = "E",
            Cnpj = Guid.NewGuid().ToString("N")[..14],
            DataCriacao = DateTime.UtcNow,
            TrialAte = DateTime.UtcNow.AddDays(30)
        };
        db.Empresas.Add(empresa);
        await db.SaveChangesAsync();
        return (db, empresa.Id);
    }

    [Fact]
    public async Task ObterPorIdAsync_RetornaNull_QuandoServicoNaoExiste()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Servico_Get_NotFound");
        await using (db)
        {
            var service = new ServicoService(db, CreateMapper());
            var result = await service.ObterPorIdAsync(empresaId, Guid.NewGuid());
            Assert.Null(result);
        }
    }

    [Fact]
    public async Task CriarAsync_RetornaServicoDto()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Servico_Create_Ok");
        await using (db)
        {
            var service = new ServicoService(db, CreateMapper());
            var dto = new ServicoCreateDto { Nome = "Corte", DuracaoMinutos = 30, Valor = 50.00m };

            var result = await service.CriarAsync(empresaId, dto);

            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.Equal("Corte", result.Nome);
            Assert.Equal(30, result.DuracaoMinutos);
            Assert.Equal(50.00m, result.Valor);
        }
    }

    [Fact]
    public async Task ListarAsync_RetornaListaOrdenadaPorNome()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Servico_List_Ok");
        await using (db)
        {
            db.Servicos.AddRange(
                new Servico { Id = Guid.NewGuid(), EmpresaId = empresaId, Nome = "Barba", DuracaoMinutos = 15, Valor = 20 },
                new Servico { Id = Guid.NewGuid(), EmpresaId = empresaId, Nome = "Corte", DuracaoMinutos = 30, Valor = 50 }
            );
            await db.SaveChangesAsync();

            var service = new ServicoService(db, CreateMapper());
            var list = await service.ListarAsync(empresaId);

            Assert.Equal(2, list.Count);
            Assert.Equal("Barba", list[0].Nome);
            Assert.Equal("Corte", list[1].Nome);
        }
    }

    [Fact]
    public async Task AtualizarAsync_RetornaNull_QuandoServicoNaoExiste()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Servico_Update_NotFound");
        await using (db)
        {
            var service = new ServicoService(db, CreateMapper());
            var result = await service.AtualizarAsync(empresaId, Guid.NewGuid(), new ServicoUpdateDto { Nome = "X", DuracaoMinutos = 30, Valor = 0 });
            Assert.Null(result);
        }
    }

    [Fact]
    public async Task AtualizarAsync_AtualizaERetornaDto()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Servico_Update_Ok");
        await using (db)
        {
            var servico = new Servico { Id = Guid.NewGuid(), EmpresaId = empresaId, Nome = "Antes", DuracaoMinutos = 30, Valor = 50 };
            db.Servicos.Add(servico);
            await db.SaveChangesAsync();

            var service = new ServicoService(db, CreateMapper());
            var result = await service.AtualizarAsync(empresaId, servico.Id, new ServicoUpdateDto { Nome = "Depois", DuracaoMinutos = 60, Valor = 100 });

            Assert.NotNull(result);
            Assert.Equal("Depois", result.Nome);
            Assert.Equal(60, result.DuracaoMinutos);
            Assert.Equal(100, result.Valor);
        }
    }

    [Fact]
    public async Task ExcluirAsync_RetornaFalse_QuandoServicoNaoExiste()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Servico_Delete_NotFound");
        await using (db)
        {
            var service = new ServicoService(db, CreateMapper());
            var result = await service.ExcluirAsync(empresaId, Guid.NewGuid());
            Assert.False(result);
        }
    }

    [Fact]
    public async Task ExcluirAsync_RemoveERetornaTrue()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Servico_Delete_Ok");
        await using (db)
        {
            var servico = new Servico { Id = Guid.NewGuid(), EmpresaId = empresaId, Nome = "Remover", DuracaoMinutos = 30, Valor = 0 };
            db.Servicos.Add(servico);
            await db.SaveChangesAsync();

            var service = new ServicoService(db, CreateMapper());
            var result = await service.ExcluirAsync(empresaId, servico.Id);

            Assert.True(result);
            var existe = await db.Servicos.AnyAsync(s => s.Id == servico.Id);
            Assert.False(existe);
        }
    }
}
