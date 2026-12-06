using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class CustomerNote : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid EmployeeId { get; set; }
    public string Note { get; set; } = string.Empty;
    public CustomerNoteCategory Category { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsPinned { get; set; }
}
