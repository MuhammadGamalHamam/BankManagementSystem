using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Domain.Entities;

public class Transfer : BaseEntity
{
    public Guid FromAccountId { get; set; }
    public Guid ToAccountId { get; set; }
    public Money Amount { get; set; } = Money.Zero("EGP");
    public TransferStatus Status { get; set; }
    public DateTime TransferDate { get; set; }
    public string Reference { get; set; } = string.Empty;
}
