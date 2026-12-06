using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IDirectDebitEntryService
{
    Task<IReadOnlyList<DirectDebit>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<DirectDebit>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<DirectDebit>> CreateAsync(DirectDebit debit, CancellationToken cancellationToken = default);
    Task<Result<DirectDebit>> UpdateAsync(DirectDebit debit, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DirectDebit>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<DirectDebit>> ExecuteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<DirectDebit>> PauseAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<DirectDebit>> ResumeAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<DirectDebit>> CancelAsync(Guid id, CancellationToken cancellationToken = default);
}
