using System.Security.Cryptography;
using System.Text;
using BankManagementSystem.Application.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class DataEncryptionService : IDataEncryptionService
{
    private const string Passphrase = "BankManagementSystem-DataEncryption-Key-Change-In-Production";
    private static readonly byte[] Key = SHA256.HashData(Encoding.UTF8.GetBytes(Passphrase));

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
        {
            return plainText;
        }

        using Aes aes = Aes.Create();
        aes.Key = Key;
        aes.GenerateIV();
        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
        using ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
        byte[] combined = new byte[aes.IV.Length + cipherBytes.Length];
        Buffer.BlockCopy(aes.IV, 0, combined, 0, aes.IV.Length);
        Buffer.BlockCopy(cipherBytes, 0, combined, aes.IV.Length, cipherBytes.Length);
        return Convert.ToBase64String(combined);
    }

    public string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText))
        {
            return cipherText;
        }

        byte[] combined = Convert.FromBase64String(cipherText);
        if (combined.Length <= 16)
        {
            throw new FormatException("Invalid encrypted value.");
        }

        byte[] iv = new byte[16];
        Buffer.BlockCopy(combined, 0, iv, 0, 16);
        byte[] cipherBytes = new byte[combined.Length - 16];
        Buffer.BlockCopy(combined, 16, cipherBytes, 0, cipherBytes.Length);
        using Aes aes = Aes.Create();
        aes.Key = Key;
        aes.IV = iv;
        using ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
        return Encoding.UTF8.GetString(plainBytes);
    }

    public string TryDecrypt(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        try
        {
            return Decrypt(value);
        }
        catch (Exception ex) when (ex is FormatException or CryptographicException)
        {
            return value;
        }
    }
}
