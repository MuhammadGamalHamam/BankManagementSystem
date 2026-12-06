namespace BankManagementSystem.Domain.Entities;

public class CustomerAnalytics : BaseEntity
{
    public Guid CustomerId { get; set; }
    public int ActivityScore { get; set; }
    public int ProfitabilityScore { get; set; }
    public int ChurnRisk { get; set; }
    public int TotalTransactions { get; set; }
    public decimal TotalVolume { get; set; }
    public DateTime CalculatedDate { get; set; }
}
