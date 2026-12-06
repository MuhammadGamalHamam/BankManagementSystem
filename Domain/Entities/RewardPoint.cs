using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class RewardPoint : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid? CreditCardId { get; set; }
    public int Points { get; set; }
    public string Source { get; set; } = string.Empty;
    public DateTime EarnedDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public RewardPointStatus Status { get; set; }
}
