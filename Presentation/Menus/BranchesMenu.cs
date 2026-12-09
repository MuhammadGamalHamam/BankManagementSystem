using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Application.Services;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class BranchesMenu : SectionMenuBase
{
    private readonly IBranchService _branchService;
    private readonly IEmployeeService _employeeService;
    private readonly ICustomerService _customerService;
    private readonly IVaultService _vaultService;
    private readonly ILeaveService _leaveService;
    private readonly IPayrollService _payrollService;
    private readonly ISafeBoxService _safeBoxService;
    private readonly ICashLimitService _cashLimitService;
    private readonly IBranchTargetService _branchTargetService;
    private readonly IBranchShiftService _branchShiftService;
    private readonly IBranchCashForecastService _branchCashForecastService;
    private readonly IEmployeePerformanceService _employeePerformanceService;

    public BranchesMenu(IAuditService auditService,
        IBranchService branchService,
        IEmployeeService employeeService,
        ICustomerService customerService,
        IVaultService vaultService,
        ILeaveService leaveService,
        IPayrollService payrollService,
        ISafeBoxService safeBoxService,
        ICashLimitService cashLimitService,
        IBranchTargetService branchTargetService,
        IBranchShiftService branchShiftService,
        IBranchCashForecastService branchCashForecastService,
        IEmployeePerformanceService employeePerformanceService) : base(auditService)
    {
        _branchService = branchService;
        _employeeService = employeeService;
        _customerService = customerService;
        _vaultService = vaultService;
        _leaveService = leaveService;
        _payrollService = payrollService;
        _safeBoxService = safeBoxService;
        _cashLimitService = cashLimitService;
        _branchTargetService = branchTargetService;
        _branchShiftService = branchShiftService;
        _branchCashForecastService = branchCashForecastService;
        _employeePerformanceService = employeePerformanceService;
    }

    internal Menu BuildBranchesMenu()
    {
        return new Menu("Branches & Staff", "Main > Branches & Staff", new List<MenuItem>
        {
            new("List branches (paged)", () => ShowListAsync("Branches", () => _branchService.ListAsync(), b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}")),
            new("Add branch", AddBranchAsync),
            new("View branch details", () => ViewEntityAsync("View Branch", () => _branchService.ListAsync(), b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch", b => { System.Console.WriteLine($"Code: {b.BranchCode}"); System.Console.WriteLine($"Name: {b.Name}"); System.Console.WriteLine($"City: {b.City}"); System.Console.WriteLine($"Address: {b.Address}"); System.Console.WriteLine($"Phone: {b.Phone}"); })),
            new("Edit branch", EditBranchAsync),
            new("Delete branch", () => DeleteEntityAsync("Delete Branch", () => _branchService.ListAsync(), b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch", id => _branchService.DeleteAsync(id), "Branch")),
            new("Restore branch", () => RestoreEntityAsync("Restore Branch", id => _branchService.RestoreAsync(id), "Branch")),
            new("Employees", () => RunSubmenuAsync(BuildEmployeesMenu())),
            new("Payrolls", () => RunSubmenuAsync(BuildPayrollsMenu())),
            new("Staff leaves", () => RunSubmenuAsync(BuildLeavesMenu())),
            new("Vault transactions", () => RunSubmenuAsync(BuildVaultMenu())),
            new("Safe deposit boxes", () => RunSubmenuAsync(BuildSafeBoxesMenu())),
            new("Branch cash limits", () => RunSubmenuAsync(BuildCashLimitsMenu())),
            new("Branch targets", () => RunSubmenuAsync(BuildBranchTargetsMenu())),
            new("Branch shifts", () => RunSubmenuAsync(BuildBranchShiftsMenu())),
            new("Branch cash forecasts", () => RunSubmenuAsync(BuildBranchCashForecastsMenu())),
            new("Employee performance", () => RunSubmenuAsync(BuildEmployeePerformanceMenu())),
        });
    }

    private async Task<bool> AddBranchAsync()
    {
        ConsoleHelper.PrintHeader("Add Branch");
        string branchCode = MenuHelper.ReadRequiredText("Branch code");
        string name = MenuHelper.ReadRequiredText("Name");
        string city = MenuHelper.ReadRequiredText("City");
        string address = MenuHelper.ReadRequiredText("Address");
        string phone = MenuHelper.ReadRequiredText("Phone");
        Branch branch = new()
        {
            BranchCode = branchCode,
            Name = name,
            City = city,
            Address = address,
            Phone = phone
        };
        Result<Branch> result = await _branchService.CreateAsync(branch);
        PrintResult(result, "Branch added.", b => $"Branch code: {b.BranchCode} - Name: {b.Name} - City: {b.City}");
        return true;
    }

    private async Task<bool> EditBranchAsync()
    {
        ConsoleHelper.PrintHeader("Edit Branch");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? selected = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (selected is null)
        {
            return true;
        }

        string? name = MenuHelper.ReadOptionalText($"Name [{selected.Name}]");
        if (!string.IsNullOrWhiteSpace(name))
        {
            selected.Name = name;
        }

        string? city = MenuHelper.ReadOptionalText($"City [{selected.City}]");
        if (!string.IsNullOrWhiteSpace(city))
        {
            selected.City = city;
        }

        string? address = MenuHelper.ReadOptionalText($"Address [{selected.Address}]");
        if (!string.IsNullOrWhiteSpace(address))
        {
            selected.Address = address;
        }

        string? phone = MenuHelper.ReadOptionalText($"Phone [{selected.Phone}]");
        if (!string.IsNullOrWhiteSpace(phone))
        {
            selected.Phone = phone;
        }

        Result<Branch> result = await _branchService.UpdateAsync(selected);
        PrintResult(result, "Branch updated.", b => $"Branch code: {b.BranchCode} - Name: {b.Name} - City: {b.City}");
        return true;
    }

    internal Menu BuildEmployeesMenu()
    {
        return new Menu("Employees", "Main > Branches & Staff > Employees", new List<MenuItem>
        {
            new("List employees (paged)", () => ShowListAsync("Employees", () => _employeeService.ListAsync(), e => $"{e.FullName} - {e.JobTitle} - salary {e.Salary:0.00} - active: {e.IsActive}")),
            new("List employees by branch", ListEmployeesByBranchAsync),
            new("Add employee", AddEmployeeAsync),
            new("View employee details", () => ViewEntityAsync("View Employee", () => _employeeService.ListAsync(), e => $"{e.FullName} - {e.JobTitle} - salary {e.Salary:0.00} - active: {e.IsActive}", "employee", e => { System.Console.WriteLine($"Name: {e.FullName}"); System.Console.WriteLine($"Job title: {e.JobTitle}"); System.Console.WriteLine($"Salary: {e.Salary:0.00}"); System.Console.WriteLine($"Hire date: {e.HireDate:yyyy-MM-dd}"); System.Console.WriteLine($"Mobile: {e.Mobile}"); System.Console.WriteLine($"Email: {e.Email}"); System.Console.WriteLine($"Active: {e.IsActive}"); })),
            new("Edit employee", EditEmployeeAsync),
            new("Delete employee", () => DeleteEntityAsync("Delete Employee", () => _employeeService.ListAsync(), e => $"{e.FullName} - {e.JobTitle} - salary {e.Salary:0.00} - active: {e.IsActive}", "employee", id => _employeeService.DeleteAsync(id), "Employee")),
            new("Restore employee", () => RestoreEntityAsync("Restore Employee", id => _employeeService.RestoreAsync(id), "Employee"))
        });
    }

    private async Task<bool> ListEmployeesByBranchAsync()
    {
        ConsoleHelper.PrintHeader("Employees by Branch");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? selected = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<Employee> employees = await _employeeService.ListByBranchAsync(selected.Id);
        MenuHelper.BrowsePaged(employees, e => $"{e.FullName} - {e.JobTitle} - salary {e.Salary:0.00} - active: {e.IsActive}", "Branch employees");
        return true;
    }

    private async Task<bool> AddEmployeeAsync()
    {
        ConsoleHelper.PrintHeader("Add Employee");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? branch = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (branch is null)
        {
            return true;
        }

        string fullName = MenuHelper.ReadRequiredText("Full name");
        EmployeeJob jobTitle = MenuHelper.ReadEnum<EmployeeJob>("Job title");
        decimal salary = MenuHelper.ReadDecimal("Salary");
        DateTime hireDate = MenuHelper.ReadDate("Hire date");
        string mobile = MenuHelper.ReadRequiredText("Mobile");
        string email = MenuHelper.ReadRequiredText("Email");
        Employee employee = new()
        {
            BranchId = branch.Id,
            FullName = fullName,
            JobTitle = jobTitle,
            Salary = salary,
            HireDate = hireDate,
            Mobile = mobile,
            Email = email,
            IsActive = true
        };
        Result<Employee> result = await _employeeService.CreateAsync(employee);
        PrintResult(result, "Employee added.", e => $"Name: {e.FullName} - Job title: {e.JobTitle} - Salary: {e.Salary:0.00} - Branch: {branch.BranchCode} - {branch.Name}");
        return true;
    }

    private async Task<bool> EditEmployeeAsync()
    {
        ConsoleHelper.PrintHeader("Edit Employee");
        IReadOnlyList<Employee> employees = await _employeeService.ListAsync();
        Employee? selected = MenuHelper.PickPaged(employees, e => $"{e.FullName} - {e.JobTitle} - salary {e.Salary:0.00} - active: {e.IsActive}", "employee");
        if (selected is null)
        {
            return true;
        }

        string? fullName = MenuHelper.ReadOptionalText($"Full name [{selected.FullName}]");
        if (!string.IsNullOrWhiteSpace(fullName))
        {
            selected.FullName = fullName;
        }

        decimal salary = MenuHelper.ReadDecimalOrDefault("Salary", selected.Salary);
        selected.Salary = salary;
        string? mobile = MenuHelper.ReadOptionalText($"Mobile [{selected.Mobile}]");
        if (!string.IsNullOrWhiteSpace(mobile))
        {
            selected.Mobile = mobile;
        }

        string? email = MenuHelper.ReadOptionalText($"Email [{selected.Email}]");
        if (!string.IsNullOrWhiteSpace(email))
        {
            selected.Email = email;
        }

        Result<Employee> result = await _employeeService.UpdateAsync(selected);
        PrintResult(result, "Employee updated.", e => $"Name: {e.FullName} - Job title: {e.JobTitle} - Salary: {e.Salary:0.00} - Active: {e.IsActive}");
        return true;
    }

    internal Menu BuildPayrollsMenu()
    {
        return new Menu("Payrolls", "Main > Branches & Staff > Payrolls", new List<MenuItem>
        {
            new("List payrolls (paged)", () => ShowListAsync("Payrolls", () => _payrollService.ListAsync(), p => $"{p.Month} - base {p.BaseSalary:0.00} - net {p.NetSalary:0.00} - paid: {p.IsPaid}")),
            new("List payrolls by month", ListPayrollsByMonthAsync),
            new("Payroll totals by month", PayrollTotalsByMonthAsync),
            new("Add payroll", AddPayrollAsync),
            new("View payroll details", () => ViewEntityAsync("View Payroll", () => _payrollService.ListAsync(), p => $"{p.Month} - base {p.BaseSalary:0.00} - net {p.NetSalary:0.00} - paid: {p.IsPaid}", "payroll", p => { System.Console.WriteLine($"Month: {p.Month}"); System.Console.WriteLine($"Base salary: {p.BaseSalary:0.00}"); System.Console.WriteLine($"Bonus: {p.Bonus:0.00}"); System.Console.WriteLine($"Deductions: {p.Deductions:0.00}"); System.Console.WriteLine($"Net salary: {p.NetSalary:0.00}"); System.Console.WriteLine($"Paid: {p.IsPaid}"); System.Console.WriteLine($"Paid at: {p.PaidAt:yyyy-MM-dd HH:mm}"); })),
            new("Edit payroll", EditPayrollAsync),
            new("Pay payroll", PayPayrollAsync),
            new("Delete payroll", () => DeleteEntityAsync("Delete Payroll", () => _payrollService.ListAsync(), p => $"{p.Month} - base {p.BaseSalary:0.00} - net {p.NetSalary:0.00} - paid: {p.IsPaid}", "payroll", id => _payrollService.DeleteAsync(id), "Payroll")),
            new("Restore payroll", () => RestoreEntityAsync("Restore Payroll", id => _payrollService.RestoreAsync(id), "Payroll"))
        });
    }

    private async Task<bool> ListPayrollsByMonthAsync()
    {
        ConsoleHelper.PrintHeader("Payrolls by Month");
        string month = MenuHelper.ReadRequiredText("Month (YYYY-MM)");
        IReadOnlyList<Payroll> payrolls = await _payrollService.ListByMonthAsync(month);
        MenuHelper.BrowsePaged(payrolls, p => $"{p.Month} - base {p.BaseSalary:0.00} - net {p.NetSalary:0.00} - paid: {p.IsPaid}", "Month payrolls");
        return true;
    }

    private async Task<bool> PayrollTotalsByMonthAsync()
    {
        ConsoleHelper.PrintHeader("Payroll Totals by Month");
        string month = MenuHelper.ReadRequiredText("Month (YYYY-MM)");
        (decimal totalBase, decimal totalBonus, decimal totalDeductions, decimal totalNet, int count, int paidCount) = await _payrollService.TotalsByMonthAsync(month);
        System.Console.WriteLine($"Payrolls: {count} (paid: {paidCount})");
        System.Console.WriteLine($"Total base: {totalBase:0.00}");
        System.Console.WriteLine($"Total bonus: {totalBonus:0.00}");
        System.Console.WriteLine($"Total deductions: {totalDeductions:0.00}");
        System.Console.WriteLine($"Total net: {totalNet:0.00}");
        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> AddPayrollAsync()
    {
        ConsoleHelper.PrintHeader("Add Payroll");
        IReadOnlyList<Employee> employees = await _employeeService.ListAsync();
        Employee? employee = MenuHelper.PickPaged(employees, e => $"{e.FullName} - {e.JobTitle} - salary {e.Salary:0.00} - active: {e.IsActive}", "employee");
        if (employee is null)
        {
            return true;
        }

        string month = MenuHelper.ReadRequiredText("Month (YYYY-MM)");
        decimal baseSalary = MenuHelper.ReadDecimal("Base salary");
        decimal bonus = MenuHelper.ReadDecimal("Bonus");
        decimal deductions = MenuHelper.ReadDecimal("Deductions");
        Payroll payroll = new()
        {
            EmployeeId = employee.Id,
            Month = month,
            BaseSalary = baseSalary,
            Bonus = bonus,
            Deductions = deductions,
            IsPaid = false
        };
        Result<Payroll> result = await _payrollService.CreateAsync(payroll);
        PrintResult(result, "Payroll added.", p => $"Employee: {employee.FullName} - Month: {p.Month} - Base salary: {p.BaseSalary:0.00} - Net salary: {p.NetSalary:0.00}");
        return true;
    }

    private async Task<bool> EditPayrollAsync()
    {
        ConsoleHelper.PrintHeader("Edit Payroll");
        IReadOnlyList<Payroll> payrolls = await _payrollService.ListAsync();
        Payroll? selected = MenuHelper.PickPaged(payrolls, p => $"{p.Month} - base {p.BaseSalary:0.00} - net {p.NetSalary:0.00} - paid: {p.IsPaid}", "payroll");
        if (selected is null)
        {
            return true;
        }

        decimal bonus = MenuHelper.ReadDecimalOrDefault("Bonus", selected.Bonus);
        selected.Bonus = bonus;
        decimal deductions = MenuHelper.ReadDecimalOrDefault("Deductions", selected.Deductions);
        selected.Deductions = deductions;
        Result<Payroll> result = await _payrollService.UpdateAsync(selected);
        PrintResult(result, "Payroll updated.", p => $"Month: {p.Month} - Bonus: {p.Bonus:0.00} - Deductions: {p.Deductions:0.00} - Net salary: {p.NetSalary:0.00}");
        return true;
    }

    private async Task<bool> PayPayrollAsync()
    {
        ConsoleHelper.PrintHeader("Pay Payroll");
        IReadOnlyList<Payroll> payrolls = await _payrollService.ListAsync();
        Payroll? selected = MenuHelper.PickPaged(payrolls, p => $"{p.Month} - base {p.BaseSalary:0.00} - net {p.NetSalary:0.00} - paid: {p.IsPaid}", "payroll");
        if (selected is null)
        {
            return true;
        }

        Result<Payroll> result = await _payrollService.PayAsync(selected.Id);
        PrintResult(result, "Payroll paid.", p => $"Month: {p.Month} - Net paid: {p.NetSalary:0.00} - Paid at: {p.PaidAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    internal Menu BuildLeavesMenu()
    {
        return new Menu("Staff Leaves", "Main > Branches & Staff > Staff Leaves", new List<MenuItem>
        {
            new("List staff leaves (paged)", () => ShowListAsync("Staff Leaves", () => _leaveService.ListAsync(), l => $"{l.LeaveType} - {l.StartDate:yyyy-MM-dd} to {l.EndDate:yyyy-MM-dd} - {l.Status}")),
            new("Add staff leave", AddLeaveAsync),
            new("View staff leave details", () => ViewEntityAsync("View Staff Leave", () => _leaveService.ListAsync(), l => $"{l.LeaveType} - {l.StartDate:yyyy-MM-dd} to {l.EndDate:yyyy-MM-dd} - {l.Status}", "staff leave", l => { System.Console.WriteLine($"Type: {l.LeaveType}"); System.Console.WriteLine($"Start date: {l.StartDate:yyyy-MM-dd}"); System.Console.WriteLine($"End date: {l.EndDate:yyyy-MM-dd}"); System.Console.WriteLine($"Status: {l.Status}"); System.Console.WriteLine($"Reason: {l.Reason}"); })),
            new("Edit staff leave", EditLeaveAsync),
            new("Approve staff leave", () => ChangeLeaveStatusAsync(1)),
            new("Reject staff leave", () => ChangeLeaveStatusAsync(2)),
            new("Cancel staff leave", () => ChangeLeaveStatusAsync(3)),
            new("Delete staff leave", () => DeleteEntityAsync("Delete Staff Leave", () => _leaveService.ListAsync(), l => $"{l.LeaveType} - {l.StartDate:yyyy-MM-dd} to {l.EndDate:yyyy-MM-dd} - {l.Status}", "staff leave", id => _leaveService.DeleteAsync(id), "StaffLeave")),
            new("Restore staff leave", () => RestoreEntityAsync("Restore Staff Leave", id => _leaveService.RestoreAsync(id), "StaffLeave"))
        });
    }

    private async Task<bool> AddLeaveAsync()
    {
        ConsoleHelper.PrintHeader("Add Staff Leave");
        IReadOnlyList<Employee> employees = await _employeeService.ListAsync();
        Employee? employee = MenuHelper.PickPaged(employees, e => $"{e.FullName} - {e.JobTitle} - salary {e.Salary:0.00} - active: {e.IsActive}", "employee");
        if (employee is null)
        {
            return true;
        }

        DateTime startDate = MenuHelper.ReadDate("Start date");
        DateTime endDate = MenuHelper.ReadDate("End date");
        LeaveType leaveType = MenuHelper.ReadEnum<LeaveType>("Leave type");
        string reason = MenuHelper.ReadRequiredText("Reason");
        StaffLeave leave = new()
        {
            EmployeeId = employee.Id,
            StartDate = startDate,
            EndDate = endDate,
            LeaveType = leaveType,
            Status = LeaveStatus.Pending,
            Reason = reason
        };
        Result<StaffLeave> result = await _leaveService.CreateAsync(leave);
        PrintResult(result, "Staff leave added.", l => $"Employee: {employee.FullName} - Type: {l.LeaveType} - {l.StartDate:yyyy-MM-dd} to {l.EndDate:yyyy-MM-dd} - Status: {l.Status}");
        return true;
    }

    private async Task<bool> EditLeaveAsync()
    {
        ConsoleHelper.PrintHeader("Edit Staff Leave");
        IReadOnlyList<StaffLeave> leaves = await _leaveService.ListAsync();
        StaffLeave? selected = MenuHelper.PickPaged(leaves, l => $"{l.LeaveType} - {l.StartDate:yyyy-MM-dd} to {l.EndDate:yyyy-MM-dd} - {l.Status}", "staff leave");
        if (selected is null)
        {
            return true;
        }

        string? reason = MenuHelper.ReadOptionalText($"Reason [{selected.Reason}]");
        if (!string.IsNullOrWhiteSpace(reason))
        {
            selected.Reason = reason;
        }

        Result<StaffLeave> result = await _leaveService.UpdateAsync(selected);
        PrintResult(result, "Staff leave updated.", l => $"Type: {l.LeaveType} - {l.StartDate:yyyy-MM-dd} to {l.EndDate:yyyy-MM-dd} - Status: {l.Status} - Reason: {l.Reason}");
        return true;
    }

    private async Task<bool> ChangeLeaveStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Staff Leave Status");
        IReadOnlyList<StaffLeave> leaves = await _leaveService.ListAsync();
        StaffLeave? selected = MenuHelper.PickPaged(leaves, l => $"{l.LeaveType} - {l.StartDate:yyyy-MM-dd} to {l.EndDate:yyyy-MM-dd} - {l.Status}", "staff leave");
        if (selected is null)
        {
            return true;
        }

        Result<StaffLeave> result = action switch
        {
            1 => await _leaveService.ApproveAsync(selected.Id),
            2 => await _leaveService.RejectAsync(selected.Id),
            _ => await _leaveService.CancelAsync(selected.Id)
        };
        PrintResult(result, action == 1 ? "Staff leave approved." : action == 2 ? "Staff leave rejected." : "Staff leave cancelled.", l => $"Type: {l.LeaveType} - {l.StartDate:yyyy-MM-dd} to {l.EndDate:yyyy-MM-dd} - Status: {l.Status}");
        return true;
    }

    internal Menu BuildVaultMenu()
    {
        return new Menu("Vault Transactions", "Main > Branches & Staff > Vault Transactions", new List<MenuItem>
        {
            new("List vault transactions (paged)", () => ShowListAsync("Vault Transactions", () => _vaultService.ListAsync(), v => $"{v.TransactionType} - {v.Amount:0.00} - {v.TransactionDate:yyyy-MM-dd} - {v.Description}")),
            new("List vault transactions by branch", ListVaultByBranchAsync),
            new("Cash in", () => VaultCashAsync(1)),
            new("Cash out", () => VaultCashAsync(2)),
            new("Branch cash position", BranchCashPositionAsync),
            new("Delete vault transaction", () => DeleteEntityAsync("Delete Vault Transaction", () => _vaultService.ListAsync(), v => $"{v.TransactionType} - {v.Amount:0.00} - {v.TransactionDate:yyyy-MM-dd} - {v.Description}", "vault transaction", id => _vaultService.DeleteAsync(id), "VaultTransaction")),
            new("Restore vault transaction", () => RestoreEntityAsync("Restore Vault Transaction", id => _vaultService.RestoreAsync(id), "VaultTransaction"))
        });
    }

    private async Task<bool> ListVaultByBranchAsync()
    {
        ConsoleHelper.PrintHeader("Vault Transactions by Branch");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? selected = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<VaultTransaction> transactions = await _vaultService.ListByBranchAsync(selected.Id);
        MenuHelper.BrowsePaged(transactions, v => $"{v.TransactionType} - {v.Amount:0.00} - {v.TransactionDate:yyyy-MM-dd} - {v.Description}", "Branch vault transactions");
        return true;
    }

    private async Task<bool> VaultCashAsync(int action)
    {
        ConsoleHelper.PrintHeader(action == 1 ? "Cash In" : "Cash Out");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? branch = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (branch is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        string description = MenuHelper.ReadRequiredText("Description");
        Result<VaultTransaction> result = action == 1
            ? await _vaultService.CashInAsync(branch.Id, amount, description)
            : await _vaultService.CashOutAsync(branch.Id, amount, description);
        PrintResult(result, action == 1 ? "Cash in recorded." : "Cash out recorded.", v => $"Amount: {v.Amount:0.00} - Description: {v.Description}");
        return true;
    }

    private async Task<bool> BranchCashPositionAsync()
    {
        ConsoleHelper.PrintHeader("Branch Cash Position");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? selected = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (selected is null)
        {
            return true;
        }

        decimal position = await _vaultService.BranchCashPositionAsync(selected.Id);
        System.Console.WriteLine($"Cash position for {selected.Name}: {position:0.00}");
        MenuHelper.Pause();
        return true;
    }

    internal Menu BuildSafeBoxesMenu()
    {
        return new Menu("Safe Deposit Boxes", "Main > Branches & Staff > Safe Deposit Boxes", new List<MenuItem>
        {
            new("List safe deposit boxes (paged)", () => ShowListAsync("Safe Deposit Boxes", () => _safeBoxService.ListAsync(), b => $"{b.BoxNumber} - {b.Size} - {b.Status} - fee {b.AnnualFee:0.00}")),
            new("Search safe deposit boxes", SearchSafeBoxAsync),
            new("Add safe deposit box", AddSafeBoxAsync),
            new("View safe deposit box details", () => ViewEntityAsync("View Safe Deposit Box", () => _safeBoxService.ListAsync(), b => $"{b.BoxNumber} - {b.Size} - {b.Status} - fee {b.AnnualFee:0.00}", "safe deposit box", b => { System.Console.WriteLine($"Box number: {b.BoxNumber}"); System.Console.WriteLine($"Size: {b.Size}"); System.Console.WriteLine($"Annual fee: {b.AnnualFee:0.00}"); System.Console.WriteLine($"Status: {b.Status}"); System.Console.WriteLine($"Rented from: {b.RentedFrom:yyyy-MM-dd}"); System.Console.WriteLine($"Rented until: {b.RentedUntil:yyyy-MM-dd}"); })),
            new("Edit safe deposit box", EditSafeBoxAsync),
            new("Rent safe deposit box", RentSafeBoxAsync),
            new("Return safe deposit box", ReturnSafeBoxAsync),
            new("Delete safe deposit box", () => DeleteEntityAsync("Delete Safe Deposit Box", () => _safeBoxService.ListAsync(), b => $"{b.BoxNumber} - {b.Size} - {b.Status} - fee {b.AnnualFee:0.00}", "safe deposit box", id => _safeBoxService.DeleteAsync(id), "SafeDepositBox")),
            new("Restore safe deposit box", () => RestoreEntityAsync("Restore Safe Deposit Box", id => _safeBoxService.RestoreAsync(id), "SafeDepositBox"))
        });
    }

    private async Task<bool> SearchSafeBoxAsync()
    {
        ConsoleHelper.PrintHeader("Search Safe Deposit Boxes");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<SafeDepositBox> boxes = await _safeBoxService.SearchAsync(term);
        MenuHelper.BrowsePaged(boxes, b => $"{b.BoxNumber} - {b.Size} - {b.Status} - fee {b.AnnualFee:0.00}", "Search results");
        return true;
    }

    private async Task<bool> AddSafeBoxAsync()
    {
        ConsoleHelper.PrintHeader("Add Safe Deposit Box");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? branch = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (branch is null)
        {
            return true;
        }

        string boxNumber = MenuHelper.ReadRequiredText("Box number");
        BoxSize size = MenuHelper.ReadEnum<BoxSize>("Size");
        decimal annualFee = MenuHelper.ReadDecimal("Annual fee");
        SafeDepositBox box = new()
        {
            BranchId = branch.Id,
            BoxNumber = boxNumber,
            Size = size,
            AnnualFee = annualFee,
            Status = BoxStatus.Available
        };
        Result<SafeDepositBox> result = await _safeBoxService.CreateAsync(box);
        PrintResult(result, "Safe deposit box added.", b => $"Box number: {b.BoxNumber} - Size: {b.Size} - Annual fee: {b.AnnualFee:0.00} - Branch: {branch.BranchCode} - {branch.Name}");
        return true;
    }

    private async Task<bool> EditSafeBoxAsync()
    {
        ConsoleHelper.PrintHeader("Edit Safe Deposit Box");
        IReadOnlyList<SafeDepositBox> boxes = await _safeBoxService.ListAsync();
        SafeDepositBox? selected = MenuHelper.PickPaged(boxes, b => $"{b.BoxNumber} - {b.Size} - {b.Status} - fee {b.AnnualFee:0.00}", "safe deposit box");
        if (selected is null)
        {
            return true;
        }

        string? boxNumber = MenuHelper.ReadOptionalText($"Box number [{selected.BoxNumber}]");
        if (!string.IsNullOrWhiteSpace(boxNumber))
        {
            selected.BoxNumber = boxNumber;
        }

        decimal annualFee = MenuHelper.ReadDecimalOrDefault("Annual fee", selected.AnnualFee);
        selected.AnnualFee = annualFee;
        Result<SafeDepositBox> result = await _safeBoxService.UpdateAsync(selected);
        PrintResult(result, "Safe deposit box updated.", b => $"Box number: {b.BoxNumber} - Size: {b.Size} - Annual fee: {b.AnnualFee:0.00} - Status: {b.Status}");
        return true;
    }

    private async Task<bool> RentSafeBoxAsync()
    {
        ConsoleHelper.PrintHeader("Rent Safe Deposit Box");
        IReadOnlyList<SafeDepositBox> boxes = await _safeBoxService.ListAsync();
        SafeDepositBox? selected = MenuHelper.PickPaged(boxes, b => $"{b.BoxNumber} - {b.Size} - {b.Status} - fee {b.AnnualFee:0.00}", "safe deposit box");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (customer is null)
        {
            return true;
        }

        Result<SafeDepositBox> result = await _safeBoxService.RentAsync(selected.Id, customer.Id);
        PrintResult(result, "Safe deposit box rented.", b => $"Box number: {b.BoxNumber} - Rented to: {customer.FullName} - From: {b.RentedFrom:yyyy-MM-dd} - Until: {b.RentedUntil:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> ReturnSafeBoxAsync()
    {
        ConsoleHelper.PrintHeader("Return Safe Deposit Box");
        IReadOnlyList<SafeDepositBox> boxes = await _safeBoxService.ListAsync();
        SafeDepositBox? selected = MenuHelper.PickPaged(boxes, b => $"{b.BoxNumber} - {b.Size} - {b.Status} - fee {b.AnnualFee:0.00}", "safe deposit box");
        if (selected is null)
        {
            return true;
        }

        Result<SafeDepositBox> result = await _safeBoxService.ReturnAsync(selected.Id);
        PrintResult(result, "Safe deposit box returned.", b => $"Box number: {b.BoxNumber} - Status: {b.Status}");
        return true;
    }

    internal Menu BuildCashLimitsMenu()
    {
        return new Menu("Branch Cash Limits", "Main > Branches & Staff > Branch Cash Limits", new List<MenuItem>
        {
            new("List branch cash limits (paged)", () => ShowListAsync("Branch Cash Limits", () => _cashLimitService.ListAsync(), l => $"{l.Currency} - limit {l.DailyLimit:0.00} - used {l.CurrentUsage:0.00} - {l.LimitDate:yyyy-MM-dd}")),
            new("Search branch cash limits", SearchCashLimitAsync),
            new("Add branch cash limit", AddCashLimitAsync),
            new("View branch cash limit details", () => ViewEntityAsync("View Branch Cash Limit", () => _cashLimitService.ListAsync(), l => $"{l.Currency} - limit {l.DailyLimit:0.00} - used {l.CurrentUsage:0.00} - {l.LimitDate:yyyy-MM-dd}", "branch cash limit", l => { System.Console.WriteLine($"Currency: {l.Currency}"); System.Console.WriteLine($"Daily limit: {l.DailyLimit:0.00}"); System.Console.WriteLine($"Current usage: {l.CurrentUsage:0.00}"); System.Console.WriteLine($"Limit date: {l.LimitDate:yyyy-MM-dd}"); })),
            new("Edit branch cash limit", EditCashLimitAsync),
            new("Delete branch cash limit", () => DeleteEntityAsync("Delete Branch Cash Limit", () => _cashLimitService.ListAsync(), l => $"{l.Currency} - limit {l.DailyLimit:0.00} - used {l.CurrentUsage:0.00} - {l.LimitDate:yyyy-MM-dd}", "branch cash limit", id => _cashLimitService.DeleteAsync(id), "BranchCashLimit")),
            new("Restore branch cash limit", () => RestoreEntityAsync("Restore Branch Cash Limit", id => _cashLimitService.RestoreAsync(id), "BranchCashLimit"))
        });
    }

    private async Task<bool> SearchCashLimitAsync()
    {
        ConsoleHelper.PrintHeader("Search Branch Cash Limits");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<BranchCashLimit> limits = await _cashLimitService.SearchAsync(term);
        MenuHelper.BrowsePaged(limits, l => $"{l.Currency} - limit {l.DailyLimit:0.00} - used {l.CurrentUsage:0.00} - {l.LimitDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddCashLimitAsync()
    {
        ConsoleHelper.PrintHeader("Add Branch Cash Limit");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? branch = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (branch is null)
        {
            return true;
        }

        string currency = MenuHelper.ReadRequiredText("Currency (e.g. EGP)");
        decimal dailyLimit = MenuHelper.ReadDecimal("Daily limit");
        DateTime limitDate = MenuHelper.ReadDate("Limit date");
        BranchCashLimit limit = new()
        {
            BranchId = branch.Id,
            Currency = currency,
            DailyLimit = dailyLimit,
            CurrentUsage = 0,
            LimitDate = limitDate
        };
        Result<BranchCashLimit> result = await _cashLimitService.CreateAsync(limit);
        PrintResult(result, "Branch cash limit added.", l => $"Branch: {branch.BranchCode} - {branch.Name} - Currency: {l.Currency} - Daily limit: {l.DailyLimit:0.00} - Date: {l.LimitDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> EditCashLimitAsync()
    {
        ConsoleHelper.PrintHeader("Edit Branch Cash Limit");
        IReadOnlyList<BranchCashLimit> limits = await _cashLimitService.ListAsync();
        BranchCashLimit? selected = MenuHelper.PickPaged(limits, l => $"{l.Currency} - limit {l.DailyLimit:0.00} - used {l.CurrentUsage:0.00} - {l.LimitDate:yyyy-MM-dd}", "branch cash limit");
        if (selected is null)
        {
            return true;
        }

        decimal dailyLimit = MenuHelper.ReadDecimalOrDefault("Daily limit", selected.DailyLimit);
        selected.DailyLimit = dailyLimit;
        decimal currentUsage = MenuHelper.ReadDecimalOrDefault("Current usage", selected.CurrentUsage);
        selected.CurrentUsage = currentUsage;
        Result<BranchCashLimit> result = await _cashLimitService.UpdateAsync(selected);
        PrintResult(result, "Branch cash limit updated.", l => $"Currency: {l.Currency} - Daily limit: {l.DailyLimit:0.00} - Used: {l.CurrentUsage:0.00} - Date: {l.LimitDate:yyyy-MM-dd}");
        return true;
    }

    internal Menu BuildBranchTargetsMenu()
    {
        return new Menu("Branch Targets", "Main > Branches & Staff > Branch Targets", new List<MenuItem>
        {
            new("List branch targets (paged)", () => ShowListAsync("Branch Targets", () => _branchTargetService.ListAsync(), t => $"{t.TargetMonth:yyyy-MM} - deposits {t.ActualDeposits:0.00}/{t.TargetDeposits:0.00} - loans {t.ActualLoans:0.00}/{t.TargetLoans:0.00}")),
            new("Search branch targets", SearchBranchTargetAsync),
            new("Add branch target", AddBranchTargetAsync),
            new("View branch target details", () => ViewEntityAsync("View Branch Target", () => _branchTargetService.ListAsync(), t => $"{t.TargetMonth:yyyy-MM} - deposits {t.ActualDeposits:0.00}/{t.TargetDeposits:0.00} - loans {t.ActualLoans:0.00}/{t.TargetLoans:0.00}", "branch target", t => { System.Console.WriteLine($"Branch id: {t.BranchId}"); System.Console.WriteLine($"Target month: {t.TargetMonth:yyyy-MM}"); System.Console.WriteLine($"Target deposits: {t.TargetDeposits:0.00}"); System.Console.WriteLine($"Target loans: {t.TargetLoans:0.00}"); System.Console.WriteLine($"Actual deposits: {t.ActualDeposits:0.00}"); System.Console.WriteLine($"Actual loans: {t.ActualLoans:0.00}"); System.Console.WriteLine($"Deposit achievement: {BranchTargetService.DepositAchievementPercent(t):0.00}%"); System.Console.WriteLine($"Loan achievement: {BranchTargetService.LoanAchievementPercent(t):0.00}%"); System.Console.WriteLine($"Created date: {t.CreatedDate:yyyy-MM-dd}"); })),
            new("Edit branch target", EditBranchTargetAsync),
            new("Delete branch target", () => DeleteEntityAsync("Delete Branch Target", () => _branchTargetService.ListAsync(), t => $"{t.TargetMonth:yyyy-MM} - deposits {t.ActualDeposits:0.00}/{t.TargetDeposits:0.00} - loans {t.ActualLoans:0.00}/{t.TargetLoans:0.00}", "branch target", id => _branchTargetService.DeleteAsync(id), "BranchTarget")),
            new("Restore branch target", () => RestoreEntityAsync("Restore Branch Target", id => _branchTargetService.RestoreAsync(id), "BranchTarget"))
        });
    }

    private async Task<bool> SearchBranchTargetAsync()
    {
        ConsoleHelper.PrintHeader("Search Branch Targets");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<BranchTarget> targets = await _branchTargetService.SearchAsync(term);
        MenuHelper.BrowsePaged(targets, t => $"{t.TargetMonth:yyyy-MM} - deposits {t.ActualDeposits:0.00}/{t.TargetDeposits:0.00} - loans {t.ActualLoans:0.00}/{t.TargetLoans:0.00}", "Search results");
        return true;
    }

    private async Task<bool> AddBranchTargetAsync()
    {
        ConsoleHelper.PrintHeader("Add Branch Target");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? selected = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (selected is null)
        {
            return true;
        }

        DateTime targetMonth = MenuHelper.ReadDate("Target month");
        decimal targetDeposits = MenuHelper.ReadDecimal("Target deposits");
        decimal targetLoans = MenuHelper.ReadDecimal("Target loans");
        decimal actualDeposits = MenuHelper.ReadDecimal("Actual deposits");
        decimal actualLoans = MenuHelper.ReadDecimal("Actual loans");
        BranchTarget target = new()
        {
            BranchId = selected.Id,
            TargetMonth = targetMonth,
            TargetDeposits = targetDeposits,
            TargetLoans = targetLoans,
            ActualDeposits = actualDeposits,
            ActualLoans = actualLoans,
            CreatedDate = DateTime.UtcNow
        };
        Result<BranchTarget> result = await _branchTargetService.CreateAsync(target);
        PrintResult(result, "Branch target added.", t => $"Branch: {selected.BranchCode} - {selected.Name} - Month: {t.TargetMonth:yyyy-MM} - Deposits: {t.ActualDeposits:0.00}/{t.TargetDeposits:0.00} - Loans: {t.ActualLoans:0.00}/{t.TargetLoans:0.00}");
        return true;
    }

    private async Task<bool> EditBranchTargetAsync()
    {
        ConsoleHelper.PrintHeader("Edit Branch Target");
        IReadOnlyList<BranchTarget> targets = await _branchTargetService.ListAsync();
        BranchTarget? selected = MenuHelper.PickPaged(targets, t => $"{t.TargetMonth:yyyy-MM} - deposits {t.ActualDeposits:0.00}/{t.TargetDeposits:0.00} - loans {t.ActualLoans:0.00}/{t.TargetLoans:0.00}", "branch target");
        if (selected is null)
        {
            return true;
        }

        DateTime? targetMonth = MenuHelper.ReadOptionalDate("Target month");
        if (targetMonth.HasValue)
        {
            selected.TargetMonth = targetMonth.Value;
        }

        decimal targetDeposits = MenuHelper.ReadDecimalOrDefault("Target deposits", selected.TargetDeposits);
        selected.TargetDeposits = targetDeposits;
        decimal targetLoans = MenuHelper.ReadDecimalOrDefault("Target loans", selected.TargetLoans);
        selected.TargetLoans = targetLoans;
        decimal actualDeposits = MenuHelper.ReadDecimalOrDefault("Actual deposits", selected.ActualDeposits);
        selected.ActualDeposits = actualDeposits;
        decimal actualLoans = MenuHelper.ReadDecimalOrDefault("Actual loans", selected.ActualLoans);
        selected.ActualLoans = actualLoans;
        Result<BranchTarget> result = await _branchTargetService.UpdateAsync(selected);
        PrintResult(result, "Branch target updated.", t => $"Month: {t.TargetMonth:yyyy-MM} - Deposits: {t.ActualDeposits:0.00}/{t.TargetDeposits:0.00} - Loans: {t.ActualLoans:0.00}/{t.TargetLoans:0.00}");
        return true;
    }

    private static (TimeSpan Start, TimeSpan End) ShiftTimes(BranchShiftType shiftType)
    {
        return shiftType switch
        {
            BranchShiftType.Morning => (TimeSpan.FromHours(8), TimeSpan.FromHours(16)),
            BranchShiftType.Evening => (TimeSpan.FromHours(16), TimeSpan.FromHours(23)),
            _ => (TimeSpan.FromHours(23), TimeSpan.FromHours(7))
        };
    }

    internal Menu BuildBranchShiftsMenu()
    {
        return new Menu("Branch Shifts", "Main > Branches & Staff > Branch Shifts", new List<MenuItem>
        {
            new("List branch shifts (paged)", () => ShowListAsync("Branch Shifts", () => _branchShiftService.ListAsync(), s => $"{s.ShiftDate:yyyy-MM-dd} - {s.ShiftType} - {s.StartTime:hh\\:mm}-{s.EndTime:hh\\:mm} - {s.Status}")),
            new("Search branch shifts", SearchBranchShiftAsync),
            new("Add branch shift", AddBranchShiftAsync),
            new("View branch shift details", () => ViewEntityAsync("View Branch Shift", () => _branchShiftService.ListAsync(), s => $"{s.ShiftDate:yyyy-MM-dd} - {s.ShiftType} - {s.StartTime:hh\\:mm}-{s.EndTime:hh\\:mm} - {s.Status}", "branch shift", s => { System.Console.WriteLine($"Branch id: {s.BranchId}"); System.Console.WriteLine($"Employee id: {s.EmployeeId}"); System.Console.WriteLine($"Shift date: {s.ShiftDate:yyyy-MM-dd}"); System.Console.WriteLine($"Shift type: {s.ShiftType}"); System.Console.WriteLine($"Start time: {s.StartTime:hh\\:mm}"); System.Console.WriteLine($"End time: {s.EndTime:hh\\:mm}"); System.Console.WriteLine($"Status: {s.Status}"); })),
            new("Edit branch shift", EditBranchShiftAsync),
            new("Delete branch shift", () => DeleteEntityAsync("Delete Branch Shift", () => _branchShiftService.ListAsync(), s => $"{s.ShiftDate:yyyy-MM-dd} - {s.ShiftType} - {s.StartTime:hh\\:mm}-{s.EndTime:hh\\:mm} - {s.Status}", "branch shift", id => _branchShiftService.DeleteAsync(id), "BranchShift")),
            new("Restore branch shift", () => RestoreEntityAsync("Restore Branch Shift", id => _branchShiftService.RestoreAsync(id), "BranchShift")),
            new("Complete shift", CompleteBranchShiftAsync),
            new("List shifts by branch", ListShiftsByBranchAsync)
        });
    }

    private async Task<bool> SearchBranchShiftAsync()
    {
        ConsoleHelper.PrintHeader("Search Branch Shifts");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<BranchShift> shifts = await _branchShiftService.ListAsync();
        IReadOnlyList<BranchShift> filtered = shifts.Where(s => s.ShiftType.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) || s.Status.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) || s.ShiftDate.ToString("yyyy-MM-dd").Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(filtered, s => $"{s.ShiftDate:yyyy-MM-dd} - {s.ShiftType} - {s.StartTime:hh\\:mm}-{s.EndTime:hh\\:mm} - {s.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddBranchShiftAsync()
    {
        ConsoleHelper.PrintHeader("Add Branch Shift");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? branch = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (branch is null)
        {
            return true;
        }

        IReadOnlyList<Employee> employees = await _employeeService.ListAsync();
        Employee? employee = MenuHelper.PickPaged(employees, e => $"{e.FullName} - {e.JobTitle} - salary {e.Salary:0.00} - active: {e.IsActive}", "employee");
        if (employee is null)
        {
            return true;
        }

        DateTime shiftDate = MenuHelper.ReadDate("Shift date");
        BranchShiftType shiftType = MenuHelper.ReadEnum<BranchShiftType>("Shift type");
        (TimeSpan startTime, TimeSpan endTime) = ShiftTimes(shiftType);
        BranchShift shift = new()
        {
            BranchId = branch.Id,
            EmployeeId = employee.Id,
            ShiftDate = shiftDate.Date,
            ShiftType = shiftType,
            StartTime = startTime,
            EndTime = endTime,
            Status = BranchShiftStatus.Scheduled
        };
        Result<BranchShift> result = await _branchShiftService.CreateAsync(shift);
        PrintResult(result, "Branch shift added.", s => $"Branch: {branch.BranchCode} - {branch.Name} - Employee: {employee.FullName} - Date: {s.ShiftDate:yyyy-MM-dd} - Type: {s.ShiftType} - {s.StartTime:hh':'mm}-{s.EndTime:hh':'mm} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> EditBranchShiftAsync()
    {
        ConsoleHelper.PrintHeader("Edit Branch Shift");
        IReadOnlyList<BranchShift> shifts = await _branchShiftService.ListAsync();
        BranchShift? selected = MenuHelper.PickPaged(shifts, s => $"{s.ShiftDate:yyyy-MM-dd} - {s.ShiftType} - {s.StartTime:hh\\:mm}-{s.EndTime:hh\\:mm} - {s.Status}", "branch shift");
        if (selected is null)
        {
            return true;
        }

        DateTime? shiftDate = MenuHelper.ReadOptionalDate($"Shift date [{selected.ShiftDate:yyyy-MM-dd}]");
        if (shiftDate.HasValue)
        {
            selected.ShiftDate = shiftDate.Value.Date;
        }

        string? shiftTypeText = MenuHelper.ReadOptionalText($"Shift type [{selected.ShiftType}]");
        if (Enum.TryParse<BranchShiftType>(shiftTypeText, true, out BranchShiftType shiftType))
        {
            selected.ShiftType = shiftType;
            (TimeSpan startTime, TimeSpan endTime) = ShiftTimes(shiftType);
            selected.StartTime = startTime;
            selected.EndTime = endTime;
        }

        Result<BranchShift> result = await _branchShiftService.UpdateAsync(selected);
        PrintResult(result, "Branch shift updated.", s => $"Date: {s.ShiftDate:yyyy-MM-dd} - Type: {s.ShiftType} - {s.StartTime:hh':'mm}-{s.EndTime:hh':'mm} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> CompleteBranchShiftAsync()
    {
        ConsoleHelper.PrintHeader("Complete Branch Shift");
        IReadOnlyList<BranchShift> shifts = await _branchShiftService.ListAsync();
        BranchShift? selected = MenuHelper.PickPaged(shifts, s => $"{s.ShiftDate:yyyy-MM-dd} - {s.ShiftType} - {s.StartTime:hh\\:mm}-{s.EndTime:hh\\:mm} - {s.Status}", "branch shift");
        if (selected is null)
        {
            return true;
        }

        Result<BranchShift> result = await _branchShiftService.CompleteAsync(selected.Id);
        PrintResult(result, "Branch shift completed.", s => $"Date: {s.ShiftDate:yyyy-MM-dd} - Type: {s.ShiftType} - {s.StartTime:hh':'mm}-{s.EndTime:hh':'mm} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> ListShiftsByBranchAsync()
    {
        ConsoleHelper.PrintHeader("Shifts by Branch");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? branch = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (branch is null)
        {
            return true;
        }

        IReadOnlyList<BranchShift> shifts = await _branchShiftService.ListByBranchAsync(branch.Id);
        MenuHelper.BrowsePaged(shifts, s => $"{s.ShiftDate:yyyy-MM-dd} - {s.ShiftType} - {s.StartTime:hh\\:mm}-{s.EndTime:hh\\:mm} - {s.Status}", $"Shifts for {branch.Name}");
        return true;
    }

    internal Menu BuildBranchCashForecastsMenu()
    {
        return new Menu("Branch Cash Forecasts", "Main > Branches & Staff > Branch Cash Forecasts", new List<MenuItem>
        {
            new("List branch cash forecasts (paged)", () => ShowListAsync("Branch Cash Forecasts", () => _branchCashForecastService.ListAsync(), f => $"{f.ForecastDate:yyyy-MM-dd} - in {f.ExpectedCashIn:0.00} - out {f.ExpectedCashOut:0.00} - required {f.RequiredCash:0.00}")),
            new("Search branch cash forecasts", SearchBranchCashForecastAsync),
            new("Add branch cash forecast", AddBranchCashForecastAsync),
            new("View branch cash forecast details", () => ViewEntityAsync("View Branch Cash Forecast", () => _branchCashForecastService.ListAsync(), f => $"{f.ForecastDate:yyyy-MM-dd} - in {f.ExpectedCashIn:0.00} - out {f.ExpectedCashOut:0.00} - required {f.RequiredCash:0.00}", "branch cash forecast", f => { System.Console.WriteLine($"Branch id: {f.BranchId}"); System.Console.WriteLine($"Forecast date: {f.ForecastDate:yyyy-MM-dd}"); System.Console.WriteLine($"Expected cash in: {f.ExpectedCashIn:0.00}"); System.Console.WriteLine($"Expected cash out: {f.ExpectedCashOut:0.00}"); System.Console.WriteLine($"Required cash: {f.RequiredCash:0.00}"); System.Console.WriteLine($"Status: {f.Status}"); })),
            new("Edit branch cash forecast", EditBranchCashForecastAsync),
            new("Delete branch cash forecast", () => DeleteEntityAsync("Delete Branch Cash Forecast", () => _branchCashForecastService.ListAsync(), f => $"{f.ForecastDate:yyyy-MM-dd} - in {f.ExpectedCashIn:0.00} - out {f.ExpectedCashOut:0.00} - required {f.RequiredCash:0.00}", "branch cash forecast", id => _branchCashForecastService.DeleteAsync(id), "BranchCashForecast")),
            new("Restore branch cash forecast", () => RestoreEntityAsync("Restore Branch Cash Forecast", id => _branchCashForecastService.RestoreAsync(id), "BranchCashForecast")),
            new("Forecast for branch", ForecastForBranchAsync)
        });
    }

    private async Task<bool> SearchBranchCashForecastAsync()
    {
        ConsoleHelper.PrintHeader("Search Branch Cash Forecasts");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<BranchCashForecast> forecasts = await _branchCashForecastService.ListAsync();
        IReadOnlyList<BranchCashForecast> filtered = forecasts.Where(f => f.ForecastDate.ToString("yyyy-MM-dd").Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(filtered, f => $"{f.ForecastDate:yyyy-MM-dd} - in {f.ExpectedCashIn:0.00} - out {f.ExpectedCashOut:0.00} - required {f.RequiredCash:0.00}", "Search results");
        return true;
    }

    private async Task<bool> AddBranchCashForecastAsync()
    {
        ConsoleHelper.PrintHeader("Add Branch Cash Forecast");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? branch = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (branch is null)
        {
            return true;
        }

        DateTime forecastDate = MenuHelper.ReadDate("Forecast date");
        decimal expectedCashIn = MenuHelper.ReadDecimal("Expected cash in");
        decimal expectedCashOut = MenuHelper.ReadDecimal("Expected cash out");
        BranchCashForecast forecast = new()
        {
            BranchId = branch.Id,
            ForecastDate = forecastDate.Date,
            ExpectedCashIn = expectedCashIn,
            ExpectedCashOut = expectedCashOut,
            RequiredCash = 0,
            Status = 0
        };
        Result<BranchCashForecast> result = await _branchCashForecastService.CreateAsync(forecast);
        PrintResult(result, "Branch cash forecast added.", f => $"Branch: {branch.BranchCode} - {branch.Name} - Date: {f.ForecastDate:yyyy-MM-dd} - In: {f.ExpectedCashIn:0.00} - Out: {f.ExpectedCashOut:0.00} - Required cash: {f.RequiredCash:0.00}");
        return true;
    }

    private async Task<bool> EditBranchCashForecastAsync()
    {
        ConsoleHelper.PrintHeader("Edit Branch Cash Forecast");
        IReadOnlyList<BranchCashForecast> forecasts = await _branchCashForecastService.ListAsync();
        BranchCashForecast? selected = MenuHelper.PickPaged(forecasts, f => $"{f.ForecastDate:yyyy-MM-dd} - in {f.ExpectedCashIn:0.00} - out {f.ExpectedCashOut:0.00} - required {f.RequiredCash:0.00}", "branch cash forecast");
        if (selected is null)
        {
            return true;
        }

        DateTime? forecastDate = MenuHelper.ReadOptionalDate($"Forecast date [{selected.ForecastDate:yyyy-MM-dd}]");
        if (forecastDate.HasValue)
        {
            selected.ForecastDate = forecastDate.Value.Date;
        }

        selected.ExpectedCashIn = MenuHelper.ReadDecimalOrDefault("Expected cash in", selected.ExpectedCashIn);
        selected.ExpectedCashOut = MenuHelper.ReadDecimalOrDefault("Expected cash out", selected.ExpectedCashOut);
        Result<BranchCashForecast> result = await _branchCashForecastService.UpdateAsync(selected);
        PrintResult(result, "Branch cash forecast updated.", f => $"Date: {f.ForecastDate:yyyy-MM-dd} - In: {f.ExpectedCashIn:0.00} - Out: {f.ExpectedCashOut:0.00} - Required cash: {f.RequiredCash:0.00}");
        return true;
    }

    private async Task<bool> ForecastForBranchAsync()
    {
        ConsoleHelper.PrintHeader("Forecast for Branch");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? branch = MenuHelper.PickPaged(branches, b => $"{b.BranchCode} - {b.Name} - {b.City} - {b.Phone}", "branch");
        if (branch is null)
        {
            return true;
        }

        DateTime forecastDate = MenuHelper.ReadDate("Forecast date");
        Result<BranchCashForecast> result = await _branchCashForecastService.ForecastForBranchAsync(branch.Id, forecastDate.Date);
        if (result.IsSuccess && result.Value is not null)
        {
            System.Console.WriteLine($"Forecast date: {result.Value.ForecastDate:yyyy-MM-dd}");
            System.Console.WriteLine($"Expected cash in: {result.Value.ExpectedCashIn:0.00}");
            System.Console.WriteLine($"Expected cash out: {result.Value.ExpectedCashOut:0.00}");
            System.Console.WriteLine($"Required cash: {result.Value.RequiredCash:0.00}");
        }

        PrintResult(result, $"Branch cash forecast ready. Required cash: {result.Value?.RequiredCash:0.00}.");
        return true;
    }

    internal Menu BuildEmployeePerformanceMenu()
    {
        return new Menu("Employee Performance", "Main > Branches & Staff > Employee Performance", new List<MenuItem>
        {
            new("List employee performance reviews (paged)", () => ShowListAsync("Employee Performance Reviews", () => _employeePerformanceService.ListAsync(), r => $"{r.ReviewPeriod} - operations {r.OperationsCompleted} - resolved {r.ComplaintsResolved} - errors {r.ErrorsCount} - score {r.Score}")),
            new("Search employee performance reviews", SearchEmployeePerformanceReviewAsync),
            new("Add employee performance review", AddEmployeePerformanceReviewAsync),
            new("View employee performance review details", () => ViewEntityAsync("View Employee Performance Review", () => _employeePerformanceService.ListAsync(), r => $"{r.ReviewPeriod} - operations {r.OperationsCompleted} - resolved {r.ComplaintsResolved} - errors {r.ErrorsCount} - score {r.Score}", "employee performance review", r => { System.Console.WriteLine($"Employee id: {r.EmployeeId}"); System.Console.WriteLine($"Review period: {r.ReviewPeriod}"); System.Console.WriteLine($"Operations completed: {r.OperationsCompleted}"); System.Console.WriteLine($"Complaints resolved: {r.ComplaintsResolved}"); System.Console.WriteLine($"Errors count: {r.ErrorsCount}"); System.Console.WriteLine($"Score: {r.Score}"); System.Console.WriteLine($"Reviewer: {r.ReviewerName}"); System.Console.WriteLine($"Review date: {r.ReviewDate:yyyy-MM-dd}"); })),
            new("Edit employee performance review", EditEmployeePerformanceReviewAsync),
            new("Delete employee performance review", () => DeleteEntityAsync("Delete Employee Performance Review", () => _employeePerformanceService.ListAsync(), r => $"{r.ReviewPeriod} - operations {r.OperationsCompleted} - resolved {r.ComplaintsResolved} - errors {r.ErrorsCount} - score {r.Score}", "employee performance review", id => _employeePerformanceService.DeleteAsync(id), "EmployeePerformanceReview")),
            new("Restore employee performance review", () => RestoreEntityAsync("Restore Employee Performance Review", id => _employeePerformanceService.RestoreAsync(id), "EmployeePerformanceReview")),
            new("Evaluate employee", EvaluateEmployeeAsync)
        });
    }

    private async Task<bool> SearchEmployeePerformanceReviewAsync()
    {
        ConsoleHelper.PrintHeader("Search Employee Performance Reviews");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<EmployeePerformanceReview> reviews = await _employeePerformanceService.ListAsync();
        IReadOnlyList<EmployeePerformanceReview> filtered = reviews.Where(r => r.ReviewPeriod.Contains(term, StringComparison.OrdinalIgnoreCase) || r.ReviewerName.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(filtered, r => $"{r.ReviewPeriod} - operations {r.OperationsCompleted} - resolved {r.ComplaintsResolved} - errors {r.ErrorsCount} - score {r.Score}", "Search results");
        return true;
    }

    private async Task<bool> AddEmployeePerformanceReviewAsync()
    {
        ConsoleHelper.PrintHeader("Add Employee Performance Review");
        IReadOnlyList<Employee> employees = await _employeeService.ListAsync();
        Employee? employee = MenuHelper.PickPaged(employees, e => $"{e.FullName} - {e.JobTitle} - salary {e.Salary:0.00} - active: {e.IsActive}", "employee");
        if (employee is null)
        {
            return true;
        }

        string reviewPeriod = MenuHelper.ReadRequiredText("Review period (yyyy-MM)");
        int operationsCompleted = MenuHelper.ReadInt("Operations completed", 0);
        int complaintsResolved = MenuHelper.ReadInt("Complaints resolved", 0);
        int errorsCount = MenuHelper.ReadInt("Errors count", 0);
        int score = MenuHelper.ReadInt("Score (0-100)", 0, 100);
        string reviewerName = MenuHelper.ReadRequiredText("Reviewer name");
        DateTime reviewDate = MenuHelper.ReadDate("Review date");
        EmployeePerformanceReview review = new()
        {
            EmployeeId = employee.Id,
            ReviewPeriod = reviewPeriod,
            OperationsCompleted = operationsCompleted,
            ComplaintsResolved = complaintsResolved,
            ErrorsCount = errorsCount,
            Score = score,
            ReviewerName = reviewerName,
            ReviewDate = reviewDate.Date
        };
        Result<EmployeePerformanceReview> result = await _employeePerformanceService.CreateAsync(review);
        PrintResult(result, "Employee performance review added.", r => $"Employee: {employee.FullName} - Period: {r.ReviewPeriod} - Operations: {r.OperationsCompleted} - Resolved: {r.ComplaintsResolved} - Errors: {r.ErrorsCount} - Score: {r.Score}");
        return true;
    }

    private async Task<bool> EditEmployeePerformanceReviewAsync()
    {
        ConsoleHelper.PrintHeader("Edit Employee Performance Review");
        IReadOnlyList<EmployeePerformanceReview> reviews = await _employeePerformanceService.ListAsync();
        EmployeePerformanceReview? selected = MenuHelper.PickPaged(reviews, r => $"{r.ReviewPeriod} - operations {r.OperationsCompleted} - resolved {r.ComplaintsResolved} - errors {r.ErrorsCount} - score {r.Score}", "employee performance review");
        if (selected is null)
        {
            return true;
        }

        string? operationsText = MenuHelper.ReadOptionalText($"Operations completed [{selected.OperationsCompleted}]");
        if (int.TryParse(operationsText, out int operationsCompleted) && operationsCompleted >= 0)
        {
            selected.OperationsCompleted = operationsCompleted;
        }

        string? complaintsText = MenuHelper.ReadOptionalText($"Complaints resolved [{selected.ComplaintsResolved}]");
        if (int.TryParse(complaintsText, out int complaintsResolved) && complaintsResolved >= 0)
        {
            selected.ComplaintsResolved = complaintsResolved;
        }

        string? errorsText = MenuHelper.ReadOptionalText($"Errors count [{selected.ErrorsCount}]");
        if (int.TryParse(errorsText, out int errorsCount) && errorsCount >= 0)
        {
            selected.ErrorsCount = errorsCount;
        }

        string? scoreText = MenuHelper.ReadOptionalText($"Score [{selected.Score}]");
        if (int.TryParse(scoreText, out int score) && score >= 0 && score <= 100)
        {
            selected.Score = score;
        }

        string? reviewerName = MenuHelper.ReadOptionalText($"Reviewer name [{selected.ReviewerName}]");
        if (!string.IsNullOrWhiteSpace(reviewerName))
        {
            selected.ReviewerName = reviewerName;
        }

        Result<EmployeePerformanceReview> result = await _employeePerformanceService.UpdateAsync(selected);
        PrintResult(result, "Employee performance review updated.", r => $"Period: {r.ReviewPeriod} - Operations: {r.OperationsCompleted} - Resolved: {r.ComplaintsResolved} - Errors: {r.ErrorsCount} - Score: {r.Score}");
        return true;
    }

    private async Task<bool> EvaluateEmployeeAsync()
    {
        ConsoleHelper.PrintHeader("Evaluate Employee");
        IReadOnlyList<Employee> employees = await _employeeService.ListAsync();
        Employee? employee = MenuHelper.PickPaged(employees, e => $"{e.FullName} - {e.JobTitle} - salary {e.Salary:0.00} - active: {e.IsActive}", "employee");
        if (employee is null)
        {
            return true;
        }

        string reviewPeriod = MenuHelper.ReadRequiredText("Review period (yyyy-MM)");
        Result<EmployeePerformanceReview> result = await _employeePerformanceService.EvaluateAsync(employee.Id, reviewPeriod);
        if (result.IsSuccess && result.Value is not null)
        {
            System.Console.WriteLine($"Operations completed: {result.Value.OperationsCompleted}");
            System.Console.WriteLine($"Complaints resolved: {result.Value.ComplaintsResolved}");
            System.Console.WriteLine($"Errors count: {result.Value.ErrorsCount}");
            System.Console.WriteLine($"Score: {result.Value.Score}");
        }

        PrintResult(result, $"Employee evaluated: {employee.FullName}. Period: {result.Value?.ReviewPeriod} - Score: {result.Value?.Score}.");
        return true;
    }
}
