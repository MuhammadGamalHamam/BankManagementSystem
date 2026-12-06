using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IDisputeService
{
    Task<IReadOnlyList<CardDispute>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<CardDispute>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CardDispute>> CreateAsync(CardDispute dispute, CancellationToken cancellationToken = default);
    Task<Result<CardDispute>> UpdateAsync(CardDispute dispute, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CardDispute>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<CardDispute>> ResolveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CardDispute>> CloseAsync(Guid id, CancellationToken cancellationToken = default);
}
