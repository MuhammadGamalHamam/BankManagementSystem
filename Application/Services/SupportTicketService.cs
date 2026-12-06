using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class SupportTicketService : ISupportTicketService
{
    private readonly IRepository<SupportTicket> _tickets;
    private readonly IRepository<SupportTicketMessage> _messages;
    private readonly IRepository<Customer> _customers;

    public SupportTicketService(IRepository<SupportTicket> tickets, IRepository<SupportTicketMessage> messages, IRepository<Customer> customers)
    {
        _tickets = tickets;
        _messages = messages;
        _customers = customers;
    }

    public async Task<IReadOnlyList<SupportTicket>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<SupportTicket> tickets = await _tickets.GetAllAsync(cancellationToken);
        return tickets.OrderByDescending(t => t.CreatedAt).ToList();
    }

    public async Task<Result<SupportTicket>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SupportTicket? ticket = await _tickets.GetByIdAsync(id, cancellationToken);
        if (ticket is null)
        {
            return Result<SupportTicket>.Failure("Support ticket not found.");
        }

        return Result<SupportTicket>.Success(ticket);
    }

    public async Task<Result<SupportTicket>> CreateAsync(SupportTicket ticket, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ticket.Subject))
        {
            return Result<SupportTicket>.Failure("Subject is required.");
        }

        Customer? customer = await _customers.GetByIdAsync(ticket.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result<SupportTicket>.Failure("Customer not found.");
        }

        await _tickets.AddAsync(ticket, cancellationToken);
        return Result<SupportTicket>.Success(ticket);
    }

    public async Task<Result<SupportTicket>> OpenAsync(SupportTicket ticket, CancellationToken cancellationToken = default)
    {
        ticket.Status = SupportTicketStatus.Open;
        return await CreateAsync(ticket, cancellationToken);
    }

    public async Task<Result<SupportTicketMessage>> ReplyAsync(Guid ticketId, string senderName, string messageText, bool isStaff, CancellationToken cancellationToken = default)
    {
        SupportTicket? ticket = await _tickets.GetByIdAsync(ticketId, cancellationToken);
        if (ticket is null)
        {
            return Result<SupportTicketMessage>.Failure("Support ticket not found.");
        }

        if (ticket.Status == SupportTicketStatus.Closed)
        {
            return Result<SupportTicketMessage>.Failure("Cannot reply to a closed ticket.");
        }

        if (string.IsNullOrWhiteSpace(senderName))
        {
            return Result<SupportTicketMessage>.Failure("Sender name is required.");
        }

        if (string.IsNullOrWhiteSpace(messageText))
        {
            return Result<SupportTicketMessage>.Failure("Message text is required.");
        }

        SupportTicketMessage message = new()
        {
            TicketId = ticketId,
            SenderName = senderName,
            MessageText = messageText,
            SentAt = DateTime.UtcNow,
            IsStaff = isStaff
        };
        await _messages.AddAsync(message, cancellationToken);
        if (isStaff && ticket.Status == SupportTicketStatus.Open)
        {
            ticket.Status = SupportTicketStatus.InProgress;
        }

        if (!isStaff && ticket.Status == SupportTicketStatus.WaitingCustomer)
        {
            ticket.Status = SupportTicketStatus.InProgress;
        }

        await _tickets.UpdateAsync(ticket, cancellationToken);
        return Result<SupportTicketMessage>.Success(message);
    }

    public async Task<Result<SupportTicket>> CloseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SupportTicket? ticket = await _tickets.GetByIdAsync(id, cancellationToken);
        if (ticket is null)
        {
            return Result<SupportTicket>.Failure("Support ticket not found.");
        }

        if (ticket.Status == SupportTicketStatus.Closed)
        {
            return Result<SupportTicket>.Failure("Support ticket is already closed.");
        }

        ticket.Status = SupportTicketStatus.Closed;
        await _tickets.UpdateAsync(ticket, cancellationToken);
        return Result<SupportTicket>.Success(ticket);
    }

    public async Task<Result<SupportTicket>> AssignAsync(Guid id, string assignedTo, CancellationToken cancellationToken = default)
    {
        SupportTicket? ticket = await _tickets.GetByIdAsync(id, cancellationToken);
        if (ticket is null)
        {
            return Result<SupportTicket>.Failure("Support ticket not found.");
        }

        if (string.IsNullOrWhiteSpace(assignedTo))
        {
            return Result<SupportTicket>.Failure("Assigned staff name is required.");
        }

        ticket.AssignedTo = assignedTo;
        ticket.Status = SupportTicketStatus.InProgress;
        await _tickets.UpdateAsync(ticket, cancellationToken);
        return Result<SupportTicket>.Success(ticket);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        SupportTicket? ticket = await _tickets.GetByIdAsync(id, cancellationToken);
        if (ticket is null)
        {
            return Result.Failure("Support ticket not found.");
        }

        await _tickets.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _tickets.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
