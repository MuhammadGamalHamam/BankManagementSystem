using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface ILiquidityForecastService
{
    Task<IReadOnlyList<LiquidityForecast>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<LiquidityForecast>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<LiquidityForecast>> CreateAsync(LiquidityForecast forecast, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LiquidityForecast>> ForecastNextWeekAsync(CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
