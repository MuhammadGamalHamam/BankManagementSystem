using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class MerchantDebitMandate : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid AccountId { get; set; }
    public string MerchantName { get; set; } = string.Empty;
    public decimal MaxAmount { get; set; }
    public int Frequency { get; set; }
    public DateTime NextDebitDate { get; set; }
    public MerchantMandateStatus Status { get; set; }
}
