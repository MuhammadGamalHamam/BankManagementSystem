using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class InsuranceTests
{
    private static InsurancePolicy CreatePolicy(Guid customerId, decimal coverageAmount, decimal premiumAmount)
    {
        return new InsurancePolicy
        {
            CustomerId = customerId,
            PolicyNumber = "POL-0001",
            PolicyType = InsurancePolicyType.Life,
            CoverageAmount = coverageAmount,
            PremiumAmount = premiumAmount,
            PremiumFrequency = InsurancePremiumFrequency.Monthly,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddYears(1),
            Status = InsurancePolicyStatus.Active
        };
    }

    private static (InsuranceService Service, Customer Customer, List<InsurancePremium> Premiums, List<InsuranceClaim> Claims) CreateService()
    {
        List<InsurancePolicy> policies = new();
        List<InsurancePremium> premiums = new();
        List<InsuranceClaim> claims = new();
        Customer customer = new()
        {
            CustomerType = CustomerType.Individual,
            FullName = "Test Customer",
            NationalId = "29001010101010",
            Mobile = "01000000001",
            Address = "Cairo",
            KYCStatus = KYCStatus.Verified
        };
        List<Customer> customers = new() { customer };
        InsuranceService service = new(new InMemoryRepository<InsurancePolicy>(policies), new InMemoryRepository<InsurancePremium>(premiums), new InMemoryRepository<InsuranceClaim>(claims), new InMemoryCustomerRepository(customers), new InMemoryRepository<Loan>(new List<Loan>()));
        return (service, customer, premiums, claims);
    }

    [Fact]
    public async Task Create_ValidPolicy_SucceedsAndIsActive()
    {
        (InsuranceService service, Customer customer, List<InsurancePremium> premiums, List<InsuranceClaim> claims) = CreateService();
        InsurancePolicy policy = CreatePolicy(customer.Id, 100000m, 1200m);
        var result = await service.CreateAsync(policy);
        Assert.True(result.IsSuccess);
        Assert.Equal(InsurancePolicyStatus.Active, result.Value!.Status);
        Assert.Equal(100000m, result.Value.CoverageAmount);
        Assert.Equal(1200m, result.Value.PremiumAmount);
    }

    [Fact]
    public async Task PayPremium_PendingPremium_MarksItPaid()
    {
        (InsuranceService service, Customer customer, List<InsurancePremium> premiums, List<InsuranceClaim> claims) = CreateService();
        InsurancePolicy policy = CreatePolicy(customer.Id, 100000m, 1200m);
        var created = await service.CreateAsync(policy);
        Assert.True(created.IsSuccess);
        InsurancePremium premium = new()
        {
            PolicyId = created.Value!.Id,
            DueDate = DateTime.Today,
            Amount = 1200m,
            Status = InsurancePremiumStatus.Pending
        };
        premiums.Add(premium);
        var paid = await service.PayPremiumAsync(created.Value.Id, premium.Id);
        Assert.True(paid.IsSuccess);
        Assert.Equal(InsurancePremiumStatus.Paid, paid.Value!.Status);
        Assert.Equal(DateTime.Today, paid.Value.PaidDate);
    }

    [Fact]
    public async Task TotalPaidPremiums_TwoPremiumsPaid_SumsCorrectly()
    {
        (InsuranceService service, Customer customer, List<InsurancePremium> premiums, List<InsuranceClaim> claims) = CreateService();
        InsurancePolicy policy = CreatePolicy(customer.Id, 100000m, 1200m);
        var created = await service.CreateAsync(policy);
        Assert.True(created.IsSuccess);
        InsurancePremium first = new() { PolicyId = created.Value!.Id, DueDate = DateTime.Today, Amount = 1200m, Status = InsurancePremiumStatus.Pending };
        InsurancePremium second = new() { PolicyId = created.Value!.Id, DueDate = DateTime.Today.AddMonths(1), Amount = 1200m, Status = InsurancePremiumStatus.Pending };
        premiums.Add(first);
        premiums.Add(second);
        var paidFirst = await service.PayPremiumAsync(created.Value.Id, first.Id);
        Assert.True(paidFirst.IsSuccess);
        var paidSecond = await service.PayPremiumAsync(created.Value.Id, second.Id);
        Assert.True(paidSecond.IsSuccess);
        IReadOnlyList<InsurancePremium> listed = await service.ListPremiumsAsync(created.Value.Id);
        Assert.Equal(2, listed.Count);
        decimal totalPaid = listed.Where(p => p.Status == InsurancePremiumStatus.Paid).Sum(p => p.Amount);
        Assert.Equal(2400m, totalPaid);
    }

    [Fact]
    public async Task FileClaim_ThenApprove_ApprovesClaimAndMarksPolicyClaimed()
    {
        (InsuranceService service, Customer customer, List<InsurancePremium> premiums, List<InsuranceClaim> claims) = CreateService();
        InsurancePolicy policy = CreatePolicy(customer.Id, 100000m, 1200m);
        var created = await service.CreateAsync(policy);
        Assert.True(created.IsSuccess);
        var filed = await service.FileClaimAsync(created.Value!.Id, 5000m, "Hospital treatment costs");
        Assert.True(filed.IsSuccess);
        Assert.Equal(InsuranceClaimStatus.Pending, filed.Value!.Status);
        Assert.Equal("CLM-0001", filed.Value.ClaimNumber);
        var decided = await service.DecideClaimAsync(filed.Value!.Id, true);
        Assert.True(decided.IsSuccess);
        Assert.Equal(InsuranceClaimStatus.Approved, decided.Value!.Status);
        Assert.NotNull(decided.Value.DecidedDate);
        var refreshed = await service.GetAsync(created.Value!.Id);
        Assert.Equal(InsurancePolicyStatus.Claimed, refreshed.Value!.Status);
    }

    [Fact]
    public async Task FileClaim_ThenReject_RejectsClaimAndKeepsPolicyActive()
    {
        (InsuranceService service, Customer customer, List<InsurancePremium> premiums, List<InsuranceClaim> claims) = CreateService();
        InsurancePolicy policy = CreatePolicy(customer.Id, 100000m, 1200m);
        var created = await service.CreateAsync(policy);
        Assert.True(created.IsSuccess);
        var filed = await service.FileClaimAsync(created.Value!.Id, 5000m, "Hospital treatment costs");
        Assert.True(filed.IsSuccess);
        var decided = await service.DecideClaimAsync(filed.Value!.Id, false);
        Assert.True(decided.IsSuccess);
        Assert.Equal(InsuranceClaimStatus.Rejected, decided.Value!.Status);
        var refreshed = await service.GetAsync(created.Value!.Id);
        Assert.Equal(InsurancePolicyStatus.Active, refreshed.Value!.Status);
    }

    [Fact]
    public async Task FileClaim_OverCoverage_Fails()
    {
        (InsuranceService service, Customer customer, List<InsurancePremium> premiums, List<InsuranceClaim> claims) = CreateService();
        InsurancePolicy policy = CreatePolicy(customer.Id, 100000m, 1200m);
        var created = await service.CreateAsync(policy);
        Assert.True(created.IsSuccess);
        var filed = await service.FileClaimAsync(created.Value!.Id, 150000m, "Hospital treatment costs");
        Assert.True(filed.IsFailure);
        Assert.Equal("Claim amount cannot exceed coverage amount.", filed.Error);
        Assert.Empty(claims);
    }
}
