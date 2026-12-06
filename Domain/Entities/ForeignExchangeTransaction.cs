namespace BankManagementSystem.Domain.Entities;

public class ForeignExchangeTransaction : BaseEntity
{
    public Guid AccountId { get; set; }
    public string FromCurrency { get; set; } = string.Empty;
    public string ToCurrency { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public decimal Amount { get; set; }
    public decimal ConvertedAmount { get; set; }
    public DateTime TransactionDate { get; set; }
}
