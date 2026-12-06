using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class AccountFreeze : BaseEntity
{
    public Guid AccountId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public Guid FrozenBy { get; set; }
    public DateTime FrozenDate { get; set; }
    public DateTime? ReleasedDate { get; set; }
    public AccountFreezeStatus Status { get; set; }
}
