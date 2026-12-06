using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IEWalletService
{
    Task<IReadOnlyList<EWallet>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<EWallet>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<EWallet>> CreateAsync(EWallet wallet, CancellationToken cancellationToken = default);
    Task<Result<EWallet>> UpdateAsync(EWallet wallet, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EWallet>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<EWallet>> TopUpAsync(Guid walletId, decimal amount, CancellationToken cancellationToken = default);
    Task<Result<EWallet>> PayAsync(Guid walletId, decimal amount, string description, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EWalletTransaction>> ListTransactionsAsync(Guid walletId, CancellationToken cancellationToken = default);
}
