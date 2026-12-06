using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface ICardlessWithdrawalService
{
    Task<IReadOnlyList<CardlessWithdrawal>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<CardlessWithdrawal>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CardlessWithdrawal>> CreateAsync(CardlessWithdrawal withdrawal, CancellationToken cancellationToken = default);
    Task<Result<CardlessWithdrawal>> UpdateAsync(CardlessWithdrawal withdrawal, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CardlessWithdrawal>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<CardlessWithdrawal>> RequestCodeAsync(Guid accountId, decimal amount, CancellationToken cancellationToken = default);
    Task<Result<CardlessWithdrawal>> RedeemAsync(string code, CancellationToken cancellationToken = default);
    Task<int> ExpireDueAsync(CancellationToken cancellationToken = default);
}
