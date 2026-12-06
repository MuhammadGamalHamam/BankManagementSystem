using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class PayrollService : IPayrollService
{
    private readonly IRepository<Payroll> _payrolls;
    private readonly IRepository<Employee> _employees;

    public PayrollService(IRepository<Payroll> payrolls, IRepository<Employee> employees)
    {
        _payrolls = payrolls;
        _employees = employees;
    }

    public async Task<IReadOnlyList<Payroll>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Payroll> payrolls = await _payrolls.GetAllAsync(cancellationToken);
        return payrolls.OrderBy(p => p.Month).ThenBy(p => p.EmployeeId).ToList();
    }

    public async Task<Result<Payroll>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Payroll? payroll = await _payrolls.GetByIdAsync(id, cancellationToken);
        if (payroll is null)
        {
            return Result<Payroll>.Failure("Payroll not found.");
        }

        return Result<Payroll>.Success(payroll);
    }

    public async Task<IReadOnlyList<Payroll>> ListByMonthAsync(string month, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Payroll> payrolls = await _payrolls.FindAsync(p => p.Month == month, cancellationToken);
        return payrolls.OrderBy(p => p.EmployeeId).ToList();
    }

    public async Task<(decimal TotalBase, decimal TotalBonus, decimal TotalDeductions, decimal TotalNet, int Count, int PaidCount)> TotalsByMonthAsync(string month, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Payroll> payrolls = await _payrolls.FindAsync(p => p.Month == month, cancellationToken);
        return (payrolls.Sum(p => p.BaseSalary), payrolls.Sum(p => p.Bonus), payrolls.Sum(p => p.Deductions), payrolls.Sum(p => p.NetSalary), payrolls.Count, payrolls.Count(p => p.IsPaid));
    }

    public async Task<Result<Payroll>> CreateAsync(Payroll payroll, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(payroll, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<Payroll>.Failure(validation.Error!);
        }

        await _payrolls.AddAsync(payroll, cancellationToken);
        return Result<Payroll>.Success(payroll);
    }

    public async Task<Result<Payroll>> UpdateAsync(Payroll payroll, CancellationToken cancellationToken = default)
    {
        Payroll? existing = await _payrolls.GetByIdAsync(payroll.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Payroll>.Failure("Payroll not found.");
        }

        Result validation = await ValidateAsync(payroll, payroll.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<Payroll>.Failure(validation.Error!);
        }

        await _payrolls.UpdateAsync(payroll, cancellationToken);
        return Result<Payroll>.Success(payroll);
    }

    public async Task<Result<Payroll>> PayAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Payroll? payroll = await _payrolls.GetByIdAsync(id, cancellationToken);
        if (payroll is null)
        {
            return Result<Payroll>.Failure("Payroll not found.");
        }

        if (payroll.IsPaid)
        {
            return Result<Payroll>.Failure("This payroll is already paid.");
        }

        payroll.IsPaid = true;
        payroll.PaidAt = DateTime.UtcNow;
        await _payrolls.UpdateAsync(payroll, cancellationToken);
        return Result<Payroll>.Success(payroll);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Payroll? payroll = await _payrolls.GetByIdAsync(id, cancellationToken);
        if (payroll is null)
        {
            return Result.Failure("Payroll not found.");
        }

        await _payrolls.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _payrolls.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    private async Task<Result> ValidateAsync(Payroll payroll, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (payroll.BaseSalary <= 0)
        {
            return Result.Failure("Base salary must be greater than zero.");
        }

        if (payroll.Bonus < 0)
        {
            return Result.Failure("Bonus cannot be negative.");
        }

        if (payroll.Deductions < 0)
        {
            return Result.Failure("Deductions cannot be negative.");
        }

        Employee? employee = await _employees.GetByIdAsync(payroll.EmployeeId, cancellationToken);
        if (employee is null)
        {
            return Result.Failure("Employee not found.");
        }

        IReadOnlyList<Payroll> duplicates = await _payrolls.FindAsync(
            p => p.Id != excludeId && p.EmployeeId == payroll.EmployeeId && p.Month == payroll.Month, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result.Failure("A payroll already exists for this employee in this month.");
        }

        return Result.Success();
    }
}
