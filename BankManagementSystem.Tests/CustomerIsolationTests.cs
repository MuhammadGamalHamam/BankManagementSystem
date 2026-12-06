using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class CustomerIsolationTests
{
    private static Customer CreateCustomer(string fullName, string nationalId, string mobile)
    {
        return new Customer
        {
            CustomerType = CustomerType.Individual,
            FullName = fullName,
            NationalId = nationalId,
            Mobile = mobile,
            Address = "Cairo",
            KYCStatus = KYCStatus.Verified
        };
    }

    private static SavingsAccount CreateSavingsAccount(Guid customerId, string number, decimal balance)
    {
        return new SavingsAccount(Guid.NewGuid(), customerId, Guid.NewGuid(), new AccountNumber(number), "EGP", new Money(balance, "EGP"), AccountStatus.Active, DateTime.Today, 5m, 0m);
    }

    private static (AccountService Accounts, TransactionService Transactions, Customer First, Customer Second, SavingsAccount FirstAccount, SavingsAccount SecondAccount) CreateServices()
    {
        Customer first = CreateCustomer("Ahmed Ali", "29001010101010", "01000000001");
        Customer second = CreateCustomer("Sara Mohamed", "29002020202020", "01000000002");
        List<Customer> customers = new() { first, second };
        SavingsAccount firstAccount = CreateSavingsAccount(first.Id, "1000000001", 10000m);
        SavingsAccount secondAccount = CreateSavingsAccount(second.Id, "1000000002", 5000m);
        List<Account> accounts = new() { firstAccount, secondAccount };
        List<Transaction> transactions = new();
        InMemoryAccountRepository accountRepository = new(accounts);
        AccountService accountService = new(accountRepository, new InMemoryCustomerRepository(customers), new InMemoryRepository<Branch>(new List<Branch>()));
        TransactionService transactionService = new(new InMemoryRepository<Transaction>(transactions), accountRepository);
        return (accountService, transactionService, first, second, firstAccount, secondAccount);
    }

    [Fact]
    public async Task ListByCustomer_ReturnsOnlyThatCustomersAccounts()
    {
        (AccountService accounts, TransactionService transactions, Customer first, Customer second, SavingsAccount firstAccount, SavingsAccount secondAccount) = CreateServices();
        IReadOnlyList<Account> firstList = await accounts.ListByCustomerAsync(first.Id);
        Assert.Single(firstList);
        Assert.Equal(firstAccount.Id, firstList[0].Id);
        IReadOnlyList<Account> secondList = await accounts.ListByCustomerAsync(second.Id);
        Assert.Single(secondList);
        Assert.Equal(secondAccount.Id, secondList[0].Id);
        IReadOnlyList<Account> unknownList = await accounts.ListByCustomerAsync(Guid.NewGuid());
        Assert.Empty(unknownList);
    }

    [Fact]
    public async Task ListByAccount_ReturnsOnlyThatAccountsTransactions()
    {
        (AccountService accounts, TransactionService transactions, Customer first, Customer second, SavingsAccount firstAccount, SavingsAccount secondAccount) = CreateServices();
        var deposit = await transactions.DepositAsync(firstAccount.Id, 1000m, "Salary deposit");
        Assert.True(deposit.IsSuccess);
        IReadOnlyList<Transaction> firstList = await transactions.ListByAccountAsync(firstAccount.Id);
        Assert.Single(firstList);
        Assert.Equal(1000m, firstList[0].Amount.Amount);
        IReadOnlyList<Transaction> secondList = await transactions.ListByAccountAsync(secondAccount.Id);
        Assert.Empty(secondList);
    }

    [Fact]
    public async Task Withdraw_OneCustomer_DoesNotAffectOtherCustomersBalance()
    {
        (AccountService accounts, TransactionService transactions, Customer first, Customer second, SavingsAccount firstAccount, SavingsAccount secondAccount) = CreateServices();
        var withdrawal = await transactions.WithdrawAsync(firstAccount.Id, 2000m, "Cash withdrawal");
        Assert.True(withdrawal.IsSuccess);
        Assert.Equal(8000m, firstAccount.Balance.Amount);
        Assert.Equal(5000m, secondAccount.Balance.Amount);
        IReadOnlyList<Transaction> secondList = await transactions.ListByAccountAsync(secondAccount.Id);
        Assert.Empty(secondList);
    }
}
