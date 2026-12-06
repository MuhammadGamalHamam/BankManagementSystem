using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace BankManagementSystem.Tests;

public class PermissionTests
{
    private static Permission CreateSectionPermission(int sectionNumber)
    {
        return new Permission
        {
            PermissionCode = "PERM_SECTION_" + sectionNumber.ToString("D2"),
            Name = "Section " + sectionNumber + " access",
            SectionKey = sectionNumber.ToString(),
            Description = "Grants access to section " + sectionNumber + "."
        };
    }

    private static (PermissionService Service, List<Permission> Permissions, List<RolePermission> RolePermissions) CreateService()
    {
        List<Permission> permissions = new();
        for (int section = 1; section <= 19; section++)
        {
            permissions.Add(CreateSectionPermission(section));
        }
        List<RolePermission> rolePermissions = new();
        PermissionService service = new(new InMemoryRepository<Permission>(permissions), new InMemoryRepository<RolePermission>(rolePermissions));
        return (service, permissions, rolePermissions);
    }

    [Fact]
    public async Task Grant_ThenIsGranted_ReturnsTrue()
    {
        (PermissionService service, List<Permission> permissions, List<RolePermission> rolePermissions) = CreateService();
        bool before = await service.IsGrantedAsync(UserRole.Teller, "PERM_SECTION_01");
        Assert.False(before);
        var granted = await service.GrantAsync(UserRole.Teller, permissions[0].Id);
        Assert.True(granted.IsSuccess);
        Assert.True(granted.Value!.IsGranted);
        bool after = await service.IsGrantedAsync(UserRole.Teller, "PERM_SECTION_01");
        Assert.True(after);
    }

    [Fact]
    public async Task Revoke_GrantedPermission_ThenIsGrantedReturnsFalse()
    {
        (PermissionService service, List<Permission> permissions, List<RolePermission> rolePermissions) = CreateService();
        var granted = await service.GrantAsync(UserRole.Teller, permissions[0].Id);
        Assert.True(granted.IsSuccess);
        bool before = await service.IsGrantedAsync(UserRole.Teller, "PERM_SECTION_01");
        Assert.True(before);
        var revoked = await service.RevokeAsync(UserRole.Teller, permissions[0].Id);
        Assert.True(revoked.IsSuccess);
        Assert.False(revoked.Value!.IsGranted);
        bool after = await service.IsGrantedAsync(UserRole.Teller, "PERM_SECTION_01");
        Assert.False(after);
    }

    [Fact]
    public async Task IsGranted_UnknownPermissionCode_ReturnsFalse()
    {
        (PermissionService service, List<Permission> permissions, List<RolePermission> rolePermissions) = CreateService();
        bool granted = await service.IsGrantedAsync(UserRole.Admin, "PERM_DOES_NOT_EXIST");
        Assert.False(granted);
    }

    [Fact]
    public async Task Admin_GrantedAllSections_HasAllSectionPermissions()
    {
        (PermissionService service, List<Permission> permissions, List<RolePermission> rolePermissions) = CreateService();
        foreach (Permission permission in permissions)
        {
            var granted = await service.GrantAsync(UserRole.Admin, permission.Id);
            Assert.True(granted.IsSuccess);
        }
        for (int section = 1; section <= 19; section++)
        {
            bool granted = await service.IsGrantedAsync(UserRole.Admin, "PERM_SECTION_" + section.ToString("D2"));
            Assert.True(granted);
        }
        IReadOnlyList<RolePermission> adminGrants = await service.ListByRoleAsync(UserRole.Admin);
        Assert.Equal(19, adminGrants.Count);
    }

    [Fact]
    public async Task Grant_OneRole_DoesNotGrantAnotherRole()
    {
        (PermissionService service, List<Permission> permissions, List<RolePermission> rolePermissions) = CreateService();
        var granted = await service.GrantAsync(UserRole.Teller, permissions[0].Id);
        Assert.True(granted.IsSuccess);
        bool teller = await service.IsGrantedAsync(UserRole.Teller, "PERM_SECTION_01");
        Assert.True(teller);
        bool auditor = await service.IsGrantedAsync(UserRole.Auditor, "PERM_SECTION_01");
        Assert.False(auditor);
        bool customer = await service.IsGrantedAsync(UserRole.Customer, "PERM_SECTION_01");
        Assert.False(customer);
    }
}
