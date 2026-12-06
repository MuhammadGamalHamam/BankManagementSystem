using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class GuardianConsent : BaseEntity
{
    public Guid MinorAccountId { get; set; }
    public Guid GuardianCustomerId { get; set; }
    public string Operation { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public GuardianConsentStatus Status { get; set; }
    public DateTime RequestedDate { get; set; }
    public DateTime? DecidedDate { get; set; }
}
