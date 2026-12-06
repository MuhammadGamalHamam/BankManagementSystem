namespace BankManagementSystem.Domain.Entities;

public class ComplaintEscalation : BaseEntity
{
    public Guid ComplaintId { get; set; }
    public int FromLevel { get; set; }
    public int ToLevel { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime EscalatedDate { get; set; }
    public string EscalatedBy { get; set; } = string.Empty;
}
