using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class EWalletTransaction : BaseEntity
{
    public Guid WalletId { get; set; }
    public EWalletTransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
}
