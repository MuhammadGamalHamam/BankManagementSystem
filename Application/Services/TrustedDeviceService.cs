using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class TrustedDeviceService : ITrustedDeviceService
{
    private readonly IRepository<TrustedDevice> _devices;

    public TrustedDeviceService(IRepository<TrustedDevice> devices)
    {
        _devices = devices;
    }

    public async Task<IReadOnlyList<TrustedDevice>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TrustedDevice> devices = await _devices.GetAllAsync(cancellationToken);
        return devices.OrderByDescending(d => d.LastUsedAt).ToList();
    }

    public async Task<Result<TrustedDevice>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TrustedDevice? device = await _devices.GetByIdAsync(id, cancellationToken);
        if (device is null)
        {
            return Result<TrustedDevice>.Failure("Trusted device not found.");
        }

        return Result<TrustedDevice>.Success(device);
    }

    public async Task<Result<TrustedDevice>> CreateAsync(TrustedDevice device, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(device.DeviceName))
        {
            return Result<TrustedDevice>.Failure("Device name is required.");
        }

        if (string.IsNullOrWhiteSpace(device.DeviceFingerprint))
        {
            return Result<TrustedDevice>.Failure("Device fingerprint is required.");
        }

        await _devices.AddAsync(device, cancellationToken);
        return Result<TrustedDevice>.Success(device);
    }

    public async Task<Result<TrustedDevice>> UpdateAsync(TrustedDevice device, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(device.DeviceName))
        {
            return Result<TrustedDevice>.Failure("Device name is required.");
        }

        if (string.IsNullOrWhiteSpace(device.DeviceFingerprint))
        {
            return Result<TrustedDevice>.Failure("Device fingerprint is required.");
        }

        device.UpdatedAt = DateTime.UtcNow;
        await _devices.UpdateAsync(device, cancellationToken);
        return Result<TrustedDevice>.Success(device);
    }

    public async Task<Result<TrustedDevice>> RegisterAsync(Guid userId, string deviceName, string fingerprint, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(deviceName))
        {
            return Result<TrustedDevice>.Failure("Device name is required.");
        }

        if (string.IsNullOrWhiteSpace(fingerprint))
        {
            return Result<TrustedDevice>.Failure("Device fingerprint is required.");
        }

        IReadOnlyList<TrustedDevice> existing = await _devices.FindAsync(d => d.AppUserId == userId && d.DeviceFingerprint == fingerprint, cancellationToken);
        TrustedDevice? found = existing.FirstOrDefault();
        if (found is not null)
        {
            found.LastUsedAt = DateTime.UtcNow;
            await _devices.UpdateAsync(found, cancellationToken);
            return Result<TrustedDevice>.Success(found);
        }

        TrustedDevice device = new()
        {
            AppUserId = userId,
            DeviceName = deviceName,
            DeviceFingerprint = fingerprint,
            LastUsedAt = DateTime.UtcNow,
            IsTrusted = false
        };
        await _devices.AddAsync(device, cancellationToken);
        return Result<TrustedDevice>.Success(device);
    }

    public async Task<Result> TrustAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TrustedDevice? device = await _devices.GetByIdAsync(id, cancellationToken);
        if (device is null)
        {
            return Result.Failure("Trusted device not found.");
        }

        device.IsTrusted = true;
        device.UpdatedAt = DateTime.UtcNow;
        await _devices.UpdateAsync(device, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> UntrustAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TrustedDevice? device = await _devices.GetByIdAsync(id, cancellationToken);
        if (device is null)
        {
            return Result.Failure("Trusted device not found.");
        }

        device.IsTrusted = false;
        device.UpdatedAt = DateTime.UtcNow;
        await _devices.UpdateAsync(device, cancellationToken);
        return Result.Success();
    }

    public async Task<bool> IsTrustedAsync(Guid userId, string fingerprint, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TrustedDevice> devices = await _devices.FindAsync(d => d.AppUserId == userId && d.DeviceFingerprint == fingerprint, cancellationToken);
        return devices.Any(d => d.IsTrusted);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        TrustedDevice? device = await _devices.GetByIdAsync(id, cancellationToken);
        if (device is null)
        {
            return Result.Failure("Trusted device not found.");
        }

        await _devices.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _devices.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
