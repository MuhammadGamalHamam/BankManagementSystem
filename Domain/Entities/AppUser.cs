using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class AppUser : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Mobile { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsLocked { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public Guid? CustomerId { get; set; }
    public bool IsAdmin => Role == UserRole.Admin;
}
