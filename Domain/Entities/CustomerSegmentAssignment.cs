namespace BankManagementSystem.Domain.Entities;

public class CustomerSegmentAssignment : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid SegmentId { get; set; }
    public DateTime AssignedAt { get; set; }
}
