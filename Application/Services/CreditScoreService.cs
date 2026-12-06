using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class CreditScoreService : ICreditScoreService
{
    private readonly IRepository<CreditScore> _scores;
    private readonly ICustomerRepository _customers;

    public CreditScoreService(IRepository<CreditScore> scores, ICustomerRepository customers)
    {
        _scores = scores;
        _customers = customers;
    }

    public async Task<IReadOnlyList<CreditScore>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CreditScore> scores = await _scores.GetAllAsync(cancellationToken);
        return scores.OrderByDescending(s => s.CheckedAt).ToList();
    }

    public async Task<Result<CreditScore>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CreditScore? score = await _scores.GetByIdAsync(id, cancellationToken);
        if (score is null)
        {
            return Result<CreditScore>.Failure("Credit score not found.");
        }

        return Result<CreditScore>.Success(score);
    }

    public async Task<Result<CreditScore>> CreateAsync(CreditScore score, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(score, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<CreditScore>.Failure(validation.Error!);
        }

        await _scores.AddAsync(score, cancellationToken);
        return Result<CreditScore>.Success(score);
    }

    public async Task<Result<CreditScore>> UpdateAsync(CreditScore score, CancellationToken cancellationToken = default)
    {
        CreditScore? existing = await _scores.GetByIdAsync(score.Id, cancellationToken);
        if (existing is null)
        {
            return Result<CreditScore>.Failure("Credit score not found.");
        }

        Result validation = await ValidateAsync(score, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<CreditScore>.Failure(validation.Error!);
        }

        await _scores.UpdateAsync(score, cancellationToken);
        return Result<CreditScore>.Success(score);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CreditScore? score = await _scores.GetByIdAsync(id, cancellationToken);
        if (score is null)
        {
            return Result.Failure("Credit score not found.");
        }

        await _scores.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _scores.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<CreditScore>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<CreditScore> scores = await _scores.GetAllAsync(cancellationToken);
        IReadOnlyList<Customer> customers = await _customers.GetAllAsync(cancellationToken);
        HashSet<Guid> matchingCustomerIds = customers
            .Where(c => c.FullName.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(c => c.Id)
            .ToHashSet();
        return scores
            .Where(s => matchingCustomerIds.Contains(s.CustomerId)
                || s.Score.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)
                || s.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(s => s.CheckedAt)
            .ToList();
    }

    private async Task<Result> ValidateAsync(CreditScore score, CancellationToken cancellationToken)
    {
        if (score.Score < 300 || score.Score > 850)
        {
            return Result.Failure("Credit score must be between 300 and 850.");
        }

        if (score.CheckedAt.Date > DateTime.Today)
        {
            return Result.Failure("Check date cannot be in the future.");
        }

        Customer? customer = await _customers.GetByIdAsync(score.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        return Result.Success();
    }
}
