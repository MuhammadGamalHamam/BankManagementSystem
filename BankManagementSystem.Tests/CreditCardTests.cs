using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class CreditCardTests
{
    private static CreditCard CreateCard(decimal creditLimit, decimal availableCredit, decimal usedCredit)
    {
        return new CreditCard
        {
            CustomerId = Guid.NewGuid(),
            AccountId = Guid.NewGuid(),
            CardNumber = "4111111111111111",
            CreditLimit = creditLimit,
            AvailableCredit = availableCredit,
            UsedCredit = usedCredit,
            InterestRate = 18m,
            MinimumDue = 100m,
            DueDate = DateTime.Today.AddDays(20),
            Status = CreditCardStatus.Active,
            ExpiryDate = DateTime.Today.AddYears(2)
        };
    }

    private static CreditCardService CreateService(List<CreditCard> cards, List<CreditCardTransaction> transactions, List<RewardPoint> rewards)
    {
        return new CreditCardService(new InMemoryRepository<CreditCard>(cards), new InMemoryRepository<CreditCardTransaction>(transactions), new InMemoryRepository<RewardPoint>(rewards), new InMemoryCustomerRepository(new List<Customer>()), new InMemoryAccountRepository(new List<Account>()));
    }

    [Fact]
    public async Task Purchase_WithinLimit_SucceedsAndReducesAvailableCredit()
    {
        List<CreditCard> cards = new();
        List<CreditCardTransaction> transactions = new();
        List<RewardPoint> rewards = new();
        CreditCard card = CreateCard(10000m, 10000m, 0m);
        cards.Add(card);
        CreditCardService service = CreateService(cards, transactions, rewards);
        var result = await service.PurchaseAsync(card.Id, "Test Store", 2500m);
        Assert.True(result.IsSuccess);
        Assert.Equal(7500m, card.AvailableCredit);
        Assert.Equal(2500m, card.UsedCredit);
        Assert.Single(transactions);
        Assert.Equal(CreditCardTransactionType.Purchase, transactions[0].Type);
        Assert.Single(rewards);
        Assert.Equal(25, rewards[0].Points);
    }

    [Fact]
    public async Task Purchase_OverLimit_FailsAndLeavesAvailableCreditUnchanged()
    {
        List<CreditCard> cards = new();
        List<CreditCardTransaction> transactions = new();
        List<RewardPoint> rewards = new();
        CreditCard card = CreateCard(10000m, 10000m, 0m);
        cards.Add(card);
        CreditCardService service = CreateService(cards, transactions, rewards);
        var result = await service.PurchaseAsync(card.Id, "Test Store", 10001m);
        Assert.True(result.IsFailure);
        Assert.Equal("Amount exceeds available credit.", result.Error);
        Assert.Equal(10000m, card.AvailableCredit);
        Assert.Equal(0m, card.UsedCredit);
        Assert.Empty(transactions);
    }

    [Fact]
    public async Task Reverse_CompletedPurchase_RestoresAvailableCredit()
    {
        List<CreditCard> cards = new();
        List<CreditCardTransaction> transactions = new();
        List<RewardPoint> rewards = new();
        CreditCard card = CreateCard(10000m, 10000m, 0m);
        cards.Add(card);
        CreditCardService service = CreateService(cards, transactions, rewards);
        var purchase = await service.PurchaseAsync(card.Id, "Test Store", 2500m);
        Assert.True(purchase.IsSuccess);
        Assert.Equal(7500m, card.AvailableCredit);
        var reverse = await service.ReverseAsync(card.Id, purchase.Value!.Id);
        Assert.True(reverse.IsSuccess);
        Assert.Equal(10000m, card.AvailableCredit);
        Assert.Equal(0m, card.UsedCredit);
        Assert.Equal(CreditCardTransactionType.Refund, reverse.Value!.Type);
    }

    [Fact]
    public async Task PayBill_ValidAmount_ReducesUsedCredit()
    {
        List<CreditCard> cards = new();
        List<CreditCardTransaction> transactions = new();
        List<RewardPoint> rewards = new();
        CreditCard card = CreateCard(10000m, 10000m, 0m);
        cards.Add(card);
        CreditCardService service = CreateService(cards, transactions, rewards);
        var purchase = await service.PurchaseAsync(card.Id, "Test Store", 2500m);
        Assert.True(purchase.IsSuccess);
        var payment = await service.PayBillAsync(card.Id, 1000m);
        Assert.True(payment.IsSuccess);
        Assert.Equal(1500m, card.UsedCredit);
        Assert.Equal(8500m, card.AvailableCredit);
        Assert.Equal(CreditCardTransactionType.Payment, payment.Value!.Type);
    }

    [Fact]
    public async Task PayBill_OverUsedCredit_FailsAndLeavesBalanceUnchanged()
    {
        List<CreditCard> cards = new();
        List<CreditCardTransaction> transactions = new();
        List<RewardPoint> rewards = new();
        CreditCard card = CreateCard(10000m, 10000m, 0m);
        cards.Add(card);
        CreditCardService service = CreateService(cards, transactions, rewards);
        var purchase = await service.PurchaseAsync(card.Id, "Test Store", 2500m);
        Assert.True(purchase.IsSuccess);
        var payment = await service.PayBillAsync(card.Id, 3000m);
        Assert.True(payment.IsFailure);
        Assert.Equal("Payment cannot exceed used credit.", payment.Error);
        Assert.Equal(2500m, card.UsedCredit);
        Assert.Equal(7500m, card.AvailableCredit);
    }
}
