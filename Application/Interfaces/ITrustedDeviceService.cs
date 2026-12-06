using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface ITrustedDeviceService
{
    Task<IReadOnlyList<TrustedDevice>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<TrustedDevice>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<TrustedDevice>> CreateAsync(TrustedDevice device, CancellationToken cancellationToken = default);
    Task<Result<TrustedDevice>> UpdateAsync(TrustedDevice device, CancellationToken cancellationToken = default);
    Task<Result<TrustedDevice>> RegisterAsync(Guid userId, string deviceName, string fingerprint, CancellationToken cancellationToken = default);
    Task<Result> TrustAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> UntrustAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> IsTrustedAsync(Guid userId, string fingerprint, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
