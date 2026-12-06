using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class StaffLeave : BaseEntity
{
    public Guid EmployeeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public LeaveType LeaveType { get; set; }
    public LeaveStatus Status { get; set; }
    public string Reason { get; set; } = string.Empty;
}
