using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Exceptions;
using Xunit;

namespace BankManagementSystem.Tests;

public class LoanApprovalTests
{
    private static Loan CreatePendingLoan(decimal amount, decimal interestRate, int termMonths)
    {
        return new Loan
        {
            CustomerId = Guid.NewGuid(),
            BranchId = Guid.NewGuid(),
            LoanType = LoanType.Personal,
            Amount = amount,
            InterestRate = interestRate,
            TermMonths = termMonths,
            Status = LoanStatus.Pending
        };
    }

    [Fact]
    public void Approve_PendingLoan_SetsApprovedStatusDatesAndInstallment()
    {
        Loan loan = CreatePendingLoan(120000m, 12m, 12);
        loan.Approve();
        Assert.Equal(LoanStatus.Approved, loan.Status);
        Assert.Equal(DateTime.Today, loan.StartDate);
        Assert.Equal(DateTime.Today.AddMonths(12), loan.EndDate);
        Assert.Equal(11200.00m, loan.MonthlyInstallment);
    }

    [Fact]
    public void Approve_NonPendingLoan_ThrowsValidationException()
    {
        Loan loan = CreatePendingLoan(120000m, 12m, 12);
        loan.Approve();
        Assert.Equal("Only a pending loan can be approved.", Assert.Throws<ValidationException>(() => loan.Approve()).Message);
    }

    [Fact]
    public void Reject_PendingLoan_SetsRejectedStatus()
    {
        Loan loan = CreatePendingLoan(50000m, 10m, 6);
        loan.Reject();
        Assert.Equal(LoanStatus.Rejected, loan.Status);
    }

    [Fact]
    public void Reject_NonPendingLoan_ThrowsValidationException()
    {
        Loan loan = CreatePendingLoan(50000m, 10m, 6);
        loan.Reject();
        Assert.Equal("Only a pending loan can be rejected.", Assert.Throws<ValidationException>(() => loan.Reject()).Message);
    }

    [Fact]
    public void Approve_RejectedLoan_ThrowsValidationException()
    {
        Loan loan = CreatePendingLoan(50000m, 10m, 6);
        loan.Reject();
        Assert.Throws<ValidationException>(() => loan.Approve());
    }

    [Fact]
    public void Approve_LoanWithDifferentTerm_CalculatesInstallmentBySameFormula()
    {
        Loan loan = CreatePendingLoan(60000m, 10m, 6);
        loan.Approve();
        Assert.Equal(10500m, loan.MonthlyInstallment);
        Assert.Equal(DateTime.Today.AddMonths(6), loan.EndDate);
    }
}
