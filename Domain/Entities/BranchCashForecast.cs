namespace BankManagementSystem.Domain.Entities;

public class BranchCashForecast : BaseEntity
{
    public Guid BranchId { get; set; }
    public DateTime ForecastDate { get; set; }
    public decimal ExpectedCashIn { get; set; }
    public decimal ExpectedCashOut { get; set; }
    public decimal RequiredCash { get; set; }
    public int Status { get; set; }
}
