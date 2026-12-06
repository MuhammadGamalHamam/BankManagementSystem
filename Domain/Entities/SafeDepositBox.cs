using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class SafeDepositBox : BaseEntity
{
    public Guid BranchId { get; set; }
    public Guid? CustomerId { get; set; }
    public string BoxNumber { get; set; } = string.Empty;
    public BoxSize Size { get; set; }
    public decimal AnnualFee { get; set; }
    public BoxStatus Status { get; set; }
    public DateTime? RentedFrom { get; set; }
    public DateTime? RentedUntil { get; set; }
}
