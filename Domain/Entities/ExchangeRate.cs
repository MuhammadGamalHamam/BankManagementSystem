namespace BankManagementSystem.Domain.Entities;

public class ExchangeRate : BaseEntity
{
    public string CurrencyFrom { get; set; } = string.Empty;
    public string CurrencyTo { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public DateTime EffectiveDate { get; set; }
}
