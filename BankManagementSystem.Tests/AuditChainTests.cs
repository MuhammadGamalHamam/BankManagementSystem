using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class AuditChainTests
{
    private static (AuditService Service, List<AuditLog> Logs) CreateService()
    {
        List<AuditLog> logs = new();
        AuditService service = new(new InMemoryRepository<AuditLog>(logs));
        return (service, logs);
    }

    [Fact]
    public async Task VerifyChain_EmptyLog_IsValidWithZeroChecked()
    {
        (AuditService service, List<AuditLog> logs) = CreateService();
        (bool isValid, int checkedCount, Guid? brokenAtId) = await service.VerifyChainAsync();
        Assert.True(isValid);
        Assert.Equal(0, checkedCount);
        Assert.Null(brokenAtId);
    }

    [Fact]
    public async Task Log_OneEntry_VerifyChainIsValid()
    {
        (AuditService service, List<AuditLog> logs) = CreateService();
        AuditLog log = await service.LogAsync("admin", "Create", "Account", "ACC-001", "Account created.");
        Assert.False(string.IsNullOrWhiteSpace(log.Hash));
        Assert.Equal(string.Empty, log.PreviousHash);
        (bool isValid, int checkedCount, Guid? brokenAtId) = await service.VerifyChainAsync();
        Assert.True(isValid);
        Assert.Equal(1, checkedCount);
        Assert.Null(brokenAtId);
    }

    [Fact]
    public async Task Log_TwoEntries_VerifyChainIsValid()
    {
        (AuditService service, List<AuditLog> logs) = CreateService();
        AuditLog first = await service.LogAsync("admin", "Create", "Account", "ACC-001", "Account created.");
        await Task.Delay(20);
        AuditLog second = await service.LogAsync("teller1", "Deposit", "Transaction", "TXN-001", "Deposit of 1000.");
        Assert.Equal(first.Hash, second.PreviousHash);
        Assert.NotEqual(first.Hash, second.Hash);
        (bool isValid, int checkedCount, Guid? brokenAtId) = await service.VerifyChainAsync();
        Assert.True(isValid);
        Assert.Equal(2, checkedCount);
        Assert.Null(brokenAtId);
    }

    [Fact]
    public async Task VerifyChain_TamperedEntry_ReportsInvalidAndBrokenAtId()
    {
        (AuditService service, List<AuditLog> logs) = CreateService();
        AuditLog first = await service.LogAsync("admin", "Create", "Account", "ACC-001", "Account created.");
        await Task.Delay(20);
        AuditLog second = await service.LogAsync("teller1", "Deposit", "Transaction", "TXN-001", "Deposit of 1000.");
        (bool beforeValid, int beforeCount, Guid? beforeBroken) = await service.VerifyChainAsync();
        Assert.True(beforeValid);
        Assert.Equal(2, beforeCount);
        logs[0].Details = "Tampered details.";
        (bool isValid, int checkedCount, Guid? brokenAtId) = await service.VerifyChainAsync();
        Assert.False(isValid);
        Assert.NotNull(brokenAtId);
        Assert.Equal(first.Id, brokenAtId);
    }
}
