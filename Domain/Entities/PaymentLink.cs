using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;

namespace BankManagementSystem.Domain.Entities;

public class PaymentLink : BaseEntity
{
    public Guid AccountId { get; set; }
    public decimal Amount { get; set; }
    public string Title { get; set; } = string.Empty;
    public string LinkCode { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public PaymentLinkStatus Status { get; set; }
    public DateTime? PaidDate { get; set; }

    public void MarkPaid()
    {
        if (Status != PaymentLinkStatus.Active)
        {
            throw new ValidationException("Only an active payment link can be paid.");
        }

        Status = PaymentLinkStatus.Paid;
        PaidDate = DateTime.UtcNow;
    }
}
