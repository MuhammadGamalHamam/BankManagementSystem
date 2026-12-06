using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class ATM : BaseEntity
{
    public Guid BranchId { get; set; }
    public string Location { get; set; } = string.Empty;
    public ATMStatus Status { get; set; }
    public decimal CashAvailable { get; set; }
}
