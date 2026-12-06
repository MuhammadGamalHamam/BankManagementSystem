using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Exceptions;

namespace BankManagementSystem.Domain.Entities;

public class FundHolding : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid FundId { get; set; }
    public decimal Units { get; set; }
    public decimal AverageCost { get; set; }
    public decimal CurrentValue { get; set; }

    public void Buy(decimal units, decimal unitPrice)
    {
        if (units <= 0)
        {
            throw new ValidationException("Units must be greater than zero.");
        }

        if (unitPrice <= 0)
        {
            throw new ValidationException("Unit price must be greater than zero.");
        }

        decimal oldCost = Units * AverageCost;
        decimal newCost = units * unitPrice;
        Units += units;
        AverageCost = (oldCost + newCost) / Units;
        CurrentValue = Units * unitPrice;
    }

    public void Sell(decimal units, decimal unitPrice)
    {
        if (units <= 0)
        {
            throw new ValidationException("Units must be greater than zero.");
        }

        if (unitPrice <= 0)
        {
            throw new ValidationException("Unit price must be greater than zero.");
        }

        if (units > Units)
        {
            throw new ValidationException("Not enough units to sell.");
        }

        Units -= units;
        CurrentValue = Units * unitPrice;
    }
}
