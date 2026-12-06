namespace BankManagementSystem.Domain.Entities;

public class BranchCashLimit : BaseEntity
{
    public Guid BranchId { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal DailyLimit { get; set; }
    public decimal CurrentUsage { get; set; }
    public DateTime LimitDate { get; set; }
}
