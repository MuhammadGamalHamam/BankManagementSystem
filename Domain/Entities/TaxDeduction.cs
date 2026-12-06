using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class TaxDeduction : BaseEntity
{
    public Guid AccountId { get; set; }
    public int TaxYear { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public DateTime DeductedDate { get; set; }
    public TaxDeductionStatus Status { get; set; }
}
