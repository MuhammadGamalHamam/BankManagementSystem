using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class InterestAccrual : BaseEntity
{
    public Guid AccountId { get; set; }
    public string Period { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public decimal Amount { get; set; }
    public DateTime PostedAt { get; set; }
    public AccrualFrequency AccrualFrequency { get; set; }
    public decimal CompoundedAmount { get; set; }
}
