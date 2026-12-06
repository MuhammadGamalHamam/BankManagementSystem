using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class ApprovalTests
{
    private static ApprovalWorkflow CreateWorkflow(int requiredApprovals)
    {
        return new ApprovalWorkflow
        {
            WorkflowCode = "WF-001",
            Name = "Loan approval workflow",
            OperationType = "Loan",
            RequiredApprovals = requiredApprovals,
            IsActive = true
        };
    }

    private static ApprovalRequest CreateRequest(Guid workflowId)
    {
        return new ApprovalRequest
        {
            WorkflowId = workflowId,
            RequestedBy = "teller1",
            OperationType = "Loan",
            EntityName = "Loan",
            EntityId = Guid.NewGuid(),
            Amount = 100000m,
            Status = ApprovalRequestStatus.Pending,
            ApprovalsCount = 0,
            RequestedDate = DateTime.UtcNow
        };
    }

    private static (ApprovalService Service, ApprovalWorkflow Workflow) CreateService(int requiredApprovals)
    {
        List<ApprovalWorkflow> workflows = new() { CreateWorkflow(requiredApprovals) };
        List<ApprovalRequest> requests = new();
        ApprovalService service = new(new InMemoryRepository<ApprovalWorkflow>(workflows), new InMemoryRepository<ApprovalRequest>(requests));
        return (service, workflows[0]);
    }

    [Fact]
    public async Task SubmitRequest_ValidRequest_CreatesPendingRequest()
    {
        (ApprovalService service, ApprovalWorkflow workflow) = CreateService(1);
        ApprovalRequest request = CreateRequest(workflow.Id);
        var result = await service.SubmitRequestAsync(request);
        Assert.True(result.IsSuccess);
        Assert.Equal(ApprovalRequestStatus.Pending, result.Value!.Status);
        Assert.Equal(0, result.Value.ApprovalsCount);
        IReadOnlyList<ApprovalRequest> pending = await service.ListPendingRequestsAsync();
        Assert.Single(pending);
    }

    [Fact]
    public async Task ApproveRequest_PendingRequest_ApprovesIt()
    {
        (ApprovalService service, ApprovalWorkflow workflow) = CreateService(1);
        ApprovalRequest request = CreateRequest(workflow.Id);
        var submitted = await service.SubmitRequestAsync(request);
        Assert.True(submitted.IsSuccess);
        var approved = await service.ApproveRequestAsync(submitted.Value!.Id, "manager1");
        Assert.True(approved.IsSuccess);
        Assert.Equal(ApprovalRequestStatus.Approved, approved.Value!.Status);
        Assert.Equal(1, approved.Value.ApprovalsCount);
        Assert.NotNull(approved.Value.DecidedDate);
    }

    [Fact]
    public async Task RejectRequest_PendingRequest_RejectsIt()
    {
        (ApprovalService service, ApprovalWorkflow workflow) = CreateService(1);
        ApprovalRequest request = CreateRequest(workflow.Id);
        var submitted = await service.SubmitRequestAsync(request);
        Assert.True(submitted.IsSuccess);
        var rejected = await service.RejectRequestAsync(submitted.Value!.Id, "manager1");
        Assert.True(rejected.IsSuccess);
        Assert.Equal(ApprovalRequestStatus.Rejected, rejected.Value!.Status);
        Assert.NotNull(rejected.Value.DecidedDate);
    }

    [Fact]
    public async Task ApproveRequest_AlreadyApproved_Fails()
    {
        (ApprovalService service, ApprovalWorkflow workflow) = CreateService(1);
        ApprovalRequest request = CreateRequest(workflow.Id);
        var submitted = await service.SubmitRequestAsync(request);
        Assert.True(submitted.IsSuccess);
        var first = await service.ApproveRequestAsync(submitted.Value!.Id, "manager1");
        Assert.True(first.IsSuccess);
        var second = await service.ApproveRequestAsync(submitted.Value.Id, "manager2");
        Assert.True(second.IsFailure);
        Assert.Equal("Only a pending approval request can be approved.", second.Error);
        Assert.Equal(1, first.Value!.ApprovalsCount);
    }

    [Fact]
    public async Task ApproveRequest_TwoRequiredApprovals_StaysPendingAfterFirst()
    {
        (ApprovalService service, ApprovalWorkflow workflow) = CreateService(2);
        ApprovalRequest request = CreateRequest(workflow.Id);
        var submitted = await service.SubmitRequestAsync(request);
        Assert.True(submitted.IsSuccess);
        var first = await service.ApproveRequestAsync(submitted.Value!.Id, "manager1");
        Assert.True(first.IsSuccess);
        Assert.Equal(ApprovalRequestStatus.Pending, first.Value!.Status);
        Assert.Equal(1, first.Value.ApprovalsCount);
        var second = await service.ApproveRequestAsync(submitted.Value.Id, "manager2");
        Assert.True(second.IsSuccess);
        Assert.Equal(ApprovalRequestStatus.Approved, second.Value!.Status);
        Assert.Equal(2, second.Value.ApprovalsCount);
    }
}
