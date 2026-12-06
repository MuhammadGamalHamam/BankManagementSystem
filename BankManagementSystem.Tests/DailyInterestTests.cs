using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class DailyInterestTests
{
    private static SavingsAccount CreateSavingsAccount(string number, decimal balance, decimal interestRate)
    {
        return new SavingsAccount(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new AccountNumber(number), "EGP", new Money(balance, "EGP"), AccountStatus.Active, DateTime.Today, interestRate, 0m);
    }

    private static CheckingAccount CreateCheckingAccount(string number, decimal balance)
    {
        return new CheckingAccount(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new AccountNumber(number), "EGP", new Money(balance, "EGP"), AccountStatus.Active, DateTime.Today, 5m, 1000m);
    }

    private static (InterestService Service, List<InterestAccrual> Accruals, List<Account> Accounts, List<Transaction> Transactions) CreateService(List<Account> accounts)
    {
        List<InterestAccrual> accruals = new();
        List<Transaction> transactions = new();
        InterestService service = new(new InMemoryRepository<InterestAccrual>(accruals), new InMemoryAccountRepository(accounts), new InMemoryRepository<Transaction>(transactions));
        return (service, accruals, accounts, transactions);
    }

    [Fact]
    public async Task AccrueDaily_ActiveSavingsAccount_PostsInterestOnce()
    {
        List<Account> accounts = new() { CreateSavingsAccount("1000000001", 36500m, 10m) };
        (InterestService service, List<InterestAccrual> accruals, List<Account> stored, List<Transaction> transactions) = CreateService(accounts);
        int created = await service.AccrueDailyAsync();
        Assert.Equal(1, created);
        Assert.Single(accruals);
        Assert.Equal(10m, accruals[0].Amount);
        Assert.Equal(DateTime.Today.ToString("yyyy-MM-dd"), accruals[0].Period);
        Assert.Equal(accounts[0].Id, accruals[0].AccountId);
        Assert.Equal(36510m, accounts[0].Balance.Amount);
        Assert.Single(transactions);
    }

    [Fact]
    public async Task AccrueDaily_SecondCallSameDay_CreatesNothing()
    {
        List<Account> accounts = new() { CreateSavingsAccount("1000000001", 36500m, 10m) };
        (InterestService service, List<InterestAccrual> accruals, List<Account> stored, List<Transaction> transactions) = CreateService(accounts);
        int first = await service.AccrueDailyAsync();
        Assert.Equal(1, first);
        Assert.Equal(36510m, accounts[0].Balance.Amount);
        int second = await service.AccrueDailyAsync();
        Assert.Equal(0, second);
        Assert.Single(accruals);
        Assert.Equal(36510m, accounts[0].Balance.Amount);
        Assert.Single(transactions);
    }

    [Fact]
    public async Task AccrueDaily_ZeroRateAndCheckingAccount_CreatesNothing()
    {
        List<Account> accounts = new() { CreateSavingsAccount("1000000001", 36500m, 0m), CreateCheckingAccount("1000000002", 10000m) };
        (InterestService service, List<InterestAccrual> accruals, List<Account> stored, List<Transaction> transactions) = CreateService(accounts);
        int created = await service.AccrueDailyAsync();
        Assert.Equal(0, created);
        Assert.Empty(accruals);
        Assert.Equal(36500m, accounts[0].Balance.Amount);
        Assert.Equal(10000m, accounts[1].Balance.Amount);
        Assert.Empty(transactions);
    }
}
