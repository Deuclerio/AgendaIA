using AtendeFlux.Domain.Enums;
using Xunit;

namespace AtendeFlux.Tests.Domain.Enums;

public class RoleUsuarioTests
{
    [Theory]
    [InlineData(RoleUsuario.AdminSistema, 0)]
    [InlineData(RoleUsuario.DonoEmpresa, 1)]
    [InlineData(RoleUsuario.Funcionario, 2)]
    public void Valores_Devem_Ser_Os_Esperados(RoleUsuario role, int valorEsperado)
    {
        Assert.Equal(valorEsperado, (int)role);
    }

    [Fact]
    public void ToString_Retorna_Nome_Do_Enum()
    {
        Assert.Equal("AdminSistema", RoleUsuario.AdminSistema.ToString());
        Assert.Equal("DonoEmpresa", RoleUsuario.DonoEmpresa.ToString());
        Assert.Equal("Funcionario", RoleUsuario.Funcionario.ToString());
    }
}
