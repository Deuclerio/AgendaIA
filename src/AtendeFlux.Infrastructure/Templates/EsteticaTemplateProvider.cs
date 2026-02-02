using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Infrastructure.Templates;

/// <summary>Template para segmento Estética: serviços e agenda típicos de clínica de estética.</summary>
internal sealed class EsteticaTemplateProvider : ISegmentoTemplateProvider
{
    public SegmentoEmpresa Segmento => SegmentoEmpresa.Estetica;

    public SegmentoTemplateData ObterTemplate() => new()
    {
        Segmento = SegmentoEmpresa.Estetica,
        Nome = "Estética",
        Descricao = "Clínica de estética: limpeza de pele, depilação, design de sobrancelhas, manicure e procedimentos faciais.",
        Icone = "bi-scissors",
        Servicos = new List<ItemServicoTemplate>
        {
            new() { Nome = "Limpeza de pele", DuracaoMinutos = 60, Valor = 150.00m },
            new() { Nome = "Design de sobrancelhas", DuracaoMinutos = 30, Valor = 45.00m },
            new() { Nome = "Depilação (área pequena)", DuracaoMinutos = 30, Valor = 35.00m },
            new() { Nome = "Depilação (área média)", DuracaoMinutos = 45, Valor = 55.00m },
            new() { Nome = "Manicure", DuracaoMinutos = 45, Valor = 40.00m },
            new() { Nome = "Pedicure", DuracaoMinutos = 60, Valor = 55.00m },
            new() { Nome = "Botox (avaliação)", DuracaoMinutos = 30, Valor = 0 },
            new() { Nome = "Peeling facial", DuracaoMinutos = 45, Valor = 180.00m }
        },
        Agenda = new AgendaTemplateConfig
        {
            HoraInicio = new TimeOnly(8, 0),
            HoraFim = new TimeOnly(19, 0),
            IntervaloMinutos = 30,
            DiasSemana = "1,2,3,4,5,6",
            PermiteEncaixe = true,
            MaxEncaixesPorDia = 4
        }
    };
}
