using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class CustomerMenu : SectionMenuBase
{
    private readonly ICustomerService _customerService;
    private readonly IAccountService _accountService;
    private readonly ITransactionService _transactionService;
    private readonly ITransferService _transferService;
    private readonly IAccountStatementService _accountStatementService;
    private readonly ISupportTicketService _supportTicketService;
    private readonly ISmartAlertService _smartAlertService;
    private readonly IDashboardService _dashboardService;

    public CustomerMenu(IAuditService auditService,
        ICustomerService customerService,
        IAccountService accountService,
        ITransactionService transactionService,
        ITransferService transferService,
        IAccountStatementService accountStatementService,
        ISupportTicketService supportTicketService,
        ISmartAlertService smartAlertService,
        IDashboardService dashboardService) : base(auditService)
    {
        _customerService = customerService;
        _accountService = accountService;
        _transactionService = transactionService;
        _transferService = transferService;
        _accountStatementService = accountStatementService;
        _supportTicketService = supportTicketService;
        _smartAlertService = smartAlertService;
        _dashboardService = dashboardService;
    }

    internal Menu BuildCustomerMenu()
    {
        if (CurrentUser.CustomerId is null)
        {
            return new Menu("My Banking", "Main > My Banking", new List<MenuItem>
            {
                new("No customer profile linked.", ShowNoProfileAsync),
                new("Logout", LogoutAsync)
            });
        }

        return new Menu("My Banking", "Main > My Banking", new List<MenuItem>
        {
            new("My dashboard", ShowMyDashboardAsync),
            new("My accounts", ShowMyAccountsAsync),
            new("My transfers", () => RunSubmenuAsync(BuildMyTransfersMenu())),
            new("My statements", ShowMyStatementsAsync),
            new("My support tickets", () => RunSubmenuAsync(BuildMyTicketsMenu())),
            new("My smart alerts", () => RunSubmenuAsync(BuildMyAlertsMenu())),
            new("Logout", LogoutAsync)
        });
    }

    private async Task<bool> ShowNoProfileAsync()
    {
        ConsoleHelper.PrintHeader("My Banking");
        System.Console.WriteLine("No customer profile linked.");
        MenuHelper.Pause();
        return true;
    }

    private Task<bool> LogoutAsync()
    {
        Session.LogoutRequested = true;
        return Task.FromResult(false);
    }

    private async Task<IReadOnlyList<Account>> MyAccountsAsync()
    {
        Guid customerId = CurrentUser.CustomerId!.Value;
        return await _accountService.ListByCustomerAsync(customerId);
    }

    private async Task<bool> ShowMyDashboardAsync()
    {
        ConsoleHelper.PrintHeader("My Dashboard");
        Result<Customer> customerResult = await _customerService.GetAsync(CurrentUser.CustomerId!.Value);
        if (customerResult.IsSuccess)
        {
            System.Console.WriteLine($"Customer: {customerResult.Value!.FullName}");
        }
        else
        {
            ConsoleHelper.PrintError(customerResult.Error ?? "Operation failed.");
        }

        IReadOnlyList<Account> accounts = await MyAccountsAsync();
        System.Console.WriteLine($"My accounts: {accounts.Count}");
        decimal totalBalance = accounts.Sum(a => a.Balance.Amount);
        System.Console.WriteLine($"Total balance: {totalBalance:0.00}");
        IReadOnlyList<SupportTicket> tickets = await _supportTicketService.ListAsync();
        int openTickets = tickets.Count(t => t.CustomerId == CurrentUser.CustomerId!.Value && t.Status != SupportTicketStatus.Closed);
        System.Console.WriteLine($"Open support tickets: {openTickets}");
        IReadOnlyList<SmartAlert> alerts = await _smartAlertService.ListAsync();
        int unreadAlerts = alerts.Count(a => a.CustomerId == CurrentUser.CustomerId!.Value && !a.IsRead);
        System.Console.WriteLine($"Unread smart alerts: {unreadAlerts}");
        int unreadMessages = await _dashboardService.UnreadMessagesCountAsync(CurrentUser.Id);
        System.Console.WriteLine($"Unread messages: {unreadMessages}");
        IReadOnlyList<Transaction> todayTransactions = await _transactionService.ListTodayAsync();
        HashSet<Guid> myAccountIds = accounts.Select(a => a.Id).ToHashSet();
        int myTodayTransactions = todayTransactions.Count(t => myAccountIds.Contains(t.AccountId));
        System.Console.WriteLine($"My transactions today: {myTodayTransactions}");
        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> ShowMyAccountsAsync()
    {
        ConsoleHelper.PrintHeader("My Accounts");
        IReadOnlyList<Account> accounts = await MyAccountsAsync();
        MenuHelper.BrowsePaged(accounts, a => $"{a.AccountNumber.Value} - {a.AccountType} - {a.Balance.Amount:0.00} {a.Currency} - {a.Status}", "My accounts");
        return true;
    }

    private Menu BuildMyTransfersMenu()
    {
        return new Menu("My Transfers", "Main > My Banking > My Transfers", new List<MenuItem>
        {
            new("List my transfers", ShowMyTransfersAsync),
            new("Transfer between my accounts", CreateMyTransferAsync)
        });
    }

    private async Task<bool> ShowMyTransfersAsync()
    {
        ConsoleHelper.PrintHeader("My Transfers");
        IReadOnlyList<Account> accounts = await MyAccountsAsync();
        HashSet<Guid> accountIds = accounts.Select(a => a.Id).ToHashSet();
        Dictionary<Guid, string> accountNumbers = accounts.ToDictionary(a => a.Id, a => a.AccountNumber.Value);
        IReadOnlyList<Transfer> transfers = await _transferService.ListAsync();
        IReadOnlyList<Transfer> mine = transfers.Where(t => accountIds.Contains(t.FromAccountId) || accountIds.Contains(t.ToAccountId)).ToList();
        MenuHelper.BrowsePaged(mine, t => $"{accountNumbers.GetValueOrDefault(t.FromAccountId, "?")} -> {accountNumbers.GetValueOrDefault(t.ToAccountId, "?")} - {t.Amount.Amount:0.00} - {t.Reference} - {t.Status} - {t.TransferDate:yyyy-MM-dd}", "My transfers");
        return true;
    }

    private async Task<bool> CreateMyTransferAsync()
    {
        ConsoleHelper.PrintHeader("Transfer Between My Accounts");
        IReadOnlyList<Account> accounts = await MyAccountsAsync();
        if (accounts.Count < 2)
        {
            ConsoleHelper.PrintError("You need at least two accounts to transfer between them.");
            return true;
        }

        Account? from = MenuHelper.PickPaged(accounts, a => $"{a.AccountNumber.Value} - {a.AccountType} - {a.Balance.Amount:0.00} {a.Currency} - {a.Status}", "source account");
        if (from is null)
        {
            return true;
        }

        IReadOnlyList<Account> destinations = accounts.Where(a => a.Id != from.Id).ToList();
        Account? to = MenuHelper.PickPaged(destinations, a => $"{a.AccountNumber.Value} - {a.AccountType} - {a.Balance.Amount:0.00} {a.Currency} - {a.Status}", "destination account");
        if (to is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        string reference = MenuHelper.ReadRequiredText("Reference");
        Result<Transfer> result = await _transferService.TransferAsync(from.Id, to.Id, amount, reference);
        PrintResult(result, "Transfer completed.", t => $"Amount: {t.Amount.Amount:0.00} {from.Currency} - From: {from.AccountNumber.Value} - To: {to.AccountNumber.Value} - Reference: {t.Reference} - Status: {t.Status}");
        return true;
    }

    private async Task<bool> ShowMyStatementsAsync()
    {
        ConsoleHelper.PrintHeader("My Statements");
        IReadOnlyList<Account> accounts = await MyAccountsAsync();
        HashSet<Guid> accountIds = accounts.Select(a => a.Id).ToHashSet();
        Dictionary<Guid, string> accountNumbers = accounts.ToDictionary(a => a.Id, a => a.AccountNumber.Value);
        IReadOnlyList<AccountStatement> statements = await _accountStatementService.ListAsync();
        IReadOnlyList<AccountStatement> mine = statements.Where(s => accountIds.Contains(s.AccountId)).ToList();
        MenuHelper.BrowsePaged(mine, s => $"{accountNumbers.GetValueOrDefault(s.AccountId, "?")} - {s.StatementMonth:yyyy-MM} - credits {s.TotalCredits:0.00} - debits {s.TotalDebits:0.00} - {s.Status}", "My statements");
        return true;
    }

    private Menu BuildMyTicketsMenu()
    {
        return new Menu("My Support Tickets", "Main > My Banking > My Support Tickets", new List<MenuItem>
        {
            new("List my support tickets", ShowMyTicketsAsync),
            new("Open new support ticket", OpenMyTicketAsync),
            new("Reply to my ticket", ReplyMyTicketAsync),
            new("Close my ticket", CloseMyTicketAsync)
        });
    }

    private async Task<bool> ShowMyTicketsAsync()
    {
        ConsoleHelper.PrintHeader("My Support Tickets");
        IReadOnlyList<SupportTicket> tickets = await MyTicketsAsync();
        MenuHelper.BrowsePaged(tickets, t => $"{t.Subject} - {t.Category} - {t.Priority} - {t.Status}", "My support tickets");
        return true;
    }

    private async Task<IReadOnlyList<SupportTicket>> MyTicketsAsync()
    {
        IReadOnlyList<SupportTicket> tickets = await _supportTicketService.ListAsync();
        return tickets.Where(t => t.CustomerId == CurrentUser.CustomerId!.Value).ToList();
    }

    private async Task<bool> OpenMyTicketAsync()
    {
        ConsoleHelper.PrintHeader("Open Support Ticket");
        string subject = MenuHelper.ReadRequiredText("Subject");
        SupportTicketCategory category = MenuHelper.ReadEnum<SupportTicketCategory>("Category");
        SupportTicketPriority priority = MenuHelper.ReadEnum<SupportTicketPriority>("Priority");
        SupportTicket ticket = new()
        {
            CustomerId = CurrentUser.CustomerId!.Value,
            Subject = subject,
            Category = category,
            Priority = priority,
            Status = SupportTicketStatus.Open
        };
        Result<SupportTicket> result = await _supportTicketService.OpenAsync(ticket);
        PrintResult(result, "Support ticket opened.", t => $"Subject: {t.Subject} - Category: {t.Category} - Priority: {t.Priority} - Status: {t.Status}");
        return true;
    }

    private async Task<bool> ReplyMyTicketAsync()
    {
        ConsoleHelper.PrintHeader("Reply to Support Ticket");
        IReadOnlyList<SupportTicket> tickets = await MyTicketsAsync();
        SupportTicket? selected = MenuHelper.PickPaged(tickets, t => $"{t.Subject} - {t.Category} - {t.Priority} - {t.Status}", "support ticket");
        if (selected is null)
        {
            return true;
        }

        string text = MenuHelper.ReadRequiredText("Your reply");
        Result<Customer> customerResult = await _customerService.GetAsync(CurrentUser.CustomerId!.Value);
        string sender = customerResult.IsSuccess ? customerResult.Value!.FullName : CurrentUser.FullName;
        Result<SupportTicketMessage> result = await _supportTicketService.ReplyAsync(selected.Id, sender, text, false);
        PrintResult(result, "Reply sent.", m => $"Ticket: {selected.Subject} - Reply sent by {m.SenderName} at {m.SentAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> CloseMyTicketAsync()
    {
        ConsoleHelper.PrintHeader("Close Support Ticket");
        IReadOnlyList<SupportTicket> tickets = await MyTicketsAsync();
        SupportTicket? selected = MenuHelper.PickPaged(tickets, t => $"{t.Subject} - {t.Category} - {t.Priority} - {t.Status}", "support ticket");
        if (selected is null)
        {
            return true;
        }

        Result<SupportTicket> result = await _supportTicketService.CloseAsync(selected.Id);
        PrintResult(result, "Support ticket closed.", t => $"Subject: {t.Subject} - Category: {t.Category} - Priority: {t.Priority} - Status: {t.Status}");
        return true;
    }

    private Menu BuildMyAlertsMenu()
    {
        return new Menu("My Smart Alerts", "Main > My Banking > My Smart Alerts", new List<MenuItem>
        {
            new("List my smart alerts", ShowMyAlertsAsync),
            new("Mark my alert as read", MarkMyAlertReadAsync)
        });
    }

    private async Task<bool> ShowMyAlertsAsync()
    {
        ConsoleHelper.PrintHeader("My Smart Alerts");
        IReadOnlyList<SmartAlert> alerts = await MyAlertsAsync();
        MenuHelper.BrowsePaged(alerts, a => $"{a.AlertType} - {a.Message} - read: {a.IsRead} - {a.CreatedAt:yyyy-MM-dd}", "My smart alerts");
        return true;
    }

    private async Task<IReadOnlyList<SmartAlert>> MyAlertsAsync()
    {
        IReadOnlyList<SmartAlert> alerts = await _smartAlertService.ListAsync();
        return alerts.Where(a => a.CustomerId == CurrentUser.CustomerId!.Value).ToList();
    }

    private async Task<bool> MarkMyAlertReadAsync()
    {
        ConsoleHelper.PrintHeader("Mark Smart Alert as Read");
        IReadOnlyList<SmartAlert> alerts = await MyAlertsAsync();
        SmartAlert? selected = MenuHelper.PickPaged(alerts, a => $"{a.AlertType} - {a.Message} - read: {a.IsRead}", "smart alert");
        if (selected is null)
        {
            return true;
        }

        Result result = await _smartAlertService.MarkReadAsync(selected.Id);
        PrintResult(result, "Smart alert marked as read.", $"Alert type: {selected.AlertType} - Message: {selected.Message}");
        return true;
    }
}
