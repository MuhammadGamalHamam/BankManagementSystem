using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Application.Services;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class MenuSession
{
    public AppUser CurrentUser { get; }
    public string ModeLabel { get; }
    public bool LogoutRequested { get; set; }

    public MenuSession(AppUser currentUser, string modeLabel)
    {
        CurrentUser = currentUser;
        ModeLabel = modeLabel;
    }
}

public abstract class SectionMenuBase
{
    protected readonly IAuditService _auditService;
    protected MenuSession Session { get; private set; } = null!;
    protected AppUser CurrentUser => Session.CurrentUser;
    protected string ModeLabel => Session.ModeLabel;

    protected SectionMenuBase(IAuditService auditService)
    {
        _auditService = auditService;
    }

    internal void SetSession(MenuSession session)
    {
        Session = session;
    }

    protected async Task<bool> RunGuardedAsync(string sectionKey, Func<Task<bool>> action)
    {
        UserRole role = CurrentUser.Role;
        if (!AuthService.CanAccess(role, sectionKey))
        {
            System.Console.WriteLine("Access denied for your role.");
            return true;
        }

        return await action();
    }

    protected static async Task<bool> RunSubmenuAsync(Menu submenu)
    {
        await submenu.RunAsync();
        return true;
    }

    protected static bool PrintResult<T>(Result<T> result, string successMessage)
    {
        if (result.IsSuccess)
        {
            ConsoleHelper.PrintSuccess(successMessage);
            return true;
        }

        ConsoleHelper.PrintError(result.Error ?? "Operation failed.");
        return false;
    }

    protected static bool PrintResult(Result result, string successMessage)
    {
        if (result.IsSuccess)
        {
            ConsoleHelper.PrintSuccess(successMessage);
            return true;
        }

        ConsoleHelper.PrintError(result.Error ?? "Operation failed.");
        return false;
    }

    protected static bool PrintResult<T>(Result<T> result, string successMessage, Func<T, string> details)
    {
        if (result.IsSuccess)
        {
            ConsoleHelper.PrintSuccess(successMessage);
            if (result.Value is not null)
            {
                ConsoleHelper.PrintDetails(details(result.Value));
            }

            return true;
        }

        ConsoleHelper.PrintError(result.Error ?? "Operation failed.");
        return false;
    }

    protected static bool PrintResult(Result result, string successMessage, string details)
    {
        if (result.IsSuccess)
        {
            ConsoleHelper.PrintSuccess(successMessage);
            if (!string.IsNullOrWhiteSpace(details))
            {
                ConsoleHelper.PrintDetails(details);
            }

            return true;
        }

        ConsoleHelper.PrintError(result.Error ?? "Operation failed.");
        return false;
    }

    protected static string ToReadableName(string pascalCaseName)
    {
        System.Text.StringBuilder readable = new();
        for (int i = 0; i < pascalCaseName.Length; i++)
        {
            if (i > 0 && char.IsUpper(pascalCaseName[i]) && char.IsLower(pascalCaseName[i - 1]))
            {
                readable.Append(' ');
            }

            readable.Append(pascalCaseName[i]);
        }

        return readable.ToString();
    }

    protected async Task LogAuditAsync(string entityName, Guid entityId, string action, string details)
    {
        await _auditService.LogAsync(CurrentUser.FullName, action, entityName, entityId.ToString(), details);
    }

    protected static Guid? ReadId(string prompt)
    {
        string idText = MenuHelper.ReadRequiredText(prompt);
        if (Guid.TryParse(idText, out Guid id))
        {
            return id;
        }

        ConsoleHelper.PrintError("Invalid id format.");
        return null;
    }

    protected static async Task<bool> ShowListAsync<T>(string title, Func<Task<IReadOnlyList<T>>> listAsync, Func<T, string> display)
    {
        ConsoleHelper.PrintHeader(title);
        IReadOnlyList<T> items = await listAsync();
        MenuHelper.BrowsePaged(items, display, title);
        return true;
    }

    protected static async Task<bool> ViewEntityAsync<T>(string title, Func<Task<IReadOnlyList<T>>> listAsync, Func<T, string> display, string label, Action<T> printDetails) where T : class
    {
        ConsoleHelper.PrintHeader(title);
        IReadOnlyList<T> items = await listAsync();
        T? selected = MenuHelper.PickPaged(items, display, label);
        if (selected is null)
        {
            return true;
        }

        printDetails(selected);
        MenuHelper.Pause();
        return true;
    }

