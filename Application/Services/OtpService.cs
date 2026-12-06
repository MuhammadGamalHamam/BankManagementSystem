using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Exceptions;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class OtpService : IOtpService
{
    private readonly IRepository<OtpCode> _otpCodes;

    public OtpService(IRepository<OtpCode> otpCodes)
    {
        _otpCodes = otpCodes;
    }

    public async Task<IReadOnlyList<OtpCode>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<OtpCode> codes = await _otpCodes.GetAllAsync(cancellationToken);
        return codes.OrderByDescending(c => c.CreatedAt).ToList();
    }

    public async Task<Result<OtpCode>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        OtpCode? code = await _otpCodes.GetByIdAsync(id, cancellationToken);
        if (code is null)
        {
            return Result<OtpCode>.Failure("OTP code not found.");
        }

        return Result<OtpCode>.Success(code);
    }

    public async Task<Result<OtpCode>> CreateAsync(OtpCode otpCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(otpCode.Code))
        {
            return Result<OtpCode>.Failure("Code is required.");
        }

        if (string.IsNullOrWhiteSpace(otpCode.Purpose))
        {
            return Result<OtpCode>.Failure("Purpose is required.");
        }

        await _otpCodes.AddAsync(otpCode, cancellationToken);
        return Result<OtpCode>.Success(otpCode);
    }

    public async Task<Result<OtpCode>> UpdateAsync(OtpCode otpCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(otpCode.Code))
        {
            return Result<OtpCode>.Failure("Code is required.");
        }

        if (string.IsNullOrWhiteSpace(otpCode.Purpose))
        {
            return Result<OtpCode>.Failure("Purpose is required.");
        }

        otpCode.UpdatedAt = DateTime.UtcNow;
        await _otpCodes.UpdateAsync(otpCode, cancellationToken);
        return Result<OtpCode>.Success(otpCode);
    }

    public async Task<Result<OtpCode>> GenerateAsync(Guid userId, string purpose, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(purpose))
        {
            return Result<OtpCode>.Failure("Purpose is required.");
        }

        string code = Random.Shared.Next(0, 1000000).ToString("D6");
        OtpCode otpCode = new()
        {
            AppUserId = userId,
            Code = code,
            Purpose = purpose,
            ExpiryDate = DateTime.UtcNow.AddMinutes(10),
            IsUsed = false,
            Attempts = 0
        };
        await _otpCodes.AddAsync(otpCode, cancellationToken);
        return Result<OtpCode>.Success(otpCode);
    }

    public async Task<Result<bool>> VerifyAsync(Guid userId, string code, string purpose, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Result<bool>.Failure("Code is required.");
        }

        IReadOnlyList<OtpCode> codes = await _otpCodes.FindAsync(c => c.AppUserId == userId && c.Purpose == purpose, cancellationToken);
        OtpCode? latest = codes.Where(c => !c.IsUsed).OrderByDescending(c => c.CreatedAt).FirstOrDefault();
        if (latest is null)
        {
            return Result<bool>.Failure("Invalid or expired verification code.");
        }

        try
        {
            bool valid = latest.Verify(code);
            await _otpCodes.UpdateAsync(latest, cancellationToken);
            if (!valid)
            {
                return Result<bool>.Failure("Invalid verification code.");
            }

            return Result<bool>.Success(true);
        }
        catch (ValidationException ex)
        {
            return Result<bool>.Failure(ex.Message);
        }
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        OtpCode? code = await _otpCodes.GetByIdAsync(id, cancellationToken);
        if (code is null)
        {
            return Result.Failure("OTP code not found.");
        }

        await _otpCodes.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _otpCodes.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
