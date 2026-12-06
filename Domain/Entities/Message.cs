namespace BankManagementSystem.Domain.Entities;

public class Message : BaseEntity
{
    public Guid SenderUserId { get; set; }
    public Guid ReceiverUserId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime SentAt { get; set; }
}
