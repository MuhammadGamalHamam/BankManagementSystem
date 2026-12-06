using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class LoanApplication : BaseEntity
{
    public Guid CustomerId { get; set; }
    public LoanType LoanType { get; set; }
    public decimal RequestedAmount { get; set; }
    public int TermMonths { get; set; }
    public decimal InterestRate { get; set; }
    public decimal MonthlyIncome { get; set; }
    public LoanApplicationStatus Status { get; set; }
    public DateTime AppliedDate { get; set; }
    public DateTime? DecisionDate { get; set; }
    public Guid? ReviewedBy { get; set; }
}
