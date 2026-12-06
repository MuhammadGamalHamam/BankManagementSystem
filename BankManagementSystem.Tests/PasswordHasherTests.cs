using System.Reflection;
using BankManagementSystem.Domain.Entities;
using Xunit;

namespace BankManagementSystem.Tests;

public class PasswordHasherTests
{
    private const string HasherTypeName = "BankManagementSystem.Application.Services.PasswordHasher";
    private const string AdminPassword = "DemoAdmin123!";
    private const string AdminUsername = "admin";

    private static Type GetHasherType()
    {
        Type? hasherType = typeof(Account).Assembly.GetType(HasherTypeName);
        if (hasherType is null)
        {
            Assert.Fail("Blocked on Worker 5: PasswordHasher type '" + HasherTypeName + "' was not found in the main project.");
        }
        return hasherType!;
    }

    private static string InvokeHashMethod(Type hasherType, string methodName, string password)
    {
        MethodInfo method = hasherType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static)!;
        return (string)method.Invoke(null, new object[] { password })!;
    }

    private static string InvokeSeededHashMethod(Type hasherType, string password, string username)
    {
        MethodInfo method = hasherType.GetMethod("HashPasswordWithSeedSalt", BindingFlags.Public | BindingFlags.Static)!;
        return (string)method.Invoke(null, new object[] { password, username })!;
    }

    private static bool InvokeVerifyMethod(Type hasherType, string password, string stored)
    {
        MethodInfo method = hasherType.GetMethod("VerifyPassword", BindingFlags.Public | BindingFlags.Static)!;
        return (bool)method.Invoke(null, new object[] { password, stored })!;
    }

    [Fact]
    public void Constants_MatchAgreedValues()
    {
        Type hasherType = GetHasherType();
        Assert.Equal(600000, (int)hasherType.GetField("Iterations")!.GetRawConstantValue()!);
        Assert.Equal(32, (int)hasherType.GetField("SaltSize")!.GetRawConstantValue()!);
        Assert.Equal(32, (int)hasherType.GetField("HashSize")!.GetRawConstantValue()!);
    }

    [Fact]
    public void VerifyPassword_CorrectPassword_ReturnsTrue()
    {
        Type hasherType = GetHasherType();
        string stored = InvokeHashMethod(hasherType, "HashPassword", "Secret123");
        Assert.True(InvokeVerifyMethod(hasherType, "Secret123", stored));
    }

    [Fact]
    public void VerifyPassword_WrongPassword_ReturnsFalse()
    {
        Type hasherType = GetHasherType();
        string stored = InvokeHashMethod(hasherType, "HashPassword", "Secret123");
        Assert.False(InvokeVerifyMethod(hasherType, "WrongPassword", stored));
    }

    [Fact]
    public void HashPassword_Twice_ProducesDifferentStringsThatBothVerify()
    {
        Type hasherType = GetHasherType();
        string first = InvokeHashMethod(hasherType, "HashPassword", "Secret123");
        string second = InvokeHashMethod(hasherType, "HashPassword", "Secret123");
        Assert.NotEqual(first, second);
        Assert.True(InvokeVerifyMethod(hasherType, "Secret123", first));
        Assert.True(InvokeVerifyMethod(hasherType, "Secret123", second));
    }

    [Fact]
    public void VerifyPassword_TamperedStoredString_ReturnsFalseWithoutThrowing()
    {
        Type hasherType = GetHasherType();
        string stored = InvokeHashMethod(hasherType, "HashPassword", "Secret123");
        string tampered = stored[..^1] + (stored[^1] == 'A' ? 'B' : 'A');
        Assert.False(InvokeVerifyMethod(hasherType, "Secret123", tampered));
    }

    [Fact]
    public void VerifyPassword_MalformedStoredString_ReturnsFalseWithoutThrowing()
    {
        Type hasherType = GetHasherType();
        Assert.False(InvokeVerifyMethod(hasherType, "Secret123", "garbage"));
    }

    [Fact]
    public void HashPasswordWithSeedSalt_SameInputs_ReturnsIdenticalStrings()
    {
        Type hasherType = GetHasherType();
        string first = InvokeSeededHashMethod(hasherType, AdminPassword, AdminUsername);
        string second = InvokeSeededHashMethod(hasherType, AdminPassword, AdminUsername);
        Assert.Equal(first, second);
        Assert.True(InvokeVerifyMethod(hasherType, AdminPassword, first));
    }
}
