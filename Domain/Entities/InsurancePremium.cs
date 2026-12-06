using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class InsurancePremium : BaseEntity
{
    public Guid PolicyId { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public DateTime? PaidDate { get; set; }
    public InsurancePremiumStatus Status { get; set; }
}
