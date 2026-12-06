using System.Collections.Generic;

namespace BankManagementSystem.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

public class ValidationException : DomainException
{
    public IReadOnlyList<string> Errors { get; }

    public ValidationException(string message)
        : base(message)
    {
        Errors = new List<string> { message };
    }

    public ValidationException(IEnumerable<string> errors)
        : base("Validation failed. See Errors for details.")
    {
        Errors = new List<string>(errors);
    }
}

public class NotFoundException : DomainException
{
    public NotFoundException(string entityName, Guid id)
        : base($"{entityName} with id {id} was not found.")
    {
    }

    public NotFoundException(string entityName, string key)
        : base($"{entityName} with key {key} was not found.")
    {
    }
}
