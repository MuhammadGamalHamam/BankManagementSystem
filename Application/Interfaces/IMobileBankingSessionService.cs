using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IMobileBankingSessionService
{
    Task<IReadOnlyList<MobileBankingSession>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<MobileBankingSession>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<MobileBankingSession>> CreateAsync(MobileBankingSession session, CancellationToken cancellationToken = default);
    Task<Result<MobileBankingSession>> UpdateAsync(MobileBankingSession session, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MobileBankingSession>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<MobileBankingSession>> LoginAsync(Guid customerId, string deviceId, string deviceModel, string ipAddress, CancellationToken cancellationToken = default);
    Task<Result<MobileBankingSession>> LogoutAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<MobileBankingSession>> BlockAsync(Guid id, CancellationToken cancellationToken = default);
}
