using AtendeFlux.Application.Interfaces;

namespace AtendeFlux.Infrastructure.Services;

/// <summary>
/// Implementação que não criptografa (passthrough). Usada quando Encryption:KeyBase64 não está configurado (ex.: desenvolvimento).
/// </summary>
public sealed class NoOpSensitiveDataProtection : ISensitiveDataProtection
{
    public string? Encrypt(string? plainText) => plainText;
    public string? Decrypt(string? cipherText) => cipherText;
}
