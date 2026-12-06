using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;

namespace BankManagementSystem.Domain.Entities;

public class ApprovalRequest : BaseEntity
{
    public Guid WorkflowId { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public string OperationType { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public decimal? Amount { get; set; }
    public ApprovalRequestStatus Status { get; set; }
    public int ApprovalsCount { get; set; }
    public DateTime RequestedDate { get; set; }
    public DateTime? DecidedDate { get; set; }

    public void Approve(int requiredApprovals)
    {
        if (Status != ApprovalRequestStatus.Pending)
        {
            throw new ValidationException("Only a pending approval request can be approved.");
        }

        ApprovalsCount++;
        if (ApprovalsCount >= requiredApprovals)
        {
            Status = ApprovalRequestStatus.Approved;
        }
    }

    public void Reject()
    {
        if (Status != ApprovalRequestStatus.Pending)
        {
            throw new ValidationException("Only a pending approval request can be rejected.");
        }

        Status = ApprovalRequestStatus.Rejected;
    }
}
