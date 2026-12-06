namespace BankManagementSystem.Domain.Entities;

public class PerformanceMetric : BaseEntity
{
    public string OperationName { get; set; } = string.Empty;
    public long DurationMs { get; set; }
    public DateTime ExecutedAt { get; set; }
    public bool WasSlow { get; set; }
}
