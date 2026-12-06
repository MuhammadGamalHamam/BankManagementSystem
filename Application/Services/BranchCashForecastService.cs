using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class BranchCashForecastService : IBranchCashForecastService
{
    private readonly IRepository<BranchCashForecast> _forecasts;
    private readonly IRepository<Branch> _branches;
    private readonly IRepository<VaultTransaction> _vaultTransactions;

    public BranchCashForecastService(IRepository<BranchCashForecast> forecasts, IRepository<Branch> branches, IRepository<VaultTransaction> vaultTransactions)
    {
        _forecasts = forecasts;
        _branches = branches;
        _vaultTransactions = vaultTransactions;
    }

    public async Task<IReadOnlyList<BranchCashForecast>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BranchCashForecast> forecasts = await _forecasts.GetAllAsync(cancellationToken);
        return forecasts.OrderByDescending(f => f.ForecastDate).ToList();
    }

    public async Task<Result<BranchCashForecast>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BranchCashForecast? forecast = await _forecasts.GetByIdAsync(id, cancellationToken);
        if (forecast is null)
        {
            return Result<BranchCashForecast>.Failure("Branch cash forecast not found.");
        }

        return Result<BranchCashForecast>.Success(forecast);
    }

    public async Task<Result<BranchCashForecast>> CreateAsync(BranchCashForecast forecast, CancellationToken cancellationToken = default)
    {
        Branch? branch = await _branches.GetByIdAsync(forecast.BranchId, cancellationToken);
        if (branch is null)
        {
            return Result<BranchCashForecast>.Failure("Branch not found.");
        }

        if (forecast.ExpectedCashIn < 0)
        {
            return Result<BranchCashForecast>.Failure("Expected cash in must not be negative.");
        }

        if (forecast.ExpectedCashOut < 0)
        {
            return Result<BranchCashForecast>.Failure("Expected cash out must not be negative.");
        }

        forecast.RequiredCash = forecast.ExpectedCashOut > forecast.ExpectedCashIn ? forecast.ExpectedCashOut - forecast.ExpectedCashIn : 0;
        await _forecasts.AddAsync(forecast, cancellationToken);
        return Result<BranchCashForecast>.Success(forecast);
    }

    public async Task<Result<BranchCashForecast>> UpdateAsync(BranchCashForecast forecast, CancellationToken cancellationToken = default)
    {
        BranchCashForecast? existing = await _forecasts.GetByIdAsync(forecast.Id, cancellationToken);
        if (existing is null)
        {
            return Result<BranchCashForecast>.Failure("Branch cash forecast not found.");
        }

        Branch? branch = await _branches.GetByIdAsync(forecast.BranchId, cancellationToken);
        if (branch is null)
        {
            return Result<BranchCashForecast>.Failure("Branch not found.");
        }

        if (forecast.ExpectedCashIn < 0)
        {
            return Result<BranchCashForecast>.Failure("Expected cash in must not be negative.");
        }

        if (forecast.ExpectedCashOut < 0)
        {
            return Result<BranchCashForecast>.Failure("Expected cash out must not be negative.");
        }

        forecast.RequiredCash = forecast.ExpectedCashOut > forecast.ExpectedCashIn ? forecast.ExpectedCashOut - forecast.ExpectedCashIn : 0;
        await _forecasts.UpdateAsync(forecast, cancellationToken);
        return Result<BranchCashForecast>.Success(forecast);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        BranchCashForecast? forecast = await _forecasts.GetByIdAsync(id, cancellationToken);
        if (forecast is null)
        {
            return Result.Failure("Branch cash forecast not found.");
        }

        await _forecasts.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _forecasts.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<BranchCashForecast>> ForecastForBranchAsync(Guid branchId, DateTime date, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BranchCashForecast> existingForecasts = await _forecasts.FindAsync(f => f.BranchId == branchId && f.ForecastDate.Date == date.Date, cancellationToken);
        BranchCashForecast? existing = existingForecasts.FirstOrDefault();
        if (existing is not null)
        {
            return Result<BranchCashForecast>.Success(existing);
        }

        Branch? branch = await _branches.GetByIdAsync(branchId, cancellationToken);
        if (branch is null)
        {
            return Result<BranchCashForecast>.Failure("Branch not found.");
        }

        DateTime windowStart = date.Date.AddDays(-7);
        IReadOnlyList<VaultTransaction> vaultTransactions = await _vaultTransactions.FindAsync(v => v.BranchId == branchId && v.TransactionDate.Date >= windowStart && v.TransactionDate.Date < date.Date, cancellationToken);
        decimal cashIn = vaultTransactions.Where(v => v.TransactionType == VaultTransactionType.CashIn).Sum(v => v.Amount);
        decimal cashOut = vaultTransactions.Where(v => v.TransactionType == VaultTransactionType.CashOut).Sum(v => v.Amount);
        decimal averageCashIn = Math.Round(cashIn / 7m, 2);
        decimal averageCashOut = Math.Round(cashOut / 7m, 2);
        BranchCashForecast forecast = new()
        {
            BranchId = branchId,
            ForecastDate = date.Date,
            ExpectedCashIn = averageCashIn,
            ExpectedCashOut = averageCashOut,
            RequiredCash = averageCashOut > averageCashIn ? averageCashOut - averageCashIn : 0,
            Status = 0
        };
        await _forecasts.AddAsync(forecast, cancellationToken);
        return Result<BranchCashForecast>.Success(forecast);
    }
}
