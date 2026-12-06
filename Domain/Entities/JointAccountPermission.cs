using BankManagementSystem.Domain.Enums;

namespace BankManagementSystem.Domain.Entities;

public class JointAccountPermission : BaseEntity
{
    public Guid JointAccountId { get; set; }
    public Guid AppUserId { get; set; }
    public JointPermissionLevel PermissionLevel { get; set; }
    public decimal? MaxWithdrawal { get; set; }
    public bool RequiresCoApproval { get; set; }
}
