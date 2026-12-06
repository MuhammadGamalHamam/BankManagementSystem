using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class CardlessTests
{
    private static SavingsAccount CreateSavingsAccount(decimal balance)
    {
        return new SavingsAccount(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new AccountNumber("1000000001"), "EGP", new Money(balance, "EGP"), AccountStatus.Active, DateTime.Today, 5m, 0m);
    }

    private static (CardlessWithdrawalService Service, SavingsAccount Account, List<CardlessWithdrawal> Withdrawals) CreateService(decimal balance)
    {
        List<CardlessWithdrawal> withdrawals = new();
        List<Account> accounts = new() { CreateSavingsAccount(balance) };
        List<Transaction> transactions = new();
        CardlessWithdrawalService service = new(new InMemoryRepository<CardlessWithdrawal>(withdrawals), new InMemoryRepository<Account>(accounts), new InMemoryRepository<Transaction>(transactions));
        return (service, (SavingsAccount)accounts[0], withdrawals);
    }

    [Fact]
    public async Task Redeem_CorrectCodeWithin15Minutes_SucceedsAndDebitsAccount()
    {
        (CardlessWithdrawalService service, SavingsAccount account, List<CardlessWithdrawal> withdrawals) = CreateService(1000m);
        var requested = await service.RequestCodeAsync(account.Id, 200m);
        Assert.True(requested.IsSuccess);
        Assert.False(string.IsNullOrWhiteSpace(requested.Value!.Code));
        Assert.Equal(CardlessWithdrawalStatus.Pending, requested.Value.Status);
        Assert.True(requested.Value.ExpiryDate > DateTime.UtcNow.AddMinutes(14));
        Assert.True(requested.Value.ExpiryDate <= DateTime.UtcNow.AddMinutes(16));
        var redeemed = await service.RedeemAsync(requested.Value.Code);
        Assert.True(redeemed.IsSuccess);
        Assert.Equal(CardlessWithdrawalStatus.Redeemed, redeemed.Value!.Status);
        Assert.NotNull(redeemed.Value.WithdrawnDate);
        Assert.Equal(800m, account.Balance.Amount);
    }

    [Fact]
    public async Task Redeem_ExpiredCode_FailsAndMarksWithdrawalExpired()
    {
        (CardlessWithdrawalService service, SavingsAccount account, List<CardlessWithdrawal> withdrawals) = CreateService(1000m);
        CardlessWithdrawal expired = new()
        {
            AccountId = account.Id,
            Code = "123456",
            Amount = 200m,
            ExpiryDate = DateTime.UtcNow.AddMinutes(-1),
            Status = CardlessWithdrawalStatus.Pending
        };
        withdrawals.Add(expired);
        var redeemed = await service.RedeemAsync("123456");
        Assert.True(redeemed.IsFailure);
        Assert.Equal("Withdrawal code has expired.", redeemed.Error);
        Assert.Equal(CardlessWithdrawalStatus.Expired, expired.Status);
        Assert.Equal(1000m, account.Balance.Amount);
    }

    [Fact]
    public async Task Redeem_WrongCode_FailsAndLeavesBalanceUnchanged()
    {
        (CardlessWithdrawalService service, SavingsAccount account, List<CardlessWithdrawal> withdrawals) = CreateService(1000m);
        var requested = await service.RequestCodeAsync(account.Id, 200m);
        Assert.True(requested.IsSuccess);
        var redeemed = await service.RedeemAsync("000000");
        Assert.True(redeemed.IsFailure);
        Assert.Equal("Cardless withdrawal not found.", redeemed.Error);
        Assert.Equal(1000m, account.Balance.Amount);
        Assert.Equal(CardlessWithdrawalStatus.Pending, requested.Value!.Status);
    }

    [Fact]
    public async Task Redeem_SameCodeTwice_SecondRedeemFails()
    {
        (CardlessWithdrawalService service, SavingsAccount account, List<CardlessWithdrawal> withdrawals) = CreateService(1000m);
        var requested = await service.RequestCodeAsync(account.Id, 200m);
        Assert.True(requested.IsSuccess);
        var first = await service.RedeemAsync(requested.Value!.Code);
        Assert.True(first.IsSuccess);
        Assert.Equal(800m, account.Balance.Amount);
        var second = await service.RedeemAsync(requested.Value.Code);
        Assert.True(second.IsFailure);
        Assert.Equal("Only a pending withdrawal can be redeemed.", second.Error);
        Assert.Equal(800m, account.Balance.Amount);
    }
}
