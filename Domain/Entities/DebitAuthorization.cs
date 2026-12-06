using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class DebitAuthorization : BaseEntity
{
    public Guid AccountId { get; set; }
    public string MerchantName { get; set; } = string.Empty;
    public decimal MaxAmount { get; set; }
    public DebitFrequency Frequency { get; set; }
    public bool IsActive { get; set; }
}
