namespace CoachForge.Infrastructure.Security;

/// <summary>
/// Contract for column-level encryption of PII fields (Constitution
/// §Compliance: field-level encryption). Default implementation uses
/// <c>pgcrypto</c> with a key fetched from Azure Key Vault at startup.
/// </summary>
public interface IColumnEncryptor
{
    /// <summary>Encrypt a plaintext PII value. Returns base64 ciphertext.</summary>
    string Encrypt(string plaintext);

    /// <summary>Decrypt a base64 ciphertext back to plaintext.</summary>
    string Decrypt(string ciphertext);
}