    protected async Task<bool> DeleteEntityAsync<T>(string title, Func<Task<IReadOnlyList<T>>> listAsync, Func<T, string> display, string label, Func<Guid, Task<Result>> deleteAsync, string entityName) where T : BaseEntity
    {
        ConsoleHelper.PrintHeader(title);
        IReadOnlyList<T> items = await listAsync();
        T? selected = MenuHelper.PickPaged(items, display, label);
        if (selected is null)
        {
            return true;
        }

        if (!MenuHelper.Confirm($"Delete {display(selected)}?"))
        {
            System.Console.WriteLine("Cancelled.");
            return true;
        }

        Result result = await deleteAsync(selected.Id);
        if (PrintResult(result, $"{ToReadableName(entityName)} deleted.", display(selected)))
        {
            await LogAuditAsync(entityName, selected.Id, "Deleted", $"Deleted {entityName} {selected.Id}.");
        }

        return true;
    }

    protected async Task<bool> RestoreEntityAsync(string title, Func<Guid, Task<Result>> restoreAsync, string entityName)
    {
        ConsoleHelper.PrintHeader(title);
        Guid? id = ReadId($"{entityName} id to restore");
        if (id is null)
        {
            return true;
        }

        Result result = await restoreAsync(id.Value);
        if (PrintResult(result, $"{ToReadableName(entityName)} restored.", $"Id: {id.Value}"))
        {
            await LogAuditAsync(entityName, id.Value, "Restored", $"Restored {entityName} {id.Value}.");
        }

        return true;
    }

    protected static async Task<Account?> PickAccountAsync(IAccountService accountService)
    {
        IReadOnlyList<Account> accounts = await accountService.ListAsync();
        return MenuHelper.PickPaged(accounts, a => $"{a.AccountNumber} - balance {a.Balance.Amount:0.00} - {a.Status}", "account");
    }
}

public sealed class MainMenu : SectionMenuBase
{
    private readonly DashboardMenu _dashboardMenu;
    private readonly CustomersMenu _customersMenu;
    private readonly AccountsMenu _accountsMenu;
    private readonly TransactionsMenu _transactionsMenu;
    private readonly CardsMenu _cardsMenu;
    private readonly LoansMenu _loansMenu;
    private readonly BranchesMenu _branchesMenu;
    private readonly UsersMenu _usersMenu;
    private readonly TreasuryMenu _treasuryMenu;
    private readonly ComplianceMenu _complianceMenu;
    private readonly DigitalBankingMenu _digitalBankingMenu;
    private readonly ReportsMenu _reportsMenu;
    private readonly NotificationsMenu _notificationsMenu;
    private readonly AdminMenu _adminMenu;
    private readonly InvestmentMenu _investmentMenu;
    private readonly DigitalPaymentsMenu _digitalPaymentsMenu;
    private readonly SecurityMenu _securityMenu;
    private readonly CustomerMenu _customerMenu;

    public MainMenu(IAuditService auditService,
        DashboardMenu dashboardMenu,
        CustomersMenu customersMenu,
        AccountsMenu accountsMenu,
        TransactionsMenu transactionsMenu,
        CardsMenu cardsMenu,
        LoansMenu loansMenu,
        BranchesMenu branchesMenu,
        UsersMenu usersMenu,
        TreasuryMenu treasuryMenu,
        ComplianceMenu complianceMenu,
        DigitalBankingMenu digitalBankingMenu,
        ReportsMenu reportsMenu,
        NotificationsMenu notificationsMenu,
        AdminMenu adminMenu,
        InvestmentMenu investmentMenu,
        DigitalPaymentsMenu digitalPaymentsMenu,
        SecurityMenu securityMenu,
        CustomerMenu customerMenu,
        AppUser currentUser,
        string modeLabel = "In-Memory") : base(auditService)
    {
        _dashboardMenu = dashboardMenu;
        _customersMenu = customersMenu;
        _accountsMenu = accountsMenu;
        _transactionsMenu = transactionsMenu;
        _cardsMenu = cardsMenu;
        _loansMenu = loansMenu;
        _branchesMenu = branchesMenu;
        _usersMenu = usersMenu;
        _treasuryMenu = treasuryMenu;
        _complianceMenu = complianceMenu;
        _digitalBankingMenu = digitalBankingMenu;
        _reportsMenu = reportsMenu;
        _notificationsMenu = notificationsMenu;
        _adminMenu = adminMenu;
        _investmentMenu = investmentMenu;
        _digitalPaymentsMenu = digitalPaymentsMenu;
        _securityMenu = securityMenu;
        _customerMenu = customerMenu;
        MenuSession session = new(currentUser, modeLabel);
        SetSession(session);
        _dashboardMenu.SetSession(session);
        _customersMenu.SetSession(session);
        _accountsMenu.SetSession(session);
        _transactionsMenu.SetSession(session);
        _cardsMenu.SetSession(session);
        _loansMenu.SetSession(session);
        _branchesMenu.SetSession(session);
        _usersMenu.SetSession(session);
        _treasuryMenu.SetSession(session);
        _complianceMenu.SetSession(session);
        _digitalBankingMenu.SetSession(session);
        _reportsMenu.SetSession(session);
        _notificationsMenu.SetSession(session);
        _adminMenu.SetSession(session);
        _investmentMenu.SetSession(session);
        _digitalPaymentsMenu.SetSession(session);
        _securityMenu.SetSession(session);
        _customerMenu.SetSession(session);
    }

