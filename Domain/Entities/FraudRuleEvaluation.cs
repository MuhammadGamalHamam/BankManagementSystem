namespace BankManagementSystem.Domain.Entities;

public class FraudRuleEvaluation : BaseEntity
{
    public Guid FraudRuleId { get; set; }
    public Guid? AccountId { get; set; }
    public Guid? TransactionId { get; set; }
    public int Score { get; set; }
    public bool Triggered { get; set; }
    public DateTime EvaluatedAt { get; set; }
}
