namespace BankManagementSystem.Domain.Entities;

public class ApprovalWorkflow : BaseEntity
{
    public string WorkflowCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string OperationType { get; set; } = string.Empty;
    public int RequiredApprovals { get; set; }
    public bool IsActive { get; set; }
}
