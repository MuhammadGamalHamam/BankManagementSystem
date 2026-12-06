using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Application.Interfaces;

public interface IMessageService
{
    Task<IReadOnlyList<Message>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<Message>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Message>> SendAsync(Message message, CancellationToken cancellationToken = default);
    Task<Result<Message>> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Message>> InboxAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<int> UnreadCountAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
