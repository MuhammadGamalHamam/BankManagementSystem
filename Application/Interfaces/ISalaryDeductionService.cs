using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ISalaryDeductionService
{
    Task<IReadOnlyList<SalaryDeductionSchedule>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<SalaryDeductionSchedule>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<SalaryDeductionSchedule>> CreateAsync(SalaryDeductionSchedule entity, CancellationToken cancellationToken = default);
    Task<Result<SalaryDeductionSchedule>> UpdateAsync(SalaryDeductionSchedule entity, CancellationToken cancellationToken = default);
    Task<int> ProcessDueAsync(CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
