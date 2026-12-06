using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class CreditScore : BaseEntity
{
    public Guid CustomerId { get; set; }
    public int Score { get; set; }
    public CreditScoreProvider Provider { get; set; }
    public DateTime CheckedAt { get; set; }
    public string? Notes { get; set; }
}
