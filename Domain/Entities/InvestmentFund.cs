using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class InvestmentFund : BaseEntity
{
    public string FundCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public FundRiskLevel RiskLevel { get; set; }
    public decimal UnitPrice { get; set; }
    public string Currency { get; set; } = string.Empty;
    public FundStatus Status { get; set; }
}
