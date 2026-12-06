using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class DocumentService : IDocumentService
{
    private readonly IRepository<CustomerDocument> _documents;
    private readonly ICustomerRepository _customers;

    public DocumentService(IRepository<CustomerDocument> documents, ICustomerRepository customers)
    {
        _documents = documents;
        _customers = customers;
    }

    public async Task<IReadOnlyList<CustomerDocument>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerDocument> documents = await _documents.GetAllAsync(cancellationToken);
        return documents.OrderByDescending(d => d.CreatedAt).ToList();
    }

    public async Task<IReadOnlyList<CustomerDocument>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerDocument> documents = await _documents.FindAsync(d => d.CustomerId == customerId, cancellationToken);
        return documents.OrderByDescending(d => d.CreatedAt).ToList();
    }

    public async Task<Result<CustomerDocument>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerDocument? document = await _documents.GetByIdAsync(id, cancellationToken);
        if (document is null)
        {
            return Result<CustomerDocument>.Failure("Document not found.");
        }

        return Result<CustomerDocument>.Success(document);
    }

    public async Task<Result<CustomerDocument>> CreateAsync(CustomerDocument document, CancellationToken cancellationToken = default)
    {
        Customer? customer = await _customers.GetByIdAsync(document.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result<CustomerDocument>.Failure("Customer not found.");
        }

        if (string.IsNullOrWhiteSpace(document.FilePath))
        {
            return Result<CustomerDocument>.Failure("File path is required.");
        }

        await _documents.AddAsync(document, cancellationToken);
        return Result<CustomerDocument>.Success(document);
    }

    public async Task<Result<CustomerDocument>> VerifyAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerDocument? document = await _documents.GetByIdAsync(id, cancellationToken);
        if (document is null)
        {
            return Result<CustomerDocument>.Failure("Document not found.");
        }

        document.Status = DocumentStatus.Verified;
        document.VerifiedAt = DateTime.UtcNow;
        await _documents.UpdateAsync(document, cancellationToken);
        if (document.DocumentType == DocumentType.NationalId || document.DocumentType == DocumentType.Passport)
        {
            Customer? customer = await _customers.GetByIdAsync(document.CustomerId, cancellationToken);
            if (customer is not null)
            {
                customer.KYCStatus = KYCStatus.Verified;
                await _customers.UpdateAsync(customer, cancellationToken);
            }
        }

        return Result<CustomerDocument>.Success(document);
    }

    public async Task<Result<CustomerDocument>> RejectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerDocument? document = await _documents.GetByIdAsync(id, cancellationToken);
        if (document is null)
        {
            return Result<CustomerDocument>.Failure("Document not found.");
        }

        document.Status = DocumentStatus.Rejected;
        await _documents.UpdateAsync(document, cancellationToken);
        return Result<CustomerDocument>.Success(document);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerDocument? document = await _documents.GetByIdAsync(id, cancellationToken);
        if (document is null)
        {
            return Result.Failure("Document not found.");
        }

        await _documents.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _documents.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
