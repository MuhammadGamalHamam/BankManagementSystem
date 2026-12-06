using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ICardService
{
    Task<IReadOnlyList<Card>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Card>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<Result<Card>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Card>> CreateAsync(Card card, CancellationToken cancellationToken = default);
    Task<Result<Card>> UpdateAsync(Card card, CancellationToken cancellationToken = default);
    Task<Result<Card>> BlockAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Card>> UnblockAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
