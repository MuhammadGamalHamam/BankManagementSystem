using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class LoanPayment : BaseEntity
{
    public Guid LoanId { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public LoanPaymentStatus Status { get; set; }
    public DateTime? PaidAt { get; set; }
}
