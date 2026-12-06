using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class InsuranceClaim : BaseEntity
{
    public Guid PolicyId { get; set; }
    public string ClaimNumber { get; set; } = string.Empty;
    public decimal ClaimAmount { get; set; }
    public DateTime ClaimDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public InsuranceClaimStatus Status { get; set; }
    public DateTime? DecidedDate { get; set; }
}
