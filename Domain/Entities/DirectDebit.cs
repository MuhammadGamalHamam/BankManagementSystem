using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Domain.Entities;

public class DirectDebit : BaseEntity
{
    public Guid AccountId { get; set; }
    public Guid CustomerId { get; set; }
    public string PayeeName { get; set; } = string.Empty;
    public Money Amount { get; set; } = Money.Zero("EGP");
    public DirectDebitFrequency Frequency { get; set; }
    public DateTime NextDebitDate { get; set; }
    public DirectDebitStatus Status { get; set; }
    public DateTime CreatedDate { get; set; }
}
