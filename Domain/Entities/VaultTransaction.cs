using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class VaultTransaction : BaseEntity
{
    public Guid BranchId { get; set; }
    public VaultTransactionType TransactionType { get; set; }
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Reference { get; set; }
}
