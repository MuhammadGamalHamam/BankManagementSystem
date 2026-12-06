namespace BankManagementSystem.Domain.Entities;

public class Payroll : BaseEntity
{
    public Guid EmployeeId { get; set; }
    public string Month { get; set; } = string.Empty;
    public decimal BaseSalary { get; set; }
    public decimal Bonus { get; set; }
    public decimal Deductions { get; set; }
    public DateTime? PaidAt { get; set; }
    public bool IsPaid { get; set; }

    public decimal NetSalary
    {
        get
        {
            return BaseSalary + Bonus - Deductions;
        }
    }
}
