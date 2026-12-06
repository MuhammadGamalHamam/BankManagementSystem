namespace BankManagementSystem.Domain.Entities;

public class SupportTicketMessage : BaseEntity
{
    public Guid TicketId { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string MessageText { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public bool IsStaff { get; set; }
}
