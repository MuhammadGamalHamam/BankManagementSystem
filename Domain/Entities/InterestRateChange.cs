using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class InterestRateChange : BaseEntity
{
    public InterestRateChangeType RateType { get; set; }
    public decimal OldRate { get; set; }
    public decimal NewRate { get; set; }
    public DateTime EffectiveDate { get; set; }
    public Guid ChangedBy { get; set; }
    public string Reason { get; set; } = string.Empty;
}
