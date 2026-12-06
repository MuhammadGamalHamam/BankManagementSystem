using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class AmlAlert : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid? AccountId { get; set; }
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public RiskLevel RiskLevel { get; set; }
    public AmlAlertStatus Status { get; set; }
    public DateTime DetectedDate { get; set; }
    public DateTime? ReviewedDate { get; set; }
}
