using AtendeFlux.Domain.Enums;

namespace AtendeFlux.Infrastructure.Templates;

/// <summary>Template para segmento Consultório: psicologia, nutrição, fisioterapia, etc.</summary>
internal sealed class ConsultorioTemplateProvider : ISegmentoTemplateProvider
{
    public SegmentoEmpresa Segmento => SegmentoEmpresa.Consultorio;

    public SegmentoTemplateData ObterTemplate() => new()
    {
        Segmento = SegmentoEmpresa.Consultorio,
        Nome = "Consultório",
        Descricao = "Consultório de psicologia, nutrição, fisioterapia ou outras especialidades com sessões por hora.",
        Icone = "bi-briefcase",
        Servicos = new List<ItemServicoTemplate>
        {
            new() { Nome = "Sessão individual (50 min)", DuracaoMinutos = 50, Valor = 180.00m },
            new() { Nome = "Sessão individual (1h)", DuracaoMinutos = 60, Valor = 200.00m },
            new() { Nome = "Avaliação inicial", DuracaoMinutos = 60, Valor = 220.00m },
            new() { Nome = "Retorno / acompanhamento", DuracaoMinutos = 30, Valor = 100.00m },
            new() { Nome = "Consulta nutricional", DuracaoMinutos = 45, Valor = 150.00m },
            new() { Nome = "Sessão de fisioterapia", DuracaoMinutos = 45, Valor = 120.00m },
            new() { Nome = "Atendimento em grupo", DuracaoMinutos = 90, Valor = 80.00m }
        },
        Agenda = new AgendaTemplateConfig
        {
            HoraInicio = new TimeOnly(8, 0),
            HoraFim = new TimeOnly(20, 0),
            IntervaloMinutos = 30,
            DiasSemana = "1,2,3,4,5,6",
            PermiteEncaixe = false,
            MaxEncaixesPorDia = 0
        }
    };
}
