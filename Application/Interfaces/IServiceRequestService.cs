using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IServiceRequestService
{
    Task<IReadOnlyList<ServiceRequest>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<ServiceRequest>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ServiceRequest>> CreateAsync(ServiceRequest request, CancellationToken cancellationToken = default);
    Task<Result<ServiceRequest>> ApproveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ServiceRequest>> RejectAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ServiceRequest>> CompleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
