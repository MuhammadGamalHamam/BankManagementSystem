using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class JointAccount : BaseEntity
{
    public Guid AccountId { get; set; }
    public Guid CustomerId { get; set; }
    public Relationship Relationship { get; set; }
    public bool CanWithdraw { get; set; }
    public DateTime AddedAt { get; set; }
}
