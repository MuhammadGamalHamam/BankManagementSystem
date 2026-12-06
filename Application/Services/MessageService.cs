using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class MessageService : IMessageService
{
    private readonly IRepository<Message> _messages;
    private readonly IRepository<AppUser> _users;

    public MessageService(IRepository<Message> messages, IRepository<AppUser> users)
    {
        _messages = messages;
        _users = users;
    }

    public async Task<IReadOnlyList<Message>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Message> messages = await _messages.GetAllAsync(cancellationToken);
        return messages.OrderByDescending(m => m.SentAt).ToList();
    }

    public async Task<Result<Message>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Message? message = await _messages.GetByIdAsync(id, cancellationToken);
        if (message is null)
        {
            return Result<Message>.Failure("Message not found.");
        }

        return Result<Message>.Success(message);
    }

    public async Task<Result<Message>> SendAsync(Message message, CancellationToken cancellationToken = default)
    {
        if (message.SenderUserId == message.ReceiverUserId)
        {
            return Result<Message>.Failure("Sender and receiver must be different.");
        }

        AppUser? sender = await _users.GetByIdAsync(message.SenderUserId, cancellationToken);
        if (sender is null)
        {
            return Result<Message>.Failure("Sender not found.");
        }

        AppUser? receiver = await _users.GetByIdAsync(message.ReceiverUserId, cancellationToken);
        if (receiver is null)
        {
            return Result<Message>.Failure("Receiver not found.");
        }

        message.SentAt = DateTime.UtcNow;
        await _messages.AddAsync(message, cancellationToken);
        return Result<Message>.Success(message);
    }

    public async Task<Result<Message>> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Message? message = await _messages.GetByIdAsync(id, cancellationToken);
        if (message is null)
        {
            return Result<Message>.Failure("Message not found.");
        }

        message.IsRead = true;
        await _messages.UpdateAsync(message, cancellationToken);
        return Result<Message>.Success(message);
    }

    public async Task<IReadOnlyList<Message>> InboxAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Message> messages = await _messages.FindAsync(m => m.ReceiverUserId == userId, cancellationToken);
        return messages.OrderBy(m => m.IsRead).ThenByDescending(m => m.SentAt).ToList();
    }

    public async Task<int> UnreadCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Message> messages = await _messages.FindAsync(m => m.ReceiverUserId == userId && !m.IsRead, cancellationToken);
        return messages.Count;
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Message? message = await _messages.GetByIdAsync(id, cancellationToken);
        if (message is null)
        {
            return Result.Failure("Message not found.");
        }

        await _messages.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _messages.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
