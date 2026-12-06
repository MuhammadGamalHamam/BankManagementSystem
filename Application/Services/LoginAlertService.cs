using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class LoginAlertService : ILoginAlertService
{
    private readonly IRepository<LoginAlert> _alerts;

    public LoginAlertService(IRepository<LoginAlert> alerts)
    {
        _alerts = alerts;
    }

    public async Task<IReadOnlyList<LoginAlert>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LoginAlert> alerts = await _alerts.GetAllAsync(cancellationToken);
        return alerts.OrderByDescending(a => a.LoginAt).ToList();
    }

    public async Task<Result<LoginAlert>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoginAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result<LoginAlert>.Failure("Login alert not found.");
        }

        return Result<LoginAlert>.Success(alert);
    }

    public async Task<Result<LoginAlert>> CreateAsync(LoginAlert alert, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(alert.DeviceName))
        {
            return Result<LoginAlert>.Failure("Device name is required.");
        }

        if (string.IsNullOrWhiteSpace(alert.IpAddress))
        {
            return Result<LoginAlert>.Failure("IP address is required.");
        }

        await _alerts.AddAsync(alert, cancellationToken);
        return Result<LoginAlert>.Success(alert);
    }

    public async Task<Result<LoginAlert>> UpdateAsync(LoginAlert alert, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(alert.DeviceName))
        {
            return Result<LoginAlert>.Failure("Device name is required.");
        }

        if (string.IsNullOrWhiteSpace(alert.IpAddress))
        {
            return Result<LoginAlert>.Failure("IP address is required.");
        }

        alert.UpdatedAt = DateTime.UtcNow;
        await _alerts.UpdateAsync(alert, cancellationToken);
        return Result<LoginAlert>.Success(alert);
    }

    public async Task<Result<LoginAlert>> RecordAsync(Guid userId, string deviceName, string ipAddress, bool wasSuccessful, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(deviceName))
        {
            return Result<LoginAlert>.Failure("Device name is required.");
        }

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            return Result<LoginAlert>.Failure("IP address is required.");
        }

        LoginAlert alert = new()
        {
            AppUserId = userId,
            DeviceName = deviceName,
            LoginAt = DateTime.UtcNow,
            IpAddress = ipAddress,
            WasSuccessful = wasSuccessful,
            Status = wasSuccessful ? LoginAlertStatus.New : LoginAlertStatus.Suspicious
        };
        await _alerts.AddAsync(alert, cancellationToken);
        return Result<LoginAlert>.Success(alert);
    }

    public async Task<Result> AcknowledgeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoginAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result.Failure("Login alert not found.");
        }

        alert.Status = LoginAlertStatus.Acknowledged;
        alert.UpdatedAt = DateTime.UtcNow;
        await _alerts.UpdateAsync(alert, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LoginAlert? alert = await _alerts.GetByIdAsync(id, cancellationToken);
        if (alert is null)
        {
            return Result.Failure("Login alert not found.");
        }

        await _alerts.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _alerts.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
