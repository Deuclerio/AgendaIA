using AtendeFlux.Domain.Entities;
using AtendeFlux.Domain.Enums;
using AtendeFlux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AtendeFlux.Tests.Infrastructure;

public static class TestDbContextFactory
{
    public static AtendeFluxDbContext CreateInMemory(string databaseName = "TestDb")
    {
        var options = new DbContextOptionsBuilder<AtendeFluxDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var context = new AtendeFluxDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    public static async Task<AtendeFluxDbContext> CreateWithEmpresaUsuarioAsync(string databaseName = "TestDb")
    {
        var context = CreateInMemory(databaseName);
        var empresaId = Guid.NewGuid();
        var empresa = new Empresa
        {
            Id = empresaId,
            Nome = "Empresa Teste",
            Cnpj = empresaId.ToString("N")[..14],
            Plano = "Trial",
            DataCriacao = DateTime.UtcNow,
            TrialAte = DateTime.UtcNow.AddDays(30)
        };
        context.Empresas.Add(empresa);

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            EmpresaId = empresa.Id,
            Nome = "Usuario Teste",
            Email = "user@test.com",
            SenhaHash = BCrypt.Net.BCrypt.HashPassword("senha123"),
            Role = RoleUsuario.DonoEmpresa
        };
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        // Reload com Empresa para Include
        await context.Entry(usuario).Reference(u => u.Empresa).LoadAsync();
        return context;
    }
}
