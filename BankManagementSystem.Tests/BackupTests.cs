using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class BackupTests
{
    private static (BackupService Service, List<BackupJob> Jobs, List<BackupHistory> History) CreateService()
    {
        List<BackupJob> jobs = new();
        List<BackupHistory> history = new();
        BackupService service = new(new InMemoryRepository<BackupJob>(jobs), new InMemoryRepository<BackupHistory>(history), null);
        return (service, jobs, history);
    }

    [Fact]
    public async Task RunBackup_ActiveJob_SucceedsAndCreatesHistoryEntry()
    {
        (BackupService service, List<BackupJob> jobs, List<BackupHistory> history) = CreateService();
        var created = await service.CreateAsync(new BackupJob { JobName = "DailyBackup", DatabaseName = "BankManagementSystemDb", Schedule = "Daily 02:00", IsActive = true });
        Assert.True(created.IsSuccess);
        Assert.True(created.Value!.IsActive);
        var run = await service.RunBackupAsync(created.Value.Id);
        Assert.True(run.IsSuccess);
        Assert.Equal(BackupStatus.Success, run.Value!.Status);
        Assert.Contains("Simulated backup", run.Value.BackupFile);
        Assert.Equal(created.Value.Id, run.Value.BackupJobId);
        IReadOnlyList<BackupHistory> listed = await service.ListHistoryAsync(created.Value.Id);
        Assert.Single(listed);
        Assert.Equal(run.Value.Id, listed[0].Id);
        var refreshed = await service.GetAsync(created.Value.Id);
        Assert.NotNull(refreshed.Value!.LastRunDate);
    }

    [Fact]
    public async Task RunBackup_InactiveJob_FailsAndCreatesNoHistory()
    {
        (BackupService service, List<BackupJob> jobs, List<BackupHistory> history) = CreateService();
        var created = await service.CreateAsync(new BackupJob { JobName = "WeeklyBackup", DatabaseName = "BankManagementSystemDb", Schedule = "Weekly Sunday 03:00", IsActive = false });
        Assert.True(created.IsSuccess);
        var run = await service.RunBackupAsync(created.Value!.Id);
        Assert.True(run.IsFailure);
        Assert.Equal("Backup job is not active.", run.Error);
        Assert.Empty(history);
    }

    [Fact]
    public async Task Create_JobWithoutName_Fails()
    {
        (BackupService service, List<BackupJob> jobs, List<BackupHistory> history) = CreateService();
        var created = await service.CreateAsync(new BackupJob { JobName = "", DatabaseName = "BankManagementSystemDb", Schedule = "Daily 02:00", IsActive = true });
        Assert.True(created.IsFailure);
        Assert.Equal("Job name is required.", created.Error);
        Assert.Empty(jobs);
    }
}
