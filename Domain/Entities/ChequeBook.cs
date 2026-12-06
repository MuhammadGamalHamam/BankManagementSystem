using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class ChequeBook : BaseEntity
{
    public Guid AccountId { get; set; }
    public string ChequeBookNumber { get; set; } = string.Empty;
    public int StartChequeNumber { get; set; }
    public int EndChequeNumber { get; set; }
    public DateTime IssuedDate { get; set; }
    public ChequeBookStatus Status { get; set; }
}
