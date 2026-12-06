using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class RolePermission : BaseEntity
{
    public Guid PermissionId { get; set; }
    public UserRole Role { get; set; }
    public bool IsGranted { get; set; }
}
