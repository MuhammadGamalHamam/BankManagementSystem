using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface ILoginAlertService
{
    Task<IReadOnlyList<LoginAlert>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<LoginAlert>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<LoginAlert>> CreateAsync(LoginAlert alert, CancellationToken cancellationToken = default);
    Task<Result<LoginAlert>> UpdateAsync(LoginAlert alert, CancellationToken cancellationToken = default);
    Task<Result<LoginAlert>> RecordAsync(Guid userId, string deviceName, string ipAddress, bool wasSuccessful, CancellationToken cancellationToken = default);
    Task<Result> AcknowledgeAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
