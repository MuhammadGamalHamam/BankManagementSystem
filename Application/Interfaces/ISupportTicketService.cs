using BankManagementSystem.Application.Common;
using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Interfaces;

public interface ISupportTicketService
{
    Task<IReadOnlyList<SupportTicket>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<SupportTicket>> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<SupportTicket>> CreateAsync(SupportTicket ticket, CancellationToken cancellationToken = default);
    Task<Result<SupportTicket>> OpenAsync(SupportTicket ticket, CancellationToken cancellationToken = default);
    Task<Result<SupportTicketMessage>> ReplyAsync(Guid ticketId, string senderName, string messageText, bool isStaff, CancellationToken cancellationToken = default);
    Task<Result<SupportTicket>> CloseAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<SupportTicket>> AssignAsync(Guid id, string assignedTo, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default);
}
