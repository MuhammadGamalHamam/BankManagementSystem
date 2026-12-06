using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class CardDispute : BaseEntity
{
    public Guid CardId { get; set; }
    public Guid? TransactionId { get; set; }
    public decimal Amount { get; set; }
    public DisputeReason Reason { get; set; }
    public DisputeStatus Status { get; set; }
    public DateTime FiledAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}
