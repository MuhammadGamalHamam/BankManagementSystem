using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IInsuranceService
{
    Task<IReadOnlyList<InsurancePolicy>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<InsurancePolicy>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<InsurancePolicy>> CreateAsync(InsurancePolicy entity, CancellationToken cancellationToken = default);
    Task<Result<InsurancePolicy>> UpdateAsync(InsurancePolicy entity, CancellationToken cancellationToken = default);
    Task<Result<InsurancePremium>> PayPremiumAsync(Guid policyId, Guid premiumId, CancellationToken cancellationToken = default);
    Task<Result<InsuranceClaim>> FileClaimAsync(Guid policyId, decimal claimAmount, string description, CancellationToken cancellationToken = default);
    Task<Result<InsuranceClaim>> DecideClaimAsync(Guid claimId, bool approve, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InsurancePremium>> ListPremiumsAsync(Guid policyId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InsuranceClaim>> ListClaimsAsync(Guid policyId, CancellationToken cancellationToken = default);

}
