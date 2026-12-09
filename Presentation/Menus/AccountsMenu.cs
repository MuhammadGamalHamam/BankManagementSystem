using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class AccountsMenu : SectionMenuBase
{
    private readonly IBranchService _branchService;
    private readonly ICustomerService _customerService;
    private readonly IAccountService _accountService;
    private readonly ITermDepositService _termDepositService;
    private readonly IBeneficiaryService _beneficiaryService;
    private readonly IStandingOrderService _standingOrderService;
    private readonly IChequeService _chequeService;
    private readonly IJointAccountService _jointAccountService;
    private readonly IScheduledPaymentService _scheduledPaymentService;
    private readonly IDirectDebitService _directDebitService;
    private readonly IJointAccountPermissionService _jointAccountPermissionService;
    private readonly IMinorAccountService _minorAccountService;
    private readonly IUserService _userService;

    public AccountsMenu(IAuditService auditService,
        IBranchService branchService,
        ICustomerService customerService,
        IAccountService accountService,
        ITermDepositService termDepositService,
        IBeneficiaryService beneficiaryService,
        IStandingOrderService standingOrderService,
        IChequeService chequeService,
        IJointAccountService jointAccountService,
        IScheduledPaymentService scheduledPaymentService,
        IDirectDebitService directDebitService,
        IJointAccountPermissionService jointAccountPermissionService,
        IMinorAccountService minorAccountService,
        IUserService userService) : base(auditService)
    {
        _branchService = branchService;
        _customerService = customerService;
        _accountService = accountService;
        _termDepositService = termDepositService;
        _beneficiaryService = beneficiaryService;
        _standingOrderService = standingOrderService;
        _chequeService = chequeService;
        _jointAccountService = jointAccountService;
        _scheduledPaymentService = scheduledPaymentService;
        _directDebitService = directDebitService;
        _jointAccountPermissionService = jointAccountPermissionService;
        _minorAccountService = minorAccountService;
        _userService = userService;
    }

    internal Menu BuildAccountsMenu()
    {
        return new Menu("Accounts", "Main > Accounts", new List<MenuItem>
        {
            new("List accounts (paged)", () => ShowListAsync("Accounts", () => _accountService.ListAsync(), a => $"{a.AccountNumber} - {a.AccountType} - {a.Currency} - balance {a.Balance.Amount:0.00} - {a.Status}")),
            new("List accounts by customer", ListAccountsByCustomerAsync),
            new("Find account by number", FindAccountByNumberAsync),
            new("Add account", AddAccountAsync),
            new("View account details", () => ViewEntityAsync("View Account", () => _accountService.ListAsync(), a => $"{a.AccountNumber} - {a.AccountType} - {a.Currency} - balance {a.Balance.Amount:0.00} - {a.Status}", "account", PrintAccountDetails)),
            new("Edit account", EditAccountAsync),
            new("Close account", () => ChangeAccountStatusAsync(1)),
            new("Freeze account", () => ChangeAccountStatusAsync(2)),
            new("Unfreeze account", () => ChangeAccountStatusAsync(3)),
            new("Delete account", () => DeleteEntityAsync("Delete Account", () => _accountService.ListAsync(), a => $"{a.AccountNumber} - {a.AccountType} - {a.Currency} - balance {a.Balance.Amount:0.00} - {a.Status}", "account", id => _accountService.DeleteAsync(id), "Account")),
            new("Restore account", () => RestoreEntityAsync("Restore Account", id => _accountService.RestoreAsync(id), "Account")),
            new("Term deposits", () => RunSubmenuAsync(BuildTermDepositsMenu())),
            new("Beneficiaries", () => RunSubmenuAsync(BuildBeneficiariesMenu())),
            new("Standing orders", () => RunSubmenuAsync(BuildStandingOrdersMenu())),
            new("Cheques", () => RunSubmenuAsync(BuildChequesMenu())),
            new("Joint accounts", () => RunSubmenuAsync(BuildJointAccountsMenu())),
            new("Joint account permissions", () => RunSubmenuAsync(BuildJointAccountPermissionsMenu())),
            new("Minor accounts", () => RunSubmenuAsync(BuildMinorAccountsMenu())),
            new("Scheduled payments", () => RunSubmenuAsync(BuildScheduledPaymentsMenu())),
            new("Debit authorizations", () => RunSubmenuAsync(BuildDirectDebitsMenu()))
        });
    }

    private static void PrintAccountDetails(Account account)
    {
        System.Console.WriteLine($"Account number: {account.AccountNumber}");
        System.Console.WriteLine($"Type: {account.AccountType}");
        System.Console.WriteLine($"Currency: {account.Currency}");
        System.Console.WriteLine($"Balance: {account.Balance.Amount:0.00}");
        System.Console.WriteLine($"Status: {account.Status}");
        System.Console.WriteLine($"Opened date: {account.OpenedDate:yyyy-MM-dd}");
        System.Console.WriteLine($"Interest rate: {account.InterestRate:0.00}");
        System.Console.WriteLine($"Overdraft limit: {account.OverdraftLimit:0.00}");
    }

    private async Task<bool> ListAccountsByCustomerAsync()
    {
        ConsoleHelper.PrintHeader("Accounts by Customer");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<Account> accounts = await _accountService.ListByCustomerAsync(selected.Id);
        MenuHelper.BrowsePaged(accounts, a => $"{a.AccountNumber} - {a.AccountType} - {a.Currency} - balance {a.Balance.Amount:0.00} - {a.Status}", "Customer accounts");
        return true;
    }

    private async Task<bool> FindAccountByNumberAsync()
    {
        ConsoleHelper.PrintHeader("Find Account by Number");
        string accountNumber = MenuHelper.ReadRequiredText("Account number");
        Result<Account> result = await _accountService.GetByNumberAsync(accountNumber);
        if (result.IsSuccess && result.Value is not null)
        {
            PrintAccountDetails(result.Value);
        }
        else
        {
            ConsoleHelper.PrintError(result.Error ?? "Account not found.");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> AddAccountAsync()
    {
        ConsoleHelper.PrintHeader("Add Account");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (customer is null)
        {
            return true;
        }

        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? branch = MenuHelper.PickPaged(branches, b => $"{b.Name} - {b.City}", "branch");
        if (branch is null)
        {
            return true;
        }

        string accountNumber = MenuHelper.ReadRequiredText("Account number");
        AccountType accountType = MenuHelper.ReadEnum<AccountType>("Account type");
        string currency = MenuHelper.ReadRequiredText("Currency (e.g. EGP)");
        decimal balance = MenuHelper.ReadDecimal("Opening balance");
        decimal interestRate = MenuHelper.ReadDecimal("Interest rate");
        decimal overdraftLimit = MenuHelper.ReadDecimal("Overdraft limit");
        Account account = accountType switch
        {
            AccountType.Savings => new SavingsAccount(Guid.NewGuid(), customer.Id, branch.Id, AccountNumber.Parse(accountNumber), currency, new Money(balance, currency), AccountStatus.Active, DateTime.Today, interestRate, overdraftLimit),
            AccountType.Checking => new CheckingAccount(Guid.NewGuid(), customer.Id, branch.Id, AccountNumber.Parse(accountNumber), currency, new Money(balance, currency), AccountStatus.Active, DateTime.Today, interestRate, overdraftLimit),
            AccountType.FixedDeposit => new FixedDepositAccount(Guid.NewGuid(), customer.Id, branch.Id, AccountNumber.Parse(accountNumber), currency, new Money(balance, currency), AccountStatus.Active, DateTime.Today, interestRate, overdraftLimit),
            _ => throw new InvalidOperationException("Unknown account type.")
        };
        Result<Account> result = await _accountService.CreateAsync(account);
        if (PrintResult(result, "Account added.", a => $"Account number: {a.AccountNumber} - Opening balance: {a.Balance.Amount:0.00} {a.Currency} - Type: {a.AccountType} - Status: {a.Status}"))
        {
            await LogAuditAsync("Account", result.Value!.Id, "Created", $"Created account {result.Value.AccountNumber}.");
        }

        return true;
    }

    private async Task<bool> EditAccountAsync()
    {
        ConsoleHelper.PrintHeader("Edit Account");
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        Account? selected = MenuHelper.PickPaged(accounts, a => $"{a.AccountNumber} - {a.AccountType} - {a.Currency} - balance {a.Balance.Amount:0.00} - {a.Status}", "account");
        if (selected is null)
        {
            return true;
        }

        string? currency = MenuHelper.ReadOptionalText($"Currency [{selected.Currency}]");
        if (!string.IsNullOrWhiteSpace(currency))
        {
            selected.Currency = currency;
        }

        decimal interestRate = MenuHelper.ReadDecimalOrDefault("Interest rate", selected.InterestRate);
        selected.InterestRate = interestRate;
        decimal overdraftLimit = MenuHelper.ReadDecimalOrDefault("Overdraft limit", selected.OverdraftLimit);
        selected.OverdraftLimit = overdraftLimit;
        Result<Account> result = await _accountService.UpdateAsync(selected);
        if (PrintResult(result, "Account updated.", a => $"Account number: {a.AccountNumber} - Currency: {a.Currency} - Interest rate: {a.InterestRate:0.00} - Overdraft limit: {a.OverdraftLimit:0.00} - Status: {a.Status}"))
        {
            await LogAuditAsync("Account", selected.Id, "Updated", $"Updated account {selected.AccountNumber}.");
        }

        return true;
    }

    private async Task<bool> ChangeAccountStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Account Status");
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        Account? selected = MenuHelper.PickPaged(accounts, a => $"{a.AccountNumber} - {a.AccountType} - {a.Currency} - balance {a.Balance.Amount:0.00} - {a.Status}", "account");
        if (selected is null)
        {
            return true;
        }

        Result<Account> result = action switch
        {
            1 => await _accountService.CloseAsync(selected.Id),
            2 => await _accountService.FreezeAsync(selected.Id),
            _ => await _accountService.UnfreezeAsync(selected.Id)
        };
        string accountStatusMessage = action switch
        {
            1 => "Account closed.",
            2 => "Account frozen.",
            _ => "Account unfrozen."
        };
        PrintResult(result, accountStatusMessage, a => $"Account number: {a.AccountNumber} - Status: {a.Status} - Balance: {a.Balance.Amount:0.00} {a.Currency}");
        return true;
    }

    internal Menu BuildTermDepositsMenu()
    {
        return new Menu("Term Deposits", "Main > Accounts > Term Deposits", new List<MenuItem>
        {
            new("List term deposits (paged)", () => ShowListAsync("Term Deposits", () => _termDepositService.ListAsync(), d => $"{d.Principal:0.00} - rate {d.InterestRate:0.00} - {d.Status} - maturity {d.MaturityDate:yyyy-MM-dd}")),
            new("Add term deposit", AddTermDepositAsync),
            new("View term deposit details", () => ViewEntityAsync("View Term Deposit", () => _termDepositService.ListAsync(), d => $"{d.Principal:0.00} - rate {d.InterestRate:0.00} - {d.Status} - maturity {d.MaturityDate:yyyy-MM-dd}", "term deposit", d => { System.Console.WriteLine($"Principal: {d.Principal:0.00}"); System.Console.WriteLine($"Interest rate: {d.InterestRate:0.00}"); System.Console.WriteLine($"Start date: {d.StartDate:yyyy-MM-dd}"); System.Console.WriteLine($"Maturity date: {d.MaturityDate:yyyy-MM-dd}"); System.Console.WriteLine($"Status: {d.Status}"); System.Console.WriteLine($"Maturity amount: {d.MaturityAmount:0.00}"); })),
            new("Close term deposit early", CloseTermDepositEarlyAsync),
            new("Mature due deposits", MatureDueDepositsAsync),
            new("Delete term deposit", () => DeleteEntityAsync("Delete Term Deposit", () => _termDepositService.ListAsync(), d => $"{d.Principal:0.00} - rate {d.InterestRate:0.00} - {d.Status} - maturity {d.MaturityDate:yyyy-MM-dd}", "term deposit", id => _termDepositService.DeleteAsync(id), "TermDeposit")),
            new("Restore term deposit", () => RestoreEntityAsync("Restore Term Deposit", id => _termDepositService.RestoreAsync(id), "TermDeposit"))
        });
    }

    private async Task<bool> AddTermDepositAsync()
    {
        ConsoleHelper.PrintHeader("Add Term Deposit");
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        Account? account = MenuHelper.PickPaged(accounts, a => $"{a.AccountNumber} - {a.AccountType} - {a.Currency} - balance {a.Balance.Amount:0.00} - {a.Status}", "account");
        if (account is null)
        {
            return true;
        }

        decimal principal = MenuHelper.ReadDecimal("Principal");
        decimal interestRate = MenuHelper.ReadDecimal("Interest rate");
        DateTime startDate = MenuHelper.ReadDate("Start date");
        DateTime maturityDate = MenuHelper.ReadDate("Maturity date");
        TermDeposit deposit = new()
        {
            AccountId = account.Id,
            Principal = principal,
            InterestRate = interestRate,
            StartDate = startDate,
            MaturityDate = maturityDate,
            Status = TermDepositStatus.Active
        };
        Result<TermDeposit> result = await _termDepositService.CreateAsync(deposit);
        PrintResult(result, "Term deposit added.", d => $"Account number: {account.AccountNumber} - Principal: {d.Principal:0.00} - Interest rate: {d.InterestRate:0.00} - Maturity date: {d.MaturityDate:yyyy-MM-dd} - Maturity amount: {d.MaturityAmount:0.00} - Status: {d.Status}");
        return true;
    }

    private async Task<bool> CloseTermDepositEarlyAsync()
    {
        ConsoleHelper.PrintHeader("Close Term Deposit Early");
        IReadOnlyList<TermDeposit> deposits = await _termDepositService.ListAsync();
        TermDeposit? selected = MenuHelper.PickPaged(deposits, d => $"{d.Principal:0.00} - rate {d.InterestRate:0.00} - {d.Status} - maturity {d.MaturityDate:yyyy-MM-dd}", "term deposit");
        if (selected is null)
        {
            return true;
        }

        Result<TermDeposit> result = await _termDepositService.CloseEarlyAsync(selected.Id);
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        PrintResult(result, "Term deposit closed early.", d => $"Account number: {accounts.FirstOrDefault(a => a.Id == d.AccountId)?.AccountNumber.Value ?? "-"} - Principal: {d.Principal:0.00} - Maturity amount after penalty: {d.MaturityAmount:0.00} - Status: {d.Status} - Maturity date: {d.MaturityDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> MatureDueDepositsAsync()
    {
        ConsoleHelper.PrintHeader("Mature Due Deposits");
        IReadOnlyList<TermDeposit> dueDeposits = (await _termDepositService.ListAsync())
            .Where(d => d.Status == TermDepositStatus.Active && d.MaturityDate.Date <= DateTime.Today)
            .ToList();
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        int count = await _termDepositService.MatureDueAsync();
        if (count == 0)
        {
            ConsoleHelper.PrintSuccess("No term deposits due for maturity.");
        }
        else
        {
            ConsoleHelper.PrintSuccess($"{count} term deposits matured.");
            foreach (TermDeposit deposit in dueDeposits)
            {
                string accountNumber = accounts.FirstOrDefault(a => a.Id == deposit.AccountId)?.AccountNumber.Value ?? "-";
                ConsoleHelper.PrintDetails($"Account number: {accountNumber} - Principal: {deposit.Principal:0.00} - Maturity amount: {deposit.MaturityAmount:0.00} - Maturity date: {deposit.MaturityDate:yyyy-MM-dd}");
            }
        }

        return true;
    }

    internal Menu BuildBeneficiariesMenu()
    {
        return new Menu("Beneficiaries", "Main > Accounts > Beneficiaries", new List<MenuItem>
        {
            new("List beneficiaries (paged)", () => ShowListAsync("Beneficiaries", () => _beneficiaryService.ListAsync(), b => $"{b.Name} - {b.AccountNumber} - {b.BankName} - active: {b.IsActive}")),
            new("List beneficiaries by customer", ListBeneficiariesByCustomerAsync),
            new("Add beneficiary", AddBeneficiaryAsync),
            new("View beneficiary details", () => ViewEntityAsync("View Beneficiary", () => _beneficiaryService.ListAsync(), b => $"{b.Name} - {b.AccountNumber} - {b.BankName} - active: {b.IsActive}", "beneficiary", b => { System.Console.WriteLine($"Name: {b.Name}"); System.Console.WriteLine($"Account number: {b.AccountNumber}"); System.Console.WriteLine($"Bank name: {b.BankName}"); System.Console.WriteLine($"Active: {b.IsActive}"); })),
            new("Edit beneficiary", EditBeneficiaryAsync),
            new("Delete beneficiary", () => DeleteEntityAsync("Delete Beneficiary", () => _beneficiaryService.ListAsync(), b => $"{b.Name} - {b.AccountNumber} - {b.BankName} - active: {b.IsActive}", "beneficiary", id => _beneficiaryService.DeleteAsync(id), "Beneficiary")),
            new("Restore beneficiary", () => RestoreEntityAsync("Restore Beneficiary", id => _beneficiaryService.RestoreAsync(id), "Beneficiary"))
        });
    }

    private async Task<bool> ListBeneficiariesByCustomerAsync()
    {
        ConsoleHelper.PrintHeader("Beneficiaries by Customer");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<Beneficiary> beneficiaries = await _beneficiaryService.ListByCustomerAsync(selected.Id);
        MenuHelper.BrowsePaged(beneficiaries, b => $"{b.Name} - {b.AccountNumber} - {b.BankName} - active: {b.IsActive}", "Customer beneficiaries");
        return true;
    }

    private async Task<bool> AddBeneficiaryAsync()
    {
        ConsoleHelper.PrintHeader("Add Beneficiary");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (selected is null)
        {
            return true;
        }

        string name = MenuHelper.ReadRequiredText("Beneficiary name");
        string accountNumber = MenuHelper.ReadRequiredText("Account number");
        string bankName = MenuHelper.ReadRequiredText("Bank name");
        Beneficiary beneficiary = new()
        {
            CustomerId = selected.Id,
            Name = name,
            AccountNumber = accountNumber,
            BankName = bankName,
            IsActive = true
        };
        Result<Beneficiary> result = await _beneficiaryService.CreateAsync(beneficiary);
        PrintResult(result, "Beneficiary added.", b => $"Name: {b.Name} - Account number: {b.AccountNumber} - Bank name: {b.BankName} - Active: {b.IsActive}");
        return true;
    }

    private async Task<bool> EditBeneficiaryAsync()
    {
        ConsoleHelper.PrintHeader("Edit Beneficiary");
        IReadOnlyList<Beneficiary> beneficiaries = await _beneficiaryService.ListAsync();
        Beneficiary? selected = MenuHelper.PickPaged(beneficiaries, b => $"{b.Name} - {b.AccountNumber} - {b.BankName} - active: {b.IsActive}", "beneficiary");
        if (selected is null)
        {
            return true;
        }

        string? name = MenuHelper.ReadOptionalText($"Name [{selected.Name}]");
        if (!string.IsNullOrWhiteSpace(name))
        {
            selected.Name = name;
        }

        string? bankName = MenuHelper.ReadOptionalText($"Bank name [{selected.BankName}]");
        if (!string.IsNullOrWhiteSpace(bankName))
        {
            selected.BankName = bankName;
        }

        Result<Beneficiary> result = await _beneficiaryService.UpdateAsync(selected);
        PrintResult(result, "Beneficiary updated.", b => $"Name: {b.Name} - Account number: {b.AccountNumber} - Bank name: {b.BankName} - Active: {b.IsActive}");
        return true;
    }

    internal Menu BuildStandingOrdersMenu()
    {
        return new Menu("Standing Orders", "Main > Accounts > Standing Orders", new List<MenuItem>
        {
            new("List standing orders (paged)", () => ShowListAsync("Standing Orders", () => _standingOrderService.ListAsync(), o => $"{o.Amount:0.00} - {o.Frequency} - next run {o.NextRunDate:yyyy-MM-dd} - active: {o.IsActive}")),
            new("Add standing order", AddStandingOrderAsync),
            new("View standing order details", () => ViewEntityAsync("View Standing Order", () => _standingOrderService.ListAsync(), o => $"{o.Amount:0.00} - {o.Frequency} - next run {o.NextRunDate:yyyy-MM-dd} - active: {o.IsActive}", "standing order", o => { System.Console.WriteLine($"Amount: {o.Amount:0.00}"); System.Console.WriteLine($"Frequency: {o.Frequency}"); System.Console.WriteLine($"Next run date: {o.NextRunDate:yyyy-MM-dd}"); System.Console.WriteLine($"Active: {o.IsActive}"); })),
            new("Edit standing order", EditStandingOrderAsync),
            new("Delete standing order", () => DeleteEntityAsync("Delete Standing Order", () => _standingOrderService.ListAsync(), o => $"{o.Amount:0.00} - {o.Frequency} - next run {o.NextRunDate:yyyy-MM-dd} - active: {o.IsActive}", "standing order", id => _standingOrderService.DeleteAsync(id), "StandingOrder")),
            new("Restore standing order", () => RestoreEntityAsync("Restore Standing Order", id => _standingOrderService.RestoreAsync(id), "StandingOrder"))
        });
    }

    private async Task<bool> AddStandingOrderAsync()
    {
        ConsoleHelper.PrintHeader("Add Standing Order");
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        Account? account = MenuHelper.PickPaged(accounts, a => $"{a.AccountNumber} - {a.AccountType} - {a.Currency} - balance {a.Balance.Amount:0.00} - {a.Status}", "account");
        if (account is null)
        {
            return true;
        }

        IReadOnlyList<Beneficiary> beneficiaries = await _beneficiaryService.ListAsync();
        Beneficiary? beneficiary = MenuHelper.PickPaged(beneficiaries, b => $"{b.Name} - {b.AccountNumber} - {b.BankName} - active: {b.IsActive}", "beneficiary");
        if (beneficiary is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        StandingOrderFrequency frequency = MenuHelper.ReadEnum<StandingOrderFrequency>("Frequency");
        DateTime nextRunDate = MenuHelper.ReadDate("Next run date");
        StandingOrder order = new()
        {
            AccountId = account.Id,
            BeneficiaryId = beneficiary.Id,
            Amount = amount,
            Frequency = frequency,
            NextRunDate = nextRunDate,
            IsActive = true
        };
        Result<StandingOrder> result = await _standingOrderService.CreateAsync(order);
        PrintResult(result, "Standing order added.", o => $"Account number: {account.AccountNumber} - Beneficiary: {beneficiary.Name} ({beneficiary.AccountNumber}) - Amount: {o.Amount:0.00} - Frequency: {o.Frequency} - Next run date: {o.NextRunDate:yyyy-MM-dd} - Active: {o.IsActive}");
        return true;
    }

    private async Task<bool> EditStandingOrderAsync()
    {
        ConsoleHelper.PrintHeader("Edit Standing Order");
        IReadOnlyList<StandingOrder> orders = await _standingOrderService.ListAsync();
        StandingOrder? selected = MenuHelper.PickPaged(orders, o => $"{o.Amount:0.00} - {o.Frequency} - next run {o.NextRunDate:yyyy-MM-dd} - active: {o.IsActive}", "standing order");
        if (selected is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimalOrDefault("Amount", selected.Amount);
        selected.Amount = amount;
        DateTime nextRunDate = MenuHelper.ReadDate("Next run date");
        selected.NextRunDate = nextRunDate;
        Result<StandingOrder> result = await _standingOrderService.UpdateAsync(selected);
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Beneficiary> beneficiaries = await _beneficiaryService.ListAsync();
        PrintResult(result, "Standing order updated.", o => $"Account number: {accounts.FirstOrDefault(a => a.Id == o.AccountId)?.AccountNumber.Value ?? "-"} - Beneficiary: {beneficiaries.FirstOrDefault(b => b.Id == o.BeneficiaryId)?.Name ?? "-"} - Amount: {o.Amount:0.00} - Frequency: {o.Frequency} - Next run date: {o.NextRunDate:yyyy-MM-dd} - Active: {o.IsActive}");
        return true;
    }

    internal Menu BuildChequesMenu()
    {
        return new Menu("Cheques", "Main > Accounts > Cheques", new List<MenuItem>
        {
            new("List cheques (paged)", () => ShowListAsync("Cheques", () => _chequeService.ListAsync(), c => $"{c.ChequeNumber} - {c.Amount:0.00} - {c.Status} - issued {c.IssueDate:yyyy-MM-dd}")),
            new("List cheques by account", ListChequesByAccountAsync),
            new("Add cheque", AddChequeAsync),
            new("View cheque details", () => ViewEntityAsync("View Cheque", () => _chequeService.ListAsync(), c => $"{c.ChequeNumber} - {c.Amount:0.00} - {c.Status} - issued {c.IssueDate:yyyy-MM-dd}", "cheque", c => { System.Console.WriteLine($"Cheque number: {c.ChequeNumber}"); System.Console.WriteLine($"Amount: {c.Amount:0.00}"); System.Console.WriteLine($"Status: {c.Status}"); System.Console.WriteLine($"Issue date: {c.IssueDate:yyyy-MM-dd}"); System.Console.WriteLine($"Clear date: {c.ClearDate:yyyy-MM-dd}"); })),
            new("Clear cheque", () => ChangeChequeStatusAsync(1)),
            new("Bounce cheque", () => ChangeChequeStatusAsync(2)),
            new("Cancel cheque", () => ChangeChequeStatusAsync(3)),
            new("Delete cheque", () => DeleteEntityAsync("Delete Cheque", () => _chequeService.ListAsync(), c => $"{c.ChequeNumber} - {c.Amount:0.00} - {c.Status} - issued {c.IssueDate:yyyy-MM-dd}", "cheque", id => _chequeService.DeleteAsync(id), "Cheque")),
            new("Restore cheque", () => RestoreEntityAsync("Restore Cheque", id => _chequeService.RestoreAsync(id), "Cheque"))
        });
    }

    private async Task<bool> ListChequesByAccountAsync()
    {
        ConsoleHelper.PrintHeader("Cheques by Account");
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        Account? selected = MenuHelper.PickPaged(accounts, a => $"{a.AccountNumber} - {a.AccountType}", "account");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<Cheque> cheques = await _chequeService.ListByAccountAsync(selected.Id);
        MenuHelper.BrowsePaged(cheques, c => $"{c.ChequeNumber} - {c.Amount:0.00} - {c.Status} - issued {c.IssueDate:yyyy-MM-dd}", "Account cheques");
        return true;
    }

    private async Task<bool> AddChequeAsync()
    {
        ConsoleHelper.PrintHeader("Add Cheque");
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        Account? account = MenuHelper.PickPaged(accounts, a => $"{a.AccountNumber} - {a.AccountType} - {a.Currency} - balance {a.Balance.Amount:0.00} - {a.Status}", "account");
        if (account is null)
        {
            return true;
        }

        string chequeNumber = MenuHelper.ReadRequiredText("Cheque number");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        DateTime issueDate = MenuHelper.ReadDate("Issue date");
        Cheque cheque = new()
        {
            AccountId = account.Id,
            ChequeNumber = chequeNumber,
            Amount = amount,
            Status = ChequeStatus.Issued,
            IssueDate = issueDate
        };
        Result<Cheque> result = await _chequeService.CreateAsync(cheque);
        PrintResult(result, "Cheque added.", c => $"Cheque number: {c.ChequeNumber} - Amount: {c.Amount:0.00} - Account number: {account.AccountNumber} - Status: {c.Status} - Issue date: {c.IssueDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> ChangeChequeStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Cheque Status");
        IReadOnlyList<Cheque> cheques = await _chequeService.ListAsync();
        Cheque? selected = MenuHelper.PickPaged(cheques, c => $"{c.ChequeNumber} - {c.Amount:0.00} - {c.Status} - issued {c.IssueDate:yyyy-MM-dd}", "cheque");
        if (selected is null)
        {
            return true;
        }

        Result<Cheque> result = action switch
        {
            1 => await _chequeService.ClearAsync(selected.Id),
            2 => await _chequeService.BounceAsync(selected.Id),
            _ => await _chequeService.CancelAsync(selected.Id)
        };
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        string chequeStatusMessage = action switch
        {
            1 => "Cheque cleared.",
            2 => "Cheque bounced.",
            _ => "Cheque cancelled."
        };
        PrintResult(result, chequeStatusMessage, c => $"Cheque number: {c.ChequeNumber} - Amount: {c.Amount:0.00} - Account number: {accounts.FirstOrDefault(a => a.Id == c.AccountId)?.AccountNumber.Value ?? "-"} - Status: {c.Status} - Issue date: {c.IssueDate:yyyy-MM-dd}");
        return true;
    }

    internal Menu BuildJointAccountsMenu()
    {
        return new Menu("Joint Accounts", "Main > Accounts > Joint Accounts", new List<MenuItem>
        {
            new("List joint accounts (paged)", ListJointAccountsAsync),
            new("Search joint accounts", SearchJointAccountAsync),
            new("Add joint holder", AddJointAccountAsync),
            new("View joint account details", ViewJointAccountAsync),
            new("Edit joint account", EditJointAccountAsync),
            new("Delete joint account", DeleteJointAccountAsync),
            new("Restore joint account", () => RestoreEntityAsync("Restore Joint Account", id => _jointAccountService.RestoreAsync(id), "JointAccount"))
        });
    }

    private async Task<bool> ListJointAccountsAsync()
    {
        ConsoleHelper.PrintHeader("Joint Accounts");
        IReadOnlyList<JointAccount> jointAccounts = await _jointAccountService.ListAsync();
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        MenuHelper.BrowsePaged(jointAccounts, j => $"{accounts.FirstOrDefault(a => a.Id == j.AccountId)?.AccountNumber.Value ?? "-"} - {customers.FirstOrDefault(c => c.Id == j.CustomerId)?.FullName ?? "-"} - {j.Relationship} - can withdraw: {j.CanWithdraw}", "Joint accounts");
        return true;
    }

    private static string FormatJointAccount(JointAccount jointAccount, IReadOnlyList<Account> accounts, IReadOnlyList<Customer> customers)
    {
        string accountNumber = accounts.FirstOrDefault(a => a.Id == jointAccount.AccountId)?.AccountNumber.Value ?? "-";
        string customerName = customers.FirstOrDefault(c => c.Id == jointAccount.CustomerId)?.FullName ?? "-";
        return $"{accountNumber} - {customerName} - {jointAccount.Relationship} - can withdraw: {jointAccount.CanWithdraw}";
    }

    private static string FormatJointPermission(JointAccountPermission permission, IReadOnlyList<JointAccount> jointAccounts, IReadOnlyList<Account> accounts, IReadOnlyList<Customer> customers, IReadOnlyList<AppUser> users)
    {
        JointAccount? jointAccount = jointAccounts.FirstOrDefault(j => j.Id == permission.JointAccountId);
        string accountNumber = jointAccount is null ? "-" : accounts.FirstOrDefault(a => a.Id == jointAccount.AccountId)?.AccountNumber.Value ?? "-";
        string customerName = jointAccount is null ? "-" : customers.FirstOrDefault(c => c.Id == jointAccount.CustomerId)?.FullName ?? "-";
        string userName = users.FirstOrDefault(u => u.Id == permission.AppUserId)?.FullName ?? "-";
        string maxWithdrawal = permission.MaxWithdrawal.HasValue ? permission.MaxWithdrawal.Value.ToString("0.00") : "none";
        return $"{accountNumber} - {customerName} - {userName} - {permission.PermissionLevel} - max withdrawal {maxWithdrawal} - co-approval: {permission.RequiresCoApproval}";
    }

    private async Task<bool> SearchJointAccountAsync()
    {
        ConsoleHelper.PrintHeader("Search Joint Accounts");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<JointAccount> jointAccounts = await _jointAccountService.SearchAsync(term);
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        MenuHelper.BrowsePaged(jointAccounts, j => $"{FormatJointAccount(j, accounts, customers)} - added {j.AddedAt:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> ViewJointAccountAsync()
    {
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        return await ViewEntityAsync("View Joint Account", () => _jointAccountService.ListAsync(), j => FormatJointAccount(j, accounts, customers), "joint account", j =>
        {
            System.Console.WriteLine($"Account number: {accounts.FirstOrDefault(a => a.Id == j.AccountId)?.AccountNumber.Value ?? "-"}");
            System.Console.WriteLine($"Customer: {customers.FirstOrDefault(c => c.Id == j.CustomerId)?.FullName ?? "-"}");
            System.Console.WriteLine($"Relationship: {j.Relationship}");
            System.Console.WriteLine($"Can withdraw: {j.CanWithdraw}");
            System.Console.WriteLine($"Added at: {j.AddedAt:yyyy-MM-dd HH:mm}");
        });
    }

    private async Task<bool> DeleteJointAccountAsync()
    {
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        return await DeleteEntityAsync("Delete Joint Account", () => _jointAccountService.ListAsync(), j => FormatJointAccount(j, accounts, customers), "joint account", id => _jointAccountService.DeleteAsync(id), "JointAccount");
    }

    private async Task<bool> AddJointAccountAsync()
    {
        ConsoleHelper.PrintHeader("Add Joint Holder");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (customer is null)
        {
            return true;
        }

        Relationship relationship = MenuHelper.ReadEnum<Relationship>("Relationship");
        bool canWithdraw = MenuHelper.Confirm("Can the joint holder withdraw?");
        JointAccount jointAccount = new()
        {
            AccountId = account.Id,
            CustomerId = customer.Id,
            Relationship = relationship,
            CanWithdraw = canWithdraw,
            AddedAt = DateTime.UtcNow
        };
        Result<JointAccount> result = await _jointAccountService.CreateAsync(jointAccount);
        PrintResult(result, "Joint holder added.", j => $"Account number: {account.AccountNumber} - Joint holder: {customer.FullName} - Relationship: {j.Relationship} - Can withdraw: {j.CanWithdraw}");
        return true;
    }

    private async Task<bool> EditJointAccountAsync()
    {
        ConsoleHelper.PrintHeader("Edit Joint Account");
        IReadOnlyList<JointAccount> jointAccounts = await _jointAccountService.ListAsync();
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        JointAccount? selected = MenuHelper.PickPaged(jointAccounts, j => FormatJointAccount(j, accounts, customers), "joint account");
        if (selected is null)
        {
            return true;
        }

        Relationship relationship = MenuHelper.ReadEnum<Relationship>("Relationship");
        selected.Relationship = relationship;
        bool canWithdraw = MenuHelper.Confirm("Can the joint holder withdraw?");
        selected.CanWithdraw = canWithdraw;
        Result<JointAccount> result = await _jointAccountService.UpdateAsync(selected);
        PrintResult(result, "Joint account updated.", j => $"{FormatJointAccount(j, accounts, customers)} - Relationship: {j.Relationship}");
        return true;
    }

    internal Menu BuildScheduledPaymentsMenu()
    {
        return new Menu("Scheduled Payments", "Main > Accounts > Scheduled Payments", new List<MenuItem>
        {
            new("List scheduled payments (paged)", () => ShowListAsync("Scheduled Payments", () => _scheduledPaymentService.ListAsync(), p => $"{p.Amount:0.00} - {p.PaymentDate:yyyy-MM-dd} - {p.Status}")),
            new("Search scheduled payments", SearchScheduledPaymentAsync),
            new("Add scheduled payment", AddScheduledPaymentAsync),
            new("View scheduled payment details", () => ViewEntityAsync("View Scheduled Payment", () => _scheduledPaymentService.ListAsync(), p => $"{p.Amount:0.00} - {p.PaymentDate:yyyy-MM-dd} - {p.Status}", "scheduled payment", p => { System.Console.WriteLine($"Amount: {p.Amount:0.00}"); System.Console.WriteLine($"Payment date: {p.PaymentDate:yyyy-MM-dd}"); System.Console.WriteLine($"Status: {p.Status}"); System.Console.WriteLine($"Description: {p.Description ?? "-"}"); })),
            new("Edit scheduled payment", EditScheduledPaymentAsync),
            new("Execute scheduled payment", () => ChangeScheduledPaymentStatusAsync(1)),
            new("Cancel scheduled payment", () => ChangeScheduledPaymentStatusAsync(2)),
            new("Delete scheduled payment", () => DeleteEntityAsync("Delete Scheduled Payment", () => _scheduledPaymentService.ListAsync(), p => $"{p.Amount:0.00} - {p.PaymentDate:yyyy-MM-dd} - {p.Status}", "scheduled payment", id => _scheduledPaymentService.DeleteAsync(id), "ScheduledPayment")),
            new("Restore scheduled payment", () => RestoreEntityAsync("Restore Scheduled Payment", id => _scheduledPaymentService.RestoreAsync(id), "ScheduledPayment"))
        });
    }

    private async Task<bool> SearchScheduledPaymentAsync()
    {
        ConsoleHelper.PrintHeader("Search Scheduled Payments");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<ScheduledPayment> payments = await _scheduledPaymentService.SearchAsync(term);
        MenuHelper.BrowsePaged(payments, p => $"{p.Amount:0.00} - {p.PaymentDate:yyyy-MM-dd} - {p.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddScheduledPaymentAsync()
    {
        ConsoleHelper.PrintHeader("Add Scheduled Payment");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        IReadOnlyList<Beneficiary> beneficiaries = await _beneficiaryService.ListAsync();
        Beneficiary? beneficiary = MenuHelper.PickPaged(beneficiaries, b => $"{b.Name} - {b.AccountNumber} - {b.BankName} - active: {b.IsActive}", "beneficiary");
        if (beneficiary is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        DateTime paymentDate = MenuHelper.ReadDate("Payment date");
        string? description = MenuHelper.ReadOptionalText("Description");
        ScheduledPayment payment = new()
        {
            AccountId = account.Id,
            BeneficiaryId = beneficiary.Id,
            Amount = amount,
            PaymentDate = paymentDate,
            Status = ScheduledPaymentStatus.Pending,
            Description = description
        };
        Result<ScheduledPayment> result = await _scheduledPaymentService.CreateAsync(payment);
        PrintResult(result, "Scheduled payment added.", p => $"Account number: {account.AccountNumber} - Beneficiary: {beneficiary.Name} - Amount: {p.Amount:0.00} - Payment date: {p.PaymentDate:yyyy-MM-dd} - Status: {p.Status} - Description: {p.Description ?? "-"}");
        return true;
    }

    private async Task<bool> EditScheduledPaymentAsync()
    {
        ConsoleHelper.PrintHeader("Edit Scheduled Payment");
        IReadOnlyList<ScheduledPayment> payments = await _scheduledPaymentService.ListAsync();
        ScheduledPayment? selected = MenuHelper.PickPaged(payments, p => $"{p.Amount:0.00} - {p.PaymentDate:yyyy-MM-dd} - {p.Status}", "scheduled payment");
        if (selected is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimalOrDefault("Amount", selected.Amount);
        selected.Amount = amount;
        DateTime paymentDate = MenuHelper.ReadDate("Payment date");
        selected.PaymentDate = paymentDate;
        string? description = MenuHelper.ReadOptionalText($"Description [{selected.Description ?? string.Empty}]");
        if (description is not null)
        {
            selected.Description = description;
        }

        Result<ScheduledPayment> result = await _scheduledPaymentService.UpdateAsync(selected);
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Beneficiary> beneficiaries = await _beneficiaryService.ListAsync();
        PrintResult(result, "Scheduled payment updated.", p => $"Account number: {accounts.FirstOrDefault(a => a.Id == p.AccountId)?.AccountNumber.Value ?? "-"} - Beneficiary: {beneficiaries.FirstOrDefault(b => b.Id == p.BeneficiaryId)?.Name ?? "-"} - Amount: {p.Amount:0.00} - Payment date: {p.PaymentDate:yyyy-MM-dd} - Status: {p.Status} - Description: {p.Description ?? "-"}");
        return true;
    }

    private async Task<bool> ChangeScheduledPaymentStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Scheduled Payment Status");
        IReadOnlyList<ScheduledPayment> payments = await _scheduledPaymentService.ListAsync();
        ScheduledPayment? selected = MenuHelper.PickPaged(payments, p => $"{p.Amount:0.00} - {p.PaymentDate:yyyy-MM-dd} - {p.Status}", "scheduled payment");
        if (selected is null)
        {
            return true;
        }

        Result<ScheduledPayment> result = action == 1
            ? await _scheduledPaymentService.ExecuteAsync(selected.Id)
            : await _scheduledPaymentService.CancelAsync(selected.Id);
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Beneficiary> beneficiaries = await _beneficiaryService.ListAsync();
        string scheduledPaymentMessage = action == 1 ? "Scheduled payment executed." : "Scheduled payment cancelled.";
        PrintResult(result, scheduledPaymentMessage, p => $"Account number: {accounts.FirstOrDefault(a => a.Id == p.AccountId)?.AccountNumber.Value ?? "-"} - Beneficiary: {beneficiaries.FirstOrDefault(b => b.Id == p.BeneficiaryId)?.Name ?? "-"} - Amount: {p.Amount:0.00} - Payment date: {p.PaymentDate:yyyy-MM-dd} - Status: {p.Status}");
        return true;
    }

    internal Menu BuildDirectDebitsMenu()
    {
        return new Menu("Debit Authorizations", "Main > Accounts > Debit Authorizations", new List<MenuItem>
        {
            new("List debit authorizations (paged)", () => ShowListAsync("Debit Authorizations", () => _directDebitService.ListAsync(), d => $"{d.MerchantName} - max {d.MaxAmount:0.00} - {d.Frequency} - active: {d.IsActive}")),
            new("Search debit authorizations", SearchDirectDebitAsync),
            new("Add debit authorization", AddDirectDebitAsync),
            new("View debit authorization details", () => ViewEntityAsync("View Debit Authorization", () => _directDebitService.ListAsync(), d => $"{d.MerchantName} - max {d.MaxAmount:0.00} - {d.Frequency} - active: {d.IsActive}", "debit authorization", d => { System.Console.WriteLine($"Merchant: {d.MerchantName}"); System.Console.WriteLine($"Max amount: {d.MaxAmount:0.00}"); System.Console.WriteLine($"Frequency: {d.Frequency}"); System.Console.WriteLine($"Active: {d.IsActive}"); })),
            new("Edit debit authorization", EditDirectDebitAsync),
            new("Activate debit authorization", () => ChangeDirectDebitStatusAsync(1)),
            new("Deactivate debit authorization", () => ChangeDirectDebitStatusAsync(2)),
            new("Delete debit authorization", () => DeleteEntityAsync("Delete Debit Authorization", () => _directDebitService.ListAsync(), d => $"{d.MerchantName} - max {d.MaxAmount:0.00} - {d.Frequency} - active: {d.IsActive}", "debit authorization", id => _directDebitService.DeleteAsync(id), "DebitAuthorization")),
            new("Restore debit authorization", () => RestoreEntityAsync("Restore Debit Authorization", id => _directDebitService.RestoreAsync(id), "DebitAuthorization"))
        });
    }

    private async Task<bool> SearchDirectDebitAsync()
    {
        ConsoleHelper.PrintHeader("Search Debit Authorizations");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<DebitAuthorization> authorizations = await _directDebitService.SearchAsync(term);
        MenuHelper.BrowsePaged(authorizations, d => $"{d.MerchantName} - max {d.MaxAmount:0.00} - {d.Frequency} - active: {d.IsActive}", "Search results");
        return true;
    }

    private async Task<bool> AddDirectDebitAsync()
    {
        ConsoleHelper.PrintHeader("Add Debit Authorization");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        string merchantName = MenuHelper.ReadRequiredText("Merchant name");
        decimal maxAmount = MenuHelper.ReadDecimal("Max amount");
        DebitFrequency frequency = MenuHelper.ReadEnum<DebitFrequency>("Frequency");
        DebitAuthorization authorization = new()
        {
            AccountId = account.Id,
            MerchantName = merchantName,
            MaxAmount = maxAmount,
            Frequency = frequency,
            IsActive = true
        };
        Result<DebitAuthorization> result = await _directDebitService.CreateAsync(authorization);
        PrintResult(result, "Debit authorization added.", d => $"Account number: {account.AccountNumber} - Merchant: {d.MerchantName} - Max amount: {d.MaxAmount:0.00} - Frequency: {d.Frequency} - Active: {d.IsActive}");
        return true;
    }

    private async Task<bool> EditDirectDebitAsync()
    {
        ConsoleHelper.PrintHeader("Edit Debit Authorization");
        IReadOnlyList<DebitAuthorization> authorizations = await _directDebitService.ListAsync();
        DebitAuthorization? selected = MenuHelper.PickPaged(authorizations, d => $"{d.MerchantName} - max {d.MaxAmount:0.00} - {d.Frequency} - active: {d.IsActive}", "debit authorization");
        if (selected is null)
        {
            return true;
        }

        string? merchantName = MenuHelper.ReadOptionalText($"Merchant name [{selected.MerchantName}]");
        if (!string.IsNullOrWhiteSpace(merchantName))
        {
            selected.MerchantName = merchantName;
        }

        decimal maxAmount = MenuHelper.ReadDecimalOrDefault("Max amount", selected.MaxAmount);
        selected.MaxAmount = maxAmount;
        Result<DebitAuthorization> result = await _directDebitService.UpdateAsync(selected);
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        PrintResult(result, "Debit authorization updated.", d => $"Account number: {accounts.FirstOrDefault(a => a.Id == d.AccountId)?.AccountNumber.Value ?? "-"} - Merchant: {d.MerchantName} - Max amount: {d.MaxAmount:0.00} - Frequency: {d.Frequency} - Active: {d.IsActive}");
        return true;
    }

    private async Task<bool> ChangeDirectDebitStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader(action == 1 ? "Activate Debit Authorization" : "Deactivate Debit Authorization");
        IReadOnlyList<DebitAuthorization> authorizations = await _directDebitService.ListAsync();
        DebitAuthorization? selected = MenuHelper.PickPaged(authorizations, d => $"{d.MerchantName} - max {d.MaxAmount:0.00} - {d.Frequency} - active: {d.IsActive}", "debit authorization");
        if (selected is null)
        {
            return true;
        }

        Result<DebitAuthorization> result = await _directDebitService.SetActiveAsync(selected.Id, action == 1);
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        PrintResult(result, action == 1 ? "Debit authorization activated." : "Debit authorization deactivated.", d => $"Account number: {accounts.FirstOrDefault(a => a.Id == d.AccountId)?.AccountNumber.Value ?? "-"} - Merchant: {d.MerchantName} - Max amount: {d.MaxAmount:0.00} - Frequency: {d.Frequency} - Active: {d.IsActive}");
        return true;
    }

    internal Menu BuildJointAccountPermissionsMenu()
    {
        return new Menu("Joint Account Permissions", "Main > Accounts > Joint Account Permissions", new List<MenuItem>
        {
            new("List joint account permissions (paged)", () => ShowListAsync("Joint Account Permissions", () => _jointAccountPermissionService.ListAsync(), p => $"{p.PermissionLevel} - max withdrawal {(p.MaxWithdrawal.HasValue ? p.MaxWithdrawal.Value.ToString("0.00") : "none")} - co-approval: {p.RequiresCoApproval}")),
            new("Search joint account permissions", SearchJointPermissionAsync),
            new("Add joint account permission", AddJointPermissionAsync),
            new("View joint account permission details", ViewJointPermissionAsync),
            new("Edit joint account permission", EditJointPermissionAsync),
            new("Delete joint account permission", DeleteJointPermissionAsync),
            new("Restore joint account permission", () => RestoreEntityAsync("Restore Joint Account Permission", id => _jointAccountPermissionService.RestoreAsync(id), "JointAccountPermission")),
            new("Check can withdraw", CheckCanWithdrawAsync)
        });
    }

    internal Menu BuildMinorAccountsMenu()
    {
        return new Menu("Minor Accounts", "Main > Accounts > Minor Accounts", new List<MenuItem>
        {
            new("List minor accounts (paged)", () => ShowListAsync("Minor Accounts", () => _minorAccountService.ListAsync(), m => $"{m.MinorFullName} - born {m.MinorBirthDate:yyyy-MM-dd} - daily limit {m.DailyLimit:0.00} - {m.Status}")),
            new("Search minor accounts", SearchMinorAccountAsync),
            new("Add minor account", AddMinorAccountAsync),
            new("View minor account details", () => ViewEntityAsync("View Minor Account", () => _minorAccountService.ListAsync(), m => $"{m.MinorFullName} - born {m.MinorBirthDate:yyyy-MM-dd} - daily limit {m.DailyLimit:0.00} - {m.Status}", "minor account", PrintMinorAccountDetails)),
            new("Edit minor account", EditMinorAccountAsync),
            new("Delete minor account", () => DeleteEntityAsync("Delete Minor Account", () => _minorAccountService.ListAsync(), m => $"{m.MinorFullName} - born {m.MinorBirthDate:yyyy-MM-dd} - daily limit {m.DailyLimit:0.00} - {m.Status}", "minor account", id => _minorAccountService.DeleteAsync(id), "MinorAccount")),
            new("Restore minor account", () => RestoreEntityAsync("Restore Minor Account", id => _minorAccountService.RestoreAsync(id), "MinorAccount")),
            new("Request guardian consent", RequestConsentAsync),
            new("Decide guardian consent", DecideConsentAsync),
            new("List guardian consents", ListConsentsAsync)
        });
    }

    private static void PrintJointPermissionDetails(JointAccountPermission permission)
    {
        System.Console.WriteLine($"Permission level: {permission.PermissionLevel}");
        System.Console.WriteLine($"Maximum withdrawal: {(permission.MaxWithdrawal.HasValue ? permission.MaxWithdrawal.Value.ToString("0.00") : "none")}");
        System.Console.WriteLine($"Requires co-approval: {permission.RequiresCoApproval}");
    }

    private static void PrintMinorAccountDetails(MinorAccount minor)
    {
        System.Console.WriteLine($"Minor full name: {minor.MinorFullName}");
        System.Console.WriteLine($"Minor birth date: {minor.MinorBirthDate:yyyy-MM-dd}");
        System.Console.WriteLine($"Daily limit: {minor.DailyLimit:0.00}");
        System.Console.WriteLine($"Status: {minor.Status}");
    }

    private async Task<bool> SearchJointPermissionAsync()
    {
        ConsoleHelper.PrintHeader("Search Joint Account Permissions");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<JointAccountPermission> permissions = await _jointAccountPermissionService.ListAsync();
        IReadOnlyList<JointAccountPermission> matched = permissions.Where(p => p.PermissionLevel.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        IReadOnlyList<JointAccount> jointAccounts = await _jointAccountService.ListAsync();
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        IReadOnlyList<AppUser> users = await _userService.ListAsync();
        MenuHelper.BrowsePaged(matched, p => FormatJointPermission(p, jointAccounts, accounts, customers, users), "Search results");
        return true;
    }

    private async Task<bool> ViewJointPermissionAsync()
    {
        IReadOnlyList<JointAccount> jointAccounts = await _jointAccountService.ListAsync();
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        IReadOnlyList<AppUser> users = await _userService.ListAsync();
        return await ViewEntityAsync("View Joint Account Permission", () => _jointAccountPermissionService.ListAsync(), p => FormatJointPermission(p, jointAccounts, accounts, customers, users), "permission", p =>
        {
            JointAccount? jointAccount = jointAccounts.FirstOrDefault(j => j.Id == p.JointAccountId);
            System.Console.WriteLine($"Account number: {(jointAccount is null ? "-" : accounts.FirstOrDefault(a => a.Id == jointAccount.AccountId)?.AccountNumber.Value ?? "-")}");
            System.Console.WriteLine($"Customer: {(jointAccount is null ? "-" : customers.FirstOrDefault(c => c.Id == jointAccount.CustomerId)?.FullName ?? "-")}");
            System.Console.WriteLine($"User: {users.FirstOrDefault(u => u.Id == p.AppUserId)?.FullName ?? "-"}");
            PrintJointPermissionDetails(p);
        });
    }

    private async Task<bool> DeleteJointPermissionAsync()
    {
        IReadOnlyList<JointAccount> jointAccounts = await _jointAccountService.ListAsync();
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        IReadOnlyList<AppUser> users = await _userService.ListAsync();
        return await DeleteEntityAsync("Delete Joint Account Permission", () => _jointAccountPermissionService.ListAsync(), p => FormatJointPermission(p, jointAccounts, accounts, customers, users), "permission", id => _jointAccountPermissionService.DeleteAsync(id), "JointAccountPermission");
    }

    private async Task<bool> AddJointPermissionAsync()
    {
        ConsoleHelper.PrintHeader("Add Joint Account Permission");
        IReadOnlyList<JointAccount> jointAccounts = await _jointAccountService.ListAsync();
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        JointAccount? jointAccount = MenuHelper.PickPaged(jointAccounts, j => FormatJointAccount(j, accounts, customers), "joint account");
        if (jointAccount is null)
        {
            return true;
        }

        IReadOnlyList<AppUser> users = await _userService.ListAsync();
        AppUser? user = MenuHelper.PickPaged(users, u => $"{u.FullName} ({u.Username})", "user");
        if (user is null)
        {
            return true;
        }

        JointPermissionLevel level = MenuHelper.ReadEnum<JointPermissionLevel>("Permission level");
        decimal maxWithdrawal = MenuHelper.ReadDecimalOrDefault("Maximum withdrawal (0 for none)", 0);
        bool requiresCoApproval = MenuHelper.Confirm("Requires co-approval?");
        JointAccountPermission permission = new()
        {
            JointAccountId = jointAccount.Id,
            AppUserId = user.Id,
            PermissionLevel = level,
            MaxWithdrawal = maxWithdrawal == 0 ? null : maxWithdrawal,
            RequiresCoApproval = requiresCoApproval
        };
        Result<JointAccountPermission> result = await _jointAccountPermissionService.CreateAsync(permission);
        PrintResult(result, "Joint account permission added.", p => FormatJointPermission(p, jointAccounts, accounts, customers, users));
        return true;
    }

    private async Task<bool> EditJointPermissionAsync()
    {
        ConsoleHelper.PrintHeader("Edit Joint Account Permission");
        IReadOnlyList<JointAccountPermission> permissions = await _jointAccountPermissionService.ListAsync();
        IReadOnlyList<JointAccount> jointAccounts = await _jointAccountService.ListAsync();
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        IReadOnlyList<AppUser> users = await _userService.ListAsync();
        JointAccountPermission? selected = MenuHelper.PickPaged(permissions, p => FormatJointPermission(p, jointAccounts, accounts, customers, users), "permission");
        if (selected is null)
        {
            return true;
        }

        decimal maxWithdrawal = MenuHelper.ReadDecimalOrDefault("Maximum withdrawal (0 for none)", selected.MaxWithdrawal ?? 0);
        selected.MaxWithdrawal = maxWithdrawal == 0 ? null : maxWithdrawal;
        Result<JointAccountPermission> result = await _jointAccountPermissionService.UpdateAsync(selected);
        PrintResult(result, "Joint account permission updated.", p => FormatJointPermission(p, jointAccounts, accounts, customers, users));
        return true;
    }

    private async Task<bool> CheckCanWithdrawAsync()
    {
        ConsoleHelper.PrintHeader("Check Can Withdraw");
        IReadOnlyList<JointAccount> jointAccounts = await _jointAccountService.ListAsync();
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        JointAccount? jointAccount = MenuHelper.PickPaged(jointAccounts, j => FormatJointAccount(j, accounts, customers), "joint account");
        if (jointAccount is null)
        {
            return true;
        }

        IReadOnlyList<AppUser> users = await _userService.ListAsync();
        AppUser? user = MenuHelper.PickPaged(users, u => $"{u.FullName} ({u.Username})", "user");
        if (user is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        Result<bool> result = await _jointAccountPermissionService.CanWithdrawAsync(jointAccount.Id, user.Id, amount);
        if (result.IsSuccess)
        {
            System.Console.WriteLine(result.Value is true ? "Withdrawal allowed." : "Withdrawal not allowed.");
        }
        else
        {
            ConsoleHelper.PrintError(result.Error ?? "Check failed.");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> SearchMinorAccountAsync()
    {
        ConsoleHelper.PrintHeader("Search Minor Accounts");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<MinorAccount> minors = await _minorAccountService.ListAsync();
        IReadOnlyList<MinorAccount> matched = minors.Where(m => m.MinorFullName.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(matched, m => $"{m.MinorFullName} - born {m.MinorBirthDate:yyyy-MM-dd} - daily limit {m.DailyLimit:0.00} - {m.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddMinorAccountAsync()
    {
        ConsoleHelper.PrintHeader("Add Minor Account");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? guardian = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "guardian");
        if (guardian is null)
        {
            return true;
        }

        string minorFullName = MenuHelper.ReadRequiredText("Minor full name");
        DateTime minorBirthDate = MenuHelper.ReadDate("Minor birth date");
        decimal dailyLimit = MenuHelper.ReadDecimal("Daily limit");
        MinorAccount minor = new()
        {
            AccountId = account.Id,
            GuardianCustomerId = guardian.Id,
            MinorFullName = minorFullName,
            MinorBirthDate = minorBirthDate,
            DailyLimit = dailyLimit
        };
        Result<MinorAccount> result = await _minorAccountService.CreateAsync(minor);
        PrintResult(result, "Minor account added.", m => $"Minor name: {m.MinorFullName} - Account number: {account.AccountNumber} - Birth date: {m.MinorBirthDate:yyyy-MM-dd} - Daily limit: {m.DailyLimit:0.00} - Status: {m.Status}");
        return true;
    }

    private async Task<bool> EditMinorAccountAsync()
    {
        ConsoleHelper.PrintHeader("Edit Minor Account");
        IReadOnlyList<MinorAccount> minors = await _minorAccountService.ListAsync();
        MinorAccount? selected = MenuHelper.PickPaged(minors, m => $"{m.MinorFullName} - born {m.MinorBirthDate:yyyy-MM-dd} - daily limit {m.DailyLimit:0.00} - {m.Status}", "minor account");
        if (selected is null)
        {
            return true;
        }

        string? minorFullName = MenuHelper.ReadOptionalText($"Minor full name [{selected.MinorFullName}]");
        if (!string.IsNullOrWhiteSpace(minorFullName))
        {
            selected.MinorFullName = minorFullName;
        }

        selected.DailyLimit = MenuHelper.ReadDecimalOrDefault("Daily limit", selected.DailyLimit);
        Result<MinorAccount> result = await _minorAccountService.UpdateAsync(selected);
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        PrintResult(result, "Minor account updated.", m => $"Minor name: {m.MinorFullName} - Account number: {accounts.FirstOrDefault(a => a.Id == m.AccountId)?.AccountNumber.Value ?? "-"} - Birth date: {m.MinorBirthDate:yyyy-MM-dd} - Daily limit: {m.DailyLimit:0.00} - Status: {m.Status}");
        return true;
    }

    private async Task<bool> RequestConsentAsync()
    {
        ConsoleHelper.PrintHeader("Request Guardian Consent");
        IReadOnlyList<MinorAccount> minors = await _minorAccountService.ListAsync();
        MinorAccount? selected = MenuHelper.PickPaged(minors, m => $"{m.MinorFullName} - born {m.MinorBirthDate:yyyy-MM-dd} - daily limit {m.DailyLimit:0.00} - {m.Status}", "minor account");
        if (selected is null)
        {
            return true;
        }

        string operation = MenuHelper.ReadRequiredText("Operation");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        Result<GuardianConsent> result = await _minorAccountService.RequestConsentAsync(selected.Id, selected.GuardianCustomerId, operation, amount);
        PrintResult(result, "Guardian consent requested.", c => $"Operation: {c.Operation} - Amount: {c.Amount:0.00} - Minor: {selected.MinorFullName} - Status: {c.Status} - Requested date: {c.RequestedDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> DecideConsentAsync()
    {
        ConsoleHelper.PrintHeader("Decide Guardian Consent");
        IReadOnlyList<MinorAccount> minors = await _minorAccountService.ListAsync();
        MinorAccount? selected = MenuHelper.PickPaged(minors, m => $"{m.MinorFullName} - born {m.MinorBirthDate:yyyy-MM-dd} - daily limit {m.DailyLimit:0.00} - {m.Status}", "minor account");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<GuardianConsent> consents = await _minorAccountService.ListConsentsAsync(selected.Id);
        GuardianConsent? consent = MenuHelper.PickPaged(consents, c => $"{c.Operation} - {c.Amount:0.00} - {c.Status} - requested {c.RequestedDate:yyyy-MM-dd}", "consent");
        if (consent is null)
        {
            return true;
        }

        bool approve = MenuHelper.Confirm($"Approve {consent.Operation} for {consent.Amount:0.00}?");
        Result<GuardianConsent> result = await _minorAccountService.DecideConsentAsync(consent.Id, approve);
        PrintResult(result, approve ? "Guardian consent approved." : "Guardian consent rejected.", c => $"Operation: {c.Operation} - Amount: {c.Amount:0.00} - Minor: {selected.MinorFullName} - Status: {c.Status} - Decided date: {(c.DecidedDate.HasValue ? c.DecidedDate.Value.ToString("yyyy-MM-dd HH:mm") : "-")}");
        return true;
    }

    private async Task<bool> ListConsentsAsync()
    {
        ConsoleHelper.PrintHeader("Guardian Consents");
        IReadOnlyList<MinorAccount> minors = await _minorAccountService.ListAsync();
        MinorAccount? selected = MenuHelper.PickPaged(minors, m => $"{m.MinorFullName} - born {m.MinorBirthDate:yyyy-MM-dd} - daily limit {m.DailyLimit:0.00} - {m.Status}", "minor account");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<GuardianConsent> consents = await _minorAccountService.ListConsentsAsync(selected.Id);
        MenuHelper.BrowsePaged(consents, c => $"{c.Operation} - {c.Amount:0.00} - {c.Status} - requested {c.RequestedDate:yyyy-MM-dd}", "Guardian consents");
        return true;
    }

}
