namespace BankManagementSystem.Domain.Entities;

public class Permission : BaseEntity
{
    public string PermissionCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string SectionKey { get; set; } = string.Empty;
    public string? Description { get; set; }
}
