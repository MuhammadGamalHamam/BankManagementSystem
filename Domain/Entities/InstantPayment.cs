using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class InstantPayment : BaseEntity
{
    public Guid FromAccountId { get; set; }
    public Guid ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public decimal Fee { get; set; }
    public string Reference { get; set; } = string.Empty;
    public InstantPaymentStatus Status { get; set; }
    public DateTime PaymentDate { get; set; }
}
