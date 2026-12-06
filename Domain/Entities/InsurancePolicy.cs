using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class InsurancePolicy : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid? LoanId { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;
    public InsurancePolicyType PolicyType { get; set; }
    public decimal CoverageAmount { get; set; }
    public decimal PremiumAmount { get; set; }
    public InsurancePremiumFrequency PremiumFrequency { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public InsurancePolicyStatus Status { get; set; }
}
