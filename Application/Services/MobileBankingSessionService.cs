using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class MobileBankingSessionService : IMobileBankingSessionService
{
    private readonly IRepository<MobileBankingSession> _sessions;
    private readonly IRepository<Customer> _customers;

    public MobileBankingSessionService(IRepository<MobileBankingSession> sessions, IRepository<Customer> customers)
    {
        _sessions = sessions;
        _customers = customers;
    }

    public async Task<IReadOnlyList<MobileBankingSession>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MobileBankingSession> sessions = await _sessions.GetAllAsync(cancellationToken);
        return sessions.OrderByDescending(s => s.LoginDate).ToList();
    }

    public async Task<Result<MobileBankingSession>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        MobileBankingSession? session = await _sessions.GetByIdAsync(id, cancellationToken);
        if (session is null)
        {
            return Result<MobileBankingSession>.Failure("Mobile banking session not found.");
        }

        return Result<MobileBankingSession>.Success(session);
    }

    public async Task<Result<MobileBankingSession>> CreateAsync(MobileBankingSession session, CancellationToken cancellationToken = default)
    {
        Result validation = await ValidateAsync(session, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<MobileBankingSession>.Failure(validation.Error!);
        }

        await _sessions.AddAsync(session, cancellationToken);
        return Result<MobileBankingSession>.Success(session);
    }

    public async Task<Result<MobileBankingSession>> UpdateAsync(MobileBankingSession session, CancellationToken cancellationToken = default)
    {
        MobileBankingSession? existing = await _sessions.GetByIdAsync(session.Id, cancellationToken);
        if (existing is null)
        {
            return Result<MobileBankingSession>.Failure("Mobile banking session not found.");
        }

        Result validation = await ValidateAsync(session, cancellationToken);
        if (validation.IsFailure)
        {
            return Result<MobileBankingSession>.Failure(validation.Error!);
        }

        await _sessions.UpdateAsync(session, cancellationToken);
        return Result<MobileBankingSession>.Success(session);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        MobileBankingSession? session = await _sessions.GetByIdAsync(id, cancellationToken);
        if (session is null)
        {
            return Result.Failure("Mobile banking session not found.");
        }

        await _sessions.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _sessions.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<IReadOnlyList<MobileBankingSession>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await ListAsync(cancellationToken);
        }

        IReadOnlyList<MobileBankingSession> sessions = await _sessions.FindAsync(
            s => s.DeviceId.Contains(term, StringComparison.OrdinalIgnoreCase)
                || s.DeviceModel.Contains(term, StringComparison.OrdinalIgnoreCase)
                || s.IpAddress.Contains(term, StringComparison.OrdinalIgnoreCase), cancellationToken);
        return sessions.OrderByDescending(s => s.LoginDate).ToList();
    }

    public async Task<Result<MobileBankingSession>> LoginAsync(Guid customerId, string deviceId, string deviceModel, string ipAddress, CancellationToken cancellationToken = default)
    {
        Customer? customer = await _customers.GetByIdAsync(customerId, cancellationToken);
        if (customer is null)
        {
            return Result<MobileBankingSession>.Failure("Customer not found.");
        }

        IReadOnlyList<MobileBankingSession> activeSessions = await _sessions.FindAsync(
            s => s.CustomerId == customerId && s.Status == MobileSessionStatus.Active, cancellationToken);
        foreach (MobileBankingSession activeSession in activeSessions)
        {
            activeSession.Status = MobileSessionStatus.Ended;
            activeSession.LogoutDate = DateTime.UtcNow;
            await _sessions.UpdateAsync(activeSession, cancellationToken);
        }

        MobileBankingSession session = new()
        {
            CustomerId = customerId,
            DeviceId = deviceId,
            DeviceModel = deviceModel,
            IpAddress = ipAddress,
            LoginDate = DateTime.UtcNow,
            LogoutDate = null,
            Status = MobileSessionStatus.Active
        };
        await _sessions.AddAsync(session, cancellationToken);
        return Result<MobileBankingSession>.Success(session);
    }

    public async Task<Result<MobileBankingSession>> LogoutAsync(Guid id, CancellationToken cancellationToken = default)
    {
        MobileBankingSession? session = await _sessions.GetByIdAsync(id, cancellationToken);
        if (session is null)
        {
            return Result<MobileBankingSession>.Failure("Mobile banking session not found.");
        }

        if (session.Status != MobileSessionStatus.Active)
        {
            return Result<MobileBankingSession>.Failure("Only an active session can be logged out.");
        }

        session.Status = MobileSessionStatus.Ended;
        session.LogoutDate = DateTime.UtcNow;
        await _sessions.UpdateAsync(session, cancellationToken);
        return Result<MobileBankingSession>.Success(session);
    }

    public async Task<Result<MobileBankingSession>> BlockAsync(Guid id, CancellationToken cancellationToken = default)
    {
        MobileBankingSession? session = await _sessions.GetByIdAsync(id, cancellationToken);
        if (session is null)
        {
            return Result<MobileBankingSession>.Failure("Mobile banking session not found.");
        }

        if (session.Status == MobileSessionStatus.Blocked)
        {
            return Result<MobileBankingSession>.Failure("Session is already blocked.");
        }

        if (session.Status == MobileSessionStatus.Active)
        {
            session.LogoutDate = DateTime.UtcNow;
        }

        session.Status = MobileSessionStatus.Blocked;
        await _sessions.UpdateAsync(session, cancellationToken);
        return Result<MobileBankingSession>.Success(session);
    }

    private async Task<Result> ValidateAsync(MobileBankingSession session, CancellationToken cancellationToken)
    {
        Customer? customer = await _customers.GetByIdAsync(session.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure("Customer not found.");
        }

        if (string.IsNullOrWhiteSpace(session.DeviceId))
        {
            return Result.Failure("Device id is required.");
        }

        if (string.IsNullOrWhiteSpace(session.DeviceModel))
        {
            return Result.Failure("Device model is required.");
        }

        if (string.IsNullOrWhiteSpace(session.IpAddress))
        {
            return Result.Failure("IP address is required.");
        }

        return Result.Success();
    }
}
