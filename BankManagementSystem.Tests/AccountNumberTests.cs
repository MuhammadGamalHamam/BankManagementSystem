using BankManagementSystem.Domain.ValueObjects;
using Xunit;

namespace BankManagementSystem.Tests;

public class AccountNumberTests
{
    [Fact]
    public void Constructor_WithThreeDigits_ThrowsArgumentException()
    {
        Assert.Equal("Account number must be exactly 10 digits.", Assert.Throws<ArgumentException>(() => new AccountNumber("123")).Message);
    }

    [Fact]
    public void Constructor_WithElevenDigits_ThrowsArgumentException()
    {
        Assert.Equal("Account number must be exactly 10 digits.", Assert.Throws<ArgumentException>(() => new AccountNumber("10000000001")).Message);
    }

    [Fact]
    public void Constructor_WithNonDigitCharacter_ThrowsArgumentException()
    {
        Assert.Equal("Account number must be exactly 10 digits.", Assert.Throws<ArgumentException>(() => new AccountNumber("100000000A")).Message);
    }

    [Fact]
    public void Constructor_WithValidTenDigits_AcceptsAndToStringReturnsIt()
    {
        AccountNumber number = new("1000000001");
        Assert.Equal("1000000001", number.Value);
        Assert.Equal("1000000001", number.ToString());
    }

    [Fact]
    public void Parse_WithValidValue_ReturnsAccountNumber()
    {
        AccountNumber number = AccountNumber.Parse("1000000001");
        Assert.Equal("1000000001", number.Value);
    }

    [Fact]
    public void Parse_WithInvalidValue_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => AccountNumber.Parse("123"));
    }

    [Fact]
    public void TryParse_WithValidValue_ReturnsTrue()
    {
        bool success = AccountNumber.TryParse("1000000001", out AccountNumber result);
        Assert.True(success);
        Assert.Equal("1000000001", result.Value);
    }

    [Fact]
    public void TryParse_WithInvalidValue_ReturnsFalse()
    {
        bool success = AccountNumber.TryParse("123", out AccountNumber _);
        Assert.False(success);
    }
}
