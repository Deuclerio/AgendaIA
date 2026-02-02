namespace AtendeFlux.Application.Interfaces;

/// <summary>
/// Abstração para criptografia de dados sensíveis (LGPD). Permite trocar implementação sem alterar consumidores (DIP, Strategy).
/// </summary>
public interface ISensitiveDataProtection
{
    /// <summary>Criptografa texto para armazenamento at rest.</summary>
    /// <param name="plainText">Texto em claro (ex.: CPF, telefone).</param>
    /// <returns>Texto criptografado (ex.: Base64) ou null se entrada for null/empty.</returns>
    string? Encrypt(string? plainText);

    /// <summary>Descriptografa texto armazenado.</summary>
    /// <param name="cipherText">Texto criptografado.</param>
    /// <returns>Texto em claro ou null se entrada for null/empty ou descriptografia falhar.</returns>
    string? Decrypt(string? cipherText);
}
