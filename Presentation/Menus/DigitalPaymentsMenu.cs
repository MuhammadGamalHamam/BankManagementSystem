using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class DigitalPaymentsMenu : SectionMenuBase
{
    private readonly ICustomerService _customerService;
    private readonly IAccountService _accountService;
    private readonly IEmployeeService _employeeService;
    private readonly IBranchService _branchService;
    private readonly IInstantPaymentService _instantPaymentService;
    private readonly IPaymentLinkService _paymentLinkService;
    private readonly IMerchantMandateService _merchantMandateService;
    private readonly IBulkPayrollService _bulkPayrollService;
    private readonly IEWalletService _eWalletService;
    private readonly ICardlessWithdrawalService _cardlessWithdrawalService;

    public DigitalPaymentsMenu(IAuditService auditService,
        ICustomerService customerService,
        IAccountService accountService,
        IEmployeeService employeeService,
        IBranchService branchService,
        IInstantPaymentService instantPaymentService,
        IPaymentLinkService paymentLinkService,
        IMerchantMandateService merchantMandateService,
        IBulkPayrollService bulkPayrollService,
        IEWalletService eWalletService,
        ICardlessWithdrawalService cardlessWithdrawalService) : base(auditService)
    {
        _customerService = customerService;
        _accountService = accountService;
        _employeeService = employeeService;
        _branchService = branchService;
        _instantPaymentService = instantPaymentService;
        _paymentLinkService = paymentLinkService;
        _merchantMandateService = merchantMandateService;
        _bulkPayrollService = bulkPayrollService;
        _eWalletService = eWalletService;
        _cardlessWithdrawalService = cardlessWithdrawalService;
    }

    internal Menu BuildDigitalPaymentsMenu()
    {
        return new Menu("Digital Payments", "Main > Digital Payments", new List<MenuItem>
        {
            new("Instant payments", () => RunSubmenuAsync(BuildInstantPaymentsMenu())),
            new("Payment links", () => RunSubmenuAsync(BuildPaymentLinksMenu())),
            new("Merchant debit mandates", () => RunSubmenuAsync(BuildMerchantMandatesMenu())),
            new("Bulk payroll", () => RunSubmenuAsync(BuildBulkPayrollMenu())),
            new("E-wallets", () => RunSubmenuAsync(BuildEWalletsMenu())),
            new("Cardless withdrawals", () => RunSubmenuAsync(BuildCardlessWithdrawalsMenu()))
        });
    }

    internal Menu BuildInstantPaymentsMenu()
    {
        return new Menu("Instant Payments", "Main > Digital Payments > Instant Payments", new List<MenuItem>
        {
            new("List instant payments (paged)", () => ShowListAsync("Instant Payments", () => _instantPaymentService.ListAsync(), p => $"{p.Reference} - {p.Amount:0.00} - fee {p.Fee:0.00} - {p.Status} - {p.PaymentDate:yyyy-MM-dd}")),
            new("Search instant payments", SearchInstantPaymentAsync),
            new("Add instant payment", AddInstantPaymentAsync),
            new("View instant payment details", () => ViewEntityAsync("View Instant Payment", () => _instantPaymentService.ListAsync(), p => $"{p.Reference} - {p.Amount:0.00} - fee {p.Fee:0.00} - {p.Status} - {p.PaymentDate:yyyy-MM-dd}", "instant payment", p => { System.Console.WriteLine($"Reference: {p.Reference}"); System.Console.WriteLine($"Amount: {p.Amount:0.00}"); System.Console.WriteLine($"Fee: {p.Fee:0.00}"); System.Console.WriteLine($"Status: {p.Status}"); System.Console.WriteLine($"Payment date: {p.PaymentDate:yyyy-MM-dd HH:mm}"); })),
            new("Edit instant payment", EditInstantPaymentAsync),
            new("Execute instant payment", ExecuteInstantPaymentAsync),
            new("Delete instant payment", () => DeleteEntityAsync("Delete Instant Payment", () => _instantPaymentService.ListAsync(), p => $"{p.Reference} - {p.Amount:0.00} - fee {p.Fee:0.00} - {p.Status} - {p.PaymentDate:yyyy-MM-dd}", "instant payment", id => _instantPaymentService.DeleteAsync(id), "InstantPayment")),
            new("Restore instant payment", () => RestoreEntityAsync("Restore Instant Payment", id => _instantPaymentService.RestoreAsync(id), "InstantPayment"))
        });
    }

    private async Task<bool> SearchInstantPaymentAsync()
    {
        ConsoleHelper.PrintHeader("Search Instant Payments");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<InstantPayment> payments = await _instantPaymentService.SearchAsync(term);
        MenuHelper.BrowsePaged(payments, p => $"{p.Reference} - {p.Amount:0.00} - fee {p.Fee:0.00} - {p.Status} - {p.PaymentDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddInstantPaymentAsync()
    {
        ConsoleHelper.PrintHeader("Add Instant Payment");
        Account? sender = await PickAccountAsync(_accountService);
        if (sender is null)
        {
            return true;
        }

        Account? receiver = await PickAccountAsync(_accountService);
        if (receiver is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        string? reference = MenuHelper.ReadOptionalText("Reference (leave empty for auto)");
        if (string.IsNullOrWhiteSpace(reference))
        {
            reference = "IP-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        }

        InstantPayment payment = new()
        {
            FromAccountId = sender.Id,
            ToAccountId = receiver.Id,
            Amount = amount,
            Reference = reference,
            Status = InstantPaymentStatus.Pending,
            PaymentDate = DateTime.UtcNow
        };
        Result<InstantPayment> result = await _instantPaymentService.CreateAsync(payment);
        PrintResult(result, "Instant payment added.", p => $"Reference: {p.Reference} - Amount: {p.Amount:0.00} - Fee: {p.Fee:0.00} - Status: {p.Status} - Payment date: {p.PaymentDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> EditInstantPaymentAsync()
    {
        ConsoleHelper.PrintHeader("Edit Instant Payment");
        IReadOnlyList<InstantPayment> payments = await _instantPaymentService.ListAsync();
        InstantPayment? selected = MenuHelper.PickPaged(payments, p => $"{p.Reference} - {p.Amount:0.00} - fee {p.Fee:0.00} - {p.Status} - {p.PaymentDate:yyyy-MM-dd}", "instant payment");
        if (selected is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimalOrDefault("Amount", selected.Amount);
        selected.Amount = amount;
        string? reference = MenuHelper.ReadOptionalText($"Reference [{selected.Reference}]");
        if (!string.IsNullOrWhiteSpace(reference))
        {
            selected.Reference = reference;
        }

        Result<InstantPayment> result = await _instantPaymentService.UpdateAsync(selected);
        PrintResult(result, "Instant payment updated.", p => $"Reference: {p.Reference} - Amount: {p.Amount:0.00} - Fee: {p.Fee:0.00} - Status: {p.Status} - Payment date: {p.PaymentDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> ExecuteInstantPaymentAsync()
    {
        ConsoleHelper.PrintHeader("Execute Instant Payment");
        IReadOnlyList<InstantPayment> payments = await _instantPaymentService.ListAsync();
        InstantPayment? selected = MenuHelper.PickPaged(payments, p => $"{p.Reference} - {p.Amount:0.00} - fee {p.Fee:0.00} - {p.Status} - {p.PaymentDate:yyyy-MM-dd}", "instant payment");
        if (selected is null)
        {
            return true;
        }

        Result<InstantPayment> result = await _instantPaymentService.ExecuteAsync(selected.Id);
        PrintResult(result, "Instant payment executed.", p => $"Reference: {p.Reference} - Amount: {p.Amount:0.00} - Fee: {p.Fee:0.00} - Status: {p.Status} - Payment date: {p.PaymentDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    internal Menu BuildPaymentLinksMenu()
    {
        return new Menu("Payment Links", "Main > Digital Payments > Payment Links", new List<MenuItem>
        {
            new("List payment links (paged)", () => ShowListAsync("Payment Links", () => _paymentLinkService.ListAsync(), l => $"{l.LinkCode} - {l.Title} - {l.Amount:0.00} - {l.Status} - expires {l.ExpiryDate:yyyy-MM-dd}")),
            new("Search payment links", SearchPaymentLinkAsync),
            new("Add payment link", AddPaymentLinkAsync),
            new("View payment link details", () => ViewEntityAsync("View Payment Link", () => _paymentLinkService.ListAsync(), l => $"{l.LinkCode} - {l.Title} - {l.Amount:0.00} - {l.Status} - expires {l.ExpiryDate:yyyy-MM-dd}", "payment link", l => { System.Console.WriteLine($"Title: {l.Title}"); System.Console.WriteLine($"Link code: {l.LinkCode}"); System.Console.WriteLine($"Amount: {l.Amount:0.00}"); System.Console.WriteLine($"Status: {l.Status}"); System.Console.WriteLine($"Expiry date: {l.ExpiryDate:yyyy-MM-dd}"); System.Console.WriteLine($"Paid date: {(l.PaidDate is null ? "-" : l.PaidDate.Value.ToString("yyyy-MM-dd HH:mm"))}"); })),
            new("Edit payment link", EditPaymentLinkAsync),
            new("Pay payment link", PayPaymentLinkAsync),
            new("Expire due payment links", ExpireDuePaymentLinksAsync),
            new("Delete payment link", () => DeleteEntityAsync("Delete Payment Link", () => _paymentLinkService.ListAsync(), l => $"{l.LinkCode} - {l.Title} - {l.Amount:0.00} - {l.Status} - expires {l.ExpiryDate:yyyy-MM-dd}", "payment link", id => _paymentLinkService.DeleteAsync(id), "PaymentLink")),
            new("Restore payment link", () => RestoreEntityAsync("Restore Payment Link", id => _paymentLinkService.RestoreAsync(id), "PaymentLink"))
        });
    }

    private async Task<bool> SearchPaymentLinkAsync()
    {
        ConsoleHelper.PrintHeader("Search Payment Links");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<PaymentLink> links = await _paymentLinkService.SearchAsync(term);
        MenuHelper.BrowsePaged(links, l => $"{l.LinkCode} - {l.Title} - {l.Amount:0.00} - {l.Status} - expires {l.ExpiryDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddPaymentLinkAsync()
    {
        ConsoleHelper.PrintHeader("Add Payment Link");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        string title = MenuHelper.ReadRequiredText("Title");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        string? linkCode = MenuHelper.ReadOptionalText("Link code (leave empty for auto)");
        if (string.IsNullOrWhiteSpace(linkCode))
        {
            linkCode = "PL-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        }

        DateTime expiryDate = MenuHelper.ReadDate("Expiry date");
        PaymentLink link = new()
        {
            AccountId = account.Id,
            Amount = amount,
            Title = title,
            LinkCode = linkCode,
            ExpiryDate = expiryDate,
            Status = PaymentLinkStatus.Active
        };
        Result<PaymentLink> result = await _paymentLinkService.CreateAsync(link);
        PrintResult(result, "Payment link added.", l => $"Link code: {l.LinkCode} - Title: {l.Title} - Amount: {l.Amount:0.00} - Status: {l.Status} - Expires: {l.ExpiryDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> EditPaymentLinkAsync()
    {
        ConsoleHelper.PrintHeader("Edit Payment Link");
        IReadOnlyList<PaymentLink> links = await _paymentLinkService.ListAsync();
        PaymentLink? selected = MenuHelper.PickPaged(links, l => $"{l.LinkCode} - {l.Title} - {l.Amount:0.00} - {l.Status} - expires {l.ExpiryDate:yyyy-MM-dd}", "payment link");
        if (selected is null)
        {
            return true;
        }

        string? title = MenuHelper.ReadOptionalText($"Title [{selected.Title}]");
        if (!string.IsNullOrWhiteSpace(title))
        {
            selected.Title = title;
        }

        decimal amount = MenuHelper.ReadDecimalOrDefault("Amount", selected.Amount);
        selected.Amount = amount;
        DateTime expiryDate = MenuHelper.ReadDate("Expiry date");
        selected.ExpiryDate = expiryDate;
        Result<PaymentLink> result = await _paymentLinkService.UpdateAsync(selected);
        PrintResult(result, "Payment link updated.", l => $"Link code: {l.LinkCode} - Title: {l.Title} - Amount: {l.Amount:0.00} - Status: {l.Status} - Expires: {l.ExpiryDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> PayPaymentLinkAsync()
    {
        ConsoleHelper.PrintHeader("Pay Payment Link");
        string linkCode = MenuHelper.ReadRequiredText("Link code");
        Result<PaymentLink> result = await _paymentLinkService.PayAsync(linkCode);
        PrintResult(result, "Payment link paid.", l => $"Link code: {l.LinkCode} - Title: {l.Title} - Amount: {l.Amount:0.00} - Status: {l.Status} - Paid date: {(l.PaidDate is null ? "-" : l.PaidDate.Value.ToString("yyyy-MM-dd HH:mm"))}");
        return true;
    }

    private async Task<bool> ExpireDuePaymentLinksAsync()
    {
        ConsoleHelper.PrintHeader("Expire Due Payment Links");
        int count = await _paymentLinkService.ExpireDueAsync();
        if (count == 0)
        {
            ConsoleHelper.PrintSuccess("No payment links were due to expire.");
        }
        else
        {
            ConsoleHelper.PrintSuccess($"Expired payment links: {count}.");
        }
        return true;
    }

    internal Menu BuildMerchantMandatesMenu()
    {
        return new Menu("Merchant Debit Mandates", "Main > Digital Payments > Merchant Debit Mandates", new List<MenuItem>
        {
            new("List merchant mandates (paged)", () => ShowListAsync("Merchant Debit Mandates", () => _merchantMandateService.ListAsync(), m => $"{m.MerchantName} - max {m.MaxAmount:0.00} - {m.Status} - next {m.NextDebitDate:yyyy-MM-dd}")),
            new("Search merchant mandates", SearchMerchantMandateAsync),
            new("Add merchant mandate", AddMerchantMandateAsync),
            new("View merchant mandate details", () => ViewEntityAsync("View Merchant Mandate", () => _merchantMandateService.ListAsync(), m => $"{m.MerchantName} - max {m.MaxAmount:0.00} - {m.Status} - next {m.NextDebitDate:yyyy-MM-dd}", "merchant mandate", m => { System.Console.WriteLine($"Merchant: {m.MerchantName}"); System.Console.WriteLine($"Max amount: {m.MaxAmount:0.00}"); System.Console.WriteLine($"Frequency: {m.Frequency}"); System.Console.WriteLine($"Next debit date: {m.NextDebitDate:yyyy-MM-dd}"); System.Console.WriteLine($"Status: {m.Status}"); })),
            new("Edit merchant mandate", EditMerchantMandateAsync),
            new("Execute due mandates", ExecuteDueMandatesAsync),
            new("Delete merchant mandate", () => DeleteEntityAsync("Delete Merchant Mandate", () => _merchantMandateService.ListAsync(), m => $"{m.MerchantName} - max {m.MaxAmount:0.00} - {m.Status} - next {m.NextDebitDate:yyyy-MM-dd}", "merchant mandate", id => _merchantMandateService.DeleteAsync(id), "MerchantDebitMandate")),
            new("Restore merchant mandate", () => RestoreEntityAsync("Restore Merchant Mandate", id => _merchantMandateService.RestoreAsync(id), "MerchantDebitMandate"))
        });
    }

    private async Task<bool> SearchMerchantMandateAsync()
    {
        ConsoleHelper.PrintHeader("Search Merchant Mandates");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<MerchantDebitMandate> mandates = await _merchantMandateService.SearchAsync(term);
        MenuHelper.BrowsePaged(mandates, m => $"{m.MerchantName} - max {m.MaxAmount:0.00} - {m.Status} - next {m.NextDebitDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddMerchantMandateAsync()
    {
        ConsoleHelper.PrintHeader("Add Merchant Mandate");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (customer is null)
        {
            return true;
        }

        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        string merchantName = MenuHelper.ReadRequiredText("Merchant name");
        decimal maxAmount = MenuHelper.ReadDecimal("Max amount");
        int frequency = MenuHelper.ReadInt("Frequency");
        DateTime nextDebitDate = MenuHelper.ReadDate("Next debit date");
        MerchantDebitMandate mandate = new()
        {
            CustomerId = customer.Id,
            AccountId = account.Id,
            MerchantName = merchantName,
            MaxAmount = maxAmount,
            Frequency = frequency,
            NextDebitDate = nextDebitDate,
            Status = MerchantMandateStatus.Active
        };
        Result<MerchantDebitMandate> result = await _merchantMandateService.CreateAsync(mandate);
        PrintResult(result, "Merchant mandate added.", m => $"Merchant: {m.MerchantName} - Max amount: {m.MaxAmount:0.00} - Frequency: {m.Frequency} - Next debit date: {m.NextDebitDate:yyyy-MM-dd} - Status: {m.Status}");
        return true;
    }

    private async Task<bool> EditMerchantMandateAsync()
    {
        ConsoleHelper.PrintHeader("Edit Merchant Mandate");
        IReadOnlyList<MerchantDebitMandate> mandates = await _merchantMandateService.ListAsync();
        MerchantDebitMandate? selected = MenuHelper.PickPaged(mandates, m => $"{m.MerchantName} - max {m.MaxAmount:0.00} - {m.Status} - next {m.NextDebitDate:yyyy-MM-dd}", "merchant mandate");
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
        int frequency = MenuHelper.ReadInt("Frequency", 1, int.MaxValue);
        selected.Frequency = frequency;
        DateTime nextDebitDate = MenuHelper.ReadDate("Next debit date");
        selected.NextDebitDate = nextDebitDate;
        MerchantMandateStatus status = MenuHelper.ReadEnum<MerchantMandateStatus>("Status");
        selected.Status = status;
        Result<MerchantDebitMandate> result = await _merchantMandateService.UpdateAsync(selected);
        PrintResult(result, "Merchant mandate updated.", m => $"Merchant: {m.MerchantName} - Max amount: {m.MaxAmount:0.00} - Frequency: {m.Frequency} - Next debit date: {m.NextDebitDate:yyyy-MM-dd} - Status: {m.Status}");
        return true;
    }

    private async Task<bool> ExecuteDueMandatesAsync()
    {
        ConsoleHelper.PrintHeader("Execute Due Mandates");
        int count = await _merchantMandateService.ExecuteDueAsync();
        if (count == 0)
        {
            ConsoleHelper.PrintSuccess("No mandates were due to execute.");
        }
        else
        {
            ConsoleHelper.PrintSuccess($"Executed mandates: {count}.");
        }
        return true;
    }

    internal Menu BuildBulkPayrollMenu()
    {
        return new Menu("Bulk Payroll", "Main > Digital Payments > Bulk Payroll", new List<MenuItem>
        {
            new("List payroll batches (paged)", () => ShowListAsync("Payroll Batches", () => _bulkPayrollService.ListAsync(), b => $"{b.CompanyName} - total {b.TotalAmount:0.00} - {b.EmployeeCount} employees - {b.Status} - pay {b.PayDate:yyyy-MM-dd}")),
            new("Search payroll batches", SearchBulkPayrollBatchAsync),
            new("Add payroll batch", AddBulkPayrollBatchAsync),
            new("View payroll batch details", () => ViewEntityAsync("View Payroll Batch", () => _bulkPayrollService.ListAsync(), b => $"{b.CompanyName} - total {b.TotalAmount:0.00} - {b.EmployeeCount} employees - {b.Status} - pay {b.PayDate:yyyy-MM-dd}", "payroll batch", b => { System.Console.WriteLine($"Company: {b.CompanyName}"); System.Console.WriteLine($"Total amount: {b.TotalAmount:0.00}"); System.Console.WriteLine($"Employee count: {b.EmployeeCount}"); System.Console.WriteLine($"Pay date: {b.PayDate:yyyy-MM-dd}"); System.Console.WriteLine($"Status: {b.Status}"); })),
            new("Edit payroll batch", EditBulkPayrollBatchAsync),
            new("Process payroll batch", ProcessBulkPayrollBatchAsync),
            new("View batch items", ViewBulkPayrollItemsAsync),
            new("Add payroll item", AddBulkPayrollItemAsync),
            new("Delete payroll item", DeleteBulkPayrollItemAsync),
            new("Delete payroll batch", () => DeleteEntityAsync("Delete Payroll Batch", () => _bulkPayrollService.ListAsync(), b => $"{b.CompanyName} - total {b.TotalAmount:0.00} - {b.EmployeeCount} employees - {b.Status} - pay {b.PayDate:yyyy-MM-dd}", "payroll batch", id => _bulkPayrollService.DeleteAsync(id), "BulkPayrollBatch")),
            new("Restore payroll batch", () => RestoreEntityAsync("Restore Payroll Batch", id => _bulkPayrollService.RestoreAsync(id), "BulkPayrollBatch"))
        });
    }

    private async Task<bool> SearchBulkPayrollBatchAsync()
    {
        ConsoleHelper.PrintHeader("Search Payroll Batches");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<BulkPayrollBatch> batches = await _bulkPayrollService.SearchAsync(term);
        MenuHelper.BrowsePaged(batches, b => $"{b.CompanyName} - total {b.TotalAmount:0.00} - {b.EmployeeCount} employees - {b.Status} - pay {b.PayDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddBulkPayrollBatchAsync()
    {
        ConsoleHelper.PrintHeader("Add Payroll Batch");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? branch = MenuHelper.PickPaged(branches, b => $"{b.Name} - {b.City}", "branch");
        if (branch is null)
        {
            return true;
        }

        string companyName = MenuHelper.ReadRequiredText("Company name");
        decimal totalAmount = MenuHelper.ReadDecimal("Total amount");
        int employeeCount = MenuHelper.ReadInt("Employee count", 0, int.MaxValue);
        DateTime payDate = MenuHelper.ReadDate("Pay date");
        BulkPayrollBatch batch = new()
        {
            BranchId = branch.Id,
            CompanyName = companyName,
            TotalAmount = totalAmount,
            EmployeeCount = employeeCount,
            PayDate = payDate,
            Status = BulkPayrollStatus.Pending
        };
        Result<BulkPayrollBatch> result = await _bulkPayrollService.CreateAsync(batch);
        PrintResult(result, "Payroll batch added.", b => $"Company: {b.CompanyName} - Total amount: {b.TotalAmount:0.00} - Employees: {b.EmployeeCount} - Pay date: {b.PayDate:yyyy-MM-dd} - Status: {b.Status}");
        return true;
    }

    private async Task<bool> EditBulkPayrollBatchAsync()
    {
        ConsoleHelper.PrintHeader("Edit Payroll Batch");
        IReadOnlyList<BulkPayrollBatch> batches = await _bulkPayrollService.ListAsync();
        BulkPayrollBatch? selected = MenuHelper.PickPaged(batches, b => $"{b.CompanyName} - total {b.TotalAmount:0.00} - {b.EmployeeCount} employees - {b.Status} - pay {b.PayDate:yyyy-MM-dd}", "payroll batch");
        if (selected is null)
        {
            return true;
        }

        string? companyName = MenuHelper.ReadOptionalText($"Company name [{selected.CompanyName}]");
        if (!string.IsNullOrWhiteSpace(companyName))
        {
            selected.CompanyName = companyName;
        }

        decimal totalAmount = MenuHelper.ReadDecimalOrDefault("Total amount", selected.TotalAmount);
        selected.TotalAmount = totalAmount;
        int employeeCount = MenuHelper.ReadInt("Employee count", 0, int.MaxValue);
        selected.EmployeeCount = employeeCount;
        DateTime payDate = MenuHelper.ReadDate("Pay date");
        selected.PayDate = payDate;
        Result<BulkPayrollBatch> result = await _bulkPayrollService.UpdateAsync(selected);
        PrintResult(result, "Payroll batch updated.", b => $"Company: {b.CompanyName} - Total amount: {b.TotalAmount:0.00} - Employees: {b.EmployeeCount} - Pay date: {b.PayDate:yyyy-MM-dd} - Status: {b.Status}");
        return true;
    }

    private async Task<bool> ProcessBulkPayrollBatchAsync()
    {
        ConsoleHelper.PrintHeader("Process Payroll Batch");
        IReadOnlyList<BulkPayrollBatch> batches = await _bulkPayrollService.ListAsync();
        BulkPayrollBatch? selected = MenuHelper.PickPaged(batches, b => $"{b.CompanyName} - total {b.TotalAmount:0.00} - {b.EmployeeCount} employees - {b.Status} - pay {b.PayDate:yyyy-MM-dd}", "payroll batch");
        if (selected is null)
        {
            return true;
        }

        Result<BulkPayrollBatch> result = await _bulkPayrollService.ProcessAsync(selected.Id);
        int paidCount = 0;
        int failedCount = 0;
        decimal totalPaid = 0m;
        if (result.IsSuccess)
        {
            IReadOnlyList<BulkPayrollItem> processedItems = await _bulkPayrollService.ListItemsAsync(selected.Id);
            paidCount = processedItems.Count(i => i.Status == BulkPayrollItemStatus.Paid);
            totalPaid = processedItems.Where(i => i.Status == BulkPayrollItemStatus.Paid).Sum(i => i.Amount);
            failedCount = processedItems.Count(i => i.Status == BulkPayrollItemStatus.Failed);
        }

        PrintResult(result, "Payroll batch processed.", b => $"Company: {b.CompanyName} - Total amount: {b.TotalAmount:0.00} - Paid items: {paidCount} - Failed items: {failedCount} - Total paid: {totalPaid:0.00} - Status: {b.Status}");
        return true;
    }

    private async Task<bool> ViewBulkPayrollItemsAsync()
    {
        ConsoleHelper.PrintHeader("Payroll Batch Items");
        IReadOnlyList<BulkPayrollBatch> batches = await _bulkPayrollService.ListAsync();
        BulkPayrollBatch? selected = MenuHelper.PickPaged(batches, b => $"{b.CompanyName} - total {b.TotalAmount:0.00} - {b.EmployeeCount} employees - {b.Status} - pay {b.PayDate:yyyy-MM-dd}", "payroll batch");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<BulkPayrollItem> items = await _bulkPayrollService.ListItemsAsync(selected.Id);
        MenuHelper.BrowsePaged(items, i => $"{i.Amount:0.00} - {i.Status} - {(i.FailureReason ?? "-")}", "Batch items");
        return true;
    }

    private async Task<bool> AddBulkPayrollItemAsync()
    {
        ConsoleHelper.PrintHeader("Add Payroll Item");
        IReadOnlyList<BulkPayrollBatch> batches = await _bulkPayrollService.ListAsync();
        BulkPayrollBatch? batch = MenuHelper.PickPaged(batches, b => $"{b.CompanyName} - total {b.TotalAmount:0.00} - {b.EmployeeCount} employees - {b.Status} - pay {b.PayDate:yyyy-MM-dd}", "payroll batch");
        if (batch is null)
        {
            return true;
        }

        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        bool assignEmployee = MenuHelper.Confirm("Assign an employee to this item? (Answering no creates the item without an employee)");
        Guid? employeeId = null;
        string? employeeName = null;
        if (assignEmployee)
        {
            IReadOnlyList<Employee> employees = await _employeeService.ListAsync();
            Employee? employee = MenuHelper.PickPaged(employees, e => $"{e.FullName} - {e.JobTitle}", "employee");
            if (employee is null)
            {
                return true;
            }

            employeeId = employee.Id;
            employeeName = employee.FullName;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        BulkPayrollItem item = new()
        {
            BatchId = batch.Id,
            EmployeeId = employeeId,
            AccountId = account.Id,
            Amount = amount,
            Status = BulkPayrollItemStatus.Pending
        };
        Result<BulkPayrollItem> result = await _bulkPayrollService.CreateItemAsync(item);
        PrintResult(result, "Payroll item added.", i => $"Batch: {batch.CompanyName} - Amount: {i.Amount:0.00} - Employee: {employeeName ?? "none"} - Account: {account.AccountNumber.Value} - Status: {i.Status}");
        return true;
    }

    private async Task<bool> DeleteBulkPayrollItemAsync()
    {
        ConsoleHelper.PrintHeader("Delete Payroll Item");
        IReadOnlyList<BulkPayrollBatch> batches = await _bulkPayrollService.ListAsync();
        BulkPayrollBatch? batch = MenuHelper.PickPaged(batches, b => $"{b.CompanyName} - total {b.TotalAmount:0.00} - {b.EmployeeCount} employees - {b.Status} - pay {b.PayDate:yyyy-MM-dd}", "payroll batch");
        if (batch is null)
        {
            return true;
        }

        IReadOnlyList<BulkPayrollItem> items = await _bulkPayrollService.ListItemsAsync(batch.Id);
        BulkPayrollItem? selected = MenuHelper.PickPaged(items, i => $"{i.Amount:0.00} - {i.Status} - {(i.FailureReason ?? "-")}", "payroll item");
        if (selected is null)
        {
            return true;
        }

        string employeeName = "none";
        if (selected.EmployeeId is not null)
        {
            Result<Employee> employeeResult = await _employeeService.GetAsync(selected.EmployeeId.Value);
            employeeName = employeeResult.IsSuccess && employeeResult.Value is not null ? employeeResult.Value.FullName : "unknown";
        }

        Result<Account> accountResult = await _accountService.GetAsync(selected.AccountId);
        string accountNumber = accountResult.IsSuccess && accountResult.Value is not null ? accountResult.Value.AccountNumber.Value : "unknown";
        string failurePart = string.IsNullOrWhiteSpace(selected.FailureReason) ? string.Empty : $" - Failure reason: {selected.FailureReason}";
        if (!MenuHelper.Confirm($"Delete payroll item from batch {batch.CompanyName} - Employee: {employeeName} - Account: {accountNumber} - Amount: {selected.Amount:0.00} - Status: {selected.Status}{failurePart}?"))
        {
            System.Console.WriteLine("Cancelled.");
            return true;
        }

        Result result = await _bulkPayrollService.DeleteItemAsync(selected.Id);
        PrintResult(result, "Payroll item deleted.", $"Batch: {batch.CompanyName} - Amount: {selected.Amount:0.00} - Employee: {employeeName} - Account: {accountNumber} - Status: {selected.Status}{failurePart}");
        return true;
    }

    internal Menu BuildEWalletsMenu()
    {
        return new Menu("E-Wallets", "Main > Digital Payments > E-Wallets", new List<MenuItem>
        {
            new("List e-wallets (paged)", () => ShowListAsync("E-Wallets", () => _eWalletService.ListAsync(), w => $"{w.WalletNumber} - balance {w.Balance.Amount:0.00} - limit {w.DailyLimit:0.00} - {w.Status}")),
            new("Search e-wallets", SearchEWalletAsync),
            new("Add e-wallet", AddEWalletAsync),
            new("View e-wallet details", () => ViewEntityAsync("View E-Wallet", () => _eWalletService.ListAsync(), w => $"{w.WalletNumber} - balance {w.Balance.Amount:0.00} - limit {w.DailyLimit:0.00} - {w.Status}", "e-wallet", w => { System.Console.WriteLine($"Wallet number: {w.WalletNumber}"); System.Console.WriteLine($"Balance: {w.Balance.Amount:0.00}"); System.Console.WriteLine($"Daily limit: {w.DailyLimit:0.00}"); System.Console.WriteLine($"Status: {w.Status}"); })),
            new("Edit e-wallet", EditEWalletAsync),
            new("Top up e-wallet", TopUpEWalletAsync),
            new("Pay from e-wallet", PayFromEWalletAsync),
            new("View wallet transactions", ViewEWalletTransactionsAsync),
            new("Delete e-wallet", () => DeleteEntityAsync("Delete E-Wallet", () => _eWalletService.ListAsync(), w => $"{w.WalletNumber} - balance {w.Balance.Amount:0.00} - limit {w.DailyLimit:0.00} - {w.Status}", "e-wallet", id => _eWalletService.DeleteAsync(id), "EWallet")),
            new("Restore e-wallet", () => RestoreEntityAsync("Restore E-Wallet", id => _eWalletService.RestoreAsync(id), "EWallet"))
        });
    }

    private async Task<bool> SearchEWalletAsync()
    {
        ConsoleHelper.PrintHeader("Search E-Wallets");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<EWallet> wallets = await _eWalletService.SearchAsync(term);
        MenuHelper.BrowsePaged(wallets, w => $"{w.WalletNumber} - balance {w.Balance.Amount:0.00} - limit {w.DailyLimit:0.00} - {w.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddEWalletAsync()
    {
        ConsoleHelper.PrintHeader("Add E-Wallet");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (customer is null)
        {
            return true;
        }

        string? walletNumber = MenuHelper.ReadOptionalText("Wallet number (leave empty for auto)");
        if (string.IsNullOrWhiteSpace(walletNumber))
        {
            walletNumber = "WLT-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        }

        decimal dailyLimit = MenuHelper.ReadDecimal("Daily limit");
        EWallet wallet = new(Guid.NewGuid(), customer.Id, walletNumber, new Money(0m, "EGP"), dailyLimit, EWalletStatus.Active);
        Result<EWallet> result = await _eWalletService.CreateAsync(wallet);
        PrintResult(result, "E-wallet added.", w => $"Wallet number: {w.WalletNumber} - Balance: {w.Balance.Amount:0.00} - Daily limit: {w.DailyLimit:0.00} - Status: {w.Status}");
        return true;
    }

    private async Task<bool> EditEWalletAsync()
    {
        ConsoleHelper.PrintHeader("Edit E-Wallet");
        IReadOnlyList<EWallet> wallets = await _eWalletService.ListAsync();
        EWallet? selected = MenuHelper.PickPaged(wallets, w => $"{w.WalletNumber} - balance {w.Balance.Amount:0.00} - limit {w.DailyLimit:0.00} - {w.Status}", "e-wallet");
        if (selected is null)
        {
            return true;
        }

        decimal dailyLimit = MenuHelper.ReadDecimalOrDefault("Daily limit", selected.DailyLimit);
        selected.DailyLimit = dailyLimit;
        EWalletStatus status = MenuHelper.ReadEnum<EWalletStatus>("Status");
        selected.Status = status;
        Result<EWallet> result = await _eWalletService.UpdateAsync(selected);
        PrintResult(result, "E-wallet updated.", w => $"Wallet number: {w.WalletNumber} - Balance: {w.Balance.Amount:0.00} - Daily limit: {w.DailyLimit:0.00} - Status: {w.Status}");
        return true;
    }

    private async Task<bool> TopUpEWalletAsync()
    {
        ConsoleHelper.PrintHeader("Top Up E-Wallet");
        IReadOnlyList<EWallet> wallets = await _eWalletService.ListAsync();
        EWallet? selected = MenuHelper.PickPaged(wallets, w => $"{w.WalletNumber} - balance {w.Balance.Amount:0.00} - limit {w.DailyLimit:0.00} - {w.Status}", "e-wallet");
        if (selected is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        Result<EWallet> result = await _eWalletService.TopUpAsync(selected.Id, amount);
        PrintResult(result, "E-wallet topped up.", w => $"Wallet number: {w.WalletNumber} - Topped up: {amount:0.00} - New balance: {w.Balance.Amount:0.00} - Status: {w.Status}");
        return true;
    }

    private async Task<bool> PayFromEWalletAsync()
    {
        ConsoleHelper.PrintHeader("Pay From E-Wallet");
        IReadOnlyList<EWallet> wallets = await _eWalletService.ListAsync();
        EWallet? selected = MenuHelper.PickPaged(wallets, w => $"{w.WalletNumber} - balance {w.Balance.Amount:0.00} - limit {w.DailyLimit:0.00} - {w.Status}", "e-wallet");
        if (selected is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        string? description = MenuHelper.ReadOptionalText("Description");
        Result<EWallet> result = await _eWalletService.PayAsync(selected.Id, amount, description ?? string.Empty);
        PrintResult(result, "Payment completed.", w => $"Wallet number: {w.WalletNumber} - Paid: {amount:0.00} - New balance: {w.Balance.Amount:0.00} - Status: {w.Status}");
        return true;
    }

    private async Task<bool> ViewEWalletTransactionsAsync()
    {
        ConsoleHelper.PrintHeader("E-Wallet Transactions");
        IReadOnlyList<EWallet> wallets = await _eWalletService.ListAsync();
        EWallet? selected = MenuHelper.PickPaged(wallets, w => $"{w.WalletNumber} - balance {w.Balance.Amount:0.00} - limit {w.DailyLimit:0.00} - {w.Status}", "e-wallet");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<EWalletTransaction> transactions = await _eWalletService.ListTransactionsAsync(selected.Id);
        MenuHelper.BrowsePaged(transactions, t => $"{t.Type} - {t.Amount:0.00} - balance after {t.BalanceAfter:0.00} - {t.TransactionDate:yyyy-MM-dd}{(string.IsNullOrWhiteSpace(t.Description) ? string.Empty : $" - {t.Description}")}", "Wallet transactions");
        return true;
    }

    internal Menu BuildCardlessWithdrawalsMenu()
    {
        return new Menu("Cardless Withdrawals", "Main > Digital Payments > Cardless Withdrawals", new List<MenuItem>
        {
            new("List cardless withdrawals (paged)", () => ShowListAsync("Cardless Withdrawals", () => _cardlessWithdrawalService.ListAsync(), w => $"{w.Code} - {w.Amount:0.00} - {w.Status} - expires {w.ExpiryDate:yyyy-MM-dd HH:mm}")),
            new("Search cardless withdrawals", SearchCardlessWithdrawalAsync),
            new("Add cardless withdrawal", AddCardlessWithdrawalAsync),
            new("View cardless withdrawal details", () => ViewEntityAsync("View Cardless Withdrawal", () => _cardlessWithdrawalService.ListAsync(), w => $"{w.Code} - {w.Amount:0.00} - {w.Status} - expires {w.ExpiryDate:yyyy-MM-dd HH:mm}", "cardless withdrawal", w => { System.Console.WriteLine($"Code: {w.Code}"); System.Console.WriteLine($"Amount: {w.Amount:0.00}"); System.Console.WriteLine($"Status: {w.Status}"); System.Console.WriteLine($"Expiry date: {w.ExpiryDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Withdrawn date: {(w.WithdrawnDate is null ? "-" : w.WithdrawnDate.Value.ToString("yyyy-MM-dd HH:mm"))}"); })),
            new("Edit cardless withdrawal", EditCardlessWithdrawalAsync),
            new("Request withdrawal code", RequestCardlessWithdrawalCodeAsync),
            new("Redeem withdrawal code", RedeemCardlessWithdrawalAsync),
            new("Expire due withdrawal codes", ExpireDueCardlessWithdrawalsAsync),
            new("Delete cardless withdrawal", () => DeleteEntityAsync("Delete Cardless Withdrawal", () => _cardlessWithdrawalService.ListAsync(), w => $"{w.Code} - {w.Amount:0.00} - {w.Status} - expires {w.ExpiryDate:yyyy-MM-dd HH:mm}", "cardless withdrawal", id => _cardlessWithdrawalService.DeleteAsync(id), "CardlessWithdrawal")),
            new("Restore cardless withdrawal", () => RestoreEntityAsync("Restore Cardless Withdrawal", id => _cardlessWithdrawalService.RestoreAsync(id), "CardlessWithdrawal"))
        });
    }

    private async Task<bool> SearchCardlessWithdrawalAsync()
    {
        ConsoleHelper.PrintHeader("Search Cardless Withdrawals");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<CardlessWithdrawal> withdrawals = await _cardlessWithdrawalService.SearchAsync(term);
        MenuHelper.BrowsePaged(withdrawals, w => $"{w.Code} - {w.Amount:0.00} - {w.Status} - expires {w.ExpiryDate:yyyy-MM-dd HH:mm}", "Search results");
        return true;
    }

    private async Task<bool> AddCardlessWithdrawalAsync()
    {
        ConsoleHelper.PrintHeader("Add Cardless Withdrawal");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        string code = MenuHelper.ReadRequiredText("Code");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        DateTime expiryDate = MenuHelper.ReadDateTime("Expiry date");
        CardlessWithdrawal withdrawal = new()
        {
            AccountId = account.Id,
            Code = code,
            Amount = amount,
            ExpiryDate = expiryDate,
            Status = CardlessWithdrawalStatus.Pending
        };
        Result<CardlessWithdrawal> result = await _cardlessWithdrawalService.CreateAsync(withdrawal);
        PrintResult(result, "Cardless withdrawal added.", w => $"Code: {w.Code} - Amount: {w.Amount:0.00} - Status: {w.Status} - Expires: {w.ExpiryDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> EditCardlessWithdrawalAsync()
    {
        ConsoleHelper.PrintHeader("Edit Cardless Withdrawal");
        IReadOnlyList<CardlessWithdrawal> withdrawals = await _cardlessWithdrawalService.ListAsync();
        CardlessWithdrawal? selected = MenuHelper.PickPaged(withdrawals, w => $"{w.Code} - {w.Amount:0.00} - {w.Status} - expires {w.ExpiryDate:yyyy-MM-dd HH:mm}", "cardless withdrawal");
        if (selected is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimalOrDefault("Amount", selected.Amount);
        selected.Amount = amount;
        DateTime expiryDate = MenuHelper.ReadDateTime("Expiry date");
        selected.ExpiryDate = expiryDate;
        Result<CardlessWithdrawal> result = await _cardlessWithdrawalService.UpdateAsync(selected);
        PrintResult(result, "Cardless withdrawal updated.", w => $"Code: {w.Code} - Amount: {w.Amount:0.00} - Status: {w.Status} - Expires: {w.ExpiryDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> RequestCardlessWithdrawalCodeAsync()
    {
        ConsoleHelper.PrintHeader("Request Withdrawal Code");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        Result<CardlessWithdrawal> result = await _cardlessWithdrawalService.RequestCodeAsync(account.Id, amount);
        if (result.IsSuccess && result.Value is not null)
        {
            System.Console.WriteLine($"Withdrawal code: {result.Value.Code}");
            System.Console.WriteLine($"Expires at: {result.Value.ExpiryDate:yyyy-MM-dd HH:mm}");
        }

        PrintResult(result, "Withdrawal code requested.");
        return true;
    }

    private async Task<bool> RedeemCardlessWithdrawalAsync()
    {
        ConsoleHelper.PrintHeader("Redeem Withdrawal Code");
        string code = MenuHelper.ReadRequiredText("Code");
        Result<CardlessWithdrawal> result = await _cardlessWithdrawalService.RedeemAsync(code);
        PrintResult(result, "Withdrawal redeemed.", w => $"Code: {w.Code} - Amount: {w.Amount:0.00} - Status: {w.Status} - Withdrawn date: {(w.WithdrawnDate is null ? "-" : w.WithdrawnDate.Value.ToString("yyyy-MM-dd HH:mm"))} - Expires: {w.ExpiryDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> ExpireDueCardlessWithdrawalsAsync()
    {
        ConsoleHelper.PrintHeader("Expire Due Withdrawal Codes");
        int count = await _cardlessWithdrawalService.ExpireDueAsync();
        if (count == 0)
        {
            ConsoleHelper.PrintSuccess("No withdrawal codes were due to expire.");
        }
        else
        {
            ConsoleHelper.PrintSuccess($"Expired withdrawal codes: {count}.");
        }
        return true;
    }
}
