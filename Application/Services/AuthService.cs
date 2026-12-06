using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IRepository<AppUser> _users;

    public AuthService(IRepository<AppUser> users)
    {
        _users = users;
    }

    public async Task<Result<AppUser>> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AppUser> matches = await _users.FindAsync(
            u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase), cancellationToken);
        AppUser? user = matches.FirstOrDefault();
        if (user is null)
        {
            return Result<AppUser>.Failure("Invalid username or password.");
        }

        if (user.IsLocked)
        {
            return Result<AppUser>.Failure("This account is locked. Contact the administrator.");
        }

        if (!PasswordHasher.VerifyPassword(password, user.PasswordHash))
        {
            return Result<AppUser>.Failure("Invalid username or password.");
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _users.UpdateAsync(user, cancellationToken);
        return Result<AppUser>.Success(user);
    }

    public async Task<Result<AppUser>> ChangePasswordAsync(Guid userId, string oldPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        AppUser? user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result<AppUser>.Failure("User not found.");
        }

        if (!PasswordHasher.VerifyPassword(oldPassword, user.PasswordHash))
        {
            return Result<AppUser>.Failure("The current password is incorrect.");
        }

        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
        {
            return Result<AppUser>.Failure("The new password must be at least 6 characters.");
        }

        user.PasswordHash = PasswordHasher.HashPassword(newPassword);
        await _users.UpdateAsync(user, cancellationToken);
        return Result<AppUser>.Success(user);
    }

    public async Task<Result<AppUser>> LockAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        AppUser? user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result<AppUser>.Failure("User not found.");
        }

        user.IsLocked = true;
        await _users.UpdateAsync(user, cancellationToken);
        return Result<AppUser>.Success(user);
    }

    public async Task<Result<AppUser>> UnlockAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        AppUser? user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result<AppUser>.Failure("User not found.");
        }

        user.IsLocked = false;
        await _users.UpdateAsync(user, cancellationToken);
        return Result<AppUser>.Success(user);
    }

    public static bool CanAccess(UserRole role, string sectionKey)
    {
        if (role == UserRole.Admin)
        {
            return true;
        }

        return role switch
        {
            UserRole.Manager => sectionKey is "1" or "2" or "3" or "4" or "5" or "6" or "7" or "9" or "10" or "11" or "12" or "13" or "16" or "17" or "18" or "19",
            UserRole.Teller => sectionKey is "1" or "2" or "3" or "4" or "5" or "11" or "13" or "17" or "19",
            UserRole.Auditor => sectionKey is "1" or "9" or "10" or "12" or "13" or "16" or "18" or "19",
            UserRole.Customer => false,
            _ => false
        };
    }
}
