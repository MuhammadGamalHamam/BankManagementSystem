using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Domain.Entities;

public class Transaction : BaseEntity
{
    public Guid AccountId { get; set; }
    public TransactionType TransactionType { get; set; }
    public Money Amount { get; set; } = Money.Zero("EGP");
    public Money BalanceAfter { get; set; } = Money.Zero("EGP");
    public string Reference { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
}
