using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IFraudRuleService
{
    Task<IReadOnlyList<FraudRule>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<FraudRule>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<FraudRule>> CreateAsync(FraudRule rule, CancellationToken cancellationToken = default);
    Task<Result<FraudRule>> UpdateAsync(FraudRule rule, CancellationToken cancellationToken = default);
    Task<(int Score, bool ShouldBlock)> EvaluateAsync(Guid accountId, decimal amount, TransactionType transactionType, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
