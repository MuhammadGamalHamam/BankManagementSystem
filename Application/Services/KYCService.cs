using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class KYCService : IKYCService
{
    private readonly IRepository<KYCReview> _reviews;
    private readonly ICustomerRepository _customers;

    public KYCService(IRepository<KYCReview> reviews, ICustomerRepository customers)
    {
        _reviews = reviews;
        _customers = customers;
    }

    public async Task<IReadOnlyList<KYCReview>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<KYCReview> reviews = await _reviews.GetAllAsync(cancellationToken);
        return reviews.OrderByDescending(r => r.CreatedAt).ToList();
    }

    public async Task<Result<KYCReview>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        KYCReview? review = await _reviews.GetByIdAsync(id, cancellationToken);
        if (review is null)
        {
            return Result<KYCReview>.Failure("KYC review not found.");
        }

        return Result<KYCReview>.Success(review);
    }

    public async Task<Result<KYCReview>> CreateAsync(KYCReview review, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(review, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<KYCReview>.Failure(validation.Error!);
        }

        await _reviews.AddAsync(review, cancellationToken);
        return Result<KYCReview>.Success(review);
    }

    public async Task<Result<KYCReview>> UpdateAsync(KYCReview review, CancellationToken cancellationToken = default)
    {
        KYCReview? existing = await _reviews.GetByIdAsync(review.Id, cancellationToken);
        if (existing is null)
        {
            return Result<KYCReview>.Failure("KYC review not found.");
        }

        Result validation = await ValidateAsync(review, review.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<KYCReview>.Failure(validation.Error!);
        }

        await _reviews.UpdateAsync(review, cancellationToken);
        return Result<KYCReview>.Success(review);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        KYCReview? review = await _reviews.GetByIdAsync(id, cancellationToken);
        if (review is null)
        {
            return Result.Failure("KYC review not found.");
        }

        await _reviews.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _reviews.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<KYCReview>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<KYCReview> reviews = await _reviews.GetAllAsync(cancellationToken);
        IReadOnlyList<Customer> customers = await _customers.GetAllAsync(cancellationToken);
        HashSet<Guid> matchingCustomerIds = customers
            .Where(c => c.FullName.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(c => c.Id)
            .ToHashSet();
        return reviews
            .Where(r => matchingCustomerIds.Contains(r.CustomerId)
                || r.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
    }

    public async Task<Result<KYCReview>> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        KYCReview? review = await _reviews.GetByIdAsync(id, cancellationToken);
        if (review is null)
        {
            return Result<KYCReview>.Failure("KYC review not found.");
        }

        if (review.Status != KYCReviewStatus.Pending)
        {
            return Result<KYCReview>.Failure("Only a pending review can be approved.");
        }

        review.Status = KYCReviewStatus.Approved;
        review.ReviewDate = DateTime.UtcNow;
        await _reviews.UpdateAsync(review, cancellationToken);
        return Result<KYCReview>.Success(review);
    }

    public async Task<Result<KYCReview>> RejectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        KYCReview? review = await _reviews.GetByIdAsync(id, cancellationToken);
        if (review is null)
        {
            return Result<KYCReview>.Failure("KYC review not found.");
        }

        if (review.Status != KYCReviewStatus.Pending)
        {
            return Result<KYCReview>.Failure("Only a pending review can be rejected.");
        }

        review.Status = KYCReviewStatus.Rejected;
        review.ReviewDate = DateTime.UtcNow;
        await _reviews.UpdateAsync(review, cancellationToken);
        return Result<KYCReview>.Success(review);
    }

    private async Task<Result> ValidateAsync(KYCReview review, Guid? excludeId, CancellationToken cancellationToken)
    {
        Customer? customer = await _customers.GetByIdAsync(review.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        IReadOnlyList<KYCReview> duplicates = await _reviews.FindAsync(
            r => r.Id != excludeId && r.CustomerId == review.CustomerId && r.Status == KYCReviewStatus.Pending, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result.Failure("A pending review already exists for this customer.");
        }

        return Result.Success();
    }
}
