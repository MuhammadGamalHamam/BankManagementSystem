using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IEmployeeService
{
    Task<IReadOnlyList<Employee>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Employee>> ListByBranchAsync(Guid branchId, CancellationToken cancellationToken = default);
    Task<Result<Employee>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Employee>> CreateAsync(Employee employee, CancellationToken cancellationToken = default);
    Task<Result<Employee>> UpdateAsync(Employee employee, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
