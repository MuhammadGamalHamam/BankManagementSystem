using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class FraudAlert : BaseEntity
{
    public Guid AccountId { get; set; }
    public FraudAlertType AlertType { get; set; }
    public int RiskScore { get; set; }
    public string Description { get; set; } = string.Empty;
    public FraudAlertStatus Status { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ResolvedDate { get; set; }
}
