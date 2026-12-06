using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class Employee : BaseEntity
{
    public Guid BranchId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public EmployeeJob JobTitle { get; set; }
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }
    public string Mobile { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
