using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class ComplianceMenu : SectionMenuBase
{
    private readonly IEmployeeService _employeeService;
    private readonly ICustomerService _customerService;
    private readonly IAccountService _accountService;
    private readonly IDocumentService _documentService;
    private readonly IAccountStatementService _accountStatementService;
    private readonly IAccountFreezeService _accountFreezeService;
    private readonly IFraudAlertService _fraudAlertService;
    private readonly IDocumentVerificationService _documentVerificationService;
    private readonly ISmsLogService _smsLogService;
    private readonly ITaxDeductionService _taxDeductionService;
    private readonly IComplaintService _complaintService;
    private readonly IComplaintEscalationService _complaintEscalationService;
    private readonly IDocumentExpiryService _documentExpiryService;

    public ComplianceMenu(IAuditService auditService,
        IEmployeeService employeeService,
        ICustomerService customerService,
        IAccountService accountService,
        IDocumentService documentService,
        IAccountStatementService accountStatementService,
        IAccountFreezeService accountFreezeService,
        IFraudAlertService fraudAlertService,
        IDocumentVerificationService documentVerificationService,
        ISmsLogService smsLogService,
        ITaxDeductionService taxDeductionService,
        IComplaintService complaintService,
        IComplaintEscalationService complaintEscalationService,
        IDocumentExpiryService documentExpiryService) : base(auditService)
    {
        _employeeService = employeeService;
        _customerService = customerService;
        _accountService = accountService;
        _documentService = documentService;
        _accountStatementService = accountStatementService;
        _accountFreezeService = accountFreezeService;
        _fraudAlertService = fraudAlertService;
        _documentVerificationService = documentVerificationService;
        _smsLogService = smsLogService;
        _taxDeductionService = taxDeductionService;
        _complaintService = complaintService;
        _complaintEscalationService = complaintEscalationService;
        _documentExpiryService = documentExpiryService;
    }

    internal Menu BuildStatementsComplianceMenu()
    {
        return new Menu("Statements & Compliance", "Main > Statements & Compliance", new List<MenuItem>
        {
            new("Account statements", () => RunSubmenuAsync(BuildAccountStatementsMenu())),
            new("Account freezes", () => RunSubmenuAsync(BuildAccountFreezesMenu())),
            new("Fraud alerts", () => RunSubmenuAsync(BuildFraudAlertsMenu())),
            new("Document verifications", () => RunSubmenuAsync(BuildDocumentVerificationsMenu())),
            new("Tax deductions", () => RunSubmenuAsync(BuildTaxDeductionsMenu())),
            new("SMS logs", () => RunSubmenuAsync(BuildSmsLogsMenu())),
            new("Complaint escalations", () => RunSubmenuAsync(BuildComplaintEscalationsMenu())),
            new("Document expiry alerts", () => RunSubmenuAsync(BuildDocumentExpiryAlertsMenu()))
        });
    }

    internal Menu BuildAccountStatementsMenu()
    {
        return new Menu("Account Statements", "Main > Statements & Compliance > Account Statements", new List<MenuItem>
        {
            new("List account statements (paged)", () => ShowListAsync("Account Statements", () => _accountStatementService.ListAsync(), s => $"{s.StatementMonth:yyyy-MM} - opening {s.OpeningBalance:0.00} - closing {s.ClosingBalance:0.00} - {s.Status}")),
            new("Search account statements", SearchAccountStatementAsync),
            new("Add account statement", AddAccountStatementAsync),
            new("View account statement details", () => ViewEntityAsync("View Account Statement", () => _accountStatementService.ListAsync(), s => $"{s.StatementMonth:yyyy-MM} - opening {s.OpeningBalance:0.00} - closing {s.ClosingBalance:0.00} - {s.Status}", "account statement", s => { System.Console.WriteLine($"Statement month: {s.StatementMonth:yyyy-MM-dd}"); System.Console.WriteLine($"Opening balance: {s.OpeningBalance:0.00}"); System.Console.WriteLine($"Closing balance: {s.ClosingBalance:0.00}"); System.Console.WriteLine($"Total credits: {s.TotalCredits:0.00}"); System.Console.WriteLine($"Total debits: {s.TotalDebits:0.00}"); System.Console.WriteLine($"Transaction count: {s.TransactionCount}"); System.Console.WriteLine($"Generated date: {s.GeneratedDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Status: {s.Status}"); })),
            new("Edit account statement", EditAccountStatementAsync),
            new("Delete account statement", () => DeleteEntityAsync("Delete Account Statement", () => _accountStatementService.ListAsync(), s => $"{s.StatementMonth:yyyy-MM} - opening {s.OpeningBalance:0.00} - closing {s.ClosingBalance:0.00} - {s.Status}", "account statement", id => _accountStatementService.DeleteAsync(id), "AccountStatement")),
            new("Restore account statement", () => RestoreEntityAsync("Restore Account Statement", id => _accountStatementService.RestoreAsync(id), "AccountStatement")),
            new("Generate statement", GenerateAccountStatementAsync),
            new("Send statement", SendAccountStatementAsync)
        });
    }

    private async Task<bool> SearchAccountStatementAsync()
    {
        ConsoleHelper.PrintHeader("Search Account Statements");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<AccountStatement> statements = await _accountStatementService.SearchAsync(term);
        MenuHelper.BrowsePaged(statements, s => $"{s.StatementMonth:yyyy-MM} - opening {s.OpeningBalance:0.00} - closing {s.ClosingBalance:0.00} - {s.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddAccountStatementAsync()
    {
        ConsoleHelper.PrintHeader("Add Account Statement");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        DateTime statementMonth = MenuHelper.ReadDate("Statement month");
        decimal openingBalance = MenuHelper.ReadDecimal("Opening balance");
        decimal closingBalance = MenuHelper.ReadDecimal("Closing balance");
        decimal totalCredits = MenuHelper.ReadDecimal("Total credits");
        decimal totalDebits = MenuHelper.ReadDecimal("Total debits");
        int transactionCount = MenuHelper.ReadInt("Transaction count", 0);
        AccountStatement statement = new()
        {
            AccountId = account.Id,
            StatementMonth = new DateTime(statementMonth.Year, statementMonth.Month, 1),
            OpeningBalance = openingBalance,
            ClosingBalance = closingBalance,
            TotalCredits = totalCredits,
            TotalDebits = totalDebits,
            TransactionCount = transactionCount,
            GeneratedDate = DateTime.UtcNow,
            Status = AccountStatementStatus.Generated
        };
        Result<AccountStatement> result = await _accountStatementService.CreateAsync(statement);
        PrintResult(result, "Account statement added.", s => $"Statement month: {s.StatementMonth:yyyy-MM} - Opening balance: {s.OpeningBalance:0.00} - Closing balance: {s.ClosingBalance:0.00} - Total credits: {s.TotalCredits:0.00} - Total debits: {s.TotalDebits:0.00} - Transactions: {s.TransactionCount} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> EditAccountStatementAsync()
    {
        ConsoleHelper.PrintHeader("Edit Account Statement");
        IReadOnlyList<AccountStatement> statements = await _accountStatementService.ListAsync();
        AccountStatement? selected = MenuHelper.PickPaged(statements, s => $"{s.StatementMonth:yyyy-MM} - opening {s.OpeningBalance:0.00} - closing {s.ClosingBalance:0.00} - {s.Status}", "account statement");
        if (selected is null)
        {
            return true;
        }

        decimal openingBalance = MenuHelper.ReadDecimalOrDefault("Opening balance", selected.OpeningBalance);
        selected.OpeningBalance = openingBalance;
        decimal closingBalance = MenuHelper.ReadDecimalOrDefault("Closing balance", selected.ClosingBalance);
        selected.ClosingBalance = closingBalance;
        decimal totalCredits = MenuHelper.ReadDecimalOrDefault("Total credits", selected.TotalCredits);
        selected.TotalCredits = totalCredits;
        decimal totalDebits = MenuHelper.ReadDecimalOrDefault("Total debits", selected.TotalDebits);
        selected.TotalDebits = totalDebits;
        int transactionCount = MenuHelper.ReadInt("Transaction count", 0);
        selected.TransactionCount = transactionCount;
        Result<AccountStatement> result = await _accountStatementService.UpdateAsync(selected);
        PrintResult(result, "Account statement updated.", s => $"Statement month: {s.StatementMonth:yyyy-MM} - Opening balance: {s.OpeningBalance:0.00} - Closing balance: {s.ClosingBalance:0.00} - Total credits: {s.TotalCredits:0.00} - Total debits: {s.TotalDebits:0.00} - Transactions: {s.TransactionCount} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> GenerateAccountStatementAsync()
    {
        ConsoleHelper.PrintHeader("Generate Account Statement");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        DateTime monthInput = MenuHelper.ReadDate("Statement month");
        DateTime month = new(monthInput.Year, monthInput.Month, 1);
        Result<AccountStatement> result = await _accountStatementService.GenerateStatementAsync(account.Id, month);
        PrintResult(result, "Account statement generated.", s => $"Statement month: {s.StatementMonth:yyyy-MM} - Opening balance: {s.OpeningBalance:0.00} - Closing balance: {s.ClosingBalance:0.00} - Total credits: {s.TotalCredits:0.00} - Total debits: {s.TotalDebits:0.00} - Transactions: {s.TransactionCount} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> SendAccountStatementAsync()
    {
        ConsoleHelper.PrintHeader("Send Account Statement");
        IReadOnlyList<AccountStatement> statements = await _accountStatementService.ListAsync();
        AccountStatement? selected = MenuHelper.PickPaged(statements, s => $"{s.StatementMonth:yyyy-MM} - opening {s.OpeningBalance:0.00} - closing {s.ClosingBalance:0.00} - {s.Status}", "account statement");
        if (selected is null)
        {
            return true;
        }

        Result<AccountStatement> result = await _accountStatementService.SendAsync(selected.Id);
        PrintResult(result, "Account statement sent.", s => $"Statement month: {s.StatementMonth:yyyy-MM} - Opening balance: {s.OpeningBalance:0.00} - Closing balance: {s.ClosingBalance:0.00} - Total credits: {s.TotalCredits:0.00} - Total debits: {s.TotalDebits:0.00} - Transactions: {s.TransactionCount} - Status: {s.Status}");
        return true;
    }

    internal Menu BuildAccountFreezesMenu()
    {
        return new Menu("Account Freezes", "Main > Statements & Compliance > Account Freezes", new List<MenuItem>
        {
            new("List account freezes (paged)", () => ShowListAsync("Account Freezes", () => _accountFreezeService.ListAsync(), f => $"{f.Reason} - {f.FrozenDate:yyyy-MM-dd} - {f.Status}")),
            new("Search account freezes", SearchAccountFreezeAsync),
            new("Add account freeze", AddAccountFreezeAsync),
            new("View account freeze details", () => ViewEntityAsync("View Account Freeze", () => _accountFreezeService.ListAsync(), f => $"{f.Reason} - {f.FrozenDate:yyyy-MM-dd} - {f.Status}", "account freeze", f => { System.Console.WriteLine($"Reason: {f.Reason}"); System.Console.WriteLine($"Frozen date: {f.FrozenDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Released date: {(f.ReleasedDate.HasValue ? f.ReleasedDate.Value.ToString("yyyy-MM-dd HH:mm") : "-")}"); System.Console.WriteLine($"Status: {f.Status}"); })),
            new("Edit account freeze", EditAccountFreezeAsync),
            new("Delete account freeze", () => DeleteEntityAsync("Delete Account Freeze", () => _accountFreezeService.ListAsync(), f => $"{f.Reason} - {f.FrozenDate:yyyy-MM-dd} - {f.Status}", "account freeze", id => _accountFreezeService.DeleteAsync(id), "AccountFreeze")),
            new("Restore account freeze", () => RestoreEntityAsync("Restore Account Freeze", id => _accountFreezeService.RestoreAsync(id), "AccountFreeze")),
            new("Release freeze", ReleaseAccountFreezeAsync)
        });
    }

    private async Task<bool> SearchAccountFreezeAsync()
    {
        ConsoleHelper.PrintHeader("Search Account Freezes");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<AccountFreeze> freezes = await _accountFreezeService.SearchAsync(term);
        MenuHelper.BrowsePaged(freezes, f => $"{f.Reason} - {f.FrozenDate:yyyy-MM-dd} - {f.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddAccountFreezeAsync()
    {
        ConsoleHelper.PrintHeader("Add Account Freeze");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        string reason = MenuHelper.ReadRequiredText("Reason");
        IReadOnlyList<Employee> employees = await _employeeService.ListAsync();
        Employee? employee = MenuHelper.PickPaged(employees, e => $"{e.FullName} - {e.JobTitle}", "employee");
        if (employee is null)
        {
            return true;
        }

        AccountFreeze freeze = new()
        {
            AccountId = account.Id,
            Reason = reason,
            FrozenBy = employee.Id,
            FrozenDate = DateTime.UtcNow,
            ReleasedDate = null,
            Status = AccountFreezeStatus.Active
        };
        Result<AccountFreeze> result = await _accountFreezeService.CreateAsync(freeze);
        PrintResult(result, "Account freeze added.", f => $"Account: {account.AccountNumber} - Reason: {f.Reason} - Frozen date: {f.FrozenDate:yyyy-MM-dd HH:mm} - Frozen by: {employee.FullName} - Status: {f.Status}");
        return true;
    }

    private async Task<bool> EditAccountFreezeAsync()
    {
        ConsoleHelper.PrintHeader("Edit Account Freeze");
        IReadOnlyList<AccountFreeze> freezes = await _accountFreezeService.ListAsync();
        AccountFreeze? selected = MenuHelper.PickPaged(freezes, f => $"{f.Reason} - {f.FrozenDate:yyyy-MM-dd} - {f.Status}", "account freeze");
        if (selected is null)
        {
            return true;
        }

        string? reason = MenuHelper.ReadOptionalText($"Reason [{selected.Reason}]");
        if (!string.IsNullOrWhiteSpace(reason))
        {
            selected.Reason = reason;
        }

        Result<AccountFreeze> result = await _accountFreezeService.UpdateAsync(selected);
        PrintResult(result, "Account freeze updated.", f => $"Reason: {f.Reason} - Frozen date: {f.FrozenDate:yyyy-MM-dd} - Status: {f.Status}");
        return true;
    }

    private async Task<bool> ReleaseAccountFreezeAsync()
    {
        ConsoleHelper.PrintHeader("Release Account Freeze");
        IReadOnlyList<AccountFreeze> freezes = await _accountFreezeService.ListAsync();
        AccountFreeze? selected = MenuHelper.PickPaged(freezes, f => $"{f.Reason} - {f.FrozenDate:yyyy-MM-dd} - {f.Status}", "account freeze");
        if (selected is null)
        {
            return true;
        }

        Result<AccountFreeze> result = await _accountFreezeService.ReleaseAsync(selected.Id);
        PrintResult(result, "Account freeze released.", f => $"Reason: {f.Reason} - Frozen date: {f.FrozenDate:yyyy-MM-dd} - Released date: {(f.ReleasedDate.HasValue ? f.ReleasedDate.Value.ToString("yyyy-MM-dd HH:mm") : "-")} - Status: {f.Status}");
        return true;
    }

    internal Menu BuildFraudAlertsMenu()
    {
        return new Menu("Fraud Alerts", "Main > Statements & Compliance > Fraud Alerts", new List<MenuItem>
        {
            new("List fraud alerts (paged)", () => ShowListAsync("Fraud Alerts", () => _fraudAlertService.ListAsync(), a => $"{a.AlertType} - risk {a.RiskScore} - {a.Status} - {a.CreatedDate:yyyy-MM-dd}")),
            new("Search fraud alerts", SearchFraudAlertAsync),
            new("Add fraud alert", AddFraudAlertAsync),
            new("View fraud alert details", () => ViewEntityAsync("View Fraud Alert", () => _fraudAlertService.ListAsync(), a => $"{a.AlertType} - risk {a.RiskScore} - {a.Status} - {a.CreatedDate:yyyy-MM-dd}", "fraud alert", a => { System.Console.WriteLine($"Account id: {a.AccountId}"); System.Console.WriteLine($"Alert type: {a.AlertType}"); System.Console.WriteLine($"Risk score: {a.RiskScore}"); System.Console.WriteLine($"Description: {a.Description}"); System.Console.WriteLine($"Status: {a.Status}"); System.Console.WriteLine($"Created date: {a.CreatedDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Resolved date: {(a.ResolvedDate.HasValue ? a.ResolvedDate.Value.ToString("yyyy-MM-dd HH:mm") : "-")}"); })),
            new("Edit fraud alert", EditFraudAlertAsync),
            new("Delete fraud alert", () => DeleteEntityAsync("Delete Fraud Alert", () => _fraudAlertService.ListAsync(), a => $"{a.AlertType} - risk {a.RiskScore} - {a.Status} - {a.CreatedDate:yyyy-MM-dd}", "fraud alert", id => _fraudAlertService.DeleteAsync(id), "FraudAlert")),
            new("Restore fraud alert", () => RestoreEntityAsync("Restore Fraud Alert", id => _fraudAlertService.RestoreAsync(id), "FraudAlert")),
            new("Investigate fraud alert", () => ChangeFraudAlertStatusAsync(1)),
            new("Resolve fraud alert", () => ChangeFraudAlertStatusAsync(2)),
            new("Dismiss fraud alert", () => ChangeFraudAlertStatusAsync(3))
        });
    }

    private async Task<bool> SearchFraudAlertAsync()
    {
        ConsoleHelper.PrintHeader("Search Fraud Alerts");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<FraudAlert> alerts = await _fraudAlertService.SearchAsync(term);
        MenuHelper.BrowsePaged(alerts, a => $"{a.AlertType} - risk {a.RiskScore} - {a.Status} - {a.CreatedDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddFraudAlertAsync()
    {
        ConsoleHelper.PrintHeader("Add Fraud Alert");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        FraudAlertType alertType = MenuHelper.ReadEnum<FraudAlertType>("Alert type");
        int riskScore = MenuHelper.ReadInt("Risk score (0-100)", 0, 100);
        string description = MenuHelper.ReadRequiredText("Description");
        FraudAlert alert = new()
        {
            AccountId = account.Id,
            AlertType = alertType,
            RiskScore = riskScore,
            Description = description,
            Status = FraudAlertStatus.Open,
            CreatedDate = DateTime.UtcNow
        };
        Result<FraudAlert> result = await _fraudAlertService.CreateAsync(alert);
        PrintResult(result, "Fraud alert added.", a => $"Alert type: {a.AlertType} - Risk score: {a.RiskScore} - Description: {a.Description} - Status: {a.Status} - Created date: {a.CreatedDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> EditFraudAlertAsync()
    {
        ConsoleHelper.PrintHeader("Edit Fraud Alert");
        IReadOnlyList<FraudAlert> alerts = await _fraudAlertService.ListAsync();
        FraudAlert? selected = MenuHelper.PickPaged(alerts, a => $"{a.AlertType} - risk {a.RiskScore} - {a.Status} - {a.CreatedDate:yyyy-MM-dd}", "fraud alert");
        if (selected is null)
        {
            return true;
        }

        string? description = MenuHelper.ReadOptionalText($"Description [{selected.Description}]");
        if (!string.IsNullOrWhiteSpace(description))
        {
            selected.Description = description;
        }

        string? riskScoreText = MenuHelper.ReadOptionalText($"Risk score [{selected.RiskScore}]");
        if (int.TryParse(riskScoreText, out int riskScore) && riskScore >= 0 && riskScore <= 100)
        {
            selected.RiskScore = riskScore;
        }

        Result<FraudAlert> result = await _fraudAlertService.UpdateAsync(selected);
        PrintResult(result, "Fraud alert updated.", a => $"Alert type: {a.AlertType} - Risk score: {a.RiskScore} - Description: {a.Description} - Status: {a.Status}");
        return true;
    }

    private async Task<bool> ChangeFraudAlertStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Fraud Alert Status");
        IReadOnlyList<FraudAlert> alerts = await _fraudAlertService.ListAsync();
        FraudAlert? selected = MenuHelper.PickPaged(alerts, a => $"{a.AlertType} - risk {a.RiskScore} - {a.Status} - {a.CreatedDate:yyyy-MM-dd}", "fraud alert");
        if (selected is null)
        {
            return true;
        }

        Result<FraudAlert> result = action switch
        {
            1 => await _fraudAlertService.InvestigateAsync(selected.Id),
            2 => await _fraudAlertService.ResolveAsync(selected.Id),
            _ => await _fraudAlertService.DismissAsync(selected.Id)
        };
        string successMessage = action switch
        {
            1 => "Fraud alert under investigation.",
            2 => "Fraud alert resolved.",
            _ => "Fraud alert dismissed."
        };
        PrintResult(result, successMessage, a => $"Alert type: {a.AlertType} - Risk score: {a.RiskScore} - Status: {a.Status} - Created date: {a.CreatedDate:yyyy-MM-dd}");
        return true;
    }

    internal Menu BuildDocumentVerificationsMenu()
    {
        return new Menu("Document Verifications", "Main > Statements & Compliance > Document Verifications", new List<MenuItem>
        {
            new("List document verifications (paged)", () => ShowListAsync("Document Verifications", () => _documentVerificationService.ListAsync(), v => $"{v.Status} - {v.VerificationDate:yyyy-MM-dd} - {v.Notes}")),
            new("Search document verifications", SearchDocumentVerificationAsync),
            new("Add document verification", AddDocumentVerificationAsync),
            new("View document verification details", () => ViewEntityAsync("View Document Verification", () => _documentVerificationService.ListAsync(), v => $"{v.Status} - {v.VerificationDate:yyyy-MM-dd} - {v.Notes}", "document verification", v => { System.Console.WriteLine($"Customer document id: {v.CustomerDocumentId}"); System.Console.WriteLine($"Verified by: {v.VerifiedBy}"); System.Console.WriteLine($"Verification date: {v.VerificationDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Status: {v.Status}"); System.Console.WriteLine($"Notes: {v.Notes}"); })),
            new("Edit document verification", EditDocumentVerificationAsync),
            new("Delete document verification", () => DeleteEntityAsync("Delete Document Verification", () => _documentVerificationService.ListAsync(), v => $"{v.Status} - {v.VerificationDate:yyyy-MM-dd} - {v.Notes}", "document verification", id => _documentVerificationService.DeleteAsync(id), "DocumentVerification")),
            new("Restore document verification", () => RestoreEntityAsync("Restore Document Verification", id => _documentVerificationService.RestoreAsync(id), "DocumentVerification")),
            new("Verify document", () => ChangeDocumentVerificationStatusAsync(1)),
            new("Reject verification", () => ChangeDocumentVerificationStatusAsync(2))
        });
    }

    private async Task<bool> SearchDocumentVerificationAsync()
    {
        ConsoleHelper.PrintHeader("Search Document Verifications");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<DocumentVerification> verifications = await _documentVerificationService.SearchAsync(term);
        MenuHelper.BrowsePaged(verifications, v => $"{v.Status} - {v.VerificationDate:yyyy-MM-dd} - {v.Notes}", "Search results");
        return true;
    }

    private async Task<bool> AddDocumentVerificationAsync()
    {
        ConsoleHelper.PrintHeader("Add Document Verification");
        IReadOnlyList<CustomerDocument> documents = await _documentService.ListAsync();
        CustomerDocument? document = MenuHelper.PickPaged(documents, d => $"{d.DocumentType} - {d.FilePath} - {d.Status}", "customer document");
        if (document is null)
        {
            return true;
        }

        IReadOnlyList<Employee> employees = await _employeeService.ListAsync();
        Employee? employee = MenuHelper.PickPaged(employees, e => $"{e.FullName} - {e.JobTitle}", "employee");
        if (employee is null)
        {
            return true;
        }

        string? notes = MenuHelper.ReadOptionalText("Notes");
        DocumentVerification verification = new()
        {
            CustomerDocumentId = document.Id,
            VerifiedBy = employee.Id,
            VerificationDate = DateTime.UtcNow,
            Status = DocumentVerificationStatus.Pending,
            Notes = notes ?? string.Empty
        };
        Result<DocumentVerification> result = await _documentVerificationService.CreateAsync(verification);
        PrintResult(result, "Document verification added.", v => $"Document type: {document.DocumentType} - Verified by: {employee.FullName} - Verification date: {v.VerificationDate:yyyy-MM-dd HH:mm} - Status: {v.Status} - Notes: {v.Notes}");
        return true;
    }

    private async Task<bool> EditDocumentVerificationAsync()
    {
        ConsoleHelper.PrintHeader("Edit Document Verification");
        IReadOnlyList<DocumentVerification> verifications = await _documentVerificationService.ListAsync();
        DocumentVerification? selected = MenuHelper.PickPaged(verifications, v => $"{v.Status} - {v.VerificationDate:yyyy-MM-dd} - {v.Notes}", "document verification");
        if (selected is null)
        {
            return true;
        }

        string? notes = MenuHelper.ReadOptionalText($"Notes [{selected.Notes}]");
        if (notes is not null)
        {
            selected.Notes = notes;
        }

        DateTime? verificationDate = MenuHelper.ReadOptionalDate($"Verification date [{selected.VerificationDate:yyyy-MM-dd}]");
        if (verificationDate.HasValue)
        {
            selected.VerificationDate = verificationDate.Value;
        }

        Result<DocumentVerification> result = await _documentVerificationService.UpdateAsync(selected);
        PrintResult(result, "Document verification updated.", v => $"Verification date: {v.VerificationDate:yyyy-MM-dd} - Status: {v.Status} - Notes: {v.Notes}");
        return true;
    }

    private async Task<bool> ChangeDocumentVerificationStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Document Verification Status");
        IReadOnlyList<DocumentVerification> verifications = await _documentVerificationService.ListAsync();
        DocumentVerification? selected = MenuHelper.PickPaged(verifications, v => $"{v.Status} - {v.VerificationDate:yyyy-MM-dd} - {v.Notes}", "document verification");
        if (selected is null)
        {
            return true;
        }

        Result<DocumentVerification> result = action == 1
            ? await _documentVerificationService.VerifyAsync(selected.Id)
            : await _documentVerificationService.RejectAsync(selected.Id);
        string successMessage = action == 1 ? "Document verified." : "Document verification rejected.";
        PrintResult(result, successMessage, v => $"Verification date: {v.VerificationDate:yyyy-MM-dd} - Status: {v.Status} - Notes: {v.Notes}");
        return true;
    }

    internal Menu BuildSmsLogsMenu()
    {
        return new Menu("SMS Logs", "Main > Statements & Compliance > SMS Logs", new List<MenuItem>
        {
            new("List SMS logs (paged)", () => ShowListAsync("SMS Logs", () => _smsLogService.ListAsync(), s => $"{s.PhoneNumber} - {s.Status} - {s.Purpose} - {s.SentDate:yyyy-MM-dd}")),
            new("Search SMS logs", SearchSmsLogAsync),
            new("Add SMS log", AddSmsLogAsync),
            new("View SMS log details", () => ViewEntityAsync("View SMS Log", () => _smsLogService.ListAsync(), s => $"{s.PhoneNumber} - {s.Status} - {s.Purpose} - {s.SentDate:yyyy-MM-dd}", "SMS log", s => { System.Console.WriteLine($"Customer id: {s.CustomerId}"); System.Console.WriteLine($"Phone number: {s.PhoneNumber}"); System.Console.WriteLine($"Message: {s.Message}"); System.Console.WriteLine($"Sent date: {s.SentDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Status: {s.Status}"); System.Console.WriteLine($"Purpose: {s.Purpose}"); })),
            new("Edit SMS log", EditSmsLogAsync),
            new("Delete SMS log", () => DeleteEntityAsync("Delete SMS Log", () => _smsLogService.ListAsync(), s => $"{s.PhoneNumber} - {s.Status} - {s.Purpose} - {s.SentDate:yyyy-MM-dd}", "SMS log", id => _smsLogService.DeleteAsync(id), "SmsLog")),
            new("Restore SMS log", () => RestoreEntityAsync("Restore SMS Log", id => _smsLogService.RestoreAsync(id), "SmsLog")),
            new("Mark delivered", () => ChangeSmsLogStatusAsync(1)),
            new("Mark failed", () => ChangeSmsLogStatusAsync(2))
        });
    }

    private async Task<bool> SearchSmsLogAsync()
    {
        ConsoleHelper.PrintHeader("Search SMS Logs");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<SmsLog> smsLogs = await _smsLogService.SearchAsync(term);
        MenuHelper.BrowsePaged(smsLogs, s => $"{s.PhoneNumber} - {s.Status} - {s.Purpose} - {s.SentDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddSmsLogAsync()
    {
        ConsoleHelper.PrintHeader("Add SMS Log");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (selected is null)
        {
            return true;
        }

        string? phoneNumber = MenuHelper.ReadOptionalText($"Phone number [{selected.Mobile}]");
        string message = MenuHelper.ReadRequiredText("Message");
        SmsPurpose purpose = MenuHelper.ReadEnum<SmsPurpose>("Purpose");
        SmsLog smsLog = new()
        {
            CustomerId = selected.Id,
            PhoneNumber = phoneNumber ?? selected.Mobile,
            Message = message,
            SentDate = DateTime.UtcNow,
            Status = SmsStatus.Sent,
            Purpose = purpose
        };
        Result<SmsLog> result = await _smsLogService.CreateAsync(smsLog);
        PrintResult(result, "SMS log added.", s => $"Phone number: {s.PhoneNumber} - Message: {s.Message} - Purpose: {s.Purpose} - Sent date: {s.SentDate:yyyy-MM-dd HH:mm} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> EditSmsLogAsync()
    {
        ConsoleHelper.PrintHeader("Edit SMS Log");
        IReadOnlyList<SmsLog> smsLogs = await _smsLogService.ListAsync();
        SmsLog? selected = MenuHelper.PickPaged(smsLogs, s => $"{s.PhoneNumber} - {s.Status} - {s.Purpose} - {s.SentDate:yyyy-MM-dd}", "SMS log");
        if (selected is null)
        {
            return true;
        }

        string? phoneNumber = MenuHelper.ReadOptionalText($"Phone number [{selected.PhoneNumber}]");
        if (!string.IsNullOrWhiteSpace(phoneNumber))
        {
            selected.PhoneNumber = phoneNumber;
        }

        string? message = MenuHelper.ReadOptionalText($"Message [{selected.Message}]");
        if (!string.IsNullOrWhiteSpace(message))
        {
            selected.Message = message;
        }

        Result<SmsLog> result = await _smsLogService.UpdateAsync(selected);
        PrintResult(result, "SMS log updated.", s => $"Phone number: {s.PhoneNumber} - Message: {s.Message} - Purpose: {s.Purpose} - Sent date: {s.SentDate:yyyy-MM-dd HH:mm} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> ChangeSmsLogStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change SMS Log Status");
        IReadOnlyList<SmsLog> smsLogs = await _smsLogService.ListAsync();
        SmsLog? selected = MenuHelper.PickPaged(smsLogs, s => $"{s.PhoneNumber} - {s.Status} - {s.Purpose} - {s.SentDate:yyyy-MM-dd}", "SMS log");
        if (selected is null)
        {
            return true;
        }

        Result<SmsLog> result = action == 1
            ? await _smsLogService.MarkDeliveredAsync(selected.Id)
            : await _smsLogService.MarkFailedAsync(selected.Id);
        string successMessage = action == 1 ? "SMS marked as delivered." : "SMS marked as failed.";
        PrintResult(result, successMessage, s => $"Phone number: {s.PhoneNumber} - Purpose: {s.Purpose} - Sent date: {s.SentDate:yyyy-MM-dd HH:mm} - Status: {s.Status}");
        return true;
    }

    internal Menu BuildTaxDeductionsMenu()
    {
        return new Menu("Tax Deductions", "Main > Statements & Compliance > Tax Deductions", new List<MenuItem>
        {
            new("List tax deductions (paged)", () => ShowListAsync("Tax Deductions", () => _taxDeductionService.ListAsync(), t => $"{t.TaxYear} - {t.InterestAmount:0.00} - tax {t.TaxAmount:0.00} - {t.Status}")),
            new("Search tax deductions", SearchTaxDeductionAsync),
            new("Add tax deduction", AddTaxDeductionAsync),
            new("View tax deduction details", () => ViewEntityAsync("View Tax Deduction", () => _taxDeductionService.ListAsync(), t => $"{t.TaxYear} - {t.InterestAmount:0.00} - tax {t.TaxAmount:0.00} - {t.Status}", "tax deduction", t => { System.Console.WriteLine($"Account id: {t.AccountId}"); System.Console.WriteLine($"Tax year: {t.TaxYear}"); System.Console.WriteLine($"Interest amount: {t.InterestAmount:0.00}"); System.Console.WriteLine($"Tax rate: {t.TaxRate:0.00}"); System.Console.WriteLine($"Tax amount: {t.TaxAmount:0.00}"); System.Console.WriteLine($"Deducted date: {t.DeductedDate:yyyy-MM-dd}"); System.Console.WriteLine($"Status: {t.Status}"); })),
            new("Edit tax deduction", EditTaxDeductionAsync),
            new("Delete tax deduction", () => DeleteEntityAsync("Delete Tax Deduction", () => _taxDeductionService.ListAsync(), t => $"{t.TaxYear} - {t.InterestAmount:0.00} - tax {t.TaxAmount:0.00} - {t.Status}", "tax deduction", id => _taxDeductionService.DeleteAsync(id), "TaxDeduction")),
            new("Restore tax deduction", () => RestoreEntityAsync("Restore Tax Deduction", id => _taxDeductionService.RestoreAsync(id), "TaxDeduction")),
            new("Refund tax", RefundTaxDeductionAsync)
        });
    }

    private async Task<bool> SearchTaxDeductionAsync()
    {
        ConsoleHelper.PrintHeader("Search Tax Deductions");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<TaxDeduction> taxDeductions = await _taxDeductionService.SearchAsync(term);
        MenuHelper.BrowsePaged(taxDeductions, t => $"{t.TaxYear} - {t.InterestAmount:0.00} - tax {t.TaxAmount:0.00} - {t.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddTaxDeductionAsync()
    {
        ConsoleHelper.PrintHeader("Add Tax Deduction");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        int taxYear = MenuHelper.ReadInt("Tax year", 2000, 2100);
        decimal interestAmount = MenuHelper.ReadDecimal("Interest amount");
        decimal taxRate = MenuHelper.ReadDecimal("Tax rate (%)");
        DateTime deductedDate = MenuHelper.ReadDate("Deducted date");
        TaxDeduction taxDeduction = new()
        {
            AccountId = account.Id,
            TaxYear = taxYear,
            InterestAmount = interestAmount,
            TaxRate = taxRate,
            DeductedDate = deductedDate,
            Status = TaxDeductionStatus.Deducted
        };
        Result<TaxDeduction> result = await _taxDeductionService.CreateAsync(taxDeduction);
        PrintResult(result, "Tax deduction added.", t => $"Tax year: {t.TaxYear} - Interest amount: {t.InterestAmount:0.00} - Tax rate: {t.TaxRate:0.00}% - Tax amount: {t.TaxAmount:0.00} - Status: {t.Status}");
        return true;
    }

    private async Task<bool> EditTaxDeductionAsync()
    {
        ConsoleHelper.PrintHeader("Edit Tax Deduction");
        IReadOnlyList<TaxDeduction> taxDeductions = await _taxDeductionService.ListAsync();
        TaxDeduction? selected = MenuHelper.PickPaged(taxDeductions, t => $"{t.TaxYear} - {t.InterestAmount:0.00} - tax {t.TaxAmount:0.00} - {t.Status}", "tax deduction");
        if (selected is null)
        {
            return true;
        }

        string? taxYearText = MenuHelper.ReadOptionalText($"Tax year [{selected.TaxYear}]");
        if (int.TryParse(taxYearText, out int taxYear))
        {
            selected.TaxYear = taxYear;
        }

        selected.InterestAmount = MenuHelper.ReadDecimalOrDefault("Interest amount", selected.InterestAmount);
        selected.TaxRate = MenuHelper.ReadDecimalOrDefault("Tax rate (%)", selected.TaxRate);
        DateTime? deductedDate = MenuHelper.ReadOptionalDate($"Deducted date [{selected.DeductedDate:yyyy-MM-dd}]");
        if (deductedDate.HasValue)
        {
            selected.DeductedDate = deductedDate.Value;
        }

        Result<TaxDeduction> result = await _taxDeductionService.UpdateAsync(selected);
        PrintResult(result, "Tax deduction updated.", t => $"Tax year: {t.TaxYear} - Interest amount: {t.InterestAmount:0.00} - Tax rate: {t.TaxRate:0.00}% - Tax amount: {t.TaxAmount:0.00} - Status: {t.Status}");
        return true;
    }

    private async Task<bool> RefundTaxDeductionAsync()
    {
        ConsoleHelper.PrintHeader("Refund Tax Deduction");
        IReadOnlyList<TaxDeduction> taxDeductions = await _taxDeductionService.ListAsync();
        TaxDeduction? selected = MenuHelper.PickPaged(taxDeductions, t => $"{t.TaxYear} - {t.InterestAmount:0.00} - tax {t.TaxAmount:0.00} - {t.Status}", "tax deduction");
        if (selected is null)
        {
            return true;
        }

        Result<TaxDeduction> result = await _taxDeductionService.RefundAsync(selected.Id);
        PrintResult(result, "Tax deduction refunded.", t => $"Tax year: {t.TaxYear} - Interest amount: {t.InterestAmount:0.00} - Tax rate: {t.TaxRate:0.00}% - Tax amount: {t.TaxAmount:0.00} - Deducted date: {t.DeductedDate:yyyy-MM-dd} - Status: {t.Status}");
        return true;
    }

    internal Menu BuildComplaintEscalationsMenu()
    {
        return new Menu("Complaint Escalations", "Main > Statements & Compliance > Complaint Escalations", new List<MenuItem>
        {
            new("List complaint escalations (paged)", () => ShowListAsync("Complaint Escalations", () => _complaintEscalationService.ListAsync(), e => $"Level {e.FromLevel} -> {e.ToLevel} - {e.Reason} - {e.EscalatedDate:yyyy-MM-dd}")),
            new("Search complaint escalations", SearchComplaintEscalationAsync),
            new("Escalate complaint", EscalateComplaintAsync),
            new("View complaint escalation details", () => ViewEntityAsync("View Complaint Escalation", () => _complaintEscalationService.ListAsync(), e => $"Level {e.FromLevel} -> {e.ToLevel} - {e.Reason} - {e.EscalatedDate:yyyy-MM-dd}", "complaint escalation", e => { System.Console.WriteLine($"Complaint id: {e.ComplaintId}"); System.Console.WriteLine($"From level: {e.FromLevel}"); System.Console.WriteLine($"To level: {e.ToLevel}"); System.Console.WriteLine($"Reason: {e.Reason}"); System.Console.WriteLine($"Escalated date: {e.EscalatedDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Escalated by: {e.EscalatedBy}"); })),
            new("Edit complaint escalation", EditComplaintEscalationAsync),
            new("Delete complaint escalation", () => DeleteEntityAsync("Delete Complaint Escalation", () => _complaintEscalationService.ListAsync(), e => $"Level {e.FromLevel} -> {e.ToLevel} - {e.Reason} - {e.EscalatedDate:yyyy-MM-dd}", "complaint escalation", id => _complaintEscalationService.DeleteAsync(id), "ComplaintEscalation")),
            new("Restore complaint escalation", () => RestoreEntityAsync("Restore Complaint Escalation", id => _complaintEscalationService.RestoreAsync(id), "ComplaintEscalation")),
            new("List escalations by complaint", ListEscalationsByComplaintAsync),
            new("List overdue complaints (SLA)", ListOverdueComplaintsAsync)
        });
    }

    private async Task<bool> SearchComplaintEscalationAsync()
    {
        ConsoleHelper.PrintHeader("Search Complaint Escalations");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<ComplaintEscalation> escalations = await _complaintEscalationService.ListAsync();
        IReadOnlyList<ComplaintEscalation> filtered = escalations.Where(e => e.Reason.Contains(term, StringComparison.OrdinalIgnoreCase) || e.EscalatedBy.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(filtered, e => $"Level {e.FromLevel} -> {e.ToLevel} - {e.Reason} - {e.EscalatedDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> EscalateComplaintAsync()
    {
        ConsoleHelper.PrintHeader("Escalate Complaint");
        IReadOnlyList<CustomerComplaint> complaints = await _complaintService.ListAsync();
        CustomerComplaint? complaint = MenuHelper.PickPaged(complaints, c => $"{c.Subject} - level {c.EscalationLevel} - {c.Status}", "complaint");
        if (complaint is null)
        {
            return true;
        }

        string reason = MenuHelper.ReadRequiredText("Reason");
        string escalatedBy = MenuHelper.ReadRequiredText("Escalated by");
        Result<ComplaintEscalation> result = await _complaintEscalationService.EscalateAsync(complaint.Id, reason, escalatedBy);
        PrintResult(result, "Complaint escalated.", e => $"Complaint: {complaint.Subject} - Level: {e.FromLevel} -> {e.ToLevel} - Reason: {e.Reason} - Escalated by: {e.EscalatedBy} - Escalated date: {e.EscalatedDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> EditComplaintEscalationAsync()
    {
        ConsoleHelper.PrintHeader("Edit Complaint Escalation");
        IReadOnlyList<ComplaintEscalation> escalations = await _complaintEscalationService.ListAsync();
        ComplaintEscalation? selected = MenuHelper.PickPaged(escalations, e => $"Level {e.FromLevel} -> {e.ToLevel} - {e.Reason} - {e.EscalatedDate:yyyy-MM-dd}", "complaint escalation");
        if (selected is null)
        {
            return true;
        }

        string? reason = MenuHelper.ReadOptionalText($"Reason [{selected.Reason}]");
        if (!string.IsNullOrWhiteSpace(reason))
        {
            selected.Reason = reason;
        }

        string? escalatedBy = MenuHelper.ReadOptionalText($"Escalated by [{selected.EscalatedBy}]");
        if (!string.IsNullOrWhiteSpace(escalatedBy))
        {
            selected.EscalatedBy = escalatedBy;
        }

        Result<ComplaintEscalation> result = await _complaintEscalationService.UpdateAsync(selected);
        PrintResult(result, "Complaint escalation updated.", e => $"Level: {e.FromLevel} -> {e.ToLevel} - Reason: {e.Reason} - Escalated by: {e.EscalatedBy} - Escalated date: {e.EscalatedDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> ListEscalationsByComplaintAsync()
    {
        ConsoleHelper.PrintHeader("Escalations by Complaint");
        IReadOnlyList<CustomerComplaint> complaints = await _complaintService.ListAsync();
        CustomerComplaint? complaint = MenuHelper.PickPaged(complaints, c => $"{c.Subject} - level {c.EscalationLevel} - {c.Status}", "complaint");
        if (complaint is null)
        {
            return true;
        }

        IReadOnlyList<ComplaintEscalation> escalations = await _complaintEscalationService.ListByComplaintAsync(complaint.Id);
        MenuHelper.BrowsePaged(escalations, e => $"Level {e.FromLevel} -> {e.ToLevel} - {e.Reason} - {e.EscalatedDate:yyyy-MM-dd}", $"Escalations for {complaint.Subject}");
        return true;
    }

    private async Task<bool> ListOverdueComplaintsAsync()
    {
        ConsoleHelper.PrintHeader("Overdue Complaints (SLA)");
        IReadOnlyList<CustomerComplaint> complaints = await _complaintService.CheckSlaAsync();
        MenuHelper.BrowsePaged(complaints, c => $"{c.Subject} - SLA due {(c.SlaDueDate.HasValue ? c.SlaDueDate.Value.ToString("yyyy-MM-dd") : "-")} - {c.Status}", "Overdue complaints");
        return true;
    }

    internal Menu BuildDocumentExpiryAlertsMenu()
    {
        return new Menu("Document Expiry Alerts", "Main > Statements & Compliance > Document Expiry Alerts", new List<MenuItem>
        {
            new("List document expiry alerts (paged)", () => ShowListAsync("Document Expiry Alerts", () => _documentExpiryService.ListAsync(), a => $"{a.ExpiryDate:yyyy-MM-dd} - {a.Status} - {a.AlertDaysBefore} days before")),
            new("Search document expiry alerts", SearchDocumentExpiryAlertAsync),
            new("Add document expiry alert", AddDocumentExpiryAlertAsync),
            new("View document expiry alert details", () => ViewEntityAsync("View Document Expiry Alert", () => _documentExpiryService.ListAsync(), a => $"{a.ExpiryDate:yyyy-MM-dd} - {a.Status} - {a.AlertDaysBefore} days before", "document expiry alert", a => { System.Console.WriteLine($"Document id: {a.DocumentId}"); System.Console.WriteLine($"Expiry date: {a.ExpiryDate:yyyy-MM-dd}"); System.Console.WriteLine($"Alert days before: {a.AlertDaysBefore}"); System.Console.WriteLine($"Status: {a.Status}"); System.Console.WriteLine($"Notified date: {(a.NotifiedDate.HasValue ? a.NotifiedDate.Value.ToString("yyyy-MM-dd HH:mm") : "-")}"); })),
            new("Edit document expiry alert", EditDocumentExpiryAlertAsync),
            new("Delete document expiry alert", () => DeleteEntityAsync("Delete Document Expiry Alert", () => _documentExpiryService.ListAsync(), a => $"{a.ExpiryDate:yyyy-MM-dd} - {a.Status} - {a.AlertDaysBefore} days before", "document expiry alert", id => _documentExpiryService.DeleteAsync(id), "DocumentExpiryAlert")),
            new("Restore document expiry alert", () => RestoreEntityAsync("Restore Document Expiry Alert", id => _documentExpiryService.RestoreAsync(id), "DocumentExpiryAlert")),
            new("Check expiring documents", CheckExpiringDocumentsAsync),
            new("Mark alert as notified", MarkAlertNotifiedAsync)
        });
    }

    private async Task<bool> SearchDocumentExpiryAlertAsync()
    {
        ConsoleHelper.PrintHeader("Search Document Expiry Alerts");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<DocumentExpiryAlert> alerts = await _documentExpiryService.ListAsync();
        IReadOnlyList<DocumentExpiryAlert> filtered = alerts.Where(a => a.Status.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) || a.ExpiryDate.ToString("yyyy-MM-dd").Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(filtered, a => $"{a.ExpiryDate:yyyy-MM-dd} - {a.Status} - {a.AlertDaysBefore} days before", "Search results");
        return true;
    }

    private async Task<bool> AddDocumentExpiryAlertAsync()
    {
        ConsoleHelper.PrintHeader("Add Document Expiry Alert");
        IReadOnlyList<CustomerDocument> documents = await _documentService.ListAsync();
        CustomerDocument? document = MenuHelper.PickPaged(documents, d => $"{d.DocumentType} - {d.FilePath} - {d.Status}", "customer document");
        if (document is null)
        {
            return true;
        }

        DateTime expiryDate = MenuHelper.ReadDate("Expiry date");
        int alertDaysBefore = MenuHelper.ReadInt("Alert days before", 0);
        DocumentExpiryAlert alert = new()
        {
            DocumentId = document.Id,
            ExpiryDate = expiryDate,
            AlertDaysBefore = alertDaysBefore,
            Status = DocumentExpiryAlertStatus.Pending,
            NotifiedDate = null
        };
        Result<DocumentExpiryAlert> result = await _documentExpiryService.CreateAsync(alert);
        PrintResult(result, "Document expiry alert added.", a => $"Document type: {document.DocumentType} - Expiry date: {a.ExpiryDate:yyyy-MM-dd} - Alert days before: {a.AlertDaysBefore} - Status: {a.Status}");
        return true;
    }

    private async Task<bool> EditDocumentExpiryAlertAsync()
    {
        ConsoleHelper.PrintHeader("Edit Document Expiry Alert");
        IReadOnlyList<DocumentExpiryAlert> alerts = await _documentExpiryService.ListAsync();
        DocumentExpiryAlert? selected = MenuHelper.PickPaged(alerts, a => $"{a.ExpiryDate:yyyy-MM-dd} - {a.Status} - {a.AlertDaysBefore} days before", "document expiry alert");
        if (selected is null)
        {
            return true;
        }

        DateTime? expiryDate = MenuHelper.ReadOptionalDate($"Expiry date [{selected.ExpiryDate:yyyy-MM-dd}]");
        if (expiryDate.HasValue)
        {
            selected.ExpiryDate = expiryDate.Value;
        }

        string? alertDaysText = MenuHelper.ReadOptionalText($"Alert days before [{selected.AlertDaysBefore}]");
        if (int.TryParse(alertDaysText, out int alertDaysBefore) && alertDaysBefore >= 0)
        {
            selected.AlertDaysBefore = alertDaysBefore;
        }

        Result<DocumentExpiryAlert> result = await _documentExpiryService.UpdateAsync(selected);
        PrintResult(result, "Document expiry alert updated.", a => $"Expiry date: {a.ExpiryDate:yyyy-MM-dd} - Alert days before: {a.AlertDaysBefore} - Status: {a.Status}");
        return true;
    }

    private async Task<bool> CheckExpiringDocumentsAsync()
    {
        ConsoleHelper.PrintHeader("Check Expiring Documents");
        int days = MenuHelper.ReadInt("Days ahead", 0);
        int created = await _documentExpiryService.CheckExpiringAsync(days);
        ConsoleHelper.PrintSuccess($"{created} expiry alerts created.");
        return true;
    }

    private async Task<bool> MarkAlertNotifiedAsync()
    {
        ConsoleHelper.PrintHeader("Mark Alert as Notified");
        IReadOnlyList<DocumentExpiryAlert> alerts = await _documentExpiryService.ListAsync();
        DocumentExpiryAlert? selected = MenuHelper.PickPaged(alerts, a => $"{a.ExpiryDate:yyyy-MM-dd} - {a.Status} - {a.AlertDaysBefore} days before", "document expiry alert");
        if (selected is null)
        {
            return true;
        }

        Result<DocumentExpiryAlert> result = await _documentExpiryService.MarkNotifiedAsync(selected.Id);
        PrintResult(result, "Alert marked as notified.", a => $"Expiry date: {a.ExpiryDate:yyyy-MM-dd} - Alert days before: {a.AlertDaysBefore} - Status: {a.Status} - Notified date: {(a.NotifiedDate.HasValue ? a.NotifiedDate.Value.ToString("yyyy-MM-dd HH:mm") : "-")}");
        return true;
    }
}
