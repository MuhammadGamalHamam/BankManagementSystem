using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface ICustomerAnalyticsService
{
    Task<IReadOnlyList<CustomerAnalytics>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<CustomerAnalytics>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CustomerAnalytics>> CreateAsync(CustomerAnalytics analytics, CancellationToken cancellationToken = default);
    Task<Result<CustomerAnalytics>> CalculateAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
