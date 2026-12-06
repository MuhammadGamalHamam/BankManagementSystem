using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IMinorAccountService
{
    Task<IReadOnlyList<MinorAccount>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<MinorAccount>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<MinorAccount>> CreateAsync(MinorAccount entity, CancellationToken cancellationToken = default);
    Task<Result<MinorAccount>> UpdateAsync(MinorAccount entity, CancellationToken cancellationToken = default);
    Task<Result<GuardianConsent>> RequestConsentAsync(Guid minorAccountId, Guid guardianCustomerId, string operation, decimal amount, CancellationToken cancellationToken = default);
    Task<Result<GuardianConsent>> DecideConsentAsync(Guid consentId, bool approve, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GuardianConsent>> ListConsentsAsync(Guid minorAccountId, CancellationToken cancellationToken = default);

}
