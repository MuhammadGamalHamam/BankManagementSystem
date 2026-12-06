using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class BranchTargetService : IBranchTargetService
{
    private readonly IRepository<BranchTarget> _targets;
    private readonly IRepository<Branch> _branches;

    public BranchTargetService(IRepository<BranchTarget> targets, IRepository<Branch> branches)
    {
        _targets = targets;
        _branches = branches;
    }

    public async Task<IReadOnlyList<BranchTarget>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BranchTarget> targets = await _targets.GetAllAsync(cancellationToken);
        return targets.OrderByDescending(t => t.CreatedAt).ToList();
    }

    public async Task<Result<BranchTarget>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BranchTarget? target = await _targets.GetByIdAsync(id, cancellationToken);
        if (target is null)
        {
            return Result<BranchTarget>.Failure("Branch target not found.");
        }

        return Result<BranchTarget>.Success(target);
    }

    public async Task<Result<BranchTarget>> CreateAsync(BranchTarget target, CancellationToken cancellationToken = default)
    {
        target.TargetMonth = new DateTime(target.TargetMonth.Year, target.TargetMonth.Month, 1);
        Result validation = await ValidateAsync(target, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<BranchTarget>.Failure(validation.Error!);
        }

        await _targets.AddAsync(target, cancellationToken);
        return Result<BranchTarget>.Success(target);
    }

    public async Task<Result<BranchTarget>> UpdateAsync(BranchTarget target, CancellationToken cancellationToken = default)
    {
        BranchTarget? existing = await _targets.GetByIdAsync(target.Id, cancellationToken);
        if (existing is null)
        {
            return Result<BranchTarget>.Failure("Branch target not found.");
        }

        target.TargetMonth = new DateTime(target.TargetMonth.Year, target.TargetMonth.Month, 1);
        Result validation = await ValidateAsync(target, target.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<BranchTarget>.Failure(validation.Error!);
        }

        await _targets.UpdateAsync(target, cancellationToken);
        return Result<BranchTarget>.Success(target);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BranchTarget? target = await _targets.GetByIdAsync(id, cancellationToken);
        if (target is null)
        {
            return Result.Failure("Branch target not found.");
        }

        await _targets.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _targets.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<BranchTarget>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<BranchTarget> targets = await _targets.GetAllAsync(cancellationToken);
        IReadOnlyList<Branch> branches = await _branches.GetAllAsync(cancellationToken);
        HashSet<Guid> matchingBranchIds = branches
            .Where(b => b.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(b => b.Id)
            .ToHashSet();
        return targets
            .Where(t => matchingBranchIds.Contains(t.BranchId))
            .OrderByDescending(t => t.CreatedAt)
            .ToList();
    }

    public static decimal DepositAchievementPercent(BranchTarget target)
    {
        if (target.TargetDeposits == 0)
        {
            return 0;
        }

        return target.ActualDeposits / target.TargetDeposits * 100;
    }

    public static decimal LoanAchievementPercent(BranchTarget target)
    {
        if (target.TargetLoans == 0)
        {
            return 0;
        }

        return target.ActualLoans / target.TargetLoans * 100;
    }

    private async Task<Result> ValidateAsync(BranchTarget target, Guid? excludeId, CancellationToken cancellationToken)
    {
        Branch? branch = await _branches.GetByIdAsync(target.BranchId, cancellationToken);
        if (branch is null)
        {
            return Result.Failure("Branch not found.");
        }

        if (target.TargetDeposits < 0)
        {
            return Result.Failure("Target deposits cannot be negative.");
        }

        if (target.TargetLoans < 0)
        {
            return Result.Failure("Target loans cannot be negative.");
        }

        if (target.ActualDeposits < 0)
        {
            return Result.Failure("Actual deposits cannot be negative.");
        }

        if (target.ActualLoans < 0)
        {
            return Result.Failure("Actual loans cannot be negative.");
        }

        IReadOnlyList<BranchTarget> duplicates = await _targets.FindAsync(
            t => t.Id != excludeId && t.BranchId == target.BranchId && t.TargetMonth == target.TargetMonth, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result.Failure("A target already exists for this branch and month.");
        }

        return Result.Success();
    }
}
