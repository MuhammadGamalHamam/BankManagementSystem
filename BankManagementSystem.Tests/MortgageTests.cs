using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class MortgageTests
{
    private static Mortgage CreateMortgage(decimal loanAmount, decimal interestRate, int termMonths)
    {
        return new Mortgage
        {
            CustomerId = Guid.NewGuid(),
            PropertyAddress = "123 Nile Street, Cairo",
            PropertyValue = 200000m,
            LoanAmount = loanAmount,
            InterestRate = interestRate,
            TermMonths = termMonths,
            MonthlyPayment = 0m,
            Status = MortgageStatus.Active,
            StartDate = DateTime.Today
        };
    }

    private static MortgageService CreateService(List<Mortgage> mortgages, List<MortgagePayment> payments)
    {
        return new MortgageService(new InMemoryRepository<Mortgage>(mortgages), new InMemoryRepository<MortgagePayment>(payments), new InMemoryCustomerRepository(new List<Customer>()), new InMemoryAccountRepository(new List<Account>()));
    }

    [Fact]
    public async Task ApplyPayment_ValidAmount_ReducesLoanBalance()
    {
        List<Mortgage> mortgages = new();
        List<MortgagePayment> payments = new();
        Mortgage mortgage = CreateMortgage(120000m, 12m, 12);
        mortgages.Add(mortgage);
        MortgageService service = CreateService(mortgages, payments);
        var result = await service.ApplyPaymentAsync(mortgage.Id, 10000m);
        Assert.True(result.IsSuccess);
        Assert.Equal(110000m, result.Value!.LoanAmount);
        Assert.Equal(MortgageStatus.Active, result.Value.Status);
    }

    [Fact]
    public async Task ApplyPayment_Overpayment_SettlesMortgageInFull()
    {
        List<Mortgage> mortgages = new();
        List<MortgagePayment> payments = new();
        Mortgage mortgage = CreateMortgage(120000m, 12m, 12);
        mortgages.Add(mortgage);
        MortgageService service = CreateService(mortgages, payments);
        var result = await service.ApplyPaymentAsync(mortgage.Id, 130000m);
        Assert.True(result.IsSuccess);
        Assert.Equal(0m, result.Value!.LoanAmount);
        Assert.Equal(MortgageStatus.PaidOff, result.Value.Status);
    }

    [Fact]
    public async Task ApplyPayment_ZeroAmount_FailsAndLeavesBalanceUnchanged()
    {
        List<Mortgage> mortgages = new();
        List<MortgagePayment> payments = new();
        Mortgage mortgage = CreateMortgage(120000m, 12m, 12);
        mortgages.Add(mortgage);
        MortgageService service = CreateService(mortgages, payments);
        var result = await service.ApplyPaymentAsync(mortgage.Id, 0m);
        Assert.True(result.IsFailure);
        Assert.Equal("Amount must be greater than zero.", result.Error);
        Assert.Equal(120000m, mortgage.LoanAmount);
    }

    [Fact]
    public async Task Approve_CreatesSchedule_AndTotalsEqualPrincipalPlusInterest()
    {
        List<Mortgage> mortgages = new();
        List<MortgagePayment> payments = new();
        Mortgage mortgage = CreateMortgage(120000m, 12m, 12);
        mortgages.Add(mortgage);
        MortgageService service = CreateService(mortgages, payments);
        var result = await service.ApproveAsync(mortgage.Id);
        Assert.True(result.IsSuccess);
        Assert.Equal(11200m, result.Value!.MonthlyPayment);
        Assert.Equal(12, payments.Count);
        decimal total = payments.Sum(p => p.Amount);
        Assert.Equal(134400m, total);
        Assert.Equal(120000m + 14400m, total);
        Assert.All(payments, p => Assert.Equal(MortgagePaymentStatus.Pending, p.Status));
    }

    [Fact]
    public async Task ApplyPayment_FullInstallment_MarksFirstPendingPaymentPaid()
    {
        List<Mortgage> mortgages = new();
        List<MortgagePayment> payments = new();
        Mortgage mortgage = CreateMortgage(120000m, 12m, 12);
        mortgages.Add(mortgage);
        MortgageService service = CreateService(mortgages, payments);
        var approved = await service.ApproveAsync(mortgage.Id);
        Assert.True(approved.IsSuccess);
        var result = await service.ApplyPaymentAsync(mortgage.Id, 11200m);
        Assert.True(result.IsSuccess);
        Assert.Equal(108800m, result.Value!.LoanAmount);
        IReadOnlyList<MortgagePayment> schedule = await service.ListPaymentsAsync(mortgage.Id);
        Assert.Equal(MortgagePaymentStatus.Paid, schedule[0].Status);
        Assert.Equal(11200m, schedule[0].PaidAmount);
        Assert.Equal(MortgagePaymentStatus.Pending, schedule[1].Status);
    }
}
