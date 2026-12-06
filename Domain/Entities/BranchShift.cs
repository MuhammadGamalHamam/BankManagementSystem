using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class BranchShift : BaseEntity
{
    public Guid BranchId { get; set; }
    public Guid EmployeeId { get; set; }
    public DateTime ShiftDate { get; set; }
    public BranchShiftType ShiftType { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public BranchShiftStatus Status { get; set; }
}
