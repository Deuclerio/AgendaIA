using System.Security.Cryptography;
using System.Text;
using AtendeFlux.Application.Interfaces;
using AtendeFlux.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace AtendeFlux.Infrastructure.Services;

/// <summary>
/// Criptografia AES-256-CBC para dados sensíveis em repouso (LGPD). Implementação de <see cref="ISensitiveDataProtection"/>.
/// </summary>
public sealed class SensitiveDataProtectionService : ISensitiveDataProtection
{
    private const int AesKeySizeBytes = 32;
    private const int AesBlockSizeBytes = 16;
    private readonly byte[] _key;

    public SensitiveDataProtectionService(IOptions<EncryptionOptions> options)
    {
        var keyBase64 = (options.Value?.KeyBase64 ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(keyBase64) || keyBase64.Length < 32)
            throw new InvalidOperationException("Encryption:KeyBase64 deve ser uma chave base64 de pelo menos 32 caracteres (32 bytes).");

        try
        {
            _key = Convert.FromBase64String(keyBase64);
            if (_key.Length != AesKeySizeBytes)
                throw new InvalidOperationException($"Encryption:KeyBase64 deve ter {AesKeySizeBytes} bytes (AES-256).");
        }
        catch (FormatException)
        {
            throw new InvalidOperationException("Encryption:KeyBase64 inválido (não é base64).");
        }
    }

    /// <inheritdoc />
    public string? Encrypt(string? plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return null;

        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor();
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
        var result = new byte[aes.IV.Length + cipherBytes.Length];
        Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
        Buffer.BlockCopy(cipherBytes, 0, result, aes.IV.Length, cipherBytes.Length);
        return Convert.ToBase64String(result);
    }

    /// <inheritdoc />
    public string? Decrypt(string? cipherText)
    {
        if (string.IsNullOrEmpty(cipherText))
            return null;

        try
        {
            var fullBytes = Convert.FromBase64String(cipherText);
            if (fullBytes.Length < AesBlockSizeBytes + 1)
                return null;

            var iv = new byte[AesBlockSizeBytes];
            var cipher = new byte[fullBytes.Length - AesBlockSizeBytes];
            Buffer.BlockCopy(fullBytes, 0, iv, 0, AesBlockSizeBytes);
            Buffer.BlockCopy(fullBytes, AesBlockSizeBytes, cipher, 0, cipher.Length);

            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = iv;
            using var decryptor = aes.CreateDecryptor();
            var plainBytes = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);
            return Encoding.UTF8.GetString(plainBytes);
        }
        catch
        {
            return null;
        }
    }
}
