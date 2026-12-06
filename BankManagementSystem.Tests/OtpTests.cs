using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class OtpTests
{
    private static OtpService CreateService(List<OtpCode> codes)
    {
        return new OtpService(new InMemoryRepository<OtpCode>(codes));
    }

    [Fact]
    public async Task Verify_CorrectCode_Succeeds()
    {
        List<OtpCode> codes = new();
        OtpService service = CreateService(codes);
        Guid userId = Guid.NewGuid();
        var generated = await service.GenerateAsync(userId, "Login");
        Assert.True(generated.IsSuccess);
        Assert.Equal(6, generated.Value!.Code.Length);
        Assert.False(generated.Value.IsUsed);
        Assert.True(generated.Value.ExpiryDate > DateTime.UtcNow);
        var verified = await service.VerifyAsync(userId, generated.Value.Code, "Login");
        Assert.True(verified.IsSuccess);
        Assert.True(verified.Value);
        Assert.True(generated.Value.IsUsed);
    }

    [Fact]
    public async Task Verify_WrongCode_FailsAndLeavesCodeUnused()
    {
        List<OtpCode> codes = new();
        OtpService service = CreateService(codes);
        Guid userId = Guid.NewGuid();
        var generated = await service.GenerateAsync(userId, "Login");
        Assert.True(generated.IsSuccess);
        var verified = await service.VerifyAsync(userId, "000000", "Login");
        Assert.True(verified.IsFailure);
        Assert.Equal("Invalid verification code.", verified.Error);
        Assert.False(generated.Value!.IsUsed);
        Assert.Equal(1, generated.Value.Attempts);
    }

    [Fact]
    public async Task Verify_ExpiredCode_Fails()
    {
        Guid userId = Guid.NewGuid();
        OtpCode expired = new()
        {
            AppUserId = userId,
            Code = "123456",
            Purpose = "Login",
            ExpiryDate = DateTime.UtcNow.AddMinutes(-1),
            IsUsed = false,
            Attempts = 0
        };
        List<OtpCode> codes = new() { expired };
        OtpService service = CreateService(codes);
        var verified = await service.VerifyAsync(userId, "123456", "Login");
        Assert.True(verified.IsFailure);
        Assert.Equal("This code has expired.", verified.Error);
    }

    [Fact]
    public async Task Verify_UsedCode_CannotBeReused()
    {
        List<OtpCode> codes = new();
        OtpService service = CreateService(codes);
        Guid userId = Guid.NewGuid();
        var generated = await service.GenerateAsync(userId, "Login");
        Assert.True(generated.IsSuccess);
        var first = await service.VerifyAsync(userId, generated.Value!.Code, "Login");
        Assert.True(first.IsSuccess);
        var second = await service.VerifyAsync(userId, generated.Value.Code, "Login");
        Assert.True(second.IsFailure);
        Assert.Equal("Invalid or expired verification code.", second.Error);
    }

    [Fact]
    public async Task Verify_WrongPurpose_Fails()
    {
        List<OtpCode> codes = new();
        OtpService service = CreateService(codes);
        Guid userId = Guid.NewGuid();
        var generated = await service.GenerateAsync(userId, "Login");
        Assert.True(generated.IsSuccess);
        var verified = await service.VerifyAsync(userId, generated.Value!.Code, "Transfer");
        Assert.True(verified.IsFailure);
        Assert.Equal("Invalid or expired verification code.", verified.Error);
    }
}
