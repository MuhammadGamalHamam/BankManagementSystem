using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class ExchangeService : IExchangeService
{
    private readonly IRepository<ExchangeRate> _rates;

    public ExchangeService(IRepository<ExchangeRate> rates)
    {
        _rates = rates;
    }

    public async Task<IReadOnlyList<ExchangeRate>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ExchangeRate> rates = await _rates.GetAllAsync(cancellationToken);
        return rates.OrderByDescending(r => r.EffectiveDate).ToList();
    }

    public async Task<Result<ExchangeRate>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ExchangeRate? rate = await _rates.GetByIdAsync(id, cancellationToken);
        if (rate is null)
        {
            return Result<ExchangeRate>.Failure("Exchange rate not found.");
        }

        return Result<ExchangeRate>.Success(rate);
    }

    public async Task<Result<ExchangeRate>> CreateAsync(ExchangeRate rate, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(rate, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<ExchangeRate>.Failure(validation.Error!);
        }

        await _rates.AddAsync(rate, cancellationToken);
        return Result<ExchangeRate>.Success(rate);
    }

    public async Task<Result<ExchangeRate>> UpdateAsync(ExchangeRate rate, CancellationToken cancellationToken = default)
    {
        ExchangeRate? existing = await _rates.GetByIdAsync(rate.Id, cancellationToken);
        if (existing is null)
        {
            return Result<ExchangeRate>.Failure("Exchange rate not found.");
        }

        Result validation = await ValidateAsync(rate, rate.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<ExchangeRate>.Failure(validation.Error!);
        }

        await _rates.UpdateAsync(rate, cancellationToken);
        return Result<ExchangeRate>.Success(rate);
    }

    public async Task<Result<decimal>> GetRateAsync(string from, string to, DateTime date, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ExchangeRate> rates = await _rates.GetAllAsync(cancellationToken);
        ExchangeRate? latest = rates
            .Where(r => string.Equals(r.CurrencyFrom, from, StringComparison.OrdinalIgnoreCase)
                && string.Equals(r.CurrencyTo, to, StringComparison.OrdinalIgnoreCase)
                && r.EffectiveDate.Date <= date.Date)
            .OrderByDescending(r => r.EffectiveDate)
            .FirstOrDefault();
        if (latest is null)
        {
            return Result<decimal>.Failure("No exchange rate found.");
        }

        return Result<decimal>.Success(latest.Rate);
    }

    public async Task<Result<decimal>> ConvertAsync(decimal amount, string from, string to, DateTime date, CancellationToken cancellationToken = default)
    {
        Result<decimal> rateResult = await GetRateAsync(from, to, date, cancellationToken);
        if (rateResult.IsFailure)
        {
            return Result<decimal>.Failure(rateResult.Error!);
        }

        return Result<decimal>.Success(amount * rateResult.Value);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ExchangeRate? rate = await _rates.GetByIdAsync(id, cancellationToken);
        if (rate is null)
        {
            return Result.Failure("Exchange rate not found.");
        }

        await _rates.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _rates.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    private async Task<Result> ValidateAsync(ExchangeRate rate, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (rate.Rate <= 0)
        {
            return Result.Failure("Exchange rate must be greater than zero.");
        }

        if (string.Equals(rate.CurrencyFrom, rate.CurrencyTo, StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure("Source and target currencies must be different.");
        }

        IReadOnlyList<ExchangeRate> matches = await _rates.FindAsync(
            r => r.Id != excludeId
                && string.Equals(r.CurrencyFrom, rate.CurrencyFrom, StringComparison.OrdinalIgnoreCase)
                && string.Equals(r.CurrencyTo, rate.CurrencyTo, StringComparison.OrdinalIgnoreCase)
                && r.EffectiveDate.Date == rate.EffectiveDate.Date, cancellationToken);
        if (matches.Count > 0)
        {
            return Result.Failure("An exchange rate already exists for this currency pair on this date.");
        }

        return Result.Success();
    }
}
