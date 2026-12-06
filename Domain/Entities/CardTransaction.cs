using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class CardTransaction : BaseEntity
{
    public Guid CardId { get; set; }
    public string MerchantName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
    public CardTransactionStatus Status { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTime? RefundedDate { get; set; }
}
