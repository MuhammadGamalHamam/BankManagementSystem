namespace BankManagementSystem.Domain.Entities;

public class EmployeePerformanceReview : BaseEntity
{
    public Guid EmployeeId { get; set; }
    public string ReviewPeriod { get; set; } = string.Empty;
    public int OperationsCompleted { get; set; }
    public int ComplaintsResolved { get; set; }
    public int ErrorsCount { get; set; }
    public int Score { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public DateTime ReviewDate { get; set; }
}
