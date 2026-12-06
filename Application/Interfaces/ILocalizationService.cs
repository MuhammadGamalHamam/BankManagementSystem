namespace BankManagementSystem.Application.Interfaces;

public interface ILocalizationService
{
    string CurrentLanguage { get; }
    string T(string key);
    void SetLanguage(string language);
}
