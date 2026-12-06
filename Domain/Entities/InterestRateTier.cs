using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class InterestRateTier : BaseEntity
{
    public AccountType AccountType { get; set; }
    public decimal MinBalance { get; set; }
    public decimal? MaxBalance { get; set; }
    public decimal Rate { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public bool IsActive { get; set; }
}
