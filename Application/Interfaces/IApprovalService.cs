using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IApprovalService
{
    Task<IReadOnlyList<ApprovalWorkflow>> ListWorkflowsAsync(CancellationToken cancellationToken = default);
    Task<Result<ApprovalWorkflow>> CreateWorkflowAsync(ApprovalWorkflow workflow, CancellationToken cancellationToken = default);
    Task<Result<ApprovalWorkflow>> UpdateWorkflowAsync(ApprovalWorkflow workflow, CancellationToken cancellationToken = default);
    Task<Result> DeleteWorkflowAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreWorkflowAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApprovalRequest>> ListRequestsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApprovalRequest>> ListPendingRequestsAsync(CancellationToken cancellationToken = default);
    Task<Result<ApprovalRequest>> GetRequestAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ApprovalRequest>> SubmitRequestAsync(ApprovalRequest request, CancellationToken cancellationToken = default);
    Task<Result<ApprovalRequest>> ApproveRequestAsync(Guid id, string approver, CancellationToken cancellationToken = default);
    Task<Result<ApprovalRequest>> RejectRequestAsync(Guid id, string approver, CancellationToken cancellationToken = default);
}
