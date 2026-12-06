using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class FundTransaction : BaseEntity
{
    public Guid FundHoldingId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid FundId { get; set; }
    public FundTransactionType Type { get; set; }
    public decimal Units { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public FundTransactionStatus Status { get; set; }
}
