using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class BulkPayrollItem : BaseEntity
{
    public Guid BatchId { get; set; }
    public Guid? EmployeeId { get; set; }
    public Guid AccountId { get; set; }
    public decimal Amount { get; set; }
    public BulkPayrollItemStatus Status { get; set; }
    public string? FailureReason { get; set; }
}
