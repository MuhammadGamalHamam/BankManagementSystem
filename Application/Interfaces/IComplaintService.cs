using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IComplaintService
{
    Task<IReadOnlyList<CustomerComplaint>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<CustomerComplaint>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CustomerComplaint>> CreateAsync(CustomerComplaint complaint, CancellationToken cancellationToken = default);
    Task<Result<CustomerComplaint>> UpdateAsync(CustomerComplaint complaint, CancellationToken cancellationToken = default);
    Task<Result<CustomerComplaint>> InvestigateAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CustomerComplaint>> ResolveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CustomerComplaint>> CloseAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ComplaintEscalation>> EscalateAsync(Guid complaintId, string reason, string escalatedBy, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CustomerComplaint>> CheckSlaAsync(CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
