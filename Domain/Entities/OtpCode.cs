using BankManagementSystem.Domain.Exceptions;

namespace BankManagementSystem.Domain.Entities;

public class OtpCode : BaseEntity
{
    public Guid AppUserId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public bool IsUsed { get; set; }
    public int Attempts { get; set; }

    public bool Verify(string code)
    {
        if (IsUsed)
        {
            throw new ValidationException("This code has already been used.");
        }

        if (DateTime.UtcNow > ExpiryDate)
        {
            throw new ValidationException("This code has expired.");
        }

        if (Attempts >= 3)
        {
            throw new ValidationException("Maximum verification attempts exceeded.");
        }

        Attempts++;
        if (!string.Equals(Code, code, StringComparison.Ordinal))
        {
            return false;
        }

        IsUsed = true;
        return true;
    }
}
