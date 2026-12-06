namespace BankManagementSystem.Application.Interfaces;

public interface IDataEncryptionService
{
    string Encrypt(string plainText);
    string Decrypt(string cipherText);
    string TryDecrypt(string value);
}
