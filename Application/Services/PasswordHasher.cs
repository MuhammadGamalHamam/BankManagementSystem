using System.Security.Cryptography;
using System.Text;

namespace BankManagementSystem.Application.Services;

public static class PasswordHasher
{
    public const int Iterations = 600000;
    public const int SaltSize = 32;
    public const int HashSize = 32;

    public static string HashPassword(string password)
    {
        ArgumentNullException.ThrowIfNull(password);
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        return BuildStored(password, salt, Iterations);
    }

    public static string HashPasswordWithSeedSalt(string password, string username)
    {
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(username);
        byte[] seedMaterial = SHA256.HashData(Encoding.UTF8.GetBytes("BankSystem-Seed:" + username));
        byte[] salt = seedMaterial.Take(SaltSize).ToArray();
        return BuildStored(password, salt, Iterations);
    }

    public static bool VerifyPassword(string password, string stored)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored))
        {
            return false;
        }
        try
        {
            string[] parts = stored.Split('$');
            if (parts.Length != 4)
            {
                return false;
            }
            if (!string.Equals(parts[0], "PBKDF2-SHA256", StringComparison.Ordinal))
            {
                return false;
            }
            if (!int.TryParse(parts[1], out int iterations) || iterations <= 0)
            {
                return false;
            }
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expectedHash = Convert.FromBase64String(parts[3]);
            if (salt.Length != SaltSize || expectedHash.Length != HashSize)
            {
                return false;
            }
            byte[] actualHash = DeriveHash(password, salt, iterations);
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException or CryptographicException)
        {
            return false;
        }
    }

    private static byte[] DeriveHash(string password, byte[] salt, int iterations)
    {
        return Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, HashSize);
    }

    private static string BuildStored(string password, byte[] salt, int iterations)
    {
        byte[] hash = DeriveHash(password, salt, iterations);
        return "PBKDF2-SHA256$" + iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
    }
}
