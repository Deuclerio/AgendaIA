using AtendeFlux.Application.DTOs.Agendamento;
using AtendeFlux.Application.DTOs.Cliente;
using AtendeFlux.Application.DTOs.Integracoes;
using AtendeFlux.Application.DTOs.Juridico;
using AtendeFlux.Application.DTOs.Lgpd;
using AtendeFlux.Application.DTOs.Servico;
using AtendeFlux.Domain.Entities;
using AtendeFlux.Domain.Enums;
using AutoMapper;

namespace AtendeFlux.Application.Mapping;

public class AtendeFluxMappingProfile : Profile
{
    public AtendeFluxMappingProfile()
    {
        CreateMap<Cliente, ClienteDto>();
        CreateMap<ClienteCreateDto, Cliente>();
        CreateMap<ClienteUpdateDto, Cliente>().ForAllMembers(o => o.Condition((src, dest, val) => val != null));

        CreateMap<Servico, ServicoDto>();
        CreateMap<ServicoCreateDto, Servico>();
        CreateMap<ServicoUpdateDto, Servico>().ForAllMembers(o => o.Condition((src, dest, val) => val != null));

        CreateMap<Agendamento, AgendamentoDto>()
            .ForMember(d => d.ClienteNome, o => o.MapFrom(s => s.Cliente.Nome))
            .ForMember(d => d.ServicoNome, o => o.MapFrom(s => s.Servico.Nome))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.Origem, o => o.MapFrom(s => s.Origem.ToString()));
        CreateMap<AgendamentoCreateDto, Agendamento>()
            .ForMember(d => d.Origem, o => o.MapFrom(s => Enum.Parse<OrigemAgendamento>(s.Origem)));

        CreateMap<IntegracaoCalendario, IntegracaoCalendarioDto>()
            .ForMember(d => d.ProvedorNome, o => o.MapFrom(s => s.Provedor.ToString()))
            .ForMember(d => d.Conectado, o => o.MapFrom(s => !string.IsNullOrEmpty(s.AccessToken)));
        CreateMap<IntegracaoProntuario, IntegracaoProntuarioDto>()
            .ForMember(d => d.ProvedorNome, o => o.MapFrom(s => s.Provedor.ToString()))
            .ForMember(d => d.Conectado, o => o.MapFrom(s => !string.IsNullOrEmpty(s.ApiKey)));
        CreateMap<IntegracaoContabilidade, IntegracaoContabilidadeDto>()
            .ForMember(d => d.ProvedorNome, o => o.MapFrom(s => s.Provedor.ToString()))
            .ForMember(d => d.Conectado, o => o.MapFrom(s => !string.IsNullOrEmpty(s.ApiKey)));

        CreateMap<Consentimento, ConsentimentoRegistradoDto>();
        CreateMap<BaseTratamento, BaseTratamentoDto>();
        CreateMap<SolicitacaoExclusao, SolicitacaoExclusaoDto>();
        CreateMap<TermoUso, TermoUsoDto>();
        CreateMap<TermoUso, TermoUsoResumoDto>();
        CreateMap<PoliticaPrivacidade, PoliticaPrivacidadeDto>();
        CreateMap<PoliticaPrivacidade, PoliticaPrivacidadeResumoDto>();
        CreateMap<ConsentimentoWhatsApp, ConsentimentoWhatsAppRegistradoDto>();
    }
}
