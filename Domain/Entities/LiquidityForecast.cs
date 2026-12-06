using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class LiquidityForecast : BaseEntity
{
    public Guid? BranchId { get; set; }
    public DateTime ForecastDate { get; set; }
    public decimal ExpectedInflows { get; set; }
    public decimal ExpectedOutflows { get; set; }
    public decimal NetCash { get; set; }
    public LiquidityForecastStatus Status { get; set; }
}
