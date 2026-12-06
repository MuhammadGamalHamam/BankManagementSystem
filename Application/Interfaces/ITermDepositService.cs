using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ITermDepositService
{
    Task<IReadOnlyList<TermDeposit>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<TermDeposit>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<TermDeposit>> CreateAsync(TermDeposit deposit, CancellationToken cancellationToken = default);
    Task<Result<TermDeposit>> CloseEarlyAsync(Guid id, CancellationToken cancellationToken = default);
    Task<int> MatureDueAsync(CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
