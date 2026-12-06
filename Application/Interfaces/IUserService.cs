using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IUserService
{
    Task<IReadOnlyList<AppUser>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<AppUser>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<AppUser>> CreateAsync(AppUser user, string password, CancellationToken cancellationToken = default);
    Task<Result<AppUser>> UpdateAsync(AppUser user, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
