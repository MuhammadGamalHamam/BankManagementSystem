using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ITermDepositRateTierService
{
    Task<IReadOnlyList<TermDepositRateTier>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<TermDepositRateTier>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<TermDepositRateTier>> CreateAsync(TermDepositRateTier entity, CancellationToken cancellationToken = default);
    Task<Result<TermDepositRateTier>> UpdateAsync(TermDepositRateTier entity, CancellationToken cancellationToken = default);
    Task<Result<decimal>> GetRateForAsync(decimal amount, int termMonths, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
