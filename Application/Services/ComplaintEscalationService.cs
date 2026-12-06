using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class ComplaintEscalationService : IComplaintEscalationService
{
    private readonly IRepository<ComplaintEscalation> _escalations;
    private readonly IRepository<CustomerComplaint> _complaints;

    public ComplaintEscalationService(IRepository<ComplaintEscalation> escalations, IRepository<CustomerComplaint> complaints)
    {
        _escalations = escalations;
        _complaints = complaints;
    }

    public async Task<IReadOnlyList<ComplaintEscalation>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ComplaintEscalation> escalations = await _escalations.GetAllAsync(cancellationToken);
        return escalations.OrderByDescending(e => e.EscalatedDate).ToList();
    }

    public async Task<Result<ComplaintEscalation>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ComplaintEscalation? escalation = await _escalations.GetByIdAsync(id, cancellationToken);
        if (escalation is null)
        {
            return Result<ComplaintEscalation>.Failure("Complaint escalation not found.");
        }

        return Result<ComplaintEscalation>.Success(escalation);
    }

    public async Task<Result<ComplaintEscalation>> CreateAsync(ComplaintEscalation escalation, CancellationToken cancellationToken = default)
    {
        CustomerComplaint? complaint = await _complaints.GetByIdAsync(escalation.ComplaintId, cancellationToken);
        if (complaint is null)
        {
            return Result<ComplaintEscalation>.Failure("Complaint not found.");
        }

        if (string.IsNullOrWhiteSpace(escalation.Reason))
        {
            return Result<ComplaintEscalation>.Failure("Escalation reason is required.");
        }

        if (string.IsNullOrWhiteSpace(escalation.EscalatedBy))
        {
            return Result<ComplaintEscalation>.Failure("Escalated by is required.");
        }

        if (escalation.ToLevel <= escalation.FromLevel)
        {
            return Result<ComplaintEscalation>.Failure("Target level must be greater than the current level.");
        }

        await _escalations.AddAsync(escalation, cancellationToken);
        return Result<ComplaintEscalation>.Success(escalation);
    }

    public async Task<Result<ComplaintEscalation>> UpdateAsync(ComplaintEscalation escalation, CancellationToken cancellationToken = default)
    {
        ComplaintEscalation? existing = await _escalations.GetByIdAsync(escalation.Id, cancellationToken);
        if (existing is null)
        {
            return Result<ComplaintEscalation>.Failure("Complaint escalation not found.");
        }

        CustomerComplaint? complaint = await _complaints.GetByIdAsync(escalation.ComplaintId, cancellationToken);
        if (complaint is null)
        {
            return Result<ComplaintEscalation>.Failure("Complaint not found.");
        }

        if (string.IsNullOrWhiteSpace(escalation.Reason))
        {
            return Result<ComplaintEscalation>.Failure("Escalation reason is required.");
        }

        if (string.IsNullOrWhiteSpace(escalation.EscalatedBy))
        {
            return Result<ComplaintEscalation>.Failure("Escalated by is required.");
        }

        if (escalation.ToLevel <= escalation.FromLevel)
        {
            return Result<ComplaintEscalation>.Failure("Target level must be greater than the current level.");
        }

        await _escalations.UpdateAsync(escalation, cancellationToken);
        return Result<ComplaintEscalation>.Success(escalation);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ComplaintEscalation? escalation = await _escalations.GetByIdAsync(id, cancellationToken);
        if (escalation is null)
        {
            return Result.Failure("Complaint escalation not found.");
        }

        await _escalations.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _escalations.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<ComplaintEscalation>> EscalateAsync(Guid complaintId, string reason, string escalatedBy, CancellationToken cancellationToken = default)
    {
        CustomerComplaint? complaint = await _complaints.GetByIdAsync(complaintId, cancellationToken);
        if (complaint is null)
        {
            return Result<ComplaintEscalation>.Failure("Complaint not found.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            return Result<ComplaintEscalation>.Failure("Escalation reason is required.");
        }

        if (string.IsNullOrWhiteSpace(escalatedBy))
        {
            return Result<ComplaintEscalation>.Failure("Escalated by is required.");
        }

        ComplaintEscalation escalation = new()
        {
            ComplaintId = complaintId,
            FromLevel = complaint.EscalationLevel,
            ToLevel = complaint.EscalationLevel + 1,
            Reason = reason,
            EscalatedDate = DateTime.UtcNow,
            EscalatedBy = escalatedBy
        };
        await _escalations.AddAsync(escalation, cancellationToken);
        complaint.EscalationLevel++;
        await _complaints.UpdateAsync(complaint, cancellationToken);
        return Result<ComplaintEscalation>.Success(escalation);
    }

    public async Task<IReadOnlyList<ComplaintEscalation>> ListByComplaintAsync(Guid complaintId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ComplaintEscalation> escalations = await _escalations.FindAsync(e => e.ComplaintId == complaintId, cancellationToken);
        return escalations.OrderByDescending(e => e.EscalatedDate).ToList();
    }
}
