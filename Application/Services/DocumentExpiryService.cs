using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class DocumentExpiryService : IDocumentExpiryService
{
    private readonly IRepository<DocumentExpiryAlert> _alerts;
    private readonly IRepository<CustomerDocument> _documents;

    public DocumentExpiryService(IRepository<DocumentExpiryAlert> alerts, IRepository<CustomerDocument> documents)
    {
        _alerts = alerts;
        _documents = documents;
    }

    public async Task<IReadOnlyList<DocumentExpiryAlert>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<DocumentExpiryAlert> alerts = await _alerts.GetAllAsync(cancellationToken);
        return alerts.OrderBy(a => a.ExpiryDate).ToList();
    }

    public async Task<Result<DocumentExpiryAlert>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DocumentExpiryAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result<DocumentExpiryAlert>.Failure("Document expiry alert not found.");
        }

        return Result<DocumentExpiryAlert>.Success(alert);
    }

    public async Task<Result<DocumentExpiryAlert>> CreateAsync(DocumentExpiryAlert alert, CancellationToken cancellationToken = default)
    {
        CustomerDocument? document = await _documents.GetByIdAsync(alert.DocumentId, cancellationToken);
        if (document is null)
        {
            return Result<DocumentExpiryAlert>.Failure("Customer document not found.");
        }

        if (alert.ExpiryDate == default)
        {
            return Result<DocumentExpiryAlert>.Failure("Expiry date is required.");
        }

        if (alert.AlertDaysBefore < 0)
        {
            return Result<DocumentExpiryAlert>.Failure("Alert days must not be negative.");
        }

        await _alerts.AddAsync(alert, cancellationToken);
        return Result<DocumentExpiryAlert>.Success(alert);
    }

    public async Task<Result<DocumentExpiryAlert>> UpdateAsync(DocumentExpiryAlert alert, CancellationToken cancellationToken = default)
    {
        DocumentExpiryAlert? existing = await _alerts.GetByIdAsync(alert.Id, cancellationToken);
        if (existing is null)
        {
            return Result<DocumentExpiryAlert>.Failure("Document expiry alert not found.");
        }

        CustomerDocument? document = await _documents.GetByIdAsync(alert.DocumentId, cancellationToken);
        if (document is null)
        {
            return Result<DocumentExpiryAlert>.Failure("Customer document not found.");
        }

        if (alert.ExpiryDate == default)
        {
            return Result<DocumentExpiryAlert>.Failure("Expiry date is required.");
        }

        if (alert.AlertDaysBefore < 0)
        {
            return Result<DocumentExpiryAlert>.Failure("Alert days must not be negative.");
        }

        await _alerts.UpdateAsync(alert, cancellationToken);
        return Result<DocumentExpiryAlert>.Success(alert);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DocumentExpiryAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result.Failure("Document expiry alert not found.");
        }

        await _alerts.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _alerts.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<int> CheckExpiringAsync(int days, CancellationToken cancellationToken = default)
    {
        if (days < 0)
        {
            return 0;
        }

        DateTime today = DateTime.Today;
        DateTime limit = today.AddDays(days);
        IReadOnlyList<CustomerDocument> documents = await _documents.GetAllAsync(cancellationToken);
        int created = 0;
        foreach (CustomerDocument document in documents)
        {
            IReadOnlyList<DocumentExpiryAlert> existingAlerts = await _alerts.FindAsync(a => a.DocumentId == document.Id, cancellationToken);
            if (existingAlerts.Count > 0)
            {
                continue;
            }

            DateTime expiryDate = document.CreatedAt.Date.AddYears(1);
            if (expiryDate > limit)
            {
                continue;
            }

            DocumentExpiryAlert alert = new()
            {
                DocumentId = document.Id,
                ExpiryDate = expiryDate,
                AlertDaysBefore = days,
                Status = expiryDate < today ? DocumentExpiryAlertStatus.Expired : DocumentExpiryAlertStatus.Pending,
                NotifiedDate = null
            };
            await _alerts.AddAsync(alert, cancellationToken);
            created++;
        }

        return created;
    }

    public async Task<Result<DocumentExpiryAlert>> MarkNotifiedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DocumentExpiryAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result<DocumentExpiryAlert>.Failure("Document expiry alert not found.");
        }

        alert.Status = DocumentExpiryAlertStatus.Notified;
        alert.NotifiedDate = DateTime.UtcNow;
        await _alerts.UpdateAsync(alert, cancellationToken);
        return Result<DocumentExpiryAlert>.Success(alert);
    }
}
