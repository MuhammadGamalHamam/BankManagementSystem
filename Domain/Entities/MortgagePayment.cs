using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class MortgagePayment : BaseEntity
{
    public Guid MortgageId { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public DateTime? PaidDate { get; set; }
    public MortgagePaymentStatus Status { get; set; }
}
