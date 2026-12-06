using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class CustomerDocument : BaseEntity
{
    public Guid CustomerId { get; set; }
    public DocumentType DocumentType { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; }
    public DateTime? VerifiedAt { get; set; }
}
