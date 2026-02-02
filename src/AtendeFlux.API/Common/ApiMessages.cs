namespace AtendeFlux.API.Common;

/// <summary>
/// Mensagens reutilizáveis da API. Use padrões (Registrado, Confirmado, etc.) para evitar repetição.
/// </summary>
public static class ApiMessages
{
    // ---- Padrões reutilizáveis (entidade + ação no passado) ----
    public static ApiMessageResponse Registrado(string entidade) => new($"{entidade} registrado.");
    public static ApiMessageResponse Confirmado(string entidade) => new($"{entidade} confirmado.");
    public static ApiMessageResponse Cancelado(string entidade) => new($"{entidade} cancelado.");
    public static ApiMessageResponse Concluido(string entidade) => new($"{entidade} concluído.");
    public static ApiMessageResponse Conectado(string entidade) => new($"{entidade} conectado.");
    public static ApiMessageResponse MarcadoComo(string status) => new($"Marcado como {status}.");

    /// <summary>Mensagem livre (ex.: ex.Message em BadRequest).</summary>
    public static ApiMessageResponse ComMensagem(string mensagem) => new(mensagem);

    // ---- Auth / validação (mensagens fixas) ----
    public static ApiMessageResponse EndpointObrigatorio => new("Endpoint é obrigatório.");
    public static ApiMessageResponse EmailOuSenhaInvalidos => new("Email ou senha inválidos.");
    public static ApiMessageResponse RefreshTokenInvalidoOuExpirado => new("Refresh token inválido ou expirado.");
    public static ApiMessageResponse SenhaAtualIncorreta => new("Senha atual incorreta.");
    public static ApiMessageResponse TokenInvalidoOuExpirado => new("Token inválido ou expirado.");
}
