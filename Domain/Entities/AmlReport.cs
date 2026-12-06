namespace BankManagementSystem.Domain.Entities;

public class AmlReport : BaseEntity
{
    public string ReportPeriod { get; set; } = string.Empty;
    public int TotalAlerts { get; set; }
    public decimal ReportedAmount { get; set; }
    public DateTime GeneratedDate { get; set; }
    public int Status { get; set; }
}
