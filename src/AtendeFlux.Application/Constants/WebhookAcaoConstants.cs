namespace AtendeFlux.Application.Constants;

/// <summary>
/// Ações retornadas pelo processamento do webhook WhatsApp. Substitui strings mágicas (Clean Code, DRY).
/// </summary>
public static class WebhookAcaoConstants
{
    public const string Confirmado = "Confirmado";
    public const string ConfirmacaoFalhou = "ConfirmacaoFalhou";
    public const string Cancelado = "Cancelado";
    public const string CancelamentoFalhou = "CancelamentoFalhou";
    public const string OfertaEncaixeAceita = "OfertaEncaixeAceita";
    public const string EncaixeJaOcupado = "EncaixeJaOcupado";
    public const string ReagendamentoSolicitado = "ReagendamentoSolicitado";
    public const string AgendamentoNaoEncontrado = "AgendamentoNaoEncontrado";
}
