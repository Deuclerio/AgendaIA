using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Infrastructure.Templates;

/// <summary>Template para segmento Clínica: consultas, exames e procedimentos clínicos.</summary>
internal sealed class ClinicaTemplateProvider : ISegmentoTemplateProvider
{
    public SegmentoEmpresa Segmento => SegmentoEmpresa.Clinica;

    public SegmentoTemplateData ObterTemplate() => new()
    {
        Segmento = SegmentoEmpresa.Clinica,
        Nome = "Clínica",
        Descricao = "Clínica médica ou multidisciplinar: consultas, retornos, exames e procedimentos ambulatoriais.",
        Icone = "bi-heart-pulse",
        Servicos = new List<ItemServicoTemplate>
        {
            new() { Nome = "Consulta (primeira vez)", DuracaoMinutos = 30, Valor = 200.00m },
            new() { Nome = "Consulta (retorno)", DuracaoMinutos = 15, Valor = 100.00m },
            new() { Nome = "Avaliação inicial", DuracaoMinutos = 45, Valor = 250.00m },
            new() { Nome = "Exame físico", DuracaoMinutos = 20, Valor = 80.00m },
            new() { Nome = "Curativo simples", DuracaoMinutos = 15, Valor = 50.00m },
            new() { Nome = "Eletrocardiograma", DuracaoMinutos = 20, Valor = 60.00m },
            new() { Nome = "Aferição de pressão e glicemia", DuracaoMinutos = 10, Valor = 25.00m },
            new() { Nome = "Procedimento ambulatorial", DuracaoMinutos = 30, Valor = 150.00m }
        },
        Agenda = new AgendaTemplateConfig
        {
            HoraInicio = new TimeOnly(7, 30),
            HoraFim = new TimeOnly(18, 0),
            IntervaloMinutos = 15,
            DiasSemana = "1,2,3,4,5",
            PermiteEncaixe = true,
            MaxEncaixesPorDia = 5
        }
    };
}
