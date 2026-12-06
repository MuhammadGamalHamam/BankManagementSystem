using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class BranchShiftService : IBranchShiftService
{
    private readonly IRepository<BranchShift> _shifts;
    private readonly IRepository<Branch> _branches;
    private readonly IRepository<Employee> _employees;

    public BranchShiftService(IRepository<BranchShift> shifts, IRepository<Branch> branches, IRepository<Employee> employees)
    {
        _shifts = shifts;
        _branches = branches;
        _employees = employees;
    }

    public async Task<IReadOnlyList<BranchShift>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BranchShift> shifts = await _shifts.GetAllAsync(cancellationToken);
        return shifts.OrderByDescending(s => s.ShiftDate).ToList();
    }

    public async Task<Result<BranchShift>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BranchShift? shift = await _shifts.GetByIdAsync(id, cancellationToken);
        if (shift is null)
        {
            return Result<BranchShift>.Failure("Branch shift not found.");
        }

        return Result<BranchShift>.Success(shift);
    }

    public async Task<Result<BranchShift>> CreateAsync(BranchShift shift, CancellationToken cancellationToken = default)
    {
        Branch? branch = await _branches.GetByIdAsync(shift.BranchId, cancellationToken);
        if (branch is null)
        {
            return Result<BranchShift>.Failure("Branch not found.");
        }

        Employee? employee = await _employees.GetByIdAsync(shift.EmployeeId, cancellationToken);
        if (employee is null)
        {
            return Result<BranchShift>.Failure("Employee not found.");
        }

        if (shift.StartTime == shift.EndTime)
        {
            return Result<BranchShift>.Failure("Shift start time must differ from end time.");
        }

        await _shifts.AddAsync(shift, cancellationToken);
        return Result<BranchShift>.Success(shift);
    }

    public async Task<Result<BranchShift>> UpdateAsync(BranchShift shift, CancellationToken cancellationToken = default)
    {
        BranchShift? existing = await _shifts.GetByIdAsync(shift.Id, cancellationToken);
        if (existing is null)
        {
            return Result<BranchShift>.Failure("Branch shift not found.");
        }

        Branch? branch = await _branches.GetByIdAsync(shift.BranchId, cancellationToken);
        if (branch is null)
        {
            return Result<BranchShift>.Failure("Branch not found.");
        }

        Employee? employee = await _employees.GetByIdAsync(shift.EmployeeId, cancellationToken);
        if (employee is null)
        {
            return Result<BranchShift>.Failure("Employee not found.");
        }

        if (shift.StartTime == shift.EndTime)
        {
            return Result<BranchShift>.Failure("Shift start time must differ from end time.");
        }

        await _shifts.UpdateAsync(shift, cancellationToken);
        return Result<BranchShift>.Success(shift);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BranchShift? shift = await _shifts.GetByIdAsync(id, cancellationToken);
        if (shift is null)
        {
            return Result.Failure("Branch shift not found.");
        }

        await _shifts.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _shifts.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<BranchShift>> ListByBranchAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BranchShift> shifts = await _shifts.FindAsync(s => s.BranchId == branchId, cancellationToken);
        return shifts.OrderBy(s => s.ShiftDate).ToList();
    }

    public async Task<Result<BranchShift>> CompleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BranchShift? shift = await _shifts.GetByIdAsync(id, cancellationToken);
        if (shift is null)
        {
            return Result<BranchShift>.Failure("Branch shift not found.");
        }

        if (shift.Status != BranchShiftStatus.Scheduled)
        {
            return Result<BranchShift>.Failure("Only a scheduled shift can be completed.");
        }

        shift.Status = BranchShiftStatus.Completed;
        await _shifts.UpdateAsync(shift, cancellationToken);
        return Result<BranchShift>.Success(shift);
    }
}
