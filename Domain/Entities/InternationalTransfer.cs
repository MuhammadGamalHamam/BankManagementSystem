using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Domain.Entities;

public class InternationalTransfer : BaseEntity
{
    public Guid FromAccountId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string SwiftCode { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public Money Amount { get; set; } = Money.Zero("EGP");
    public decimal Fee { get; set; }
    public InternationalTransferStatus Status { get; set; }
    public DateTime TransferDate { get; set; }
}
