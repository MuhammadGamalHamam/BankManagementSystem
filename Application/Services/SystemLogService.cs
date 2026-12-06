using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class SystemLogService : ISystemLogService
{
    private readonly IRepository<SystemLog> _logs;
    private readonly IRepository<PerformanceMetric> _metrics;

    public SystemLogService(IRepository<SystemLog> logs, IRepository<PerformanceMetric> metrics)
    {
        _logs = logs;
        _metrics = metrics;
    }

    public async Task<IReadOnlyList<SystemLog>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<SystemLog> logs = await _logs.GetAllAsync(cancellationToken);
        return logs.OrderByDescending(l => l.LoggedAt).ToList();
    }

    public async Task<Result<SystemLog>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SystemLog? log = await _logs.GetByIdAsync(id, cancellationToken);
        if (log is null)
        {
            return Result<SystemLog>.Failure("System log not found.");
        }

        return Result<SystemLog>.Success(log);
    }

    public async Task<Result<SystemLog>> CreateAsync(SystemLog log, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(log.Source))
        {
            return Result<SystemLog>.Failure("Log source is required.");
        }

        if (string.IsNullOrWhiteSpace(log.Message))
        {
            return Result<SystemLog>.Failure("Log message is required.");
        }

        if (log.LoggedAt == default)
        {
            log.LoggedAt = DateTime.UtcNow;
        }

        await _logs.AddAsync(log, cancellationToken);
        return Result<SystemLog>.Success(log);
    }

    public async Task<Result<SystemLog>> UpdateAsync(SystemLog log, CancellationToken cancellationToken = default)
    {
        SystemLog? existing = await _logs.GetByIdAsync(log.Id, cancellationToken);
        if (existing is null)
        {
            return Result<SystemLog>.Failure("System log not found.");
        }

        if (string.IsNullOrWhiteSpace(log.Source))
        {
            return Result<SystemLog>.Failure("Log source is required.");
        }

        if (string.IsNullOrWhiteSpace(log.Message))
        {
            return Result<SystemLog>.Failure("Log message is required.");
        }

        await _logs.UpdateAsync(log, cancellationToken);
        return Result<SystemLog>.Success(log);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SystemLog? log = await _logs.GetByIdAsync(id, cancellationToken);
        if (log is null)
        {
            return Result.Failure("System log not found.");
        }

        await _logs.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _logs.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<SystemLog>> LogAsync(SystemLogLevel level, string source, string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            return Result<SystemLog>.Failure("Log source is required.");
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            return Result<SystemLog>.Failure("Log message is required.");
        }

        SystemLog log = new()
        {
            LogLevel = level,
            Source = source,
            Message = message,
            LoggedAt = DateTime.UtcNow
        };
        await _logs.AddAsync(log, cancellationToken);
        return Result<SystemLog>.Success(log);
    }

    public async Task<Result<PerformanceMetric>> LogMetricAsync(string operationName, long durationMs, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(operationName))
        {
            return Result<PerformanceMetric>.Failure("Operation name is required.");
        }

        if (durationMs < 0)
        {
            return Result<PerformanceMetric>.Failure("Duration must not be negative.");
        }

        PerformanceMetric metric = new()
        {
            OperationName = operationName,
            DurationMs = durationMs,
            ExecutedAt = DateTime.UtcNow,
            WasSlow = durationMs > 1000
        };
        await _metrics.AddAsync(metric, cancellationToken);
        return Result<PerformanceMetric>.Success(metric);
    }

    public async Task<IReadOnlyList<PerformanceMetric>> ListSlowMetricsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PerformanceMetric> metrics = await _metrics.FindAsync(m => m.WasSlow, cancellationToken);
        return metrics.OrderByDescending(m => m.DurationMs).ToList();
    }
}
