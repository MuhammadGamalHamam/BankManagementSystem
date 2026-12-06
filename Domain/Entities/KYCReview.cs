using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class KYCReview : BaseEntity
{
    public Guid CustomerId { get; set; }
    public KYCReviewType ReviewType { get; set; }
    public KYCReviewStatus Status { get; set; }
    public string? ReviewedBy { get; set; }
    public DateTime? ReviewDate { get; set; }
    public string? Notes { get; set; }
}
