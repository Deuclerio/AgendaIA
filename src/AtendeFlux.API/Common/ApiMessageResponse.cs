namespace AtendeFlux.API.Common;

/// <summary>
/// Resposta padronizada da API com uma única mensagem (serializa como "message" em JSON).
/// </summary>
public record ApiMessageResponse(string Message);
