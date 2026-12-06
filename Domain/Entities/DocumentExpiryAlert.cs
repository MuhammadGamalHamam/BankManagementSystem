using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class DocumentExpiryAlert : BaseEntity
{
    public Guid DocumentId { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int AlertDaysBefore { get; set; }
    public DocumentExpiryAlertStatus Status { get; set; }
    public DateTime? NotifiedDate { get; set; }
}
