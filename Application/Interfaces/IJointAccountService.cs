using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IJointAccountService
{
    Task<IReadOnlyList<JointAccount>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<JointAccount>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<JointAccount>> CreateAsync(JointAccount jointAccount, CancellationToken cancellationToken = default);
    Task<Result<JointAccount>> UpdateAsync(JointAccount jointAccount, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JointAccount>> SearchAsync(string term, CancellationToken cancellationToken = default);
}
