using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class InterestRateChangeService : IInterestRateChangeService
{
    private readonly IRepository<InterestRateChange> _changes;
    private readonly IRepository<Employee> _employees;

    public InterestRateChangeService(IRepository<InterestRateChange> changes, IRepository<Employee> employees)
    {
        _changes = changes;
        _employees = employees;
    }

    public async Task<IReadOnlyList<InterestRateChange>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InterestRateChange> changes = await _changes.GetAllAsync(cancellationToken);
        return changes.OrderByDescending(c => c.CreatedAt).ToList();
    }

    public async Task<Result<InterestRateChange>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InterestRateChange? change = await _changes.GetByIdAsync(id, cancellationToken);
        if (change is null)
        {
            return Result<InterestRateChange>.Failure("Interest rate change not found.");
        }

        return Result<InterestRateChange>.Success(change);
    }

    public async Task<Result<InterestRateChange>> CreateAsync(InterestRateChange change, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(change, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<InterestRateChange>.Failure(validation.Error!);
        }

        await _changes.AddAsync(change, cancellationToken);
        return Result<InterestRateChange>.Success(change);
    }

    public async Task<Result<InterestRateChange>> UpdateAsync(InterestRateChange change, CancellationToken cancellationToken = default)
    {
        InterestRateChange? existing = await _changes.GetByIdAsync(change.Id, cancellationToken);
        if (existing is null)
        {
            return Result<InterestRateChange>.Failure("Interest rate change not found.");
        }

        Result validation = await ValidateAsync(change, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<InterestRateChange>.Failure(validation.Error!);
        }

        await _changes.UpdateAsync(change, cancellationToken);
        return Result<InterestRateChange>.Success(change);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InterestRateChange? change = await _changes.GetByIdAsync(id, cancellationToken);
        if (change is null)
        {
            return Result.Failure("Interest rate change not found.");
        }

        await _changes.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _changes.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<InterestRateChange>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<InterestRateChange> changes = await _changes.FindAsync(
            c => c.Reason.Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return changes.OrderByDescending(c => c.CreatedAt).ToList();
    }

    private async Task<Result> ValidateAsync(InterestRateChange change, CancellationToken cancellationToken)
    {
        if (change.NewRate < 0)
        {
            return Result.Failure("New rate cannot be negative.");
        }

        if (change.NewRate == change.OldRate)
        {
            return Result.Failure("New rate must be different from old rate.");
        }

        Employee? employee = await _employees.GetByIdAsync(change.ChangedBy, cancellationToken);
        if (employee is null)
        {
            return Result.Failure("Employee not found.");
        }

        if (string.IsNullOrWhiteSpace(change.Reason))
        {
            return Result.Failure("Reason is required.");
        }

        return Result.Success();
    }
}
