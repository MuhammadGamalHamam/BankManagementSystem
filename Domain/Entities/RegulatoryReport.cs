using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class RegulatoryReport : BaseEntity
{
    public string ReportCode { get; set; } = string.Empty;
    public string ReportName { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int RecordCount { get; set; }
    public DateTime GeneratedDate { get; set; }
    public RegulatoryReportStatus Status { get; set; }
}
