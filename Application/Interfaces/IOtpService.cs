using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IOtpService
{
    Task<IReadOnlyList<OtpCode>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<OtpCode>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<OtpCode>> CreateAsync(OtpCode otpCode, CancellationToken cancellationToken = default);
    Task<Result<OtpCode>> UpdateAsync(OtpCode otpCode, CancellationToken cancellationToken = default);
    Task<Result<OtpCode>> GenerateAsync(Guid userId, string purpose, CancellationToken cancellationToken = default);
    Task<Result<bool>> VerifyAsync(Guid userId, string code, string purpose, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
