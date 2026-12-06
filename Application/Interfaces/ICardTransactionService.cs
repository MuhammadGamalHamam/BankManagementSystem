using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ICardTransactionService
{
    Task<IReadOnlyList<CardTransaction>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<CardTransaction>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CardTransaction>> CreateAsync(CardTransaction transaction, CancellationToken cancellationToken = default);
    Task<Result<CardTransaction>> UpdateAsync(CardTransaction transaction, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CardTransaction>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<CardTransaction>> RefundAsync(Guid id, CancellationToken cancellationToken = default);
}
