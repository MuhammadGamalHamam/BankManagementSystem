using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class ApprovalService : IApprovalService
{
    private readonly IRepository<ApprovalWorkflow> _workflows;
    private readonly IRepository<ApprovalRequest> _requests;

    public ApprovalService(IRepository<ApprovalWorkflow> workflows, IRepository<ApprovalRequest> requests)
    {
        _workflows = workflows;
        _requests = requests;
    }

    public async Task<IReadOnlyList<ApprovalWorkflow>> ListWorkflowsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ApprovalWorkflow> workflows = await _workflows.GetAllAsync(cancellationToken);
        return workflows.OrderBy(w => w.WorkflowCode).ToList();
    }

    public async Task<Result<ApprovalWorkflow>> CreateWorkflowAsync(ApprovalWorkflow workflow, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workflow.WorkflowCode))
        {
            return Result<ApprovalWorkflow>.Failure("Workflow code is required.");
        }

        if (string.IsNullOrWhiteSpace(workflow.Name))
        {
            return Result<ApprovalWorkflow>.Failure("Workflow name is required.");
        }

        if (string.IsNullOrWhiteSpace(workflow.OperationType))
        {
            return Result<ApprovalWorkflow>.Failure("Operation type is required.");
        }

        if (workflow.RequiredApprovals < 1)
        {
            return Result<ApprovalWorkflow>.Failure("Required approvals must be at least one.");
        }

        IReadOnlyList<ApprovalWorkflow> duplicates = await _workflows.FindAsync(w => w.WorkflowCode == workflow.WorkflowCode, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<ApprovalWorkflow>.Failure("A workflow with this code already exists.");
        }

        await _workflows.AddAsync(workflow, cancellationToken);
        return Result<ApprovalWorkflow>.Success(workflow);
    }

    public async Task<Result<ApprovalWorkflow>> UpdateWorkflowAsync(ApprovalWorkflow workflow, CancellationToken cancellationToken = default)
    {
        ApprovalWorkflow? existing = await _workflows.GetByIdAsync(workflow.Id, cancellationToken);
        if (existing is null)
        {
            return Result<ApprovalWorkflow>.Failure("Approval workflow not found.");
        }

        if (string.IsNullOrWhiteSpace(workflow.WorkflowCode))
        {
            return Result<ApprovalWorkflow>.Failure("Workflow code is required.");
        }

        if (string.IsNullOrWhiteSpace(workflow.Name))
        {
            return Result<ApprovalWorkflow>.Failure("Workflow name is required.");
        }

        if (string.IsNullOrWhiteSpace(workflow.OperationType))
        {
            return Result<ApprovalWorkflow>.Failure("Operation type is required.");
        }

        if (workflow.RequiredApprovals < 1)
        {
            return Result<ApprovalWorkflow>.Failure("Required approvals must be at least one.");
        }

        IReadOnlyList<ApprovalWorkflow> duplicates = await _workflows.FindAsync(w => w.WorkflowCode == workflow.WorkflowCode && w.Id != workflow.Id, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<ApprovalWorkflow>.Failure("A workflow with this code already exists.");
        }

        await _workflows.UpdateAsync(workflow, cancellationToken);
        return Result<ApprovalWorkflow>.Success(workflow);
    }

    public async Task<Result> DeleteWorkflowAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ApprovalWorkflow? workflow = await _workflows.GetByIdAsync(id, cancellationToken);
        if (workflow is null)
        {
            return Result.Failure("Approval workflow not found.");
        }

        await _workflows.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreWorkflowAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _workflows.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<ApprovalRequest>> ListRequestsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ApprovalRequest> requests = await _requests.GetAllAsync(cancellationToken);
        return requests.OrderByDescending(r => r.RequestedDate).ToList();
    }

    public async Task<IReadOnlyList<ApprovalRequest>> ListPendingRequestsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ApprovalRequest> requests = await _requests.FindAsync(r => r.Status == ApprovalRequestStatus.Pending, cancellationToken);
        return requests.OrderBy(r => r.RequestedDate).ToList();
    }

    public async Task<Result<ApprovalRequest>> GetRequestAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ApprovalRequest? request = await _requests.GetByIdAsync(id, cancellationToken);
        if (request is null)
        {
            return Result<ApprovalRequest>.Failure("Approval request not found.");
        }

        return Result<ApprovalRequest>.Success(request);
    }

    public async Task<Result<ApprovalRequest>> SubmitRequestAsync(ApprovalRequest request, CancellationToken cancellationToken = default)
    {
        ApprovalWorkflow? workflow = await _workflows.GetByIdAsync(request.WorkflowId, cancellationToken);
        if (workflow is null)
        {
            return Result<ApprovalRequest>.Failure("Approval workflow not found.");
        }

        if (!workflow.IsActive)
        {
            return Result<ApprovalRequest>.Failure("Approval workflow is not active.");
        }

        if (string.IsNullOrWhiteSpace(request.RequestedBy))
        {
            return Result<ApprovalRequest>.Failure("Requested by is required.");
        }

        if (string.IsNullOrWhiteSpace(request.OperationType))
        {
            return Result<ApprovalRequest>.Failure("Operation type is required.");
        }

        if (string.IsNullOrWhiteSpace(request.EntityName))
        {
            return Result<ApprovalRequest>.Failure("Entity name is required.");
        }

        request.Status = ApprovalRequestStatus.Pending;
        request.ApprovalsCount = 0;
        if (request.RequestedDate == default)
        {
            request.RequestedDate = DateTime.UtcNow;
        }

        await _requests.AddAsync(request, cancellationToken);
        return Result<ApprovalRequest>.Success(request);
    }

    public async Task<Result<ApprovalRequest>> ApproveRequestAsync(Guid id, string approver, CancellationToken cancellationToken = default)
    {
        ApprovalRequest? request = await _requests.GetByIdAsync(id, cancellationToken);
        if (request is null)
        {
            return Result<ApprovalRequest>.Failure("Approval request not found.");
        }

        ApprovalWorkflow? workflow = await _workflows.GetByIdAsync(request.WorkflowId, cancellationToken);
        if (workflow is null)
        {
            return Result<ApprovalRequest>.Failure("Approval workflow not found.");
        }

        try
        {
            request.Approve(workflow.RequiredApprovals);
        }
        catch (ValidationException ex)
        {
            return Result<ApprovalRequest>.Failure(ex.Message);
        }

        if (request.Status == ApprovalRequestStatus.Approved)
        {
            request.DecidedDate = DateTime.UtcNow;
        }

        await _requests.UpdateAsync(request, cancellationToken);
        return Result<ApprovalRequest>.Success(request);
    }

    public async Task<Result<ApprovalRequest>> RejectRequestAsync(Guid id, string approver, CancellationToken cancellationToken = default)
    {
        ApprovalRequest? request = await _requests.GetByIdAsync(id, cancellationToken);
        if (request is null)
        {
            return Result<ApprovalRequest>.Failure("Approval request not found.");
        }

        try
        {
            request.Reject();
        }
        catch (ValidationException ex)
        {
            return Result<ApprovalRequest>.Failure(ex.Message);
        }

        request.DecidedDate = DateTime.UtcNow;
        await _requests.UpdateAsync(request, cancellationToken);
        return Result<ApprovalRequest>.Success(request);
    }
}
