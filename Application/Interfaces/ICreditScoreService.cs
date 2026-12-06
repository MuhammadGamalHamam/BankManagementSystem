using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ICreditScoreService
{
    Task<IReadOnlyList<CreditScore>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<CreditScore>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CreditScore>> CreateAsync(CreditScore score, CancellationToken cancellationToken = default);
    Task<Result<CreditScore>> UpdateAsync(CreditScore score, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CreditScore>> SearchAsync(string term, CancellationToken cancellationToken = default);
}
