using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;

namespace BankManagementSystem.Domain.Entities;

public class Mortgage : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid? AccountId { get; set; }
    public string PropertyAddress { get; set; } = string.Empty;
    public decimal PropertyValue { get; set; }
    public decimal LoanAmount { get; set; }
    public decimal InterestRate { get; set; }
    public int TermMonths { get; set; }
    public decimal MonthlyPayment { get; set; }
    public MortgageStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public void ApplyPayment(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ValidationException("Amount must be greater than zero.");
        }

        if (Status != MortgageStatus.Active)
        {
            throw new ValidationException("Only an active mortgage can receive payments.");
        }

        LoanAmount -= amount;
        if (LoanAmount <= 0)
        {
            LoanAmount = 0;
            Status = MortgageStatus.PaidOff;
        }
    }
}
