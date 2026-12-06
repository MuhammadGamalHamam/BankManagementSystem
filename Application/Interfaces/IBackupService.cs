using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IBackupService
{
    Task<IReadOnlyList<BackupJob>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<BackupJob>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<BackupJob>> CreateAsync(BackupJob job, CancellationToken cancellationToken = default);
    Task<Result<BackupJob>> UpdateAsync(BackupJob job, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<BackupHistory>> RunBackupAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BackupHistory>> ListHistoryAsync(Guid jobId, CancellationToken cancellationToken = default);
}
