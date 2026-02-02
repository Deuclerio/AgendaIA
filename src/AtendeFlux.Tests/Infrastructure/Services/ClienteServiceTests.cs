using AtendeFlux.Application.DTOs.Cliente;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Infrastructure.Data;
using AtendeFlux.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using AtendeFlux.Application.Mapping;
using Xunit;

namespace AtendeFlux.Tests.Infrastructure.Services;

public class ClienteServiceTests
{
    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<AtendeFluxMappingProfile>());
        return config.CreateMapper();
    }

    private static ISensitiveDataProtection CreateDataProtection() => new NoOpSensitiveDataProtection();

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
    public async Task ObterPorIdAsync_RetornaNull_QuandoClienteNaoExiste()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Cliente_Get_NotFound");
        await using (db)
        {
            var service = new ClienteService(db, CreateMapper(), CreateDataProtection());
            var result = await service.ObterPorIdAsync(empresaId, Guid.NewGuid());
            Assert.Null(result);
        }
    }

    [Fact]
    public async Task CriarAsync_RetornaClienteDto()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Cliente_Create_Ok");
        await using (db)
        {
            var service = new ClienteService(db, CreateMapper(), CreateDataProtection());
            var dto = new ClienteCreateDto { Nome = "João", Telefone = "11999999999", Email = "joao@test.com" };

            var result = await service.CriarAsync(empresaId, dto);

            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.Equal("João", result.Nome);
            Assert.Equal("11999999999", result.Telefone);
            Assert.Equal("joao@test.com", result.Email);
        }
    }

    [Fact]
    public async Task ListarAsync_RetornaListaOrdenadaPorNome()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Cliente_List_Ok");
        await using (db)
        {
            db.Clientes.AddRange(
                new Cliente { Id = Guid.NewGuid(), EmpresaId = empresaId, Nome = "Zebra" },
                new Cliente { Id = Guid.NewGuid(), EmpresaId = empresaId, Nome = "Ana" }
            );
            await db.SaveChangesAsync();

            var service = new ClienteService(db, CreateMapper(), CreateDataProtection());
            var list = await service.ListarAsync(empresaId);

            Assert.Equal(2, list.Count);
            Assert.Equal("Ana", list[0].Nome);
            Assert.Equal("Zebra", list[1].Nome);
        }
    }

    [Fact]
    public async Task AtualizarAsync_RetornaNull_QuandoClienteNaoExiste()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Cliente_Update_NotFound");
        await using (db)
        {
            var service = new ClienteService(db, CreateMapper(), CreateDataProtection());
            var result = await service.AtualizarAsync(empresaId, Guid.NewGuid(), new ClienteUpdateDto { Nome = "X", Telefone = null, Email = null });
            Assert.Null(result);
        }
    }

    [Fact]
    public async Task AtualizarAsync_AtualizaERetornaDto()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Cliente_Update_Ok");
        await using (db)
        {
            var cliente = new Cliente { Id = Guid.NewGuid(), EmpresaId = empresaId, Nome = "Antes" };
            db.Clientes.Add(cliente);
            await db.SaveChangesAsync();

            var service = new ClienteService(db, CreateMapper(), CreateDataProtection());
            var result = await service.AtualizarAsync(empresaId, cliente.Id, new ClienteUpdateDto { Nome = "Depois", Telefone = "11888887777", Email = "depois@test.com" });

            Assert.NotNull(result);
            Assert.Equal("Depois", result.Nome);
            Assert.Equal("11888887777", result.Telefone);
            Assert.Equal("depois@test.com", result.Email);
        }
    }

    [Fact]
    public async Task ExcluirAsync_RetornaFalse_QuandoClienteNaoExiste()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Cliente_Delete_NotFound");
        await using (db)
        {
            var service = new ClienteService(db, CreateMapper(), CreateDataProtection());
            var result = await service.ExcluirAsync(empresaId, Guid.NewGuid());
            Assert.False(result);
        }
    }

    [Fact]
    public async Task ExcluirAsync_RemoveERetornaTrue()
    {
        var (db, empresaId) = await CreateDbComEmpresaAsync("Cliente_Delete_Ok");
        await using (db)
        {
            var cliente = new Cliente { Id = Guid.NewGuid(), EmpresaId = empresaId, Nome = "Remover" };
            db.Clientes.Add(cliente);
            await db.SaveChangesAsync();

            var service = new ClienteService(db, CreateMapper(), CreateDataProtection());
            var result = await service.ExcluirAsync(empresaId, cliente.Id);

            Assert.True(result);
            var existe = await db.Clientes.AnyAsync(c => c.Id == cliente.Id);
            Assert.False(existe);
        }
    }
}
