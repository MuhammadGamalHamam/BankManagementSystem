using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IATMService
{
    Task<IReadOnlyList<ATM>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<ATM>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ATM>> CreateAsync(ATM atm, CancellationToken cancellationToken = default);
    Task<Result<ATM>> UpdateAsync(ATM atm, CancellationToken cancellationToken = default);
    Task<Result<ATMTransaction>> WithdrawAsync(Guid atmId, Guid accountId, Guid cardId, decimal amount, CancellationToken cancellationToken = default);
    Task<Result<ATMTransaction>> DepositAsync(Guid atmId, Guid accountId, Guid cardId, decimal amount, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
