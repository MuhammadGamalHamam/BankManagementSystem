using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class CashLimitService : ICashLimitService
{
    private readonly IRepository<BranchCashLimit> _limits;
    private readonly IRepository<Branch> _branches;

    public CashLimitService(IRepository<BranchCashLimit> limits, IRepository<Branch> branches)
    {
        _limits = limits;
        _branches = branches;
    }

    public async Task<IReadOnlyList<BranchCashLimit>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BranchCashLimit> limits = await _limits.GetAllAsync(cancellationToken);
        return limits.OrderByDescending(l => l.LimitDate).ToList();
    }

    public async Task<Result<BranchCashLimit>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BranchCashLimit? limit = await _limits.GetByIdAsync(id, cancellationToken);
        if (limit is null)
        {
            return Result<BranchCashLimit>.Failure("Branch cash limit not found.");
        }

        return Result<BranchCashLimit>.Success(limit);
    }

    public async Task<Result<BranchCashLimit>> CreateAsync(BranchCashLimit limit, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(limit, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<BranchCashLimit>.Failure(validation.Error!);
        }

        await _limits.AddAsync(limit, cancellationToken);
        return Result<BranchCashLimit>.Success(limit);
    }

    public async Task<Result<BranchCashLimit>> UpdateAsync(BranchCashLimit limit, CancellationToken cancellationToken = default)
    {
        BranchCashLimit? existing = await _limits.GetByIdAsync(limit.Id, cancellationToken);
        if (existing is null)
        {
            return Result<BranchCashLimit>.Failure("Branch cash limit not found.");
        }

        Result validation = await ValidateAsync(limit, limit.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<BranchCashLimit>.Failure(validation.Error!);
        }

        await _limits.UpdateAsync(limit, cancellationToken);
        return Result<BranchCashLimit>.Success(limit);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BranchCashLimit? limit = await _limits.GetByIdAsync(id, cancellationToken);
        if (limit is null)
        {
            return Result.Failure("Branch cash limit not found.");
        }

        await _limits.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _limits.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<BranchCashLimit>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<BranchCashLimit> limits = await _limits.FindAsync(
            l => l.Currency.Contains(term, StringComparison.OrdinalIgnoreCase)
                || l.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return limits.OrderByDescending(l => l.LimitDate).ToList();
    }

    private async Task<Result> ValidateAsync(BranchCashLimit limit, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (limit.DailyLimit <= 0)
        {
            return Result.Failure("Daily limit must be greater than zero.");
        }

        if (limit.CurrentUsage < 0)
        {
            return Result.Failure("Current usage cannot be negative.");
        }

        if (limit.CurrentUsage > limit.DailyLimit)
        {
            return Result.Failure("Current usage cannot exceed the daily limit.");
        }

        Branch? branch = await _branches.GetByIdAsync(limit.BranchId, cancellationToken);
        if (branch is null)
        {
            return Result.Failure("Branch not found.");
        }

        IReadOnlyList<BranchCashLimit> duplicates = await _limits.FindAsync(
            l => l.Id != excludeId && l.BranchId == limit.BranchId && string.Equals(l.Currency, limit.Currency, StringComparison.OrdinalIgnoreCase) && l.LimitDate.Date == limit.LimitDate.Date, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result.Failure("A cash limit already exists for this branch, currency and date.");
        }

        return Result.Success();
    }
}
