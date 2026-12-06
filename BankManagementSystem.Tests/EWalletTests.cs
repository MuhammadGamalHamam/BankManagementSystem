using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class EWalletTests
{
    private static EWallet CreateWallet(decimal balance, decimal dailyLimit)
    {
        return new EWallet(Guid.NewGuid(), Guid.NewGuid(), "WLT-000001", new Money(balance, "EGP"), dailyLimit, EWalletStatus.Active);
    }

    private static EWalletService CreateService(List<EWallet> wallets, List<EWalletTransaction> transactions)
    {
        return new EWalletService(new InMemoryRepository<EWallet>(wallets), new InMemoryRepository<EWalletTransaction>(transactions), new InMemoryRepository<Customer>(new List<Customer>()));
    }

    [Fact]
    public void Credit_PositiveAmount_IncreasesBalance()
    {
        EWallet wallet = CreateWallet(1000m, 5000m);
        wallet.Credit(500m);
        Assert.Equal(1500m, wallet.Balance.Amount);
    }

    [Fact]
    public void Charge_WithinBalance_DecreasesBalance()
    {
        EWallet wallet = CreateWallet(1000m, 5000m);
        wallet.Charge(300m);
        Assert.Equal(700m, wallet.Balance.Amount);
    }

    [Fact]
    public async Task TopUp_ValidAmount_IncreasesBalanceAndRecordsTransaction()
    {
        List<EWallet> wallets = new();
        List<EWalletTransaction> transactions = new();
        EWallet wallet = CreateWallet(1000m, 5000m);
        wallets.Add(wallet);
        EWalletService service = CreateService(wallets, transactions);
        var result = await service.TopUpAsync(wallet.Id, 500m);
        Assert.True(result.IsSuccess);
        Assert.Equal(1500m, result.Value!.Balance.Amount);
        Assert.Single(transactions);
        Assert.Equal(EWalletTransactionType.TopUp, transactions[0].Type);
        Assert.Equal(1500m, transactions[0].BalanceAfter);
    }

    [Fact]
    public async Task Pay_ValidAmount_DecreasesBalanceAndRecordsTransaction()
    {
        List<EWallet> wallets = new();
        List<EWalletTransaction> transactions = new();
        EWallet wallet = CreateWallet(1000m, 5000m);
        wallets.Add(wallet);
        EWalletService service = CreateService(wallets, transactions);
        var result = await service.PayAsync(wallet.Id, 300m, "Grocery shopping");
        Assert.True(result.IsSuccess);
        Assert.Equal(700m, result.Value!.Balance.Amount);
        Assert.Single(transactions);
        Assert.Equal(EWalletTransactionType.Payment, transactions[0].Type);
        Assert.Equal(300m, transactions[0].Amount);
    }

    [Fact]
    public async Task Pay_OverBalance_FailsAndLeavesBalanceUnchanged()
    {
        List<EWallet> wallets = new();
        List<EWalletTransaction> transactions = new();
        EWallet wallet = CreateWallet(500m, 5000m);
        wallets.Add(wallet);
        EWalletService service = CreateService(wallets, transactions);
        var result = await service.PayAsync(wallet.Id, 800m, "Grocery shopping");
        Assert.True(result.IsFailure);
        Assert.Equal("Insufficient balance.", result.Error);
        Assert.Equal(500m, wallet.Balance.Amount);
        Assert.Empty(transactions);
    }

    [Fact]
    public async Task Pay_OverDailyLimit_FailsEvenWithSufficientBalance()
    {
        List<EWallet> wallets = new();
        List<EWalletTransaction> transactions = new();
        EWallet wallet = CreateWallet(5000m, 1000m);
        wallets.Add(wallet);
        EWalletService service = CreateService(wallets, transactions);
        var result = await service.PayAsync(wallet.Id, 1500m, "Grocery shopping");
        Assert.True(result.IsFailure);
        Assert.Equal("Amount exceeds the daily limit.", result.Error);
        Assert.Equal(5000m, wallet.Balance.Amount);
        Assert.Empty(transactions);
    }
}
