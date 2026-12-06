using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class SupportTicket : BaseEntity
{
    public Guid CustomerId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public SupportTicketCategory Category { get; set; }
    public SupportTicketPriority Priority { get; set; }
    public SupportTicketStatus Status { get; set; }
    public string? AssignedTo { get; set; }
}
