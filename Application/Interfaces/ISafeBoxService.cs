using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ISafeBoxService
{
    Task<IReadOnlyList<SafeDepositBox>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<SafeDepositBox>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<SafeDepositBox>> CreateAsync(SafeDepositBox box, CancellationToken cancellationToken = default);
    Task<Result<SafeDepositBox>> UpdateAsync(SafeDepositBox box, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SafeDepositBox>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<SafeDepositBox>> RentAsync(Guid boxId, Guid customerId, CancellationToken cancellationToken = default);
    Task<Result<SafeDepositBox>> ReturnAsync(Guid boxId, CancellationToken cancellationToken = default);
}
