using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class UserService : IUserService
{
    private readonly IRepository<AppUser> _users;

    public UserService(IRepository<AppUser> users)
    {
        _users = users;
    }

    public async Task<IReadOnlyList<AppUser>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AppUser> users = await _users.GetAllAsync(cancellationToken);
        return users.OrderBy(u => u.Username).ToList();
    }

    public async Task<Result<AppUser>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        AppUser? user = await _users.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return Result<AppUser>.Failure("User not found.");
        }

        return Result<AppUser>.Success(user);
    }

    public async Task<Result<AppUser>> CreateAsync(AppUser user, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(user.Username))
        {
            return Result<AppUser>.Failure("Username is required.");
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
        {
            return Result<AppUser>.Failure("The password must be at least 6 characters.");
        }

        IReadOnlyList<AppUser> matches = await _users.FindAsync(
            u => string.Equals(u.Username, user.Username, StringComparison.OrdinalIgnoreCase), cancellationToken);
        if (matches.Count > 0)
        {
            return Result<AppUser>.Failure("Username already exists.");
        }

        user.PasswordHash = PasswordHasher.HashPassword(password);
        await _users.AddAsync(user, cancellationToken);
        return Result<AppUser>.Success(user);
    }

    public async Task<Result<AppUser>> UpdateAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        AppUser? existing = await _users.GetByIdAsync(user.Id, cancellationToken);
        if (existing is null)
        {
            return Result<AppUser>.Failure("User not found.");
        }

        IReadOnlyList<AppUser> matches = await _users.FindAsync(
            u => u.Id != user.Id && string.Equals(u.Username, user.Username, StringComparison.OrdinalIgnoreCase), cancellationToken);
        if (matches.Count > 0)
        {
            return Result<AppUser>.Failure("Username already exists.");
        }

        await _users.UpdateAsync(user, cancellationToken);
        return Result<AppUser>.Success(user);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        AppUser? user = await _users.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return Result.Failure("User not found.");
        }

        if (user.Role == UserRole.Admin)
        {
            IReadOnlyList<AppUser> admins = await _users.FindAsync(u => u.Role == UserRole.Admin, cancellationToken);
            if (admins.Count <= 1)
            {
                return Result.Failure("Cannot delete the last administrator.");
            }
        }

        await _users.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _users.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
