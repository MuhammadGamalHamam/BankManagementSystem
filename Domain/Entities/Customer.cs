using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class Customer : BaseEntity
{
    public CustomerType CustomerType { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Address { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public KYCStatus KYCStatus { get; set; }
    public bool IsActive { get; set; } = true;
}
