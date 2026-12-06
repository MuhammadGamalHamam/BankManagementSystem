using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class ServiceRequest : BaseEntity
{
    public Guid CustomerId { get; set; }
    public ServiceRequestType RequestType { get; set; }
    public ServiceRequestStatus Status { get; set; }
    public DateTime RequestDate { get; set; }
}
