using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class SalaryDeductionSchedule : BaseEntity
{
    public Guid LoanId { get; set; }
    public Guid CustomerId { get; set; }
    public string EmployerName { get; set; } = string.Empty;
    public decimal MonthlySalary { get; set; }
    public decimal DeductionAmount { get; set; }
    public int DeductionDay { get; set; }
    public SalaryDeductionStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
