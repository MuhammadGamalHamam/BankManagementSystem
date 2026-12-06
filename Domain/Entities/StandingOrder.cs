using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class StandingOrder : BaseEntity
{
    public Guid AccountId { get; set; }
    public Guid BeneficiaryId { get; set; }
    public decimal Amount { get; set; }
    public StandingOrderFrequency Frequency { get; set; }
    public DateTime NextRunDate { get; set; }
    public bool IsActive { get; set; } = true;
}
