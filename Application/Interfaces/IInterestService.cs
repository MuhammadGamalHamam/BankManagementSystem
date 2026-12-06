using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IInterestService
{
    Task<IReadOnlyList<InterestAccrual>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InterestAccrual>> ListByAccountAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task<int> AccrueMonthlyAsync(string period, CancellationToken cancellationToken = default);
    Task<int> PostDailyInterestAsync(CancellationToken cancellationToken = default);
    Task<int> AccrueDailyAsync(CancellationToken cancellationToken = default);
    Task<decimal> TotalInterestAsync(string period, CancellationToken cancellationToken = default);
}
