namespace BankManagementSystem.Domain.Entities;

public class CustomerSegment : BaseEntity
{
    public string SegmentCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal MinBalance { get; set; }
    public string? Description { get; set; }
}
