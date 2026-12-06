using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class InstantPaymentTests
{
    private static SavingsAccount CreateSavingsAccount(Guid customerId, string number, decimal balance)
    {
        return new SavingsAccount(Guid.NewGuid(), customerId, Guid.NewGuid(), new AccountNumber(number), "EGP", new Money(balance, "EGP"), AccountStatus.Active, DateTime.Today, 5m, 0m);
    }

    private static FixedDepositAccount CreateFixedDepositAccount(Guid customerId, string number, decimal balance)
    {
        return new FixedDepositAccount(Guid.NewGuid(), customerId, Guid.NewGuid(), new AccountNumber(number), "EGP", new Money(balance, "EGP"), AccountStatus.Active, DateTime.Today, 10m, 0m);
    }

    private static InstantPaymentService CreateService(List<InstantPayment> payments, List<Account> accounts, List<Transaction> transactions)
    {
        return new InstantPaymentService(new InMemoryRepository<InstantPayment>(payments), new InMemoryRepository<Account>(accounts), new InMemoryRepository<Transaction>(transactions), new InMemoryRepository<AccountFreeze>(new List<AccountFreeze>()));
    }

    [Fact]
    public async Task Execute_ValidTransfer_DebitsSenderAmountPlusFeeAndCreditsReceiver()
    {
        List<InstantPayment> payments = new();
        List<Account> accounts = new() { CreateSavingsAccount(Guid.NewGuid(), "1000000001", 10000m), CreateSavingsAccount(Guid.NewGuid(), "1000000002", 500m) };
        List<Transaction> transactions = new();
        InstantPaymentService service = CreateService(payments, accounts, transactions);
        var created = await service.CreateAsync(new InstantPayment { FromAccountId = accounts[0].Id, ToAccountId = accounts[1].Id, Amount = 1000m, Reference = "IP-0001" });
        Assert.True(created.IsSuccess);
        Assert.Equal(10m, created.Value!.Fee);
        Assert.Equal(InstantPaymentStatus.Pending, created.Value.Status);
        var executed = await service.ExecuteAsync(created.Value.Id);
        Assert.True(executed.IsSuccess);
        Assert.Equal(InstantPaymentStatus.Completed, executed.Value!.Status);
        Assert.Equal(8990m, accounts[0].Balance.Amount);
        Assert.Equal(1500m, accounts[1].Balance.Amount);
        Assert.Equal(2, transactions.Count);
    }

    [Fact]
    public async Task Create_LargeAmount_CalculatesHalfPercentFee()
    {
        List<InstantPayment> payments = new();
        List<Account> accounts = new() { CreateSavingsAccount(Guid.NewGuid(), "1000000001", 20000m), CreateSavingsAccount(Guid.NewGuid(), "1000000002", 500m) };
        List<Transaction> transactions = new();
        InstantPaymentService service = CreateService(payments, accounts, transactions);
        var created = await service.CreateAsync(new InstantPayment { FromAccountId = accounts[0].Id, ToAccountId = accounts[1].Id, Amount = 10000m, Reference = "IP-0002" });
        Assert.True(created.IsSuccess);
        Assert.Equal(50m, created.Value!.Fee);
    }

    [Fact]
    public async Task Create_SameAccount_Fails()
    {
        List<InstantPayment> payments = new();
        List<Account> accounts = new() { CreateSavingsAccount(Guid.NewGuid(), "1000000001", 10000m) };
        List<Transaction> transactions = new();
        InstantPaymentService service = CreateService(payments, accounts, transactions);
        var created = await service.CreateAsync(new InstantPayment { FromAccountId = accounts[0].Id, ToAccountId = accounts[0].Id, Amount = 1000m, Reference = "IP-0003" });
        Assert.True(created.IsFailure);
        Assert.Equal("Sender and receiver accounts must be different.", created.Error);
        Assert.Empty(payments);
    }

    [Fact]
    public async Task Execute_FixedDepositSender_FailsAndLeavesBalancesUnchanged()
    {
        List<InstantPayment> payments = new();
        List<Account> accounts = new() { CreateFixedDepositAccount(Guid.NewGuid(), "1000000001", 10000m), CreateSavingsAccount(Guid.NewGuid(), "1000000002", 500m) };
        List<Transaction> transactions = new();
        InstantPayment payment = new() { FromAccountId = accounts[0].Id, ToAccountId = accounts[1].Id, Amount = 1000m, Fee = 10m, Reference = "IP-0004", Status = InstantPaymentStatus.Pending, PaymentDate = DateTime.UtcNow };
        payments.Add(payment);
        InstantPaymentService service = CreateService(payments, accounts, transactions);
        var executed = await service.ExecuteAsync(payment.Id);
        Assert.True(executed.IsFailure);
        Assert.Equal("Fixed deposit accounts do not allow direct withdrawals.", executed.Error);
        Assert.Equal(10000m, accounts[0].Balance.Amount);
        Assert.Equal(500m, accounts[1].Balance.Amount);
        Assert.Empty(transactions);
    }

    [Fact]
    public async Task Execute_InsufficientBalance_FailsAndLeavesBalancesUnchanged()
    {
        List<InstantPayment> payments = new();
        List<Account> accounts = new() { CreateSavingsAccount(Guid.NewGuid(), "1000000001", 500m), CreateSavingsAccount(Guid.NewGuid(), "1000000002", 500m) };
        List<Transaction> transactions = new();
        InstantPayment payment = new() { FromAccountId = accounts[0].Id, ToAccountId = accounts[1].Id, Amount = 1000m, Fee = 10m, Reference = "IP-0005", Status = InstantPaymentStatus.Pending, PaymentDate = DateTime.UtcNow };
        payments.Add(payment);
        InstantPaymentService service = CreateService(payments, accounts, transactions);
        var executed = await service.ExecuteAsync(payment.Id);
        Assert.True(executed.IsFailure);
        Assert.Equal(500m, accounts[0].Balance.Amount);
        Assert.Equal(500m, accounts[1].Balance.Amount);
        Assert.Empty(transactions);
    }

    [Fact]
    public async Task Execute_AlreadyCompleted_FailsAndDoesNotDebitTwice()
    {
        List<InstantPayment> payments = new();
        List<Account> accounts = new() { CreateSavingsAccount(Guid.NewGuid(), "1000000001", 10000m), CreateSavingsAccount(Guid.NewGuid(), "1000000002", 500m) };
        List<Transaction> transactions = new();
        InstantPaymentService service = CreateService(payments, accounts, transactions);
        var created = await service.CreateAsync(new InstantPayment { FromAccountId = accounts[0].Id, ToAccountId = accounts[1].Id, Amount = 1000m, Reference = "IP-0006" });
        Assert.True(created.IsSuccess);
        var first = await service.ExecuteAsync(created.Value!.Id);
        Assert.True(first.IsSuccess);
        var second = await service.ExecuteAsync(created.Value.Id);
        Assert.True(second.IsFailure);
        Assert.Equal("Only a pending instant payment can be executed.", second.Error);
        Assert.Equal(8990m, accounts[0].Balance.Amount);
        Assert.Equal(1500m, accounts[1].Balance.Amount);
    }
}
