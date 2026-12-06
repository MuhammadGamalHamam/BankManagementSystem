using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class ScheduledPayment : BaseEntity
{
    public Guid AccountId { get; set; }
    public Guid BeneficiaryId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public ScheduledPaymentStatus Status { get; set; }
    public string? Description { get; set; }
}
