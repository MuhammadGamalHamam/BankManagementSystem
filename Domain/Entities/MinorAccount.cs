using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class MinorAccount : BaseEntity
{
    public Guid AccountId { get; set; }
    public Guid GuardianCustomerId { get; set; }
    public string MinorFullName { get; set; } = string.Empty;
    public DateTime MinorBirthDate { get; set; }
    public decimal DailyLimit { get; set; }
    public MinorAccountStatus Status { get; set; }
}
