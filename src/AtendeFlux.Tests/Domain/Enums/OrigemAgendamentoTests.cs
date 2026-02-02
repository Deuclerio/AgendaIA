using AtendeFlux.Domain.Enums;
using Xunit;

namespace AtendeFlux.Tests.Domain.Enums;

public class OrigemAgendamentoTests
{
    [Theory]
    [InlineData(OrigemAgendamento.Manual, 0)]
    [InlineData(OrigemAgendamento.WhatsApp, 1)]
    public void Valores_Devem_Ser_Os_Esperados(OrigemAgendamento origem, int valorEsperado)
    {
        Assert.Equal(valorEsperado, (int)origem);
    }

    [Fact]
    public void ToString_Retorna_Nome_Do_Enum()
    {
        Assert.Equal("Manual", OrigemAgendamento.Manual.ToString());
        Assert.Equal("WhatsApp", OrigemAgendamento.WhatsApp.ToString());
    }
}
