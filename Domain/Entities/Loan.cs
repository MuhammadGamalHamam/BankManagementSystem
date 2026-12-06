using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;

namespace BankManagementSystem.Domain.Entities;

public class Loan : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid? AccountId { get; set; }
    public Guid BranchId { get; set; }
    public LoanType LoanType { get; set; }
    public decimal Amount { get; set; }
    public decimal InterestRate { get; set; }
    public int TermMonths { get; set; }
    public LoanStatus Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal MonthlyInstallment { get; set; }

    public void Approve()
    {
        if (Status != LoanStatus.Pending)
        {
            throw new ValidationException("Only a pending loan can be approved.");
        }

        StartDate = DateTime.Today;
        EndDate = StartDate.Value.AddMonths(TermMonths);
        Status = LoanStatus.Approved;
        MonthlyInstallment = Amount * (1 + InterestRate / 100 * TermMonths / 12) / TermMonths;
    }

    public void Reject()
    {
        if (Status != LoanStatus.Pending)
        {
            throw new ValidationException("Only a pending loan can be rejected.");
        }

        Status = LoanStatus.Rejected;
    }
}
