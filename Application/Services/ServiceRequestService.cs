using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class ServiceRequestService : IServiceRequestService
{
    private readonly IRepository<ServiceRequest> _requests;

    public ServiceRequestService(IRepository<ServiceRequest> requests)
    {
        _requests = requests;
    }

    public async Task<IReadOnlyList<ServiceRequest>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ServiceRequest> requests = await _requests.GetAllAsync(cancellationToken);
        return requests.OrderByDescending(r => r.RequestDate).ToList();
    }

    public async Task<Result<ServiceRequest>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ServiceRequest? request = await _requests.GetByIdAsync(id, cancellationToken);
        if (request is null)
        {
            return Result<ServiceRequest>.Failure("Service request not found.");
        }

        return Result<ServiceRequest>.Success(request);
    }

    public async Task<Result<ServiceRequest>> CreateAsync(ServiceRequest request, CancellationToken cancellationToken = default)
    {
        await _requests.AddAsync(request, cancellationToken);
        return Result<ServiceRequest>.Success(request);
    }

    public async Task<Result<ServiceRequest>> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ServiceRequest? request = await _requests.GetByIdAsync(id, cancellationToken);
        if (request is null)
        {
            return Result<ServiceRequest>.Failure("Service request not found.");
        }

        if (request.Status != ServiceRequestStatus.Pending)
        {
            return Result<ServiceRequest>.Failure("Only a pending service request can be approved.");
        }

        request.Status = ServiceRequestStatus.Approved;
        await _requests.UpdateAsync(request, cancellationToken);
        return Result<ServiceRequest>.Success(request);
    }

    public async Task<Result<ServiceRequest>> RejectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ServiceRequest? request = await _requests.GetByIdAsync(id, cancellationToken);
        if (request is null)
        {
            return Result<ServiceRequest>.Failure("Service request not found.");
        }

        if (request.Status != ServiceRequestStatus.Pending)
        {
            return Result<ServiceRequest>.Failure("Only a pending service request can be rejected.");
        }

        request.Status = ServiceRequestStatus.Rejected;
        await _requests.UpdateAsync(request, cancellationToken);
        return Result<ServiceRequest>.Success(request);
    }

    public async Task<Result<ServiceRequest>> CompleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ServiceRequest? request = await _requests.GetByIdAsync(id, cancellationToken);
        if (request is null)
        {
            return Result<ServiceRequest>.Failure("Service request not found.");
        }

        if (request.Status != ServiceRequestStatus.Approved)
        {
            return Result<ServiceRequest>.Failure("Only an approved service request can be completed.");
        }

        request.Status = ServiceRequestStatus.Completed;
        await _requests.UpdateAsync(request, cancellationToken);
        return Result<ServiceRequest>.Success(request);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ServiceRequest? request = await _requests.GetByIdAsync(id, cancellationToken);
        if (request is null)
        {
            return Result.Failure("Service request not found.");
        }

        await _requests.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _requests.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }
}
