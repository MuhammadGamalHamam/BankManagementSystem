using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IEmployeePerformanceService
{
    Task<IReadOnlyList<EmployeePerformanceReview>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<EmployeePerformanceReview>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<EmployeePerformanceReview>> CreateAsync(EmployeePerformanceReview review, CancellationToken cancellationToken = default);
    Task<Result<EmployeePerformanceReview>> UpdateAsync(EmployeePerformanceReview review, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<EmployeePerformanceReview>> EvaluateAsync(Guid employeeId, string period, CancellationToken cancellationToken = default);
}
