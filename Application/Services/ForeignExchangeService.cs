using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class ForeignExchangeService : IForeignExchangeService
{
    private readonly IRepository<ForeignExchangeTransaction> _fxTransactions;
    private readonly IAccountRepository _accounts;
    private readonly IRepository<ExchangeRate> _rates;

    public ForeignExchangeService(IRepository<ForeignExchangeTransaction> fxTransactions, IAccountRepository accounts, IRepository<ExchangeRate> rates)
    {
        _fxTransactions = fxTransactions;
        _accounts = accounts;
        _rates = rates;
    }

    public async Task<IReadOnlyList<ForeignExchangeTransaction>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ForeignExchangeTransaction> fxTransactions = await _fxTransactions.GetAllAsync(cancellationToken);
        return fxTransactions.OrderByDescending(f => f.CreatedAt).ToList();
    }

    public async Task<Result<ForeignExchangeTransaction>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ForeignExchangeTransaction? fxTransaction = await _fxTransactions.GetByIdAsync(id, cancellationToken);
        if (fxTransaction is null)
        {
            return Result<ForeignExchangeTransaction>.Failure("Foreign exchange transaction not found.");
        }

        return Result<ForeignExchangeTransaction>.Success(fxTransaction);
    }

    public async Task<Result<ForeignExchangeTransaction>> CreateAsync(ForeignExchangeTransaction fxTransaction, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(fxTransaction, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<ForeignExchangeTransaction>.Failure(validation.Error!);
        }

        fxTransaction.ConvertedAmount = fxTransaction.Amount * fxTransaction.Rate;
        await _fxTransactions.AddAsync(fxTransaction, cancellationToken);
        return Result<ForeignExchangeTransaction>.Success(fxTransaction);
    }

    public async Task<Result<ForeignExchangeTransaction>> UpdateAsync(ForeignExchangeTransaction fxTransaction, CancellationToken cancellationToken = default)
    {
        ForeignExchangeTransaction? existing = await _fxTransactions.GetByIdAsync(fxTransaction.Id, cancellationToken);
        if (existing is null)
        {
            return Result<ForeignExchangeTransaction>.Failure("Foreign exchange transaction not found.");
        }

        Result validation = await ValidateAsync(fxTransaction, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<ForeignExchangeTransaction>.Failure(validation.Error!);
        }

        fxTransaction.ConvertedAmount = fxTransaction.Amount * fxTransaction.Rate;
        await _fxTransactions.UpdateAsync(fxTransaction, cancellationToken);
        return Result<ForeignExchangeTransaction>.Success(fxTransaction);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ForeignExchangeTransaction? fxTransaction = await _fxTransactions.GetByIdAsync(id, cancellationToken);
        if (fxTransaction is null)
        {
            return Result.Failure("Foreign exchange transaction not found.");
        }

        await _fxTransactions.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _fxTransactions.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<ForeignExchangeTransaction>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<ForeignExchangeTransaction> fxTransactions = await _fxTransactions.FindAsync(
            f => f.FromCurrency.Contains(term, StringComparison.OrdinalIgnoreCase)
                || f.ToCurrency.Contains(term, StringComparison.OrdinalIgnoreCase)
                || f.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return fxTransactions.OrderByDescending(f => f.CreatedAt).ToList();
    }

    public async Task<Result<decimal>> GetLatestRateAsync(string from, string to, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ExchangeRate> rates = await _rates.GetAllAsync(cancellationToken);
        ExchangeRate? latest = rates
            .Where(r => string.Equals(r.CurrencyFrom, from, StringComparison.OrdinalIgnoreCase)
                && string.Equals(r.CurrencyTo, to, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(r => r.EffectiveDate)
            .FirstOrDefault();
        if (latest is null)
        {
            return Result<decimal>.Failure("No exchange rate found.");
        }

        return Result<decimal>.Success(latest.Rate);
    }

    private async Task<Result> ValidateAsync(ForeignExchangeTransaction fxTransaction, CancellationToken cancellationToken)
    {
        if (fxTransaction.Amount <= 0)
        {
            return Result.Failure("Amount must be greater than zero.");
        }

        if (fxTransaction.Rate <= 0)
        {
            return Result.Failure("Rate must be greater than zero.");
        }

        if (string.Equals(fxTransaction.FromCurrency, fxTransaction.ToCurrency, StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure("Source and target currencies must be different.");
        }

        Account? account = await _accounts.GetByIdAsync(fxTransaction.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure("Account not found.");
        }

        return Result.Success();
    }
}
