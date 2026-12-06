using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.ValueObjects;
using Xunit;

namespace BankManagementSystem.Tests;

public class AccountWithdrawalTests
{
    private static SavingsAccount CreateSavingsAccount(decimal balance)
    {
        return new SavingsAccount(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new AccountNumber("1000000001"), "EGP", new Money(balance, "EGP"), AccountStatus.Active, DateTime.Today, 5m, 0m);
    }

    private static CheckingAccount CreateCheckingAccount(decimal balance, decimal overdraftLimit)
    {
        return new CheckingAccount(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new AccountNumber("1000000002"), "EGP", new Money(balance, "EGP"), AccountStatus.Active, DateTime.Today, 0m, overdraftLimit);
    }

    private static FixedDepositAccount CreateFixedDepositAccount(decimal balance)
    {
        return new FixedDepositAccount(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new AccountNumber("1000000003"), "EGP", new Money(balance, "EGP"), AccountStatus.Active, DateTime.Today, 10m, 0m);
    }

    [Fact]
    public void SavingsAccount_WithdrawLeaving50_ThrowsValidationExceptionAndBalanceUnchanged()
    {
        SavingsAccount account = CreateSavingsAccount(1000m);
        Assert.Equal("Balance would fall below the minimum balance of 100.", Assert.Throws<ValidationException>(() => account.Withdraw(new Money(950m, "EGP"))).Message);
        Assert.Equal(1000m, account.Balance.Amount);
        Assert.Empty(account.Transactions);
    }

    [Fact]
    public void SavingsAccount_WithdrawLeavingExactly100_Succeeds()
    {
        SavingsAccount account = CreateSavingsAccount(1000m);
        Transaction transaction = account.Withdraw(new Money(900m, "EGP"));
        Assert.Equal(100m, account.Balance.Amount);
        Assert.Equal(100m, transaction.BalanceAfter.Amount);
    }

    [Fact]
    public void CheckingAccount_WithdrawWithinOverdraft_SucceedsToExactlyNegativeLimit()
    {
        CheckingAccount account = CreateCheckingAccount(100m, 500m);
        Transaction transaction = account.Withdraw(new Money(600m, "EGP"));
        Assert.Equal(-500m, account.Balance.Amount);
        Assert.Equal(-500m, transaction.BalanceAfter.Amount);
    }

    [Fact]
    public void CheckingAccount_WithdrawBeyondOverdraft_ThrowsValidationException()
    {
        CheckingAccount account = CreateCheckingAccount(100m, 500m);
        Assert.Equal("Insufficient balance.", Assert.Throws<ValidationException>(() => account.Withdraw(new Money(601m, "EGP"))).Message);
        Assert.Equal(100m, account.Balance.Amount);
    }

    [Fact]
    public void FixedDepositAccount_Withdraw_AlwaysThrowsValidationException()
    {
        FixedDepositAccount account = CreateFixedDepositAccount(10000m);
        Assert.Equal("Fixed deposit accounts do not allow direct withdrawals.", Assert.Throws<ValidationException>(() => account.Withdraw(new Money(100m, "EGP"))).Message);
        Assert.Equal(10000m, account.Balance.Amount);
    }

    [Fact]
    public void Deposit_NegativeAmount_ThrowsValidationException()
    {
        SavingsAccount account = CreateSavingsAccount(1000m);
        Assert.Equal("Amount must be greater than zero.", Assert.Throws<ValidationException>(() => account.Deposit(new Money(-5m, "EGP"))).Message);
    }

    [Fact]
    public void Deposit_ZeroAmount_ThrowsValidationException()
    {
        SavingsAccount account = CreateSavingsAccount(1000m);
        Assert.Equal("Amount must be greater than zero.", Assert.Throws<ValidationException>(() => account.Deposit(new Money(0m, "EGP"))).Message);
    }

    [Fact]
    public void Deposit_ValidAmount_IncreasesBalanceAndAppendsOneTransaction()
    {
        SavingsAccount account = CreateSavingsAccount(1000m);
        Transaction transaction = account.Deposit(new Money(250m, "EGP"));
        Assert.Equal(1250m, account.Balance.Amount);
        Assert.Single(account.Transactions);
        Assert.Equal(TransactionType.Deposit, account.Transactions[0].TransactionType);
        Assert.Equal(250m, account.Transactions[0].Amount.Amount);
        Assert.Equal(1250m, account.Transactions[0].BalanceAfter.Amount);
        Assert.Same(account.Transactions[0], transaction);
    }

    [Fact]
    public void Withdraw_ValidAmount_ReturnsTransactionWithCorrectBalanceAfter()
    {
        SavingsAccount account = CreateSavingsAccount(1000m);
        Transaction transaction = account.Withdraw(new Money(300m, "EGP"));
        Assert.Equal(700m, account.Balance.Amount);
        Assert.Equal(TransactionType.Withdrawal, transaction.TransactionType);
        Assert.Equal(300m, transaction.Amount.Amount);
        Assert.Equal(700m, transaction.BalanceAfter.Amount);
        Assert.Equal(account.Id, transaction.AccountId);
    }

    [Fact]
    public void Withdraw_FromFrozenAccount_ThrowsValidationException()
    {
        SavingsAccount account = new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new AccountNumber("1000000001"), "EGP", new Money(1000m, "EGP"), AccountStatus.Frozen, DateTime.Today, 5m, 0m);
        Assert.Equal("Account is not active.", Assert.Throws<ValidationException>(() => account.Withdraw(new Money(100m, "EGP"))).Message);
    }
}
