using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class FinancialStatement : BaseEntity
{
    public FinancialStatementType StatementType { get; set; }
    public string Period { get; set; } = string.Empty;
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetResult { get; set; }
    public DateTime GeneratedDate { get; set; }
    public FinancialStatementStatus Status { get; set; }
}
