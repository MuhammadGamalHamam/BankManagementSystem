using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Domain.Entities;

public class WireTransfer : BaseEntity
{
    public Guid FromAccountId { get; set; }
    public Guid ToAccountId { get; set; }
    public Money Amount { get; set; } = Money.Zero("EGP");
    public decimal Fee { get; set; }
    public string Reference { get; set; } = string.Empty;
    public WireTransferStatus Status { get; set; }
    public DateTime TransferDate { get; set; }
    public DateTime ValueDate { get; set; }
}
