using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IFraudAlertService
{
    Task<IReadOnlyList<FraudAlert>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<FraudAlert>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<FraudAlert>> CreateAsync(FraudAlert alert, CancellationToken cancellationToken = default);
    Task<Result<FraudAlert>> UpdateAsync(FraudAlert alert, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FraudAlert>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<FraudAlert>> InvestigateAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<FraudAlert>> ResolveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<FraudAlert>> DismissAsync(Guid id, CancellationToken cancellationToken = default);
}
