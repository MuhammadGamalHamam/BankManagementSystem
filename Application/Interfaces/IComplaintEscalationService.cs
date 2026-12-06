using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IComplaintEscalationService
{
    Task<IReadOnlyList<ComplaintEscalation>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<ComplaintEscalation>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ComplaintEscalation>> CreateAsync(ComplaintEscalation escalation, CancellationToken cancellationToken = default);
    Task<Result<ComplaintEscalation>> UpdateAsync(ComplaintEscalation escalation, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ComplaintEscalation>> EscalateAsync(Guid complaintId, string reason, string escalatedBy, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ComplaintEscalation>> ListByComplaintAsync(Guid complaintId, CancellationToken cancellationToken = default);
}
