using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IAuthService
{
    Task<Result<AppUser>> LoginAsync(string username, string password, CancellationToken cancellationToken = default);
    Task<Result<AppUser>> ChangePasswordAsync(Guid userId, string oldPassword, string newPassword, CancellationToken cancellationToken = default);
    Task<Result<AppUser>> LockAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Result<AppUser>> UnlockAsync(Guid userId, CancellationToken cancellationToken = default);
}
