using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class BankGuarantee : BaseEntity
{
    public Guid CustomerId { get; set; }
    public GuaranteeType GuaranteeType { get; set; }
    public decimal Amount { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public GuaranteeStatus Status { get; set; }
    public string Beneficiary { get; set; } = string.Empty;
}
