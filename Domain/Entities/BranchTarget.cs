namespace BankManagementSystem.Domain.Entities;

public class BranchTarget : BaseEntity
{
    public Guid BranchId { get; set; }
    public DateTime TargetMonth { get; set; }
    public decimal TargetDeposits { get; set; }
    public decimal TargetLoans { get; set; }
    public decimal ActualDeposits { get; set; }
    public decimal ActualLoans { get; set; }
    public DateTime CreatedDate { get; set; }
}
