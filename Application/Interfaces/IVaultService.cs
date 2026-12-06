using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IVaultService
{
    Task<IReadOnlyList<VaultTransaction>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VaultTransaction>> ListByBranchAsync(Guid branchId, CancellationToken cancellationToken = default);
    Task<Result<VaultTransaction>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<VaultTransaction>> CashInAsync(Guid branchId, decimal amount, string description, CancellationToken cancellationToken = default);
    Task<Result<VaultTransaction>> CashOutAsync(Guid branchId, decimal amount, string description, CancellationToken cancellationToken = default);
    Task<decimal> BranchCashPositionAsync(Guid branchId, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
