using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class Fee : BaseEntity
{
    public Guid AccountId { get; set; }
    public FeeType FeeType { get; set; }
    public decimal Amount { get; set; }
    public DateTime FeeDate { get; set; }
    public string Description { get; set; } = string.Empty;
}
