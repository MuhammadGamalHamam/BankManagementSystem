using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class SmsLogService : ISmsLogService
{
    private readonly IRepository<SmsLog> _smsLogs;
    private readonly IRepository<Customer> _customers;

    public SmsLogService(IRepository<SmsLog> smsLogs, IRepository<Customer> customers)
    {
        _smsLogs = smsLogs;
        _customers = customers;
    }

    public async Task<IReadOnlyList<SmsLog>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<SmsLog> smsLogs = await _smsLogs.GetAllAsync(cancellationToken);
        return smsLogs.OrderByDescending(s => s.CreatedAt).ToList();
    }

    public async Task<Result<SmsLog>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SmsLog? smsLog = await _smsLogs.GetByIdAsync(id, cancellationToken);
        if (smsLog is null)
        {
            return Result<SmsLog>.Failure("SMS log not found.");
        }

        return Result<SmsLog>.Success(smsLog);
    }

    public async Task<Result<SmsLog>> CreateAsync(SmsLog smsLog, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(smsLog, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<SmsLog>.Failure(validation.Error!);
        }

        await _smsLogs.AddAsync(smsLog, cancellationToken);
        return Result<SmsLog>.Success(smsLog);
    }

    public async Task<Result<SmsLog>> UpdateAsync(SmsLog smsLog, CancellationToken cancellationToken = default)
    {
        SmsLog? existing = await _smsLogs.GetByIdAsync(smsLog.Id, cancellationToken);
        if (existing is null)
        {
            return Result<SmsLog>.Failure("SMS log not found.");
        }

        Result validation = await ValidateAsync(smsLog, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<SmsLog>.Failure(validation.Error!);
        }

        await _smsLogs.UpdateAsync(smsLog, cancellationToken);
        return Result<SmsLog>.Success(smsLog);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SmsLog? smsLog = await _smsLogs.GetByIdAsync(id, cancellationToken);
        if (smsLog is null)
        {
            return Result.Failure("SMS log not found.");
        }

        await _smsLogs.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _smsLogs.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<SmsLog>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<SmsLog> smsLogs = await _smsLogs.FindAsync(
            s => s.PhoneNumber.Contains(term, StringComparison.OrdinalIgnoreCase)
                || s.Message.Contains(term, StringComparison.OrdinalIgnoreCase)
                || s.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return smsLogs.OrderByDescending(s => s.CreatedAt).ToList();
    }

    public async Task<Result<SmsLog>> MarkDeliveredAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SmsLog? smsLog = await _smsLogs.GetByIdAsync(id, cancellationToken);
        if (smsLog is null)
        {
            return Result<SmsLog>.Failure("SMS log not found.");
        }

        if (smsLog.Status != SmsStatus.Sent)
        {
            return Result<SmsLog>.Failure("Only a sent SMS can be marked delivered.");
        }

        smsLog.Status = SmsStatus.Delivered;
        await _smsLogs.UpdateAsync(smsLog, cancellationToken);
        return Result<SmsLog>.Success(smsLog);
    }

    public async Task<Result<SmsLog>> MarkFailedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SmsLog? smsLog = await _smsLogs.GetByIdAsync(id, cancellationToken);
        if (smsLog is null)
        {
            return Result<SmsLog>.Failure("SMS log not found.");
        }

        if (smsLog.Status != SmsStatus.Sent)
        {
            return Result<SmsLog>.Failure("Only a sent SMS can be marked failed.");
        }

        smsLog.Status = SmsStatus.Failed;
        await _smsLogs.UpdateAsync(smsLog, cancellationToken);
        return Result<SmsLog>.Success(smsLog);
    }

    private async Task<Result> ValidateAsync(SmsLog smsLog, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(smsLog.PhoneNumber))
        {
            return Result.Failure("Phone number is required.");
        }

        if (string.IsNullOrWhiteSpace(smsLog.Message))
        {
            return Result.Failure("Message is required.");
        }

        Customer? customer = await _customers.GetByIdAsync(smsLog.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        return Result.Success();
    }
}
