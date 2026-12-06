using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class ConditionalScheduledPayment : BaseEntity
{
    public Guid? ScheduledPaymentId { get; set; }
    public Guid AccountId { get; set; }
    public string PayeeName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public ConditionalType ConditionType { get; set; }
    public decimal ConditionValue { get; set; }
    public DateTime NextRunDate { get; set; }
    public ConditionalPaymentStatus Status { get; set; }
    public DateTime? LastRunDate { get; set; }
    public string? LastRunResult { get; set; }
}
