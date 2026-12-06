using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class TransferTrackingEvent : BaseEntity
{
    public Guid InternationalTransferId { get; set; }
    public TransferTrackingStatus EventStatus { get; set; }
    public string Location { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string? Notes { get; set; }
}
