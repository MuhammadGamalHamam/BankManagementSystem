using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IForeignExchangeService
{
    Task<IReadOnlyList<ForeignExchangeTransaction>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<ForeignExchangeTransaction>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ForeignExchangeTransaction>> CreateAsync(ForeignExchangeTransaction fxTransaction, CancellationToken cancellationToken = default);
    Task<Result<ForeignExchangeTransaction>> UpdateAsync(ForeignExchangeTransaction fxTransaction, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ForeignExchangeTransaction>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<decimal>> GetLatestRateAsync(string from, string to, CancellationToken cancellationToken = default);
}
