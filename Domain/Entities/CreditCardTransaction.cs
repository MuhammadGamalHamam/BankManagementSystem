using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class CreditCardTransaction : BaseEntity
{
    public Guid CreditCardId { get; set; }
    public string MerchantName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public CreditCardTransactionType Type { get; set; }
    public CreditCardTransactionStatus Status { get; set; }
}
