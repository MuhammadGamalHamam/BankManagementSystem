using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class ComplaintService : IComplaintService
{
    private readonly IRepository<CustomerComplaint> _complaints;
    private readonly IComplaintEscalationService _escalationService;

    public ComplaintService(IRepository<CustomerComplaint> complaints, IComplaintEscalationService escalationService)
    {
        _complaints = complaints;
        _escalationService = escalationService;
    }

    public async Task<IReadOnlyList<CustomerComplaint>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerComplaint> complaints = await _complaints.GetAllAsync(cancellationToken);
        return complaints.OrderByDescending(c => c.CreatedAt).ToList();
    }

    public async Task<Result<CustomerComplaint>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerComplaint? complaint = await _complaints.GetByIdAsync(id, cancellationToken);
        if (complaint is null)
        {
            return Result<CustomerComplaint>.Failure("Complaint not found.");
        }

        return Result<CustomerComplaint>.Success(complaint);
    }

    public async Task<Result<CustomerComplaint>> CreateAsync(CustomerComplaint complaint, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(complaint.Subject))
        {
            return Result<CustomerComplaint>.Failure("Complaint subject is required.");
        }

        if (string.IsNullOrWhiteSpace(complaint.Description))
        {
            return Result<CustomerComplaint>.Failure("Complaint description is required.");
        }

        complaint.SlaDueDate = complaint.CreatedAt.AddDays(7);
        await _complaints.AddAsync(complaint, cancellationToken);
        return Result<CustomerComplaint>.Success(complaint);
    }

    public async Task<Result<CustomerComplaint>> UpdateAsync(CustomerComplaint complaint, CancellationToken cancellationToken = default)
    {
        CustomerComplaint? existing = await _complaints.GetByIdAsync(complaint.Id, cancellationToken);
        if (existing is null)
        {
            return Result<CustomerComplaint>.Failure("Complaint not found.");
        }

        if (string.IsNullOrWhiteSpace(complaint.Subject))
        {
            return Result<CustomerComplaint>.Failure("Complaint subject is required.");
        }

        if (string.IsNullOrWhiteSpace(complaint.Description))
        {
            return Result<CustomerComplaint>.Failure("Complaint description is required.");
        }

        await _complaints.UpdateAsync(complaint, cancellationToken);
        return Result<CustomerComplaint>.Success(complaint);
    }

    public async Task<Result<CustomerComplaint>> InvestigateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerComplaint? complaint = await _complaints.GetByIdAsync(id, cancellationToken);
        if (complaint is null)
        {
            return Result<CustomerComplaint>.Failure("Complaint not found.");
        }

        if (complaint.Status != ComplaintStatus.Open)
        {
            return Result<CustomerComplaint>.Failure("Only an open complaint can be investigated.");
        }

        complaint.Status = ComplaintStatus.Investigating;
        await _complaints.UpdateAsync(complaint, cancellationToken);
        return Result<CustomerComplaint>.Success(complaint);
    }

    public async Task<Result<CustomerComplaint>> ResolveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerComplaint? complaint = await _complaints.GetByIdAsync(id, cancellationToken);
        if (complaint is null)
        {
            return Result<CustomerComplaint>.Failure("Complaint not found.");
        }

        if (complaint.Status != ComplaintStatus.Open && complaint.Status != ComplaintStatus.Investigating)
        {
            return Result<CustomerComplaint>.Failure("Only an open or investigating complaint can be resolved.");
        }

        complaint.Status = ComplaintStatus.Resolved;
        complaint.ResolvedAt = DateTime.UtcNow;
        await _complaints.UpdateAsync(complaint, cancellationToken);
        return Result<CustomerComplaint>.Success(complaint);
    }

    public async Task<Result<CustomerComplaint>> CloseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerComplaint? complaint = await _complaints.GetByIdAsync(id, cancellationToken);
        if (complaint is null)
        {
            return Result<CustomerComplaint>.Failure("Complaint not found.");
        }

        if (complaint.Status != ComplaintStatus.Resolved)
        {
            return Result<CustomerComplaint>.Failure("Only a resolved complaint can be closed.");
        }

        complaint.Status = ComplaintStatus.Closed;
        await _complaints.UpdateAsync(complaint, cancellationToken);
        return Result<CustomerComplaint>.Success(complaint);
    }

    public async Task<Result<ComplaintEscalation>> EscalateAsync(Guid complaintId, string reason, string escalatedBy, CancellationToken cancellationToken = default)
    {
        return await _escalationService.EscalateAsync(complaintId, reason, escalatedBy, cancellationToken);
    }

    public async Task<IReadOnlyList<CustomerComplaint>> CheckSlaAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerComplaint> overdue = await _complaints.FindAsync(
            c => c.SlaDueDate.HasValue && c.SlaDueDate.Value.Date < DateTime.Today && c.Status != ComplaintStatus.Resolved && c.Status != ComplaintStatus.Closed, cancellationToken);
        return overdue.OrderBy(c => c.SlaDueDate).ToList();
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerComplaint? complaint = await _complaints.GetByIdAsync(id, cancellationToken);
        if (complaint is null)
        {
            return Result.Failure("Complaint not found.");
        }

        await _complaints.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _complaints.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
