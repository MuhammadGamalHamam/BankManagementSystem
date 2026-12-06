using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.ValueObjects;
using Xunit;

namespace BankManagementSystem.Tests;

public class TermDepositTests
{
    private static TermDeposit CreateActiveDeposit(decimal principal, decimal interestRate, DateTime startDate, DateTime maturityDate)
    {
        decimal days = (decimal)(maturityDate - startDate).TotalDays;
        decimal maturityAmount = principal + principal * interestRate / 100 * days / 365;
        return new TermDeposit
        {
            AccountId = Guid.NewGuid(),
            Principal = principal,
            InterestRate = interestRate,
            StartDate = startDate,
            MaturityDate = maturityDate,
            Status = TermDepositStatus.Active,
            MaturityAmount = maturityAmount
        };
    }

    [Fact]
    public void WithdrawEarly_OneYearDeposit_ReturnsPrincipalPlusNinetyPercentOfInterest()
    {
        TermDeposit deposit = CreateActiveDeposit(10000m, 10m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1));
        Assert.Equal(11000m, deposit.MaturityAmount);
        Money payout = deposit.WithdrawEarly();
        Assert.Equal(10900m, payout.Amount);
        Assert.Equal("EGP", payout.Currency);
    }

    [Fact]
    public void WithdrawEarly_ActiveDeposit_UpdatesMaturityAmountAndStatus()
    {
        TermDeposit deposit = CreateActiveDeposit(10000m, 10m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1));
        deposit.WithdrawEarly();
        Assert.Equal(10900m, deposit.MaturityAmount);
        Assert.Equal(TermDepositStatus.EarlyWithdrawn, deposit.Status);
    }

    [Fact]
    public void WithdrawEarly_TwoYearDeposit_ReturnsPrincipalPlusNinetyPercentOfInterest()
    {
        TermDeposit deposit = CreateActiveDeposit(50000m, 12m, new DateTime(2026, 1, 1), new DateTime(2028, 1, 1));
        Assert.Equal(62000m, deposit.MaturityAmount);
        Money payout = deposit.WithdrawEarly();
        Assert.Equal(60800m, payout.Amount);
    }

    [Fact]
    public void WithdrawEarly_ClosedDeposit_ThrowsValidationException()
    {
        TermDeposit deposit = CreateActiveDeposit(10000m, 10m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1));
        deposit.Status = TermDepositStatus.Closed;
        Assert.Equal("Only an active term deposit can be closed early.", Assert.Throws<ValidationException>(() => deposit.WithdrawEarly()).Message);
    }

    [Fact]
    public void WithdrawEarly_MaturedDeposit_ThrowsValidationException()
    {
        TermDeposit deposit = CreateActiveDeposit(10000m, 10m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1));
        deposit.Status = TermDepositStatus.Matured;
        Assert.Throws<ValidationException>(() => deposit.WithdrawEarly());
    }

    [Fact]
    public void WithdrawEarly_Twice_SecondCallThrowsValidationException()
    {
        TermDeposit deposit = CreateActiveDeposit(10000m, 10m, new DateTime(2026, 1, 1), new DateTime(2027, 1, 1));
        deposit.WithdrawEarly();
        Assert.Throws<ValidationException>(() => deposit.WithdrawEarly());
    }
}
