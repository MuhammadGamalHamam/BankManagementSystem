using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IOverdraftFacilityService
{
    Task<IReadOnlyList<OverdraftFacility>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<OverdraftFacility>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<OverdraftFacility>> CreateAsync(OverdraftFacility facility, CancellationToken cancellationToken = default);
    Task<Result<OverdraftFacility>> UpdateAsync(OverdraftFacility facility, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OverdraftFacility>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<OverdraftFacility>> RevokeAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<OverdraftFacility>> ExpireAsync(Guid id, CancellationToken cancellationToken = default);
}
