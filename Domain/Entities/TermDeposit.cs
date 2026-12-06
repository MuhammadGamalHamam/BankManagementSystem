using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Domain.Entities;

public class TermDeposit : BaseEntity
{
    public Guid AccountId { get; set; }
    public decimal Principal { get; set; }
    public decimal InterestRate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime MaturityDate { get; set; }
    public TermDepositStatus Status { get; set; }
    public decimal MaturityAmount { get; set; }

    public Money WithdrawEarly()
    {
        if (Status != TermDepositStatus.Active)
        {
            throw new ValidationException("Only an active term deposit can be closed early.");
        }

        decimal interest = MaturityAmount - Principal;
        MaturityAmount = Principal + interest * 0.9m;
        Status = TermDepositStatus.EarlyWithdrawn;
        return new Money(MaturityAmount, "EGP");
    }
}
