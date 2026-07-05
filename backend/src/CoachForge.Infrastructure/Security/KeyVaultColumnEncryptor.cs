using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Logging;

namespace CoachForge.Infrastructure.Security;

/// <summary>
/// Default <see cref="IColumnEncryptor"/> implementation. Fetches a
/// symmetric key from Azure Key Vault at startup and uses AES-GCM
/// for encryption. Key rotation: re-fetch on a timer or via T121
/// (ColumnEncryptorRotationTests).
/// </summary>
public sealed class KeyVaultColumnEncryptor : IColumnEncryptor
{
    private const string SecretName = "pii-column-encryption-key";
    private readonly byte[] _key;
    private readonly ILogger<KeyVaultColumnEncryptor> _logger;

    public KeyVaultColumnEncryptor(string keyVaultUri, ILogger<KeyVaultColumnEncryptor> logger)
    {
        _logger = logger;
        var client = new SecretClient(new Uri(keyVaultUri), new DefaultAzureCredential());
        var secret = client.GetSecret(SecretName).Value;
        _key = Convert.FromBase64String(secret.Value);
        if (_key.Length != 32)
        {
            throw new InvalidOperationException(
                $"PII encryption key must be 32 bytes (AES-256). Got {_key.Length}.");
        }
        _logger.LogInformation("PII column encryption key loaded from {Uri}", keyVaultUri);
    }

    public string Encrypt(string plaintext)
    {
        if (string.IsNullOrEmpty(plaintext)) return string.Empty;
        var nonce = new byte[12];
        System.Security.Cryptography.RandomNumberGenerator.Fill(nonce);
        var bytes = System.Text.Encoding.UTF8.GetBytes(plaintext);
        var ciphertext = new byte[bytes.Length];
        var tag = new byte[16];

        using var aes = new System.Security.Cryptography.AesGcm(_key, 16);
        aes.Encrypt(nonce, bytes, ciphertext, tag);

        var combined = new byte[nonce.Length + ciphertext.Length + tag.Length];
        Buffer.BlockCopy(nonce, 0, combined, 0, nonce.Length);
        Buffer.BlockCopy(ciphertext, 0, combined, nonce.Length, ciphertext.Length);
        Buffer.BlockCopy(tag, 0, combined, nonce.Length + ciphertext.Length, tag.Length);
        return Convert.ToBase64String(combined);
    }

    public string Decrypt(string ciphertext)
    {
        if (string.IsNullOrEmpty(ciphertext)) return string.Empty;
        var combined = Convert.FromBase64String(ciphertext);
        var nonce = new byte[12];
        var tag = new byte[16];
        var body = new byte[combined.Length - nonce.Length - tag.Length];
        Buffer.BlockCopy(combined, 0, nonce, 0, nonce.Length);
        Buffer.BlockCopy(combined, nonce.Length, body, 0, body.Length);
        Buffer.BlockCopy(combined, nonce.Length + body.Length, tag, 0, tag.Length);

        var plaintext = new byte[body.Length];
        using var aes = new System.Security.Cryptography.AesGcm(_key, 16);
        aes.Decrypt(nonce, body, tag, plaintext);
        return System.Text.Encoding.UTF8.GetString(plaintext);
    }
}
