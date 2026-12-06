
namespace BankManagementSystem.Domain.Entities;

public class TermDepositRateTier : BaseEntity
{
    public decimal MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public int MinTermMonths { get; set; }
    public int? MaxTermMonths { get; set; }
    public decimal InterestRate { get; set; }
    public bool IsActive { get; set; }
}
