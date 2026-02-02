namespace AtendeFlux.Infrastructure.Constants;

/// <summary>
/// Constantes de infraestrutura (configuração, mensagens de erro). Elimina strings mágicas (Clean Code).
/// </summary>
public static class InfrastructureConstants
{
    public static class MensagensErro
    {
        public const string ConnectionStringNaoConfigurada = "ConnectionString 'DefaultConnection' não configurada.";
        public const string JwtNaoConfigurado = "JWT não configurado.";
        public const string FormatoPayloadWebhookNaoReconhecido = "Formato de payload não reconhecido.";
    }
}
