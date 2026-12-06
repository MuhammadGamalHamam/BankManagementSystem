using BankManagementSystem.Domain.ValueObjects;
using Xunit;

namespace BankManagementSystem.Tests;

public class MoneyTests
{
    [Fact]
    public void Constructor_WithNegativeAmount_IsAllowedForOverdraftBalances()
    {
        Money money = new Money(-5m, "EGP");
        Assert.Equal(-5m, money.Amount);
        Assert.Equal("EGP", money.Currency);
    }

    [Fact]
    public void Constructor_WithEmptyCurrency_ThrowsArgumentException()
    {
        Assert.Equal("Currency must be exactly 3 letters.", Assert.Throws<ArgumentException>(() => new Money(100m, "")).Message);
    }

    [Fact]
    public void Constructor_WithTwoLetterCurrency_ThrowsArgumentException()
    {
        Assert.Equal("Currency must be exactly 3 letters.", Assert.Throws<ArgumentException>(() => new Money(100m, "EG")).Message);
    }

    [Fact]
    public void Constructor_WithFourLetterCurrency_ThrowsArgumentException()
    {
        Assert.Equal("Currency must be exactly 3 letters.", Assert.Throws<ArgumentException>(() => new Money(100m, "EGPP")).Message);
    }

    [Fact]
    public void Add_DifferentCurrencies_ThrowsInvalidOperationException()
    {
        Money usd = new(100m, "USD");
        Money egp = new(50m, "EGP");
        Assert.Equal("Currencies must match.", Assert.Throws<InvalidOperationException>(() => usd + egp).Message);
    }

    [Fact]
    public void Add_SameCurrency_ReturnsCorrectSum()
    {
        Money first = new(100m, "USD");
        Money second = new(50m, "USD");
        Money result = first + second;
        Assert.Equal(150m, result.Amount);
        Assert.Equal("USD", result.Currency);
    }

    [Fact]
    public void Subtract_SameCurrency_ReturnsCorrectDifference()
    {
        Money first = new(100m, "EGP");
        Money second = new(30m, "EGP");
        Money result = first - second;
        Assert.Equal(70m, result.Amount);
        Assert.Equal("EGP", result.Currency);
    }

    [Fact]
    public void Comparisons_SameCurrency_WorkCorrectly()
    {
        Money small = new(50m, "EGP");
        Money large = new(100m, "EGP");
        Money equal = new(50m, "EGP");
        Assert.True(small < large);
        Assert.True(large > small);
        Assert.True(small == equal);
        Assert.True(small <= equal);
        Assert.True(large >= small);
    }

    [Fact]
    public void Zero_WithEgpCurrency_ReturnsZeroAmount()
    {
        Money zero = Money.Zero("EGP");
        Assert.Equal(0m, zero.Amount);
        Assert.Equal("EGP", zero.Currency);
    }

    [Fact]
    public void Constructor_WithLowercaseCurrency_NormalizesToUppercase()
    {
        Money money = new(10m, "usd");
        Assert.Equal("USD", money.Currency);
    }
}
