namespace AtendeFlux.Infrastructure.Options;

/// <summary>
/// Opções para criptografia de dados sensíveis (LGPD). Chave deve vir de variável de ambiente ou Key Vault.
/// </summary>
public class EncryptionOptions
{
    public const string SectionName = "Encryption";

    /// <summary>Chave base64 (32 bytes para AES-256). Ex.: gerar com Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).</summary>
    public string KeyBase64 { get; set; } = string.Empty;
}
