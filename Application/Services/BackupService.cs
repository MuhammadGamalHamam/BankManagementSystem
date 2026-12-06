using Microsoft.Data.SqlClient;
using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class BackupService : IBackupService
{
    private readonly IRepository<BackupJob> _jobs;
    private readonly IRepository<BackupHistory> _history;
    private readonly string? _connectionString;

    public BackupService(IRepository<BackupJob> jobs, IRepository<BackupHistory> history, string? connectionString = null)
    {
        _jobs = jobs;
        _history = history;
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<BackupJob>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BackupJob> jobs = await _jobs.GetAllAsync(cancellationToken);
        return jobs.OrderBy(j => j.JobName).ToList();
    }

    public async Task<Result<BackupJob>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BackupJob? job = await _jobs.GetByIdAsync(id, cancellationToken);
        if (job is null)
        {
            return Result<BackupJob>.Failure("Backup job not found.");
        }

        return Result<BackupJob>.Success(job);
    }

    public async Task<Result<BackupJob>> CreateAsync(BackupJob job, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(job.JobName))
        {
            return Result<BackupJob>.Failure("Job name is required.");
        }

        if (string.IsNullOrWhiteSpace(job.DatabaseName))
        {
            return Result<BackupJob>.Failure("Database name is required.");
        }

        if (string.IsNullOrWhiteSpace(job.Schedule))
        {
            return Result<BackupJob>.Failure("Schedule is required.");
        }

        await _jobs.AddAsync(job, cancellationToken);
        return Result<BackupJob>.Success(job);
    }

    public async Task<Result<BackupJob>> UpdateAsync(BackupJob job, CancellationToken cancellationToken = default)
    {
        BackupJob? existing = await _jobs.GetByIdAsync(job.Id, cancellationToken);
        if (existing is null)
        {
            return Result<BackupJob>.Failure("Backup job not found.");
        }

        if (string.IsNullOrWhiteSpace(job.JobName))
        {
            return Result<BackupJob>.Failure("Job name is required.");
        }

        if (string.IsNullOrWhiteSpace(job.DatabaseName))
        {
            return Result<BackupJob>.Failure("Database name is required.");
        }

        if (string.IsNullOrWhiteSpace(job.Schedule))
        {
            return Result<BackupJob>.Failure("Schedule is required.");
        }

        await _jobs.UpdateAsync(job, cancellationToken);
        return Result<BackupJob>.Success(job);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BackupJob? job = await _jobs.GetByIdAsync(id, cancellationToken);
        if (job is null)
        {
            return Result.Failure("Backup job not found.");
        }

        await _jobs.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _jobs.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<BackupHistory>> RunBackupAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        BackupJob? job = await _jobs.GetByIdAsync(jobId, cancellationToken);
        if (job is null)
        {
            return Result<BackupHistory>.Failure("Backup job not found.");
        }

        if (!job.IsActive)
        {
            return Result<BackupHistory>.Failure("Backup job is not active.");
        }

        DateTime startedAt = DateTime.UtcNow;
        string fileName = job.JobName.Replace(" ", "") + "_" + startedAt.ToString("yyyyMMdd_HHmmss") + ".bak";
        string folder = Path.Combine(AppContext.BaseDirectory, "data", "backups");
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, fileName);
        BackupStatus status = BackupStatus.Success;
        long sizeBytes = 0;
        string backupFile = path;
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            backupFile = "Simulated backup (in-memory mode) - " + fileName;
        }
        else
        {
            try
            {
                string databaseName = new SqlConnectionStringBuilder(_connectionString).InitialCatalog;
                await using SqlConnection connection = new(_connectionString);
                await connection.OpenAsync(cancellationToken);
                await using SqlCommand command = new($"BACKUP DATABASE [{databaseName}] TO DISK = @path WITH INIT", connection);
                command.CommandTimeout = 300;
                command.Parameters.AddWithValue("@path", path);
                await command.ExecuteNonQueryAsync(cancellationToken);
                if (File.Exists(path))
                {
                    sizeBytes = new FileInfo(path).Length;
                }
            }
            catch (Exception ex) when (ex is SqlException or InvalidOperationException or IOException or UnauthorizedAccessException)
            {
                status = BackupStatus.Failed;
            }
        }

        DateTime finishedAt = DateTime.UtcNow;
        BackupHistory history = new()
        {
            BackupJobId = jobId,
            BackupFile = backupFile,
            SizeBytes = sizeBytes,
            Status = status,
            StartedAt = startedAt,
            FinishedAt = finishedAt
        };
        await _history.AddAsync(history, cancellationToken);
        job.LastRunDate = startedAt;
        await _jobs.UpdateAsync(job, cancellationToken);
        if (status == BackupStatus.Failed)
        {
            return Result<BackupHistory>.Failure("Backup failed. See backup history for details.");
        }

        return Result<BackupHistory>.Success(history);
    }

    public async Task<IReadOnlyList<BackupHistory>> ListHistoryAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BackupHistory> history = await _history.FindAsync(h => h.BackupJobId == jobId, cancellationToken);
        return history.OrderByDescending(h => h.StartedAt).ToList();
    }
}
