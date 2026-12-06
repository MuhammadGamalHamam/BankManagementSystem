using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ITransactionService
{
    Task<bool> HasActiveFreezeAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transaction>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transaction>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transaction>> ListTodayAsync(CancellationToken cancellationToken = default);
    Task<Result<Transaction>> DepositAsync(Guid accountId, decimal amount, string description, CancellationToken cancellationToken = default);
    Task<Result<Transaction>> WithdrawAsync(Guid accountId, decimal amount, string description, CancellationToken cancellationToken = default);
}
