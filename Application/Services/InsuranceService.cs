using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Application.Services;

public sealed class InsuranceService : IInsuranceService
{
    private readonly IRepository<InsurancePolicy> _policies;
    private readonly IRepository<InsurancePremium> _premiums;
    private readonly IInsuranceClaimRepository _claims;
    private readonly ICustomerRepository _customers;
    private readonly IRepository<Loan> _loans;

    public InsuranceService(IRepository<InsurancePolicy> policies, IRepository<InsurancePremium> premiums, IInsuranceClaimRepository claims, ICustomerRepository customers, IRepository<Loan> loans)
    {
        _policies = policies;
        _premiums = premiums;
        _claims = claims;
        _customers = customers;
        _loans = loans;
    }

    public async Task<IReadOnlyList<InsurancePolicy>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InsurancePolicy> items = await _policies.GetAllAsync(cancellationToken);
        return items.OrderByDescending(e => e.CreatedAt).ToList();
    }

    public async Task<Result<InsurancePolicy>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InsurancePolicy? entity = await _policies.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<InsurancePolicy>.Failure("Insurance policy not found.");
        }

        return Result<InsurancePolicy>.Success(entity);
    }

    public async Task<Result<InsurancePolicy>> CreateAsync(InsurancePolicy entity, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entity.PolicyNumber))
        {
            return Result<InsurancePolicy>.Failure("Policy number is required.");
        }

        if (entity.CoverageAmount <= 0)
        {
            return Result<InsurancePolicy>.Failure("Coverage amount must be greater than zero.");
        }

        if (entity.PremiumAmount <= 0)
        {
            return Result<InsurancePolicy>.Failure("Premium amount must be greater than zero.");
        }

        if (entity.EndDate <= entity.StartDate)
        {
            return Result<InsurancePolicy>.Failure("End date must be after the start date.");
        }

        Customer? customer = await _customers.GetByIdAsync(entity.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result<InsurancePolicy>.Failure("Customer not found.");
        }

        if (entity.LoanId.HasValue)
        {
            Loan? loan = await _loans.GetByIdAsync(entity.LoanId.Value, cancellationToken);
            if (loan is null)
            {
                return Result<InsurancePolicy>.Failure("Loan not found.");
            }
        }

        entity.Status = InsurancePolicyStatus.Active;
        await _policies.AddAsync(entity, cancellationToken);
        return Result<InsurancePolicy>.Success(entity);
    }

    public async Task<Result<InsurancePolicy>> UpdateAsync(InsurancePolicy entity, CancellationToken cancellationToken = default)
    {
        InsurancePolicy? existing = await _policies.GetByIdAsync(entity.Id, cancellationToken);
        if (existing is null)
        {
            return Result<InsurancePolicy>.Failure("Insurance policy not found.");
        }

        await _policies.UpdateAsync(entity, cancellationToken);
        return Result<InsurancePolicy>.Success(entity);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        InsurancePolicy? entity = await _policies.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure("Insurance policy not found.");
        }

        await _policies.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _policies.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<InsurancePremium>> PayPremiumAsync(Guid policyId, Guid premiumId, CancellationToken cancellationToken = default)
    {
        InsurancePolicy? policy = await _policies.GetByIdAsync(policyId, cancellationToken);
        if (policy is null)
        {
            return Result<InsurancePremium>.Failure("Insurance policy not found.");
        }

        if (policy.Status != InsurancePolicyStatus.Active)
        {
            return Result<InsurancePremium>.Failure("Insurance policy is not active.");
        }

        InsurancePremium? premium = await _premiums.GetByIdAsync(premiumId, cancellationToken);
        if (premium is null)
        {
            return Result<InsurancePremium>.Failure("Insurance premium not found.");
        }

        if (premium.PolicyId != policyId)
        {
            return Result<InsurancePremium>.Failure("Premium does not belong to this policy.");
        }

        if (premium.Status != InsurancePremiumStatus.Pending && premium.Status != InsurancePremiumStatus.Overdue)
        {
            return Result<InsurancePremium>.Failure("Only a pending or overdue premium can be paid.");
        }

        premium.Status = InsurancePremiumStatus.Paid;
        premium.PaidDate = DateTime.Today;
        await _premiums.UpdateAsync(premium, cancellationToken);
        return Result<InsurancePremium>.Success(premium);
    }

    public async Task<Result<InsuranceClaim>> FileClaimAsync(Guid policyId, decimal claimAmount, string description, CancellationToken cancellationToken = default)
    {
        InsurancePolicy? policy = await _policies.GetByIdAsync(policyId, cancellationToken);
        if (policy is null)
        {
            return Result<InsuranceClaim>.Failure("Insurance policy not found.");
        }

        if (policy.Status != InsurancePolicyStatus.Active)
        {
            return Result<InsuranceClaim>.Failure("Insurance policy is not active.");
        }

        if (claimAmount <= 0)
        {
            return Result<InsuranceClaim>.Failure("Claim amount must be greater than zero.");
        }

        if (claimAmount > policy.CoverageAmount)
        {
            return Result<InsuranceClaim>.Failure("Claim amount cannot exceed coverage amount.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            return Result<InsuranceClaim>.Failure("Claim description is required.");
        }

        int nextClaimNumber = await _claims.GetNextClaimNumberAsync(cancellationToken);
        InsuranceClaim claim = new()
        {
            PolicyId = policy.Id,
            ClaimNumber = "CLM-" + nextClaimNumber.ToString("D4"),
            ClaimAmount = claimAmount,
            ClaimDate = DateTime.Today,
            Description = description,
            Status = InsuranceClaimStatus.Pending
        };
        await _claims.AddAsync(claim, cancellationToken);
        return Result<InsuranceClaim>.Success(claim);
    }

    public async Task<Result<InsuranceClaim>> DecideClaimAsync(Guid claimId, bool approve, CancellationToken cancellationToken = default)
    {
        InsuranceClaim? claim = await _claims.GetByIdAsync(claimId, cancellationToken);
        if (claim is null)
        {
            return Result<InsuranceClaim>.Failure("Insurance claim not found.");
        }

        if (claim.Status != InsuranceClaimStatus.Pending)
        {
            return Result<InsuranceClaim>.Failure("Only a pending claim can be decided.");
        }

        claim.Status = approve ? InsuranceClaimStatus.Approved : InsuranceClaimStatus.Rejected;
        claim.DecidedDate = DateTime.Today;
        await _claims.UpdateAsync(claim, cancellationToken);
        if (approve)
        {
            InsurancePolicy? policy = await _policies.GetByIdAsync(claim.PolicyId, cancellationToken);
            if (policy is not null)
            {
                policy.Status = InsurancePolicyStatus.Claimed;
                await _policies.UpdateAsync(policy, cancellationToken);
            }
        }

        return Result<InsuranceClaim>.Success(claim);
    }
    public async Task<IReadOnlyList<InsurancePremium>> ListPremiumsAsync(Guid policyId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InsurancePremium> premiums = await _premiums.FindAsync(p => p.PolicyId == policyId, cancellationToken);
        return premiums.OrderBy(p => p.DueDate).ToList();
    }

    public async Task<IReadOnlyList<InsuranceClaim>> ListClaimsAsync(Guid policyId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InsuranceClaim> claims = await _claims.FindAsync(c => c.PolicyId == policyId, cancellationToken);
        return claims.OrderByDescending(c => c.ClaimDate).ToList();
    }

}
