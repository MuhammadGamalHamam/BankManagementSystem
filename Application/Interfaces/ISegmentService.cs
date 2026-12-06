using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ISegmentService
{
    Task<IReadOnlyList<CustomerSegment>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<CustomerSegment>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CustomerSegment>> CreateAsync(CustomerSegment segment, CancellationToken cancellationToken = default);
    Task<Result<CustomerSegment>> UpdateAsync(CustomerSegment segment, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CustomerSegment>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<CustomerSegmentAssignment>> AssignAsync(Guid customerId, Guid segmentId, CancellationToken cancellationToken = default);
    Task<Result> UnassignAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CustomerSegmentAssignment>> ListAssignmentsAsync(CancellationToken cancellationToken = default);
    Task<Result<CustomerSegment>> GetSegmentForCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
}
