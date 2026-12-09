using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class AdminMenu : SectionMenuBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPermissionService _permissionService;
    private readonly IApprovalService _approvalService;
    private readonly IBackupService _backupService;
    private readonly ISystemLogService _systemLogService;

    public AdminMenu(IAuditService auditService,
        IUnitOfWork unitOfWork,
        IPermissionService permissionService,
        IApprovalService approvalService,
        IBackupService backupService,
        ISystemLogService systemLogService) : base(auditService)
    {
        _unitOfWork = unitOfWork;
        _permissionService = permissionService;
        _approvalService = approvalService;
        _backupService = backupService;
        _systemLogService = systemLogService;
    }

    internal Menu BuildAdminMenu()
    {
        return new Menu("Data & Admin", "Main > Data & Admin", new List<MenuItem>
        {
            new("Export all tables to CSV", ExportAllCsvAsync),
            new("Backup (export all tables to CSV)", ExportAllCsvAsync),
            new("Export all tables to Excel", ExportAllExcelAsync),
            new("Export all tables to PDF", ExportAllPdfAsync),
            new("Export account statement to PDF", ExportStatementPdfAsync),
            new("View audit log", ViewAuditLogAsync),
            new("View today's audit log", ViewTodayAuditLogAsync),
            new("View audit log by user", ViewAuditLogByUserAsync),
            new("Permissions", () => RunSubmenuAsync(BuildPermissionsMenu())),
            new("Approval requests", () => RunSubmenuAsync(BuildApprovalRequestsMenu())),
            new("Backup jobs", () => RunSubmenuAsync(BuildBackupJobsMenu())),
            new("System logs", () => RunSubmenuAsync(BuildSystemLogsMenu()))
        });
    }

    private async Task<bool> ExportAllCsvAsync()
    {
        ConsoleHelper.PrintHeader("Export All Tables to CSV");
        string folder = Path.Combine("data", "exports");
        IReadOnlyList<string> paths = await ReportExporter.ExportAllCsvAsync(_unitOfWork, folder);
        foreach (string path in paths)
        {
            System.Console.WriteLine($"[OK] {path}");
        }

        ConsoleHelper.PrintSuccess($"Exported {paths.Count} tables to {folder}.");
        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> ExportAllExcelAsync()
    {
        ConsoleHelper.PrintHeader("Export All Tables to Excel");
        string folder = Path.Combine("data", "exports");
        IReadOnlyList<string> paths = await ReportExporter.ExportAllExcelAsync(_unitOfWork, folder);
        foreach (string path in paths)
        {
            System.Console.WriteLine($"[OK] {path}");
        }

        ConsoleHelper.PrintSuccess($"Exported {paths.Count} tables to {folder}.");
        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> ExportAllPdfAsync()
    {
        ConsoleHelper.PrintHeader("Export All Tables to PDF");
        string folder = Path.Combine("data", "exports");
        IReadOnlyList<string> paths = await ReportExporter.ExportAllPdfAsync(_unitOfWork, folder);
        foreach (string path in paths)
        {
            System.Console.WriteLine($"[OK] {path}");
        }

        ConsoleHelper.PrintSuccess($"Exported {paths.Count} tables to {folder}.");
        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> ExportStatementPdfAsync()
    {
        ConsoleHelper.PrintHeader("Export Account Statement to PDF");
        IReadOnlyList<Account> accounts = await _unitOfWork.Accounts.GetAllAsync();
        Account? selected = MenuHelper.PickPaged(accounts, a => $"{a.AccountNumber} - balance {a.Balance.Amount:0.00}", "account");
        if (selected is null)
        {
            return true;
        }

        string folder = Path.Combine("data", "exports");
        string path = await ReportExporter.ExportStatementPdfAsync(_unitOfWork, selected.Id, folder);
        System.Console.WriteLine($"[OK] {path}");
        ConsoleHelper.PrintSuccess($"Statement exported to {path}.");
        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> ViewAuditLogAsync()
    {
        ConsoleHelper.PrintHeader("Audit Log");
        IReadOnlyList<AuditLog> logs = await _auditService.ListAsync();
        MenuHelper.BrowsePaged(logs, l => $"{l.Timestamp:yyyy-MM-dd HH:mm} - {l.UserName} - {l.Action} {l.EntityName} - {l.Details}", "Audit log");
        return true;
    }

    private async Task<bool> ViewTodayAuditLogAsync()
    {
        ConsoleHelper.PrintHeader("Today's Audit Log");
        IReadOnlyList<AuditLog> logs = await _auditService.ListTodayAsync();
        MenuHelper.BrowsePaged(logs, l => $"{l.Timestamp:yyyy-MM-dd HH:mm} - {l.UserName} - {l.Action} {l.EntityName} - {l.Details}", "Today's audit log");
        return true;
    }

    private async Task<bool> ViewAuditLogByUserAsync()
    {
        ConsoleHelper.PrintHeader("Audit Log by User");
        string userName = MenuHelper.ReadRequiredText("User name");
        IReadOnlyList<AuditLog> logs = await _auditService.ListByUserAsync(userName);
        MenuHelper.BrowsePaged(logs, l => $"{l.Timestamp:yyyy-MM-dd HH:mm} - {l.Action} {l.EntityName} - {l.Details}", $"Audit log for {userName}");
        return true;
    }

    internal Menu BuildPermissionsMenu()
    {
        return new Menu("Permissions", "Main > Data & Admin > Permissions", new List<MenuItem>
        {
            new("List permissions (paged)", () => ShowListAsync("Permissions", () => _permissionService.ListAsync(), p => $"{p.PermissionCode} - {p.Name} - section {p.SectionKey}")),
            new("Search permissions", SearchPermissionAsync),
            new("Add permission", AddPermissionAsync),
            new("View permission details", () => ViewEntityAsync("View Permission", () => _permissionService.ListAsync(), p => $"{p.PermissionCode} - {p.Name} - section {p.SectionKey}", "permission", p => { System.Console.WriteLine($"Permission code: {p.PermissionCode}"); System.Console.WriteLine($"Name: {p.Name}"); System.Console.WriteLine($"Section key: {p.SectionKey}"); System.Console.WriteLine($"Description: {p.Description ?? "-"}"); })),
            new("Edit permission", EditPermissionAsync),
            new("Delete permission", () => DeleteEntityAsync("Delete Permission", () => _permissionService.ListAsync(), p => $"{p.PermissionCode} - {p.Name} - section {p.SectionKey}", "permission", id => _permissionService.DeleteAsync(id), "Permission")),
            new("Restore permission", () => RestoreEntityAsync("Restore Permission", id => _permissionService.RestoreAsync(id), "Permission")),
            new("Grant permission to role", GrantPermissionAsync),
            new("Revoke permission from role", RevokePermissionAsync),
            new("List permissions by role", ListPermissionsByRoleAsync)
        });
    }

    private async Task<bool> SearchPermissionAsync()
    {
        ConsoleHelper.PrintHeader("Search Permissions");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<Permission> permissions = await _permissionService.ListAsync();
        IReadOnlyList<Permission> filtered = permissions.Where(p => p.PermissionCode.Contains(term, StringComparison.OrdinalIgnoreCase) || p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) || p.SectionKey.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(filtered, p => $"{p.PermissionCode} - {p.Name} - section {p.SectionKey}", "Search results");
        return true;
    }

    private async Task<bool> AddPermissionAsync()
    {
        ConsoleHelper.PrintHeader("Add Permission");
        string permissionCode = MenuHelper.ReadRequiredText("Permission code");
        string name = MenuHelper.ReadRequiredText("Name");
        string sectionKey = MenuHelper.ReadRequiredText("Section key");
        string? description = MenuHelper.ReadOptionalText("Description");
        Permission permission = new()
        {
            PermissionCode = permissionCode,
            Name = name,
            SectionKey = sectionKey,
            Description = description
        };
        Result<Permission> result = await _permissionService.CreateAsync(permission);
        PrintResult(result, "Permission added.", p => $"Permission code: {p.PermissionCode} - Name: {p.Name} - Section: {p.SectionKey}");
        return true;
    }

    private async Task<bool> EditPermissionAsync()
    {
        ConsoleHelper.PrintHeader("Edit Permission");
        IReadOnlyList<Permission> permissions = await _permissionService.ListAsync();
        Permission? selected = MenuHelper.PickPaged(permissions, p => $"{p.PermissionCode} - {p.Name} - section {p.SectionKey}", "permission");
        if (selected is null)
        {
            return true;
        }

        string? name = MenuHelper.ReadOptionalText($"Name [{selected.Name}]");
        if (!string.IsNullOrWhiteSpace(name))
        {
            selected.Name = name;
        }

        string? sectionKey = MenuHelper.ReadOptionalText($"Section key [{selected.SectionKey}]");
        if (!string.IsNullOrWhiteSpace(sectionKey))
        {
            selected.SectionKey = sectionKey;
        }

        string? description = MenuHelper.ReadOptionalText($"Description [{selected.Description ?? "-"}]");
        if (description is not null)
        {
            selected.Description = description;
        }

        Result<Permission> result = await _permissionService.UpdateAsync(selected);
        PrintResult(result, "Permission updated.", p => $"Permission code: {p.PermissionCode} - Name: {p.Name} - Section: {p.SectionKey}");
        return true;
    }

    private async Task<bool> GrantPermissionAsync()
    {
        ConsoleHelper.PrintHeader("Grant Permission to Role");
        IReadOnlyList<Permission> permissions = await _permissionService.ListAsync();
        Permission? permission = MenuHelper.PickPaged(permissions, p => $"{p.PermissionCode} - {p.Name} - section {p.SectionKey}", "permission");
        if (permission is null)
        {
            return true;
        }

        UserRole role = MenuHelper.ReadEnum<UserRole>("Role");
        Result<RolePermission> result = await _permissionService.GrantAsync(role, permission.Id);
        PrintResult(result, "Permission granted.", rp => $"Permission code: {permission.PermissionCode} - Name: {permission.Name} - Role: {role} - Granted: {(rp.IsGranted ? "Yes" : "No")}");
        return true;
    }

    private async Task<bool> RevokePermissionAsync()
    {
        ConsoleHelper.PrintHeader("Revoke Permission from Role");
        IReadOnlyList<Permission> permissions = await _permissionService.ListAsync();
        Permission? permission = MenuHelper.PickPaged(permissions, p => $"{p.PermissionCode} - {p.Name} - section {p.SectionKey}", "permission");
        if (permission is null)
        {
            return true;
        }

        UserRole role = MenuHelper.ReadEnum<UserRole>("Role");
        Result<RolePermission> result = await _permissionService.RevokeAsync(role, permission.Id);
        PrintResult(result, "Permission revoked.", rp => $"Permission code: {permission.PermissionCode} - Name: {permission.Name} - Role: {role} - Granted: {(rp.IsGranted ? "Yes" : "No")}");
        return true;
    }

    private async Task<bool> ListPermissionsByRoleAsync()
    {
        ConsoleHelper.PrintHeader("Permissions by Role");
        UserRole role = MenuHelper.ReadEnum<UserRole>("Role");
        IReadOnlyList<RolePermission> grants = await _permissionService.ListByRoleAsync(role);
        IReadOnlyList<Permission> permissions = await _permissionService.ListAsync();
        MenuHelper.BrowsePaged(grants, g => $"{permissions.FirstOrDefault(p => p.Id == g.PermissionId)?.PermissionCode ?? g.PermissionId.ToString()} - {(g.IsGranted ? "Granted" : "Revoked")}", $"Permissions for {role}");
        return true;
    }

    internal Menu BuildApprovalRequestsMenu()
    {
        return new Menu("Approval Requests", "Main > Data & Admin > Approval Requests", new List<MenuItem>
        {
            new("List approval requests (paged)", () => ShowListAsync("Approval Requests", () => _approvalService.ListRequestsAsync(), r => $"{r.OperationType} - {r.RequestedBy} - {r.Status} - {r.RequestedDate:yyyy-MM-dd}")),
            new("List pending approval requests (paged)", () => ShowListAsync("Pending Approval Requests", () => _approvalService.ListPendingRequestsAsync(), r => $"{r.OperationType} - {r.RequestedBy} - {r.RequestedDate:yyyy-MM-dd}")),
            new("Search approval requests", SearchApprovalRequestAsync),
            new("Submit approval request", SubmitApprovalRequestAsync),
            new("View approval request details", async () =>
            {
                IReadOnlyList<ApprovalWorkflow> workflows = await _approvalService.ListWorkflowsAsync();
                return await ViewEntityAsync("View Approval Request", () => _approvalService.ListRequestsAsync(), r => $"{r.OperationType} - {r.RequestedBy} - {r.Status} - {r.RequestedDate:yyyy-MM-dd} - approvals {r.ApprovalsCount}/{workflows.FirstOrDefault(w => w.Id == r.WorkflowId)?.RequiredApprovals.ToString() ?? "?"}", "approval request", r => { System.Console.WriteLine($"Workflow id: {r.WorkflowId}"); System.Console.WriteLine($"Requested by: {r.RequestedBy}"); System.Console.WriteLine($"Operation type: {r.OperationType}"); System.Console.WriteLine($"Entity: {r.EntityName} ({r.EntityId})"); System.Console.WriteLine($"Amount: {(r.Amount.HasValue ? r.Amount.Value.ToString("0.00") : "-")}"); System.Console.WriteLine($"Status: {r.Status}"); System.Console.WriteLine($"Approvals: {r.ApprovalsCount}"); System.Console.WriteLine($"Required approvals: {workflows.FirstOrDefault(w => w.Id == r.WorkflowId)?.RequiredApprovals.ToString() ?? "-"}"); System.Console.WriteLine($"Requested date: {r.RequestedDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Decided date: {(r.DecidedDate.HasValue ? r.DecidedDate.Value.ToString("yyyy-MM-dd HH:mm") : "-")}"); });
            }),
            new("Approve approval request", ApproveApprovalRequestAsync),
            new("Reject approval request", RejectApprovalRequestAsync),
            new("List approval workflows", () => ShowListAsync("Approval Workflows", () => _approvalService.ListWorkflowsAsync(), w => $"{w.WorkflowCode} - {w.Name} - {w.RequiredApprovals} approvals - {(w.IsActive ? "Active" : "Inactive")}")),
            new("Add approval workflow", AddApprovalWorkflowAsync),
            new("Edit approval workflow", EditApprovalWorkflowAsync),
            new("Delete approval workflow", () => DeleteEntityAsync("Delete Approval Workflow", () => _approvalService.ListWorkflowsAsync(), w => $"{w.WorkflowCode} - {w.Name} - {w.RequiredApprovals} approvals - {(w.IsActive ? "Active" : "Inactive")}", "approval workflow", id => _approvalService.DeleteWorkflowAsync(id), "ApprovalWorkflow")),
            new("Restore approval workflow", () => RestoreEntityAsync("Restore Approval Workflow", id => _approvalService.RestoreWorkflowAsync(id), "ApprovalWorkflow"))
        });
    }

    private async Task<bool> SearchApprovalRequestAsync()
    {
        ConsoleHelper.PrintHeader("Search Approval Requests");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<ApprovalRequest> requests = await _approvalService.ListRequestsAsync();
        IReadOnlyList<ApprovalRequest> filtered = requests.Where(r => r.OperationType.Contains(term, StringComparison.OrdinalIgnoreCase) || r.RequestedBy.Contains(term, StringComparison.OrdinalIgnoreCase) || r.Status.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(filtered, r => $"{r.OperationType} - {r.RequestedBy} - {r.Status} - {r.RequestedDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> SubmitApprovalRequestAsync()
    {
        ConsoleHelper.PrintHeader("Submit Approval Request");
        IReadOnlyList<ApprovalWorkflow> workflows = await _approvalService.ListWorkflowsAsync();
        ApprovalWorkflow? workflow = MenuHelper.PickPaged(workflows, w => $"{w.WorkflowCode} - {w.Name} - {w.RequiredApprovals} approvals - {(w.IsActive ? "Active" : "Inactive")}", "approval workflow");
        if (workflow is null)
        {
            return true;
        }

        string requestedBy = MenuHelper.ReadRequiredText("Requested by");
        string? operationType = MenuHelper.ReadOptionalText($"Operation type [{workflow.OperationType}]");
        string entityName = MenuHelper.ReadRequiredText("Entity name");
        Guid? entityId = ReadId("Entity id");
        if (entityId is null)
        {
            return true;
        }

        string? amountText = MenuHelper.ReadOptionalText("Amount (optional)");
        decimal? amount = decimal.TryParse(amountText, out decimal parsedAmount) ? parsedAmount : null;
        ApprovalRequest request = new()
        {
            WorkflowId = workflow.Id,
            RequestedBy = requestedBy,
            OperationType = operationType ?? workflow.OperationType,
            EntityName = entityName,
            EntityId = entityId.Value,
            Amount = amount,
            Status = ApprovalRequestStatus.Pending,
            ApprovalsCount = 0,
            RequestedDate = DateTime.UtcNow,
            DecidedDate = null
        };
        Result<ApprovalRequest> result = await _approvalService.SubmitRequestAsync(request);
        PrintResult(result, "Approval request submitted.", r => $"Operation type: {r.OperationType} - Requested by: {r.RequestedBy} - Amount: {(r.Amount.HasValue ? r.Amount.Value.ToString("0.00") : "-")} - Status: {r.Status} - Requested date: {r.RequestedDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> ApproveApprovalRequestAsync()
    {
        ConsoleHelper.PrintHeader("Approve Approval Request");
        IReadOnlyList<ApprovalRequest> requests = await _approvalService.ListPendingRequestsAsync();
        IReadOnlyList<ApprovalWorkflow> workflows = await _approvalService.ListWorkflowsAsync();
        ApprovalRequest? selected = MenuHelper.PickPaged(requests, r => $"{r.OperationType} - {r.RequestedBy} - {r.Status} - {r.RequestedDate:yyyy-MM-dd} - approvals {r.ApprovalsCount}/{workflows.FirstOrDefault(w => w.Id == r.WorkflowId)?.RequiredApprovals.ToString() ?? "?"}", "approval request");
        if (selected is null)
        {
            return true;
        }

        string approver = MenuHelper.ReadRequiredText("Approver");
        string requiredApprovals = workflows.FirstOrDefault(w => w.Id == selected.WorkflowId)?.RequiredApprovals.ToString() ?? "?";
        Result<ApprovalRequest> result = await _approvalService.ApproveRequestAsync(selected.Id, approver);
        PrintResult(result, "Approval request approved.", r => $"Operation type: {r.OperationType} - Requested by: {r.RequestedBy} - Amount: {(r.Amount.HasValue ? r.Amount.Value.ToString("0.00") : "-")} - Approvals: {r.ApprovalsCount}/{requiredApprovals} - Status: {r.Status}");
        return true;
    }

    private async Task<bool> RejectApprovalRequestAsync()
    {
        ConsoleHelper.PrintHeader("Reject Approval Request");
        IReadOnlyList<ApprovalRequest> requests = await _approvalService.ListPendingRequestsAsync();
        IReadOnlyList<ApprovalWorkflow> workflows = await _approvalService.ListWorkflowsAsync();
        ApprovalRequest? selected = MenuHelper.PickPaged(requests, r => $"{r.OperationType} - {r.RequestedBy} - {r.Status} - {r.RequestedDate:yyyy-MM-dd} - approvals {r.ApprovalsCount}/{workflows.FirstOrDefault(w => w.Id == r.WorkflowId)?.RequiredApprovals.ToString() ?? "?"}", "approval request");
        if (selected is null)
        {
            return true;
        }

        string approver = MenuHelper.ReadRequiredText("Approver");
        Result<ApprovalRequest> result = await _approvalService.RejectRequestAsync(selected.Id, approver);
        PrintResult(result, "Approval request rejected.", r => $"Operation type: {r.OperationType} - Requested by: {r.RequestedBy} - Amount: {(r.Amount.HasValue ? r.Amount.Value.ToString("0.00") : "-")} - Status: {r.Status}");
        return true;
    }

    private async Task<bool> AddApprovalWorkflowAsync()
    {
        ConsoleHelper.PrintHeader("Add Approval Workflow");
        string workflowCode = MenuHelper.ReadRequiredText("Workflow code");
        string name = MenuHelper.ReadRequiredText("Name");
        string operationType = MenuHelper.ReadRequiredText("Operation type");
        int requiredApprovals = MenuHelper.ReadInt("Required approvals", 1);
        bool isActive = MenuHelper.Confirm("Is active?");
        ApprovalWorkflow workflow = new()
        {
            WorkflowCode = workflowCode,
            Name = name,
            OperationType = operationType,
            RequiredApprovals = requiredApprovals,
            IsActive = isActive
        };
        Result<ApprovalWorkflow> result = await _approvalService.CreateWorkflowAsync(workflow);
        PrintResult(result, "Approval workflow added.", w => $"Workflow code: {w.WorkflowCode} - Name: {w.Name} - Operation type: {w.OperationType} - Required approvals: {w.RequiredApprovals} - Status: {(w.IsActive ? "Active" : "Inactive")}");
        return true;
    }

    private async Task<bool> EditApprovalWorkflowAsync()
    {
        ConsoleHelper.PrintHeader("Edit Approval Workflow");
        IReadOnlyList<ApprovalWorkflow> workflows = await _approvalService.ListWorkflowsAsync();
        ApprovalWorkflow? selected = MenuHelper.PickPaged(workflows, w => $"{w.WorkflowCode} - {w.Name} - {w.RequiredApprovals} approvals - {(w.IsActive ? "Active" : "Inactive")}", "approval workflow");
        if (selected is null)
        {
            return true;
        }

        string? name = MenuHelper.ReadOptionalText($"Name [{selected.Name}]");
        if (!string.IsNullOrWhiteSpace(name))
        {
            selected.Name = name;
        }

        string? operationType = MenuHelper.ReadOptionalText($"Operation type [{selected.OperationType}]");
        if (!string.IsNullOrWhiteSpace(operationType))
        {
            selected.OperationType = operationType;
        }

        string? requiredText = MenuHelper.ReadOptionalText($"Required approvals [{selected.RequiredApprovals}]");
        if (int.TryParse(requiredText, out int requiredApprovals) && requiredApprovals >= 1)
        {
            selected.RequiredApprovals = requiredApprovals;
        }

        string? isActiveText = MenuHelper.ReadOptionalText($"Is active [{(selected.IsActive ? "yes" : "no")}] (yes/no)");
        if (isActiveText is not null)
        {
            if (isActiveText.Equals("yes", StringComparison.OrdinalIgnoreCase))
            {
                selected.IsActive = true;
            }
            else if (isActiveText.Equals("no", StringComparison.OrdinalIgnoreCase))
            {
                selected.IsActive = false;
            }
        }

        Result<ApprovalWorkflow> result = await _approvalService.UpdateWorkflowAsync(selected);
        PrintResult(result, "Approval workflow updated.", w => $"Workflow code: {w.WorkflowCode} - Name: {w.Name} - Operation type: {w.OperationType} - Required approvals: {w.RequiredApprovals} - Status: {(w.IsActive ? "Active" : "Inactive")}");
        return true;
    }

    internal Menu BuildBackupJobsMenu()
    {
        return new Menu("Backup Jobs", "Main > Data & Admin > Backup Jobs", new List<MenuItem>
        {
            new("List backup jobs (paged)", () => ShowListAsync("Backup Jobs", () => _backupService.ListAsync(), j => $"{j.JobName} - {j.DatabaseName} - {j.Schedule} - {(j.IsActive ? "Active" : "Inactive")}")),
            new("Search backup jobs", SearchBackupJobAsync),
            new("Add backup job", AddBackupJobAsync),
            new("View backup job details", () => ViewEntityAsync("View Backup Job", () => _backupService.ListAsync(), j => $"{j.JobName} - {j.DatabaseName} - {j.Schedule} - {(j.IsActive ? "Active" : "Inactive")}", "backup job", j => { System.Console.WriteLine($"Job name: {j.JobName}"); System.Console.WriteLine($"Database name: {j.DatabaseName}"); System.Console.WriteLine($"Schedule: {j.Schedule}"); System.Console.WriteLine($"Last run date: {(j.LastRunDate.HasValue ? j.LastRunDate.Value.ToString("yyyy-MM-dd HH:mm") : "-")}"); System.Console.WriteLine($"Is active: {(j.IsActive ? "Yes" : "No")}"); })),
            new("Edit backup job", EditBackupJobAsync),
            new("Delete backup job", () => DeleteEntityAsync("Delete Backup Job", () => _backupService.ListAsync(), j => $"{j.JobName} - {j.DatabaseName} - {j.Schedule} - {(j.IsActive ? "Active" : "Inactive")}", "backup job", id => _backupService.DeleteAsync(id), "BackupJob")),
            new("Restore backup job", () => RestoreEntityAsync("Restore Backup Job", id => _backupService.RestoreAsync(id), "BackupJob")),
            new("Run backup", RunBackupJobAsync),
            new("List backup history", ListBackupHistoryAsync)
        });
    }

    private async Task<bool> SearchBackupJobAsync()
    {
        ConsoleHelper.PrintHeader("Search Backup Jobs");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<BackupJob> jobs = await _backupService.ListAsync();
        IReadOnlyList<BackupJob> filtered = jobs.Where(j => j.JobName.Contains(term, StringComparison.OrdinalIgnoreCase) || j.DatabaseName.Contains(term, StringComparison.OrdinalIgnoreCase) || j.Schedule.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(filtered, j => $"{j.JobName} - {j.DatabaseName} - {j.Schedule} - {(j.IsActive ? "Active" : "Inactive")}", "Search results");
        return true;
    }

    private async Task<bool> AddBackupJobAsync()
    {
        ConsoleHelper.PrintHeader("Add Backup Job");
        string jobName = MenuHelper.ReadRequiredText("Job name");
        string? databaseName = MenuHelper.ReadOptionalText("Database name [BankManagementSystemDb]");
        string schedule = MenuHelper.ReadRequiredText("Schedule");
        bool isActive = MenuHelper.Confirm("Is active?");
        BackupJob job = new()
        {
            JobName = jobName,
            DatabaseName = databaseName ?? "BankManagementSystemDb",
            Schedule = schedule,
            LastRunDate = null,
            IsActive = isActive
        };
        Result<BackupJob> result = await _backupService.CreateAsync(job);
        PrintResult(result, "Backup job added.", j => $"Job name: {j.JobName} - Database: {j.DatabaseName} - Schedule: {j.Schedule} - Status: {(j.IsActive ? "Active" : "Inactive")}");
        return true;
    }

    private async Task<bool> EditBackupJobAsync()
    {
        ConsoleHelper.PrintHeader("Edit Backup Job");
        IReadOnlyList<BackupJob> jobs = await _backupService.ListAsync();
        BackupJob? selected = MenuHelper.PickPaged(jobs, j => $"{j.JobName} - {j.DatabaseName} - {j.Schedule} - {(j.IsActive ? "Active" : "Inactive")}", "backup job");
        if (selected is null)
        {
            return true;
        }

        string? jobName = MenuHelper.ReadOptionalText($"Job name [{selected.JobName}]");
        if (!string.IsNullOrWhiteSpace(jobName))
        {
            selected.JobName = jobName;
        }

        string? databaseName = MenuHelper.ReadOptionalText($"Database name [{selected.DatabaseName}]");
        if (!string.IsNullOrWhiteSpace(databaseName))
        {
            selected.DatabaseName = databaseName;
        }

        string? schedule = MenuHelper.ReadOptionalText($"Schedule [{selected.Schedule}]");
        if (!string.IsNullOrWhiteSpace(schedule))
        {
            selected.Schedule = schedule;
        }

        Result<BackupJob> result = await _backupService.UpdateAsync(selected);
        PrintResult(result, "Backup job updated.", j => $"Job name: {j.JobName} - Database: {j.DatabaseName} - Schedule: {j.Schedule} - Status: {(j.IsActive ? "Active" : "Inactive")}");
        return true;
    }

    private async Task<bool> RunBackupJobAsync()
    {
        ConsoleHelper.PrintHeader("Run Backup Job");
        IReadOnlyList<BackupJob> jobs = await _backupService.ListAsync();
        BackupJob? selected = MenuHelper.PickPaged(jobs, j => $"{j.JobName} - {j.DatabaseName} - {j.Schedule} - {(j.IsActive ? "Active" : "Inactive")}", "backup job");
        if (selected is null)
        {
            return true;
        }

        Result<BackupHistory> result = await _backupService.RunBackupAsync(selected.Id);
        if (result.IsSuccess && result.Value is not null)
        {
            System.Console.WriteLine($"Backup file: {result.Value.BackupFile}");
            System.Console.WriteLine($"Size bytes: {result.Value.SizeBytes}");
            System.Console.WriteLine($"Status: {result.Value.Status}");
        }

        PrintResult(result, $"Backup completed. Backup file: {result.Value?.BackupFile ?? "-"}.");
        return true;
    }

    private async Task<bool> ListBackupHistoryAsync()
    {
        ConsoleHelper.PrintHeader("Backup History");
        IReadOnlyList<BackupJob> jobs = await _backupService.ListAsync();
        BackupJob? selected = MenuHelper.PickPaged(jobs, j => $"{j.JobName} - {j.DatabaseName} - {j.Schedule} - {(j.IsActive ? "Active" : "Inactive")}", "backup job");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<BackupHistory> history = await _backupService.ListHistoryAsync(selected.Id);
        MenuHelper.BrowsePaged(history, h => $"{h.StartedAt:yyyy-MM-dd HH:mm} - {h.Status} - {h.SizeBytes} bytes - {h.BackupFile}", $"Backup history for {selected.JobName}");
        return true;
    }

    internal Menu BuildSystemLogsMenu()
    {
        return new Menu("System Logs", "Main > Data & Admin > System Logs", new List<MenuItem>
        {
            new("List system logs (paged)", () => ShowListAsync("System Logs", () => _systemLogService.ListAsync(), l => $"{l.LoggedAt:yyyy-MM-dd HH:mm} - {l.LogLevel} - {l.Source} - {l.Message}")),
            new("Search system logs", SearchSystemLogAsync),
            new("Add system log", AddSystemLogAsync),
            new("View system log details", () => ViewEntityAsync("View System Log", () => _systemLogService.ListAsync(), l => $"{l.LoggedAt:yyyy-MM-dd HH:mm} - {l.LogLevel} - {l.Source} - {l.Message}", "system log", l => { System.Console.WriteLine($"Log level: {l.LogLevel}"); System.Console.WriteLine($"Source: {l.Source}"); System.Console.WriteLine($"Message: {l.Message}"); System.Console.WriteLine($"Logged at: {l.LoggedAt:yyyy-MM-dd HH:mm}"); })),
            new("Edit system log", EditSystemLogAsync),
            new("Delete system log", () => DeleteEntityAsync("Delete System Log", () => _systemLogService.ListAsync(), l => $"{l.LoggedAt:yyyy-MM-dd HH:mm} - {l.LogLevel} - {l.Source} - {l.Message}", "system log", id => _systemLogService.DeleteAsync(id), "SystemLog")),
            new("Restore system log", () => RestoreEntityAsync("Restore System Log", id => _systemLogService.RestoreAsync(id), "SystemLog")),
            new("Write log entry", WriteLogEntryAsync),
            new("Record performance metric", RecordPerformanceMetricAsync),
            new("List slow metrics", ListSlowMetricsAsync)
        });
    }

    private async Task<bool> SearchSystemLogAsync()
    {
        ConsoleHelper.PrintHeader("Search System Logs");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<SystemLog> logs = await _systemLogService.ListAsync();
        IReadOnlyList<SystemLog> filtered = logs.Where(l => l.Source.Contains(term, StringComparison.OrdinalIgnoreCase) || l.Message.Contains(term, StringComparison.OrdinalIgnoreCase) || l.LogLevel.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(filtered, l => $"{l.LoggedAt:yyyy-MM-dd HH:mm} - {l.LogLevel} - {l.Source} - {l.Message}", "Search results");
        return true;
    }

    private async Task<bool> AddSystemLogAsync()
    {
        ConsoleHelper.PrintHeader("Add System Log");
        SystemLogLevel level = MenuHelper.ReadEnum<SystemLogLevel>("Log level");
        string source = MenuHelper.ReadRequiredText("Source");
        string message = MenuHelper.ReadRequiredText("Message");
        SystemLog log = new()
        {
            LogLevel = level,
            Source = source,
            Message = message,
            LoggedAt = DateTime.UtcNow
        };
        Result<SystemLog> result = await _systemLogService.CreateAsync(log);
        PrintResult(result, "System log added.", l => $"Log level: {l.LogLevel} - Source: {l.Source} - Message: {l.Message} - Logged at: {l.LoggedAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> EditSystemLogAsync()
    {
        ConsoleHelper.PrintHeader("Edit System Log");
        IReadOnlyList<SystemLog> logs = await _systemLogService.ListAsync();
        SystemLog? selected = MenuHelper.PickPaged(logs, l => $"{l.LoggedAt:yyyy-MM-dd HH:mm} - {l.LogLevel} - {l.Source} - {l.Message}", "system log");
        if (selected is null)
        {
            return true;
        }

        string? source = MenuHelper.ReadOptionalText($"Source [{selected.Source}]");
        if (!string.IsNullOrWhiteSpace(source))
        {
            selected.Source = source;
        }

        string? message = MenuHelper.ReadOptionalText($"Message [{selected.Message}]");
        if (!string.IsNullOrWhiteSpace(message))
        {
            selected.Message = message;
        }

        Result<SystemLog> result = await _systemLogService.UpdateAsync(selected);
        PrintResult(result, "System log updated.", l => $"Log level: {l.LogLevel} - Source: {l.Source} - Message: {l.Message} - Logged at: {l.LoggedAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> WriteLogEntryAsync()
    {
        ConsoleHelper.PrintHeader("Write Log Entry");
        SystemLogLevel level = MenuHelper.ReadEnum<SystemLogLevel>("Log level");
        string source = MenuHelper.ReadRequiredText("Source");
        string message = MenuHelper.ReadRequiredText("Message");
        Result<SystemLog> result = await _systemLogService.LogAsync(level, source, message);
        PrintResult(result, "Log entry written.", l => $"Log level: {l.LogLevel} - Source: {l.Source} - Message: {l.Message} - Logged at: {l.LoggedAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> RecordPerformanceMetricAsync()
    {
        ConsoleHelper.PrintHeader("Record Performance Metric");
        string operationName = MenuHelper.ReadRequiredText("Operation name");
        long durationMs = MenuHelper.ReadInt("Duration (ms)", 0);
        Result<PerformanceMetric> result = await _systemLogService.LogMetricAsync(operationName, durationMs);
        if (result.IsSuccess && result.Value is not null)
        {
            System.Console.WriteLine($"Was slow: {(result.Value.WasSlow ? "Yes" : "No")}");
        }

        PrintResult(result, $"Performance metric recorded for {operationName} in {durationMs} ms.");
        return true;
    }

    private async Task<bool> ListSlowMetricsAsync()
    {
        ConsoleHelper.PrintHeader("Slow Performance Metrics");
        IReadOnlyList<PerformanceMetric> metrics = await _systemLogService.ListSlowMetricsAsync();
        MenuHelper.BrowsePaged(metrics, m => $"{m.OperationName} - {m.DurationMs} ms - {m.ExecutedAt:yyyy-MM-dd HH:mm}", "Slow metrics");
        return true;
    }
}
