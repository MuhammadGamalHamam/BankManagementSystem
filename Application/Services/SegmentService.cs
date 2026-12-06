using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class SegmentService : ISegmentService
{
    private readonly IRepository<CustomerSegment> _segments;
    private readonly IRepository<CustomerSegmentAssignment> _assignments;
    private readonly ICustomerRepository _customers;
    private readonly IAccountRepository _accounts;

    public SegmentService(IRepository<CustomerSegment> segments, IRepository<CustomerSegmentAssignment> assignments, ICustomerRepository customers, IAccountRepository accounts)
    {
        _segments = segments;
        _assignments = assignments;
        _customers = customers;
        _accounts = accounts;
    }

    public async Task<IReadOnlyList<CustomerSegment>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerSegment> segments = await _segments.GetAllAsync(cancellationToken);
        return segments.OrderBy(s => s.SegmentCode).ToList();
    }

    public async Task<Result<CustomerSegment>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerSegment? segment = await _segments.GetByIdAsync(id, cancellationToken);
        if (segment is null)
        {
            return Result<CustomerSegment>.Failure("Customer segment not found.");
        }

        return Result<CustomerSegment>.Success(segment);
    }

    public async Task<Result<CustomerSegment>> CreateAsync(CustomerSegment segment, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(segment, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<CustomerSegment>.Failure(validation.Error!);
        }

        await _segments.AddAsync(segment, cancellationToken);
        return Result<CustomerSegment>.Success(segment);
    }

    public async Task<Result<CustomerSegment>> UpdateAsync(CustomerSegment segment, CancellationToken cancellationToken = default)
    {
        CustomerSegment? existing = await _segments.GetByIdAsync(segment.Id, cancellationToken);
        if (existing is null)
        {
            return Result<CustomerSegment>.Failure("Customer segment not found.");
        }

        Result validation = await ValidateAsync(segment, segment.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<CustomerSegment>.Failure(validation.Error!);
        }

        await _segments.UpdateAsync(segment, cancellationToken);
        return Result<CustomerSegment>.Success(segment);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerSegment? segment = await _segments.GetByIdAsync(id, cancellationToken);
        if (segment is null)
        {
            return Result.Failure("Customer segment not found.");
        }

        await _segments.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _segments.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<CustomerSegment>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<CustomerSegment> segments = await _segments.FindAsync(
            s => s.SegmentCode.Contains(term, StringComparison.OrdinalIgnoreCase)
                || s.Name.Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return segments.OrderBy(s => s.SegmentCode).ToList();
    }

    public async Task<Result<CustomerSegmentAssignment>> AssignAsync(Guid customerId, Guid segmentId, CancellationToken cancellationToken = default)
    {
        Customer? customer = await _customers.GetByIdAsync(customerId, cancellationToken);
        if (customer is null)
        {
            return Result<CustomerSegmentAssignment>.Failure("Customer not found.");
        }

        CustomerSegment? segment = await _segments.GetByIdAsync(segmentId, cancellationToken);
        if (segment is null)
        {
            return Result<CustomerSegmentAssignment>.Failure("Customer segment not found.");
        }

        IReadOnlyList<Account> accounts = await _accounts.FindAsync(a => a.CustomerId == customerId, cancellationToken);
        decimal totalBalance = accounts.Sum(a => a.Balance.Amount);
        if (totalBalance < segment.MinBalance)
        {
            return Result<CustomerSegmentAssignment>.Failure("Customer balance is below the segment minimum balance.");
        }

        IReadOnlyList<CustomerSegmentAssignment> existingAssignments = await _assignments.FindAsync(a => a.CustomerId == customerId, cancellationToken);
        CustomerSegmentAssignment? existing = existingAssignments.FirstOrDefault();
        if (existing is not null)
        {
            existing.SegmentId = segmentId;
            existing.AssignedAt = DateTime.UtcNow;
            await _assignments.UpdateAsync(existing, cancellationToken);
            return Result<CustomerSegmentAssignment>.Success(existing);
        }

        CustomerSegmentAssignment assignment = new()
        {
            CustomerId = customerId,
            SegmentId = segmentId,
            AssignedAt = DateTime.UtcNow
        };
        await _assignments.AddAsync(assignment, cancellationToken);
        return Result<CustomerSegmentAssignment>.Success(assignment);
    }

    public async Task<Result> UnassignAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerSegmentAssignment> assignments = await _assignments.FindAsync(a => a.CustomerId == customerId, cancellationToken);
        CustomerSegmentAssignment? assignment = assignments.FirstOrDefault();
        if (assignment is null)
        {
            return Result.Failure("Customer has no segment assigned.");
        }

        await _assignments.DeleteAsync(assignment.Id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<CustomerSegmentAssignment>> ListAssignmentsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerSegmentAssignment> assignments = await _assignments.GetAllAsync(cancellationToken);
        return assignments.OrderByDescending(a => a.AssignedAt).ToList();
    }

    public async Task<Result<CustomerSegment>> GetSegmentForCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerSegmentAssignment> assignments = await _assignments.FindAsync(a => a.CustomerId == customerId, cancellationToken);
        CustomerSegmentAssignment? assignment = assignments.FirstOrDefault();
        if (assignment is null)
        {
            return Result<CustomerSegment>.Failure("Customer has no segment assigned.");
        }

        CustomerSegment? segment = await _segments.GetByIdAsync(assignment.SegmentId, cancellationToken);
        if (segment is null)
        {
            return Result<CustomerSegment>.Failure("Customer segment not found.");
        }

        return Result<CustomerSegment>.Success(segment);
    }

    private async Task<Result> ValidateAsync(CustomerSegment segment, Guid? excludeId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(segment.SegmentCode))
        {
            return Result.Failure("Segment code is required.");
        }

        if (string.IsNullOrWhiteSpace(segment.Name))
        {
            return Result.Failure("Segment name is required.");
        }

        if (segment.MinBalance < 0)
        {
            return Result.Failure("Minimum balance cannot be negative.");
        }

        IReadOnlyList<CustomerSegment> duplicates = await _segments.FindAsync(
            s => s.Id != excludeId && string.Equals(s.SegmentCode, segment.SegmentCode, StringComparison.OrdinalIgnoreCase), cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result.Failure("Segment code already exists.");
        }

        return Result.Success();
    }
}
