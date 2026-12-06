using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class EmployeeService : IEmployeeService
{
    private readonly IRepository<Employee> _employees;
    private readonly IRepository<Branch> _branches;

    public EmployeeService(IRepository<Employee> employees, IRepository<Branch> branches)
    {
        _employees = employees;
        _branches = branches;
    }

    public async Task<IReadOnlyList<Employee>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Employee> employees = await _employees.GetAllAsync(cancellationToken);
        return employees.OrderBy(e => e.FullName).ToList();
    }

    public async Task<IReadOnlyList<Employee>> ListByBranchAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Employee> employees = await _employees.FindAsync(e => e.BranchId == branchId, cancellationToken);
        return employees.OrderBy(e => e.FullName).ToList();
    }

    public async Task<Result<Employee>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Employee? employee = await _employees.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return Result<Employee>.Failure("Employee not found.");
        }

        return Result<Employee>.Success(employee);
    }

    public async Task<Result<Employee>> CreateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(employee, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<Employee>.Failure(validation.Error!);
        }

        await _employees.AddAsync(employee, cancellationToken);
        return Result<Employee>.Success(employee);
    }

    public async Task<Result<Employee>> UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        Employee? existing = await _employees.GetByIdAsync(employee.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Employee>.Failure("Employee not found.");
        }

        Result validation = await ValidateAsync(employee, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<Employee>.Failure(validation.Error!);
        }

        await _employees.UpdateAsync(employee, cancellationToken);
        return Result<Employee>.Success(employee);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Employee? employee = await _employees.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return Result.Failure("Employee not found.");
        }

        await _employees.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _employees.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    private async Task<Result> ValidateAsync(Employee employee, CancellationToken cancellationToken)
    {
        if (employee.Salary <= 0)
        {
            return Result.Failure("Salary must be greater than zero.");
        }

        if (employee.HireDate.Date > DateTime.Today)
        {
            return Result.Failure("Hire date cannot be in the future.");
        }

        Branch? branch = await _branches.GetByIdAsync(employee.BranchId, cancellationToken);
        if (branch is null)
        {
            return Result.Failure("Branch not found.");
        }

        return Result.Success();
    }
}
