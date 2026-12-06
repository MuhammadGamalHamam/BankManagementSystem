using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface ICreditCardService
{
    Task<IReadOnlyList<CreditCard>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<CreditCard>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CreditCard>> CreateAsync(CreditCard entity, CancellationToken cancellationToken = default);
    Task<Result<CreditCard>> UpdateAsync(CreditCard entity, CancellationToken cancellationToken = default);
    Task<Result<CreditCardTransaction>> PurchaseAsync(Guid cardId, string merchant, decimal amount, CancellationToken cancellationToken = default);
    Task<Result<CreditCardTransaction>> ReverseAsync(Guid cardId, Guid transactionId, CancellationToken cancellationToken = default);
    Task<Result<CreditCardTransaction>> PayBillAsync(Guid cardId, decimal amount, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CreditCardTransaction>> ListTransactionsAsync(Guid cardId, CancellationToken cancellationToken = default);

}
