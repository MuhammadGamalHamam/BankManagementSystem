using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class BranchService : IBranchService
{
    private readonly IRepository<Branch> _branches;

    public BranchService(IRepository<Branch> branches)
    {
        _branches = branches;
    }

    public async Task<IReadOnlyList<Branch>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Branch> branches = await _branches.GetAllAsync(cancellationToken);
        return branches.OrderBy(b => b.Name).ToList();
    }

    public async Task<Result<Branch>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Branch? branch = await _branches.GetByIdAsync(id, cancellationToken);
        if (branch is null)
        {
            return Result<Branch>.Failure("Branch not found.");
        }

        return Result<Branch>.Success(branch);
    }

    public async Task<Result<Branch>> CreateAsync(Branch branch, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(branch, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<Branch>.Failure(validation.Error!);
        }

        await _branches.AddAsync(branch, cancellationToken);
        return Result<Branch>.Success(branch);
    }

    public async Task<Result<Branch>> UpdateAsync(Branch branch, CancellationToken cancellationToken = default)
    {
        Branch? existing = await _branches.GetByIdAsync(branch.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Branch>.Failure("Branch not found.");
        }

        Result validation = await ValidateAsync(branch, branch.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<Branch>.Failure(validation.Error!);
        }

        await _branches.UpdateAsync(branch, cancellationToken);
        return Result<Branch>.Success(branch);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Branch? branch = await _branches.GetByIdAsync(id, cancellationToken);
        if (branch is null)
        {
            return Result.Failure("Branch not found.");
        }

        await _branches.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _branches.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    private async Task<Result> ValidateAsync(Branch branch, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(branch.BranchCode))
        {
            return Result.Failure("Branch code is required.");
        }

        IReadOnlyList<Branch> matches = await _branches.FindAsync(
            b => b.Id != excludeId && string.Equals(b.BranchCode, branch.BranchCode, StringComparison.OrdinalIgnoreCase), cancellationToken);
        if (matches.Count > 0)
        {
            return Result.Failure("Branch code already exists.");
        }

        return Result.Success();
    }
}
