using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class SalaryDeductionService : ISalaryDeductionService
{
    private readonly IRepository<SalaryDeductionSchedule> _schedules;
    private readonly IRepository<Loan> _loans;
    private readonly ICustomerRepository _customers;

    public SalaryDeductionService(IRepository<SalaryDeductionSchedule> schedules, IRepository<Loan> loans, ICustomerRepository customers)
    {
        _schedules = schedules;
        _loans = loans;
        _customers = customers;
    }

    public async Task<IReadOnlyList<SalaryDeductionSchedule>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<SalaryDeductionSchedule> items = await _schedules.GetAllAsync(cancellationToken);
        return items.OrderByDescending(e => e.CreatedAt).ToList();
    }

    public async Task<Result<SalaryDeductionSchedule>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SalaryDeductionSchedule? entity = await _schedules.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<SalaryDeductionSchedule>.Failure("Salary deduction schedule not found.");
        }

        return Result<SalaryDeductionSchedule>.Success(entity);
    }

    public async Task<Result<SalaryDeductionSchedule>> CreateAsync(SalaryDeductionSchedule entity, CancellationToken cancellationToken = default)
    {
        if (entity.MonthlySalary <= 0)
        {
            return Result<SalaryDeductionSchedule>.Failure("Monthly salary must be greater than zero.");
        }

        if (entity.DeductionAmount <= 0)
        {
            return Result<SalaryDeductionSchedule>.Failure("Deduction amount must be greater than zero.");
        }

        if (entity.DeductionAmount > entity.MonthlySalary)
        {
            return Result<SalaryDeductionSchedule>.Failure("Deduction amount cannot exceed monthly salary.");
        }

        if (entity.DeductionDay < 1 || entity.DeductionDay > 31)
        {
            return Result<SalaryDeductionSchedule>.Failure("Deduction day must be between 1 and 31.");
        }

        Loan? loan = await _loans.GetByIdAsync(entity.LoanId, cancellationToken);
        if (loan is null)
        {
            return Result<SalaryDeductionSchedule>.Failure("Loan not found.");
        }

        Customer? customer = await _customers.GetByIdAsync(entity.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result<SalaryDeductionSchedule>.Failure("Customer not found.");
        }

        entity.Status = SalaryDeductionStatus.Active;
        await _schedules.AddAsync(entity, cancellationToken);
        return Result<SalaryDeductionSchedule>.Success(entity);
    }

    public async Task<Result<SalaryDeductionSchedule>> UpdateAsync(SalaryDeductionSchedule entity, CancellationToken cancellationToken = default)
    {
        SalaryDeductionSchedule? existing = await _schedules.GetByIdAsync(entity.Id, cancellationToken);
        if (existing is null)
        {
            return Result<SalaryDeductionSchedule>.Failure("Salary deduction schedule not found.");
        }

        await _schedules.UpdateAsync(entity, cancellationToken);
        return Result<SalaryDeductionSchedule>.Success(entity);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SalaryDeductionSchedule? entity = await _schedules.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure("Salary deduction schedule not found.");
        }

        await _schedules.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _schedules.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<int> ProcessDueAsync(CancellationToken cancellationToken = default)
    {
        DateTime today = DateTime.Today;
        IReadOnlyList<SalaryDeductionSchedule> due = await _schedules.FindAsync(
            s => s.Status == SalaryDeductionStatus.Active && s.DeductionDay == today.Day
                && s.StartDate.Date <= today && (!s.EndDate.HasValue || s.EndDate.Value.Date >= today), cancellationToken);
        foreach (SalaryDeductionSchedule schedule in due)
        {
            if (schedule.EndDate.HasValue && schedule.EndDate.Value.Date <= today)
            {
                schedule.Status = SalaryDeductionStatus.Completed;
            }

            await _schedules.UpdateAsync(schedule, cancellationToken);
        }

        return due.Count;
    }
}
