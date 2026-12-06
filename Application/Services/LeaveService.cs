using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class LeaveService : ILeaveService
{
    private readonly IRepository<StaffLeave> _leaves;

    public LeaveService(IRepository<StaffLeave> leaves)
    {
        _leaves = leaves;
    }

    public async Task<IReadOnlyList<StaffLeave>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<StaffLeave> leaves = await _leaves.GetAllAsync(cancellationToken);
        return leaves.OrderByDescending(l => l.StartDate).ToList();
    }

    public async Task<Result<StaffLeave>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        StaffLeave? leave = await _leaves.GetByIdAsync(id, cancellationToken);
        if (leave is null)
        {
            return Result<StaffLeave>.Failure("Leave not found.");
        }

        return Result<StaffLeave>.Success(leave);
    }

    public async Task<Result<StaffLeave>> CreateAsync(StaffLeave leave, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(leave, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<StaffLeave>.Failure(validation.Error!);
        }

        await _leaves.AddAsync(leave, cancellationToken);
        return Result<StaffLeave>.Success(leave);
    }

    public async Task<Result<StaffLeave>> UpdateAsync(StaffLeave leave, CancellationToken cancellationToken = default)
    {
        StaffLeave? existing = await _leaves.GetByIdAsync(leave.Id, cancellationToken);
        if (existing is null)
        {
            return Result<StaffLeave>.Failure("Leave not found.");
        }

        Result validation = await ValidateAsync(leave, leave.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<StaffLeave>.Failure(validation.Error!);
        }

        await _leaves.UpdateAsync(leave, cancellationToken);
        return Result<StaffLeave>.Success(leave);
    }

    public async Task<Result<StaffLeave>> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        StaffLeave? leave = await _leaves.GetByIdAsync(id, cancellationToken);
        if (leave is null)
        {
            return Result<StaffLeave>.Failure("Leave not found.");
        }

        if (leave.Status != LeaveStatus.Pending)
        {
            return Result<StaffLeave>.Failure("Only a pending leave can be approved.");
        }

        leave.Status = LeaveStatus.Approved;
        await _leaves.UpdateAsync(leave, cancellationToken);
        return Result<StaffLeave>.Success(leave);
    }

    public async Task<Result<StaffLeave>> RejectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        StaffLeave? leave = await _leaves.GetByIdAsync(id, cancellationToken);
        if (leave is null)
        {
            return Result<StaffLeave>.Failure("Leave not found.");
        }

        if (leave.Status != LeaveStatus.Pending)
        {
            return Result<StaffLeave>.Failure("Only a pending leave can be rejected.");
        }

        leave.Status = LeaveStatus.Rejected;
        await _leaves.UpdateAsync(leave, cancellationToken);
        return Result<StaffLeave>.Success(leave);
    }

    public async Task<Result<StaffLeave>> CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        StaffLeave? leave = await _leaves.GetByIdAsync(id, cancellationToken);
        if (leave is null)
        {
            return Result<StaffLeave>.Failure("Leave not found.");
        }

        if (leave.Status != LeaveStatus.Pending)
        {
            return Result<StaffLeave>.Failure("Only a pending leave can be cancelled.");
        }

        leave.Status = LeaveStatus.Cancelled;
        await _leaves.UpdateAsync(leave, cancellationToken);
        return Result<StaffLeave>.Success(leave);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        StaffLeave? leave = await _leaves.GetByIdAsync(id, cancellationToken);
        if (leave is null)
        {
            return Result.Failure("Leave not found.");
        }

        await _leaves.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _leaves.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    private async Task<Result> ValidateAsync(StaffLeave leave, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (leave.EndDate.Date < leave.StartDate.Date)
        {
            return Result.Failure("End date cannot be before start date.");
        }

        IReadOnlyList<StaffLeave> existing = await _leaves.FindAsync(l => l.EmployeeId == leave.EmployeeId, cancellationToken);
        bool overlaps = existing.Any(l => l.Id != excludeId
            && l.Status != LeaveStatus.Rejected
            && l.Status != LeaveStatus.Cancelled
            && l.StartDate.Date <= leave.EndDate.Date
            && l.EndDate.Date >= leave.StartDate.Date);
        if (overlaps)
        {
            return Result.Failure("Leave overlaps with an existing leave for this employee.");
        }

        return Result.Success();
    }
}
