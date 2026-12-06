using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class DocumentVerification : BaseEntity
{
    public Guid CustomerDocumentId { get; set; }
    public Guid VerifiedBy { get; set; }
    public DateTime VerificationDate { get; set; }
    public DocumentVerificationStatus Status { get; set; }
    public string Notes { get; set; } = string.Empty;
}
