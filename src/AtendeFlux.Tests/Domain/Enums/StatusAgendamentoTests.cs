using AtendeFlux.Domain.Enums;
using Xunit;

namespace AtendeFlux.Tests.Domain.Enums;

public class StatusAgendamentoTests
{
    [Theory]
    [InlineData(StatusAgendamento.Agendado, 0)]
    [InlineData(StatusAgendamento.Confirmado, 1)]
    [InlineData(StatusAgendamento.Cancelado, 2)]
    [InlineData(StatusAgendamento.Faltou, 3)]
    [InlineData(StatusAgendamento.Concluido, 4)]
    public void Valores_Devem_Ser_Os_Esperados(StatusAgendamento status, int valorEsperado)
    {
        Assert.Equal(valorEsperado, (int)status);
    }

    [Fact]
    public void ToString_Retorna_Nome_Do_Enum()
    {
        Assert.Equal("Agendado", StatusAgendamento.Agendado.ToString());
        Assert.Equal("Confirmado", StatusAgendamento.Confirmado.ToString());
        Assert.Equal("Cancelado", StatusAgendamento.Cancelado.ToString());
        Assert.Equal("Faltou", StatusAgendamento.Faltou.ToString());
        Assert.Equal("Concluido", StatusAgendamento.Concluido.ToString());
    }
}
