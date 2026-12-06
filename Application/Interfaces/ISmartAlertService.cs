using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface ISmartAlertService
{
    Task<IReadOnlyList<SmartAlert>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<SmartAlert>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<SmartAlert>> CreateAsync(SmartAlert alert, CancellationToken cancellationToken = default);
    Task<int> GenerateDueAlertsAsync(CancellationToken cancellationToken = default);
    Task<Result> MarkReadAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
