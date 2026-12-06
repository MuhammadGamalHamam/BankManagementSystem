using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IBranchCashForecastService
{
    Task<IReadOnlyList<BranchCashForecast>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<BranchCashForecast>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<BranchCashForecast>> CreateAsync(BranchCashForecast forecast, CancellationToken cancellationToken = default);
    Task<Result<BranchCashForecast>> UpdateAsync(BranchCashForecast forecast, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<BranchCashForecast>> ForecastForBranchAsync(Guid branchId, DateTime date, CancellationToken cancellationToken = default);
}
