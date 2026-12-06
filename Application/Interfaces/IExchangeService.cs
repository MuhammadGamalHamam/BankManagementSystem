using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IExchangeService
{
    Task<IReadOnlyList<ExchangeRate>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<ExchangeRate>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ExchangeRate>> CreateAsync(ExchangeRate rate, CancellationToken cancellationToken = default);
    Task<Result<ExchangeRate>> UpdateAsync(ExchangeRate rate, CancellationToken cancellationToken = default);
    Task<Result<decimal>> GetRateAsync(string from, string to, DateTime date, CancellationToken cancellationToken = default);
    Task<Result<decimal>> ConvertAsync(decimal amount, string from, string to, DateTime date, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