    public async Task<bool> RunAsync(CancellationToken cancellationToken = default)
    {
        System.Console.WriteLine($"Logged in as: {CurrentUser.FullName} ({CurrentUser.Role}) | Database: BankManagementSystemDb ({ModeLabel})");
        System.Console.WriteLine("Welcome to BankSystem National Bank.");
        if (CurrentUser.Role == UserRole.Customer)
        {
            Menu customerMenu = _customerMenu.BuildCustomerMenu();
            await customerMenu.RunAsync(cancellationToken);
            System.Console.WriteLine("Goodbye!");
            return Session.LogoutRequested;
        }

        Menu mainMenu = BuildMainMenu();
        await mainMenu.RunAsync(cancellationToken);
        System.Console.WriteLine("Goodbye!");
        return Session.LogoutRequested;
    }

    private Task<bool> LogoutAsync()
    {
        Session.LogoutRequested = true;
        return Task.FromResult(false);
    }

    private Menu BuildMainMenu()
    {
        return new Menu(
            "Main Menu",
            "Main",
            new List<MenuItem>
            {
                new("Dashboard", () => RunGuardedAsync("1", () => RunSubmenuAsync(_dashboardMenu.BuildDashboardMenu()))),
                new("Customers", () => RunGuardedAsync("2", () => RunSubmenuAsync(_customersMenu.BuildCustomersMenu()))),
                new("Accounts", () => RunGuardedAsync("3", () => RunSubmenuAsync(_accountsMenu.BuildAccountsMenu()))),
                new("Transactions", () => RunGuardedAsync("4", () => RunSubmenuAsync(_transactionsMenu.BuildTransactionsMenu()))),
                new("Cards & ATMs", () => RunGuardedAsync("5", () => RunSubmenuAsync(_cardsMenu.BuildCardsMenu()))),
                new("Loans", () => RunGuardedAsync("6", () => RunSubmenuAsync(_loansMenu.BuildLoansMenu()))),
                new("Branches & Staff", () => RunGuardedAsync("7", () => RunSubmenuAsync(_branchesMenu.BuildBranchesMenu()))),
                new("Users & Messages", () => RunGuardedAsync("8", () => RunSubmenuAsync(_usersMenu.BuildUsersMenu()))),
                new("Treasury & International", () => RunGuardedAsync("9", () => RunSubmenuAsync(_treasuryMenu.BuildTreasuryMenu()))),
                new("Statements & Compliance", () => RunGuardedAsync("10", () => RunSubmenuAsync(_complianceMenu.BuildStatementsComplianceMenu()))),
                new("Digital Banking", () => RunGuardedAsync("11", () => RunSubmenuAsync(_digitalBankingMenu.BuildDigitalBankingMenu()))),
                new("Reports & Analytics", () => RunGuardedAsync("12", () => RunSubmenuAsync(_reportsMenu.BuildReportsMenu()))),
                new("Reminders & Notifications", () => RunGuardedAsync("13", () => RunSubmenuAsync(_notificationsMenu.BuildNotificationsMenu()))),
                new("Data & Admin", () => RunGuardedAsync("14", () => RunSubmenuAsync(_adminMenu.BuildAdminMenu()))),
                new("Investment & Insurance", () => RunGuardedAsync("16", () => RunSubmenuAsync(_investmentMenu.BuildInvestmentMenu()))),
                new("Digital Payments", () => RunGuardedAsync("17", () => RunSubmenuAsync(_digitalPaymentsMenu.BuildDigitalPaymentsMenu()))),
                new("Security & Compliance", () => RunGuardedAsync("18", () => RunSubmenuAsync(_securityMenu.BuildSecurityMenu()))),
                new("Logout & Switch User", () => RunGuardedAsync("19", LogoutAsync))
            },
            isRoot: true);
    }
}
