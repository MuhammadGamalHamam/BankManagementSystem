using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class FraudRule : BaseEntity
{
    public string RuleCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public FraudRuleType RuleType { get; set; }
    public decimal ThresholdValue { get; set; }
    public int RiskScore { get; set; }
    public bool IsActive { get; set; }
    public FraudRuleAction Action { get; set; }
}
