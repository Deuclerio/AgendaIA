using System.ComponentModel;

namespace AtendeFlux.API.Constants;

/// <summary>
/// Títulos de página usados no layout (ViewData["Title"]).
/// Texto de exibição obtido via <see cref="PageTitleExtensions.GetDisplayName"/>.
/// </summary>
public enum PageTitle
{
    [Description("Login")]
    Login,

    [Description("Dashboard")]
    Dashboard,

    [Description("Clientes")]
    Clientes,

    [Description("Serviços")]
    Servicos,

    [Description("Agendamentos")]
    Agendamentos,

    [Description("Templates por segmento")]
    TemplatesPorSegmento,

    [Description("Integrações")]
    Integracoes,

    [Description("Termos de Uso")]
    TermosDeUso,

    [Description("Política de Privacidade")]
    PoliticaDePrivacidade,

    [Description("LGPD - Informações sobre tratamento de dados")]
    Lgpd,

    [Description("Consentimento para comunicação via WhatsApp")]
    ConsentimentoWhatsApp,

    [Description("Financeiro")]
    Financeiro,

    [Description("Relatórios")]
    Relatorios,

    [Description("Encaixes")]
    Encaixes,

    [Description("Perfil da empresa")]
    Perfil,

    [Description("Configurações")]
    Configuracoes,

    [Description("Criar conta")]
    Cadastro,

    [Description("Esqueci minha senha")]
    EsqueciSenha,

    [Description("Redefinir senha")]
    RedefinirSenha,

    [Description("Alterar senha")]
    AlterarSenha,

    [Description("Solicitações de cadastro")]
    SolicitacoesCadastro,
}
