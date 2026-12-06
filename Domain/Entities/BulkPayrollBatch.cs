using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class BulkPayrollBatch : BaseEntity
{
    public Guid BranchId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int EmployeeCount { get; set; }
    public DateTime PayDate { get; set; }
    public BulkPayrollStatus Status { get; set; }
}
