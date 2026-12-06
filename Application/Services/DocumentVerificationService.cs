using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class DocumentVerificationService : IDocumentVerificationService
{
    private readonly IRepository<DocumentVerification> _verifications;
    private readonly IRepository<CustomerDocument> _documents;
    private readonly IRepository<Employee> _employees;

    public DocumentVerificationService(IRepository<DocumentVerification> verifications, IRepository<CustomerDocument> documents, IRepository<Employee> employees)
    {
        _verifications = verifications;
        _documents = documents;
        _employees = employees;
    }

    public async Task<IReadOnlyList<DocumentVerification>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<DocumentVerification> verifications = await _verifications.GetAllAsync(cancellationToken);
        return verifications.OrderByDescending(v => v.CreatedAt).ToList();
    }

    public async Task<Result<DocumentVerification>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DocumentVerification? verification = await _verifications.GetByIdAsync(id, cancellationToken);
        if (verification is null)
        {
            return Result<DocumentVerification>.Failure("Document verification not found.");
        }

        return Result<DocumentVerification>.Success(verification);
    }

    public async Task<Result<DocumentVerification>> CreateAsync(DocumentVerification verification, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(verification, null, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<DocumentVerification>.Failure(validation.Error!);
        }

        if (verification.VerificationDate == default)
        {
            verification.VerificationDate = DateTime.UtcNow;
        }

        await _verifications.AddAsync(verification, cancellationToken);
        return Result<DocumentVerification>.Success(verification);
    }

    public async Task<Result<DocumentVerification>> UpdateAsync(DocumentVerification verification, CancellationToken cancellationToken = default)
    {
        DocumentVerification? existing = await _verifications.GetByIdAsync(verification.Id, cancellationToken);
        if (existing is null)
        {
            return Result<DocumentVerification>.Failure("Document verification not found.");
        }

        Result validation = await ValidateAsync(verification, verification.Id, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<DocumentVerification>.Failure(validation.Error!);
        }

        await _verifications.UpdateAsync(verification, cancellationToken);
        return Result<DocumentVerification>.Success(verification);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DocumentVerification? verification = await _verifications.GetByIdAsync(id, cancellationToken);
        if (verification is null)
        {
            return Result.Failure("Document verification not found.");
        }

        await _verifications.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _verifications.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<DocumentVerification>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<DocumentVerification> verifications = await _verifications.FindAsync(
            v => v.Notes.Contains(term, StringComparison.OrdinalIgnoreCase)
                || v.Id.ToString().Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return verifications.OrderByDescending(v => v.CreatedAt).ToList();
    }

    public async Task<Result<DocumentVerification>> VerifyAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DocumentVerification? verification = await _verifications.GetByIdAsync(id, cancellationToken);
        if (verification is null)
        {
            return Result<DocumentVerification>.Failure("Document verification not found.");
        }

        if (verification.Status != DocumentVerificationStatus.Pending)
        {
            return Result<DocumentVerification>.Failure("Only a pending verification can be verified.");
        }

        verification.Status = DocumentVerificationStatus.Verified;
        verification.VerificationDate = DateTime.UtcNow;
        await _verifications.UpdateAsync(verification, cancellationToken);
        return Result<DocumentVerification>.Success(verification);
    }

    public async Task<Result<DocumentVerification>> RejectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DocumentVerification? verification = await _verifications.GetByIdAsync(id, cancellationToken);
        if (verification is null)
        {
            return Result<DocumentVerification>.Failure("Document verification not found.");
        }

        if (verification.Status != DocumentVerificationStatus.Pending)
        {
            return Result<DocumentVerification>.Failure("Only a pending verification can be rejected.");
        }

        verification.Status = DocumentVerificationStatus.Rejected;
        verification.VerificationDate = DateTime.UtcNow;
        await _verifications.UpdateAsync(verification, cancellationToken);
        return Result<DocumentVerification>.Success(verification);
    }

    private async Task<Result> ValidateAsync(DocumentVerification verification, Guid? excludeId, CancellationToken cancellationToken)
    {
        CustomerDocument? document = await _documents.GetByIdAsync(verification.CustomerDocumentId, cancellationToken);
        if (document is null)
        {
            return Result.Failure("Customer document not found.");
        }

        Employee? employee = await _employees.GetByIdAsync(verification.VerifiedBy, cancellationToken);
        if (employee is null)
        {
            return Result.Failure("Employee not found.");
        }

        IReadOnlyList<DocumentVerification> duplicates = await _verifications.FindAsync(
            v => v.Id != excludeId && v.CustomerDocumentId == verification.CustomerDocumentId && v.Status == DocumentVerificationStatus.Pending, cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result.Failure("A pending verification already exists for this document.");
        }

        return Result.Success();
    }
}
