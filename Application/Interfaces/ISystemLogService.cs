using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ISystemLogService
{
    Task<IReadOnlyList<SystemLog>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<SystemLog>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<SystemLog>> CreateAsync(SystemLog log, CancellationToken cancellationToken = default);
    Task<Result<SystemLog>> UpdateAsync(SystemLog log, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<SystemLog>> LogAsync(SystemLogLevel level, string source, string message, CancellationToken cancellationToken = default);
    Task<Result<PerformanceMetric>> LogMetricAsync(string operationName, long durationMs, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PerformanceMetric>> ListSlowMetricsAsync(CancellationToken cancellationToken = default);
}
