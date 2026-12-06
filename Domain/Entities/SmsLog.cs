using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class SmsLog : BaseEntity
{
    public Guid CustomerId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime SentDate { get; set; }
    public SmsStatus Status { get; set; }
    public SmsPurpose Purpose { get; set; }
}
