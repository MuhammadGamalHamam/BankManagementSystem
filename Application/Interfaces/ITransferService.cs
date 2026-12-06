using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ITransferService
{
    Task<IReadOnlyList<Transfer>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<Transfer>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Transfer>> TransferAsync(Guid fromAccountId, Guid toAccountId, decimal amount, string reference, CancellationToken cancellationToken = default);
}
