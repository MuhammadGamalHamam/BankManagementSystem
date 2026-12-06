using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class OverdraftFacility : BaseEntity
{
    public Guid AccountId { get; set; }
    public decimal LimitAmount { get; set; }
    public decimal InterestRate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public OverdraftFacilityStatus Status { get; set; }
}
