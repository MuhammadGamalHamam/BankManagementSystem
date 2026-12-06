using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface IMerchantMandateService
{
    Task<IReadOnlyList<MerchantDebitMandate>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<MerchantDebitMandate>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<MerchantDebitMandate>> CreateAsync(MerchantDebitMandate mandate, CancellationToken cancellationToken = default);
    Task<Result<MerchantDebitMandate>> UpdateAsync(MerchantDebitMandate mandate, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MerchantDebitMandate>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<int> ExecuteDueAsync(CancellationToken cancellationToken = default);
}
