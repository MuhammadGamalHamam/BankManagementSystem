using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class LoanCollateral : BaseEntity
{
    public Guid LoanId { get; set; }
    public CollateralType CollateralType { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal EstimatedValue { get; set; }
    public CollateralStatus Status { get; set; }
}
