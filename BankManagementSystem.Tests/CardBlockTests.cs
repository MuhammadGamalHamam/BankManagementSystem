using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Exceptions;
using Xunit;

namespace BankManagementSystem.Tests;

public class CardBlockTests
{
    private static Card CreateCard(CardStatus status)
    {
        return new Card
        {
            AccountId = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            CardNumber = "1234567890123456",
            CardType = CardType.Debit,
            ExpiryDate = DateTime.Today.AddYears(2),
            Status = status,
            DailyLimit = 5000m
        };
    }

    [Fact]
    public void Block_ActiveCard_SetsBlockedStatus()
    {
        Card card = CreateCard(CardStatus.Active);
        card.Block();
        Assert.Equal(CardStatus.Blocked, card.Status);
    }

    [Fact]
    public void Block_BlockedCard_ThrowsValidationException()
    {
        Card card = CreateCard(CardStatus.Active);
        card.Block();
        Assert.Equal("Only an active card can be blocked.", Assert.Throws<ValidationException>(() => card.Block()).Message);
    }

    [Fact]
    public void Unblock_BlockedCard_SetsActiveStatus()
    {
        Card card = CreateCard(CardStatus.Blocked);
        card.Unblock();
        Assert.Equal(CardStatus.Active, card.Status);
    }

    [Fact]
    public void Unblock_ActiveCard_ThrowsValidationException()
    {
        Card card = CreateCard(CardStatus.Active);
        Assert.Equal("Only a blocked card can be unblocked.", Assert.Throws<ValidationException>(() => card.Unblock()).Message);
    }

    [Fact]
    public void Block_ExpiredCard_ThrowsValidationException()
    {
        Card card = CreateCard(CardStatus.Expired);
        Assert.Throws<ValidationException>(() => card.Block());
    }

    [Fact]
    public void BlockThenUnblock_ActiveCard_ReturnsToActiveStatus()
    {
        Card card = CreateCard(CardStatus.Active);
        card.Block();
        card.Unblock();
        Assert.Equal(CardStatus.Active, card.Status);
    }
}
