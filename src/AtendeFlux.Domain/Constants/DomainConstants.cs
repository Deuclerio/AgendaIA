namespace AtendeFlux.Domain.Constants;

/// <summary>
/// Mensagens e constantes do domínio. Centraliza textos para exceções e regras de negócio (DRY, Clean Code).
/// </summary>
public static class DomainConstants
{
    public static class MensagensErro
    {
        public const string ServicoNaoEncontrado = "Serviço não encontrado.";
        public const string ClienteNaoEncontrado = "Cliente não encontrado.";
        public const string ConflitoHorarioAgendamento = "Já existe agendamento neste horário.";
        public const string EmpresaNaoIdentificadaWebhook = "Empresa não identificada para o webhook.";
        /// <summary>Resposta quando a empresa está bloqueada por inadimplência.</summary>
        public const string EmpresaBloqueadaPorPagamento = "Acesso bloqueado por inadimplência. Regularize seu pagamento para continuar.";
    }

    /// <summary>Quantidade máxima de itens da fila de encaixe a considerar ao oferecer vaga.</summary>
    public const int ReencaixeFilaMaxItens = 10;

    /// <summary>Quantidade padrão de slots a sugerir no reagendamento via WhatsApp.</summary>
    public const int ReagendamentoSlotsSugeridosPadrao = 5;

    /// <summary>Nome da empresa "sistema" onde ficam usuários AdminSistema. Excluída da listagem de tenants no painel admin.</summary>
    public const string NomeEmpresaSistema = "AtendeFlux Sistema";
}
