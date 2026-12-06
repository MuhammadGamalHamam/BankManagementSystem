using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class RiskProfile : BaseEntity
{
    public Guid CustomerId { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public decimal DailyWithdrawalLimit { get; set; }
    public decimal DailyTransferLimit { get; set; }
    public int Score { get; set; }
    public DateTime ReviewDate { get; set; }
}
