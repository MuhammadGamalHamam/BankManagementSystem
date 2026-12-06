using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class CustomerNoteService : ICustomerNoteService
{
    private readonly IRepository<CustomerNote> _notes;
    private readonly IRepository<Customer> _customers;
    private readonly IRepository<Employee> _employees;

    public CustomerNoteService(IRepository<CustomerNote> notes, IRepository<Customer> customers, IRepository<Employee> employees)
    {
        _notes = notes;
        _customers = customers;
        _employees = employees;
    }

    public async Task<IReadOnlyList<CustomerNote>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerNote> notes = await _notes.GetAllAsync(cancellationToken);
        return notes.OrderByDescending(n => n.CreatedAt).ToList();
    }

    public async Task<Result<CustomerNote>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerNote? note = await _notes.GetByIdAsync(id, cancellationToken);
        if (note is null)
        {
            return Result<CustomerNote>.Failure("Customer note not found.");
        }

        return Result<CustomerNote>.Success(note);
    }

    public async Task<Result<CustomerNote>> CreateAsync(CustomerNote note, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(note, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<CustomerNote>.Failure(validation.Error!);
        }

        await _notes.AddAsync(note, cancellationToken);
        return Result<CustomerNote>.Success(note);
    }

    public async Task<Result<CustomerNote>> UpdateAsync(CustomerNote note, CancellationToken cancellationToken = default)
    {
        CustomerNote? existing = await _notes.GetByIdAsync(note.Id, cancellationToken);
        if (existing is null)
        {
            return Result<CustomerNote>.Failure("Customer note not found.");
        }

        Result validation = await ValidateAsync(note, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<CustomerNote>.Failure(validation.Error!);
        }

        await _notes.UpdateAsync(note, cancellationToken);
        return Result<CustomerNote>.Success(note);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerNote? note = await _notes.GetByIdAsync(id, cancellationToken);
        if (note is null)
        {
            return Result.Failure("Customer note not found.");
        }

        await _notes.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _notes.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<CustomerNote>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<CustomerNote> notes = await _notes.FindAsync(
            n => n.Note.Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return notes.OrderByDescending(n => n.CreatedAt).ToList();
    }

    public async Task<Result<CustomerNote>> PinAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerNote? note = await _notes.GetByIdAsync(id, cancellationToken);
        if (note is null)
        {
            return Result<CustomerNote>.Failure("Customer note not found.");
        }

        note.IsPinned = true;
        await _notes.UpdateAsync(note, cancellationToken);
        return Result<CustomerNote>.Success(note);
    }

    public async Task<Result<CustomerNote>> UnpinAsync(Guid id, CancellationToken cancellationToken = default)
    {
        CustomerNote? note = await _notes.GetByIdAsync(id, cancellationToken);
        if (note is null)
        {
            return Result<CustomerNote>.Failure("Customer note not found.");
        }

        note.IsPinned = false;
        await _notes.UpdateAsync(note, cancellationToken);
        return Result<CustomerNote>.Success(note);
    }

    private async Task<Result> ValidateAsync(CustomerNote note, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(note.Note))
        {
            return Result.Failure("Note is required.");
        }

        Customer? customer = await _customers.GetByIdAsync(note.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        Employee? employee = await _employees.GetByIdAsync(note.EmployeeId, cancellationToken);
        if (employee is null)
        {
            return Result.Failure("Employee not found.");
        }

        return Result.Success();
    }
}
