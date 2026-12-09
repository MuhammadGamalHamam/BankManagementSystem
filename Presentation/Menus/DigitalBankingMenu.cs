using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class DigitalBankingMenu : SectionMenuBase
{
    private readonly ICustomerService _customerService;
    private readonly IAccountService _accountService;
    private readonly ICardService _cardService;
    private readonly IDirectDebitEntryService _directDebitEntryService;
    private readonly IOverdraftFacilityService _overdraftFacilityService;
    private readonly ICardTransactionService _cardTransactionService;
    private readonly IWireTransferService _wireTransferService;
    private readonly IMobileBankingSessionService _mobileBankingSessionService;
    private readonly IChequeBookService _chequeBookService;
    private readonly ISupportTicketService _supportTicketService;

    public DigitalBankingMenu(IAuditService auditService,
        ICustomerService customerService,
        IAccountService accountService,
        ICardService cardService,
        IDirectDebitEntryService directDebitEntryService,
        IOverdraftFacilityService overdraftFacilityService,
        ICardTransactionService cardTransactionService,
        IWireTransferService wireTransferService,
        IMobileBankingSessionService mobileBankingSessionService,
        IChequeBookService chequeBookService,
        ISupportTicketService supportTicketService) : base(auditService)
    {
        _customerService = customerService;
        _accountService = accountService;
        _cardService = cardService;
        _directDebitEntryService = directDebitEntryService;
        _overdraftFacilityService = overdraftFacilityService;
        _cardTransactionService = cardTransactionService;
        _wireTransferService = wireTransferService;
        _mobileBankingSessionService = mobileBankingSessionService;
        _chequeBookService = chequeBookService;
        _supportTicketService = supportTicketService;
    }

    internal Menu BuildDigitalBankingMenu()
    {
        return new Menu("Digital Banking", "Main > Digital Banking", new List<MenuItem>
        {
            new("Direct debits", () => RunSubmenuAsync(BuildDirectDebitEntriesMenu())),
            new("Wire transfers", () => RunSubmenuAsync(BuildWireTransfersMenu())),
            new("Mobile banking sessions", () => RunSubmenuAsync(BuildMobileBankingSessionsMenu())),
            new("Overdraft facilities", () => RunSubmenuAsync(BuildOverdraftFacilitiesMenu())),
            new("Card transactions", () => RunSubmenuAsync(BuildCardTransactionsMenu())),
            new("Cheque books", () => RunSubmenuAsync(BuildChequeBooksMenu())),
            new("Support tickets", () => RunSubmenuAsync(BuildSupportTicketsMenu()))
        });
    }

    internal Menu BuildDirectDebitEntriesMenu()
    {
        return new Menu("Direct Debits", "Main > Digital Banking > Direct Debits", new List<MenuItem>
        {
            new("List direct debits (paged)", () => ShowListAsync("Direct Debits", () => _directDebitEntryService.ListAsync(), d => $"{d.PayeeName} - {d.Amount.Amount:0.00} - {d.Frequency} - {d.Status} - next {d.NextDebitDate:yyyy-MM-dd}")),
            new("Search direct debits", SearchDirectDebitEntryAsync),
            new("Add direct debit", AddDirectDebitEntryAsync),
            new("View direct debit details", () => ViewEntityAsync("View Direct Debit", () => _directDebitEntryService.ListAsync(), d => $"{d.PayeeName} - {d.Amount.Amount:0.00} - {d.Frequency} - {d.Status} - next {d.NextDebitDate:yyyy-MM-dd}", "direct debit", d => { System.Console.WriteLine($"Payee: {d.PayeeName}"); System.Console.WriteLine($"Amount: {d.Amount.Amount:0.00}"); System.Console.WriteLine($"Frequency: {d.Frequency}"); System.Console.WriteLine($"Next debit date: {d.NextDebitDate:yyyy-MM-dd}"); System.Console.WriteLine($"Status: {d.Status}"); System.Console.WriteLine($"Created date: {d.CreatedDate:yyyy-MM-dd}"); })),
            new("Edit direct debit", EditDirectDebitEntryAsync),
            new("Delete direct debit", () => DeleteEntityAsync("Delete Direct Debit", () => _directDebitEntryService.ListAsync(), d => $"{d.PayeeName} - {d.Amount.Amount:0.00} - {d.Frequency} - {d.Status} - next {d.NextDebitDate:yyyy-MM-dd}", "direct debit", id => _directDebitEntryService.DeleteAsync(id), "DirectDebit")),
            new("Restore direct debit", () => RestoreEntityAsync("Restore Direct Debit", id => _directDebitEntryService.RestoreAsync(id), "DirectDebit")),
            new("Execute direct debit", ExecuteDirectDebitEntryAsync),
            new("Pause direct debit", () => ChangeDirectDebitEntryStatusAsync(1)),
            new("Resume direct debit", () => ChangeDirectDebitEntryStatusAsync(2)),
            new("Cancel direct debit", () => ChangeDirectDebitEntryStatusAsync(3))
        });
    }

    private async Task<bool> SearchDirectDebitEntryAsync()
    {
        ConsoleHelper.PrintHeader("Search Direct Debits");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<DirectDebit> debits = await _directDebitEntryService.SearchAsync(term);
        MenuHelper.BrowsePaged(debits, d => $"{d.PayeeName} - {d.Amount.Amount:0.00} - {d.Frequency} - {d.Status} - next {d.NextDebitDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddDirectDebitEntryAsync()
    {
        ConsoleHelper.PrintHeader("Add Direct Debit");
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

        string payeeName = MenuHelper.ReadRequiredText("Payee name");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        DirectDebitFrequency frequency = MenuHelper.ReadEnum<DirectDebitFrequency>("Frequency");
        DateTime nextDebitDate = MenuHelper.ReadDate("Next debit date");
        DirectDebit debit = new()
        {
            AccountId = account.Id,
            CustomerId = customer.Id,
            PayeeName = payeeName,
            Amount = new Money(amount, account.Currency),
            Frequency = frequency,
            NextDebitDate = nextDebitDate,
            Status = DirectDebitStatus.Active,
            CreatedDate = DateTime.UtcNow
        };
        Result<DirectDebit> result = await _directDebitEntryService.CreateAsync(debit);
        PrintResult(result, "Direct debit added.", d => $"Payee: {d.PayeeName} - Amount: {d.Amount.Amount:0.00} {d.Amount.Currency} - Frequency: {d.Frequency} - Next debit date: {d.NextDebitDate:yyyy-MM-dd} - Status: {d.Status}");
        return true;
    }

    private async Task<bool> EditDirectDebitEntryAsync()
    {
        ConsoleHelper.PrintHeader("Edit Direct Debit");
        IReadOnlyList<DirectDebit> debits = await _directDebitEntryService.ListAsync();
        DirectDebit? selected = MenuHelper.PickPaged(debits, d => $"{d.PayeeName} - {d.Amount.Amount:0.00} - {d.Frequency} - {d.Status} - next {d.NextDebitDate:yyyy-MM-dd}", "direct debit");
        if (selected is null)
        {
            return true;
        }

        string? payeeName = MenuHelper.ReadOptionalText($"Payee name [{selected.PayeeName}]");
        if (!string.IsNullOrWhiteSpace(payeeName))
        {
            selected.PayeeName = payeeName;
        }

        decimal amount = MenuHelper.ReadDecimalOrDefault("Amount", selected.Amount.Amount);
        selected.Amount = new Money(amount, selected.Amount.Currency);
        DateTime nextDebitDate = MenuHelper.ReadDate("Next debit date");
        selected.NextDebitDate = nextDebitDate;
        Result<DirectDebit> result = await _directDebitEntryService.UpdateAsync(selected);
        PrintResult(result, "Direct debit updated.", d => $"Payee: {d.PayeeName} - Amount: {d.Amount.Amount:0.00} {d.Amount.Currency} - Frequency: {d.Frequency} - Next debit date: {d.NextDebitDate:yyyy-MM-dd} - Status: {d.Status}");
        return true;
    }

    private async Task<bool> ExecuteDirectDebitEntryAsync()
    {
        ConsoleHelper.PrintHeader("Execute Direct Debit");
        IReadOnlyList<DirectDebit> debits = await _directDebitEntryService.ListAsync();
        DirectDebit? selected = MenuHelper.PickPaged(debits, d => $"{d.PayeeName} - {d.Amount.Amount:0.00} - {d.Frequency} - {d.Status} - next {d.NextDebitDate:yyyy-MM-dd}", "direct debit");
        if (selected is null)
        {
            return true;
        }

        Result<DirectDebit> result = await _directDebitEntryService.ExecuteAsync(selected.Id);
        PrintResult(result, "Direct debit executed.", d => $"Payee: {d.PayeeName} - Amount: {d.Amount.Amount:0.00} {d.Amount.Currency} - Frequency: {d.Frequency} - Next debit date: {d.NextDebitDate:yyyy-MM-dd} - Status: {d.Status}");
        return true;
    }

    private async Task<bool> ChangeDirectDebitEntryStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader(action == 1 ? "Pause Direct Debit" : action == 2 ? "Resume Direct Debit" : "Cancel Direct Debit");
        IReadOnlyList<DirectDebit> debits = await _directDebitEntryService.ListAsync();
        DirectDebit? selected = MenuHelper.PickPaged(debits, d => $"{d.PayeeName} - {d.Amount.Amount:0.00} - {d.Frequency} - {d.Status} - next {d.NextDebitDate:yyyy-MM-dd}", "direct debit");
        if (selected is null)
        {
            return true;
        }

        Result<DirectDebit> result = action switch
        {
            1 => await _directDebitEntryService.PauseAsync(selected.Id),
            2 => await _directDebitEntryService.ResumeAsync(selected.Id),
            _ => await _directDebitEntryService.CancelAsync(selected.Id)
        };
        string successMessage = action switch
        {
            1 => "Direct debit paused.",
            2 => "Direct debit resumed.",
            _ => "Direct debit cancelled."
        };
        PrintResult(result, successMessage, d => $"Payee: {d.PayeeName} - Amount: {d.Amount.Amount:0.00} {d.Amount.Currency} - Frequency: {d.Frequency} - Next debit date: {d.NextDebitDate:yyyy-MM-dd} - Status: {d.Status}");
        return true;
    }

    internal Menu BuildOverdraftFacilitiesMenu()
    {
        return new Menu("Overdraft Facilities", "Main > Digital Banking > Overdraft Facilities", new List<MenuItem>
        {
            new("List overdraft facilities (paged)", () => ShowListAsync("Overdraft Facilities", () => _overdraftFacilityService.ListAsync(), f => $"limit {f.LimitAmount:0.00} - rate {f.InterestRate:0.00} - {f.Status} - expires {f.ExpiryDate:yyyy-MM-dd}")),
            new("Search overdraft facilities", SearchOverdraftFacilityAsync),
            new("Add overdraft facility", AddOverdraftFacilityAsync),
            new("View overdraft facility details", () => ViewEntityAsync("View Overdraft Facility", () => _overdraftFacilityService.ListAsync(), f => $"limit {f.LimitAmount:0.00} - rate {f.InterestRate:0.00} - {f.Status} - expires {f.ExpiryDate:yyyy-MM-dd}", "overdraft facility", f => { System.Console.WriteLine($"Limit amount: {f.LimitAmount:0.00}"); System.Console.WriteLine($"Interest rate: {f.InterestRate:0.00}"); System.Console.WriteLine($"Start date: {f.StartDate:yyyy-MM-dd}"); System.Console.WriteLine($"Expiry date: {f.ExpiryDate:yyyy-MM-dd}"); System.Console.WriteLine($"Status: {f.Status}"); })),
            new("Edit overdraft facility", EditOverdraftFacilityAsync),
            new("Delete overdraft facility", () => DeleteEntityAsync("Delete Overdraft Facility", () => _overdraftFacilityService.ListAsync(), f => $"limit {f.LimitAmount:0.00} - rate {f.InterestRate:0.00} - {f.Status} - expires {f.ExpiryDate:yyyy-MM-dd}", "overdraft facility", id => _overdraftFacilityService.DeleteAsync(id), "OverdraftFacility")),
            new("Restore overdraft facility", () => RestoreEntityAsync("Restore Overdraft Facility", id => _overdraftFacilityService.RestoreAsync(id), "OverdraftFacility")),
            new("Revoke facility", () => ChangeOverdraftFacilityStatusAsync(1)),
            new("Mark expired", () => ChangeOverdraftFacilityStatusAsync(2))
        });
    }

    private async Task<bool> SearchOverdraftFacilityAsync()
    {
        ConsoleHelper.PrintHeader("Search Overdraft Facilities");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<OverdraftFacility> facilities = await _overdraftFacilityService.SearchAsync(term);
        MenuHelper.BrowsePaged(facilities, f => $"limit {f.LimitAmount:0.00} - rate {f.InterestRate:0.00} - {f.Status} - expires {f.ExpiryDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddOverdraftFacilityAsync()
    {
        ConsoleHelper.PrintHeader("Add Overdraft Facility");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        decimal limitAmount = MenuHelper.ReadDecimal("Limit amount");
        decimal interestRate = MenuHelper.ReadDecimal("Interest rate");
        DateTime startDate = MenuHelper.ReadDate("Start date");
        DateTime expiryDate = MenuHelper.ReadDate("Expiry date");
        OverdraftFacility facility = new()
        {
            AccountId = account.Id,
            LimitAmount = limitAmount,
            InterestRate = interestRate,
            StartDate = startDate,
            ExpiryDate = expiryDate,
            Status = OverdraftFacilityStatus.Active
        };
        Result<OverdraftFacility> result = await _overdraftFacilityService.CreateAsync(facility);
        PrintResult(result, "Overdraft facility added.", f => $"Limit: {f.LimitAmount:0.00} - Interest rate: {f.InterestRate:0.00} - Status: {f.Status} - Expires: {f.ExpiryDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> EditOverdraftFacilityAsync()
    {
        ConsoleHelper.PrintHeader("Edit Overdraft Facility");
        IReadOnlyList<OverdraftFacility> facilities = await _overdraftFacilityService.ListAsync();
        OverdraftFacility? selected = MenuHelper.PickPaged(facilities, f => $"limit {f.LimitAmount:0.00} - rate {f.InterestRate:0.00} - {f.Status} - expires {f.ExpiryDate:yyyy-MM-dd}", "overdraft facility");
        if (selected is null)
        {
            return true;
        }

        decimal limitAmount = MenuHelper.ReadDecimalOrDefault("Limit amount", selected.LimitAmount);
        selected.LimitAmount = limitAmount;
        decimal interestRate = MenuHelper.ReadDecimalOrDefault("Interest rate", selected.InterestRate);
        selected.InterestRate = interestRate;
        DateTime expiryDate = MenuHelper.ReadDate("Expiry date");
        selected.ExpiryDate = expiryDate;
        Result<OverdraftFacility> result = await _overdraftFacilityService.UpdateAsync(selected);
        PrintResult(result, "Overdraft facility updated.", f => $"Limit: {f.LimitAmount:0.00} - Interest rate: {f.InterestRate:0.00} - Status: {f.Status} - Expires: {f.ExpiryDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> ChangeOverdraftFacilityStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader(action == 1 ? "Revoke Overdraft Facility" : "Mark Overdraft Facility Expired");
        IReadOnlyList<OverdraftFacility> facilities = await _overdraftFacilityService.ListAsync();
        OverdraftFacility? selected = MenuHelper.PickPaged(facilities, f => $"limit {f.LimitAmount:0.00} - rate {f.InterestRate:0.00} - {f.Status} - expires {f.ExpiryDate:yyyy-MM-dd}", "overdraft facility");
        if (selected is null)
        {
            return true;
        }

        Result<OverdraftFacility> result = action switch
        {
            1 => await _overdraftFacilityService.RevokeAsync(selected.Id),
            _ => await _overdraftFacilityService.ExpireAsync(selected.Id)
        };
        string successMessage = action switch
        {
            1 => "Overdraft facility revoked.",
            _ => "Overdraft facility marked expired."
        };
        PrintResult(result, successMessage, f => $"Limit: {f.LimitAmount:0.00} - Interest rate: {f.InterestRate:0.00} - Status: {f.Status} - Expires: {f.ExpiryDate:yyyy-MM-dd}");
        return true;
    }

    internal Menu BuildCardTransactionsMenu()
    {
        return new Menu("Card Transactions", "Main > Digital Banking > Card Transactions", new List<MenuItem>
        {
            new("List card transactions (paged)", () => ShowListAsync("Card Transactions", () => _cardTransactionService.ListAsync(), t => $"{t.MerchantName} - {t.Amount:0.00} {t.Currency} - {t.Category} - {t.Status}")),
            new("Search card transactions", SearchCardTransactionAsync),
            new("Add card transaction", AddCardTransactionAsync),
            new("View card transaction details", () => ViewEntityAsync("View Card Transaction", () => _cardTransactionService.ListAsync(), t => $"{t.MerchantName} - {t.Amount:0.00} {t.Currency} - {t.Category} - {t.Status}", "card transaction", t => { System.Console.WriteLine($"Merchant: {t.MerchantName}"); System.Console.WriteLine($"Amount: {t.Amount:0.00} {t.Currency}"); System.Console.WriteLine($"Category: {t.Category}"); System.Console.WriteLine($"Status: {t.Status}"); System.Console.WriteLine($"Transaction date: {t.TransactionDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Refunded date: {(t.RefundedDate.HasValue ? t.RefundedDate.Value.ToString("yyyy-MM-dd HH:mm") : "-")}"); })),
            new("Edit card transaction", EditCardTransactionAsync),
            new("Delete card transaction", () => DeleteEntityAsync("Delete Card Transaction", () => _cardTransactionService.ListAsync(), t => $"{t.MerchantName} - {t.Amount:0.00} {t.Currency} - {t.Category} - {t.Status}", "card transaction", id => _cardTransactionService.DeleteAsync(id), "CardTransaction")),
            new("Restore card transaction", () => RestoreEntityAsync("Restore Card Transaction", id => _cardTransactionService.RestoreAsync(id), "CardTransaction")),
            new("Refund transaction", RefundCardTransactionAsync)
        });
    }

    private async Task<bool> SearchCardTransactionAsync()
    {
        ConsoleHelper.PrintHeader("Search Card Transactions");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<CardTransaction> transactions = await _cardTransactionService.SearchAsync(term);
        MenuHelper.BrowsePaged(transactions, t => $"{t.MerchantName} - {t.Amount:0.00} {t.Currency} - {t.Category} - {t.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddCardTransactionAsync()
    {
        ConsoleHelper.PrintHeader("Add Card Transaction");
        IReadOnlyList<Card> cards = await _cardService.ListAsync();
        Card? card = MenuHelper.PickPaged(cards, c => $"{c.CardNumber} - {c.CardType} - {c.Status}", "card");
        if (card is null)
        {
            return true;
        }

        string merchantName = MenuHelper.ReadRequiredText("Merchant name");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        string currency = MenuHelper.ReadRequiredText("Currency (3 letters, e.g. EGP)");
        string category = MenuHelper.ReadRequiredText("Category");
        CardTransaction transaction = new()
        {
            CardId = card.Id,
            MerchantName = merchantName,
            Amount = amount,
            Currency = currency,
            TransactionDate = DateTime.UtcNow,
            Status = CardTransactionStatus.Completed,
            Category = category,
            RefundedDate = null
        };
        Result<CardTransaction> result = await _cardTransactionService.CreateAsync(transaction);
        PrintResult(result, "Card transaction added.", t => $"Merchant: {t.MerchantName} - Amount: {t.Amount:0.00} {t.Currency} - Category: {t.Category} - Status: {t.Status} - Date: {t.TransactionDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> EditCardTransactionAsync()
    {
        ConsoleHelper.PrintHeader("Edit Card Transaction");
        IReadOnlyList<CardTransaction> transactions = await _cardTransactionService.ListAsync();
        CardTransaction? selected = MenuHelper.PickPaged(transactions, t => $"{t.MerchantName} - {t.Amount:0.00} {t.Currency} - {t.Category} - {t.Status}", "card transaction");
        if (selected is null)
        {
            return true;
        }

        string? merchantName = MenuHelper.ReadOptionalText($"Merchant name [{selected.MerchantName}]");
        if (!string.IsNullOrWhiteSpace(merchantName))
        {
            selected.MerchantName = merchantName;
        }

        decimal amount = MenuHelper.ReadDecimalOrDefault("Amount", selected.Amount);
        selected.Amount = amount;
        string? currency = MenuHelper.ReadOptionalText($"Currency [{selected.Currency}]");
        if (!string.IsNullOrWhiteSpace(currency))
        {
            selected.Currency = currency;
        }

        string? category = MenuHelper.ReadOptionalText($"Category [{selected.Category}]");
        if (!string.IsNullOrWhiteSpace(category))
        {
            selected.Category = category;
        }

        Result<CardTransaction> result = await _cardTransactionService.UpdateAsync(selected);
        PrintResult(result, "Card transaction updated.", t => $"Merchant: {t.MerchantName} - Amount: {t.Amount:0.00} {t.Currency} - Category: {t.Category} - Status: {t.Status} - Date: {t.TransactionDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> RefundCardTransactionAsync()
    {
        ConsoleHelper.PrintHeader("Refund Card Transaction");
        IReadOnlyList<CardTransaction> transactions = await _cardTransactionService.ListAsync();
        CardTransaction? selected = MenuHelper.PickPaged(transactions, t => $"{t.MerchantName} - {t.Amount:0.00} {t.Currency} - {t.Category} - {t.Status}", "card transaction");
        if (selected is null)
        {
            return true;
        }

        Result<CardTransaction> result = await _cardTransactionService.RefundAsync(selected.Id);
        PrintResult(result, "Card transaction refunded.", t => $"Merchant: {t.MerchantName} - Amount: {t.Amount:0.00} {t.Currency} - Category: {t.Category} - Status: {t.Status} - Refunded date: {(t.RefundedDate.HasValue ? t.RefundedDate.Value.ToString("yyyy-MM-dd HH:mm") : "-")}");
        return true;
    }

    internal Menu BuildWireTransfersMenu()
    {
        return new Menu("Wire Transfers", "Main > Digital Banking > Wire Transfers", new List<MenuItem>
        {
            new("List wire transfers (paged)", () => ShowListAsync("Wire Transfers", () => _wireTransferService.ListAsync(), t => $"{t.Reference} - {t.Amount.Amount:0.00} - fee {t.Fee:0.00} - {t.Status}")),
            new("Search wire transfers", SearchWireTransferAsync),
            new("Add wire transfer", AddWireTransferAsync),
            new("View wire transfer details", () => ViewEntityAsync("View Wire Transfer", () => _wireTransferService.ListAsync(), t => $"{t.Reference} - {t.Amount.Amount:0.00} - fee {t.Fee:0.00} - {t.Status}", "wire transfer", t => { System.Console.WriteLine($"Reference: {t.Reference}"); System.Console.WriteLine($"Amount: {t.Amount.Amount:0.00}"); System.Console.WriteLine($"Fee: {t.Fee:0.00}"); System.Console.WriteLine($"Status: {t.Status}"); System.Console.WriteLine($"Transfer date: {t.TransferDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Value date: {t.ValueDate:yyyy-MM-dd}"); })),
            new("Edit wire transfer", EditWireTransferAsync),
            new("Approve transfer", () => ChangeWireTransferStatusAsync(1)),
            new("Reject transfer", () => ChangeWireTransferStatusAsync(2)),
            new("Complete transfer", () => ChangeWireTransferStatusAsync(3)),
            new("Delete wire transfer", () => DeleteEntityAsync("Delete Wire Transfer", () => _wireTransferService.ListAsync(), t => $"{t.Reference} - {t.Amount.Amount:0.00} - fee {t.Fee:0.00} - {t.Status}", "wire transfer", id => _wireTransferService.DeleteAsync(id), "WireTransfer")),
            new("Restore wire transfer", () => RestoreEntityAsync("Restore Wire Transfer", id => _wireTransferService.RestoreAsync(id), "WireTransfer"))
        });
    }

    private async Task<bool> SearchWireTransferAsync()
    {
        ConsoleHelper.PrintHeader("Search Wire Transfers");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<WireTransfer> transfers = await _wireTransferService.SearchAsync(term);
        MenuHelper.BrowsePaged(transfers, t => $"{t.Reference} - {t.Amount.Amount:0.00} - fee {t.Fee:0.00} - {t.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddWireTransferAsync()
    {
        ConsoleHelper.PrintHeader("Add Wire Transfer");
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
            reference = "WTR-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        }

        DateTime valueDate = MenuHelper.ReadDate("Value date");
        WireTransfer transfer = new()
        {
            FromAccountId = sender.Id,
            ToAccountId = receiver.Id,
            Amount = new Money(amount, sender.Currency),
            Reference = reference,
            Status = WireTransferStatus.Pending,
            TransferDate = DateTime.UtcNow,
            ValueDate = valueDate
        };
        Result<WireTransfer> result = await _wireTransferService.CreateAsync(transfer);
        PrintResult(result, "Wire transfer added.", t => $"Reference: {t.Reference} - Amount: {t.Amount.Amount:0.00} {t.Amount.Currency} - Fee: {t.Fee:0.00} - Status: {t.Status} - Value date: {t.ValueDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> EditWireTransferAsync()
    {
        ConsoleHelper.PrintHeader("Edit Wire Transfer");
        IReadOnlyList<WireTransfer> transfers = await _wireTransferService.ListAsync();
        WireTransfer? selected = MenuHelper.PickPaged(transfers, t => $"{t.Reference} - {t.Amount.Amount:0.00} - fee {t.Fee:0.00} - {t.Status}", "wire transfer");
        if (selected is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimalOrDefault("Amount", selected.Amount.Amount);
        selected.Amount = new Money(amount, selected.Amount.Currency);
        string? reference = MenuHelper.ReadOptionalText($"Reference [{selected.Reference}]");
        if (!string.IsNullOrWhiteSpace(reference))
        {
            selected.Reference = reference;
        }

        Result<WireTransfer> result = await _wireTransferService.UpdateAsync(selected);
        PrintResult(result, "Wire transfer updated.", t => $"Reference: {t.Reference} - Amount: {t.Amount.Amount:0.00} {t.Amount.Currency} - Fee: {t.Fee:0.00} - Status: {t.Status} - Value date: {t.ValueDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> ChangeWireTransferStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Wire Transfer Status");
        IReadOnlyList<WireTransfer> transfers = await _wireTransferService.ListAsync();
        WireTransfer? selected = MenuHelper.PickPaged(transfers, t => $"{t.Reference} - {t.Amount.Amount:0.00} - fee {t.Fee:0.00} - {t.Status}", "wire transfer");
        if (selected is null)
        {
            return true;
        }

        Result<WireTransfer> result = action switch
        {
            1 => await _wireTransferService.ApproveAsync(selected.Id),
            2 => await _wireTransferService.RejectAsync(selected.Id),
            _ => await _wireTransferService.CompleteAsync(selected.Id)
        };
        string successMessage = action switch
        {
            1 => "Wire transfer approved.",
            2 => "Wire transfer rejected.",
            _ => "Wire transfer completed."
        };
        PrintResult(result, successMessage, t => $"Reference: {t.Reference} - Amount: {t.Amount.Amount:0.00} {t.Amount.Currency} - Fee: {t.Fee:0.00} - Status: {t.Status} - Value date: {t.ValueDate:yyyy-MM-dd}");
        return true;
    }

    internal Menu BuildMobileBankingSessionsMenu()
    {
        return new Menu("Mobile Banking Sessions", "Main > Digital Banking > Mobile Banking Sessions", new List<MenuItem>
        {
            new("List mobile banking sessions (paged)", () => ShowListAsync("Mobile Banking Sessions", () => _mobileBankingSessionService.ListAsync(), s => $"{s.DeviceModel} - {s.DeviceId} - {s.IpAddress} - {s.Status}")),
            new("Search mobile banking sessions", SearchMobileBankingSessionAsync),
            new("Add mobile banking session", AddMobileBankingSessionAsync),
            new("View mobile banking session details", () => ViewEntityAsync("View Mobile Banking Session", () => _mobileBankingSessionService.ListAsync(), s => $"{s.DeviceModel} - {s.DeviceId} - {s.IpAddress} - {s.Status}", "mobile banking session", s => { System.Console.WriteLine($"Device id: {s.DeviceId}"); System.Console.WriteLine($"Device model: {s.DeviceModel}"); System.Console.WriteLine($"IP address: {s.IpAddress}"); System.Console.WriteLine($"Login date: {s.LoginDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Logout date: {(s.LogoutDate.HasValue ? s.LogoutDate.Value.ToString("yyyy-MM-dd HH:mm") : "-")}"); System.Console.WriteLine($"Status: {s.Status}"); })),
            new("Edit mobile banking session", EditMobileBankingSessionAsync),
            new("Login (new session)", LoginMobileBankingSessionAsync),
            new("Logout session", () => ChangeMobileBankingSessionStatusAsync(1)),
            new("Block session", () => ChangeMobileBankingSessionStatusAsync(2)),
            new("Delete mobile banking session", () => DeleteEntityAsync("Delete Mobile Banking Session", () => _mobileBankingSessionService.ListAsync(), s => $"{s.DeviceModel} - {s.DeviceId} - {s.IpAddress} - {s.Status}", "mobile banking session", id => _mobileBankingSessionService.DeleteAsync(id), "MobileBankingSession")),
            new("Restore mobile banking session", () => RestoreEntityAsync("Restore Mobile Banking Session", id => _mobileBankingSessionService.RestoreAsync(id), "MobileBankingSession"))
        });
    }

    private async Task<bool> SearchMobileBankingSessionAsync()
    {
        ConsoleHelper.PrintHeader("Search Mobile Banking Sessions");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<MobileBankingSession> sessions = await _mobileBankingSessionService.SearchAsync(term);
        MenuHelper.BrowsePaged(sessions, s => $"{s.DeviceModel} - {s.DeviceId} - {s.IpAddress} - {s.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddMobileBankingSessionAsync()
    {
        ConsoleHelper.PrintHeader("Add Mobile Banking Session");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (selected is null)
        {
            return true;
        }

        string deviceId = MenuHelper.ReadRequiredText("Device id");
        string deviceModel = MenuHelper.ReadRequiredText("Device model");
        string ipAddress = MenuHelper.ReadRequiredText("IP address");
        MobileBankingSession session = new()
        {
            CustomerId = selected.Id,
            DeviceId = deviceId,
            DeviceModel = deviceModel,
            IpAddress = ipAddress,
            LoginDate = DateTime.UtcNow,
            LogoutDate = null,
            Status = MobileSessionStatus.Active
        };
        Result<MobileBankingSession> result = await _mobileBankingSessionService.CreateAsync(session);
        PrintResult(result, "Mobile banking session added.", s => $"Device: {s.DeviceModel} ({s.DeviceId}) - IP address: {s.IpAddress} - Login date: {s.LoginDate:yyyy-MM-dd HH:mm} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> EditMobileBankingSessionAsync()
    {
        ConsoleHelper.PrintHeader("Edit Mobile Banking Session");
        IReadOnlyList<MobileBankingSession> sessions = await _mobileBankingSessionService.ListAsync();
        MobileBankingSession? selected = MenuHelper.PickPaged(sessions, s => $"{s.DeviceModel} - {s.DeviceId} - {s.IpAddress} - {s.Status}", "mobile banking session");
        if (selected is null)
        {
            return true;
        }

        string? deviceId = MenuHelper.ReadOptionalText($"Device id [{selected.DeviceId}]");
        if (!string.IsNullOrWhiteSpace(deviceId))
        {
            selected.DeviceId = deviceId;
        }

        string? deviceModel = MenuHelper.ReadOptionalText($"Device model [{selected.DeviceModel}]");
        if (!string.IsNullOrWhiteSpace(deviceModel))
        {
            selected.DeviceModel = deviceModel;
        }

        string? ipAddress = MenuHelper.ReadOptionalText($"IP address [{selected.IpAddress}]");
        if (!string.IsNullOrWhiteSpace(ipAddress))
        {
            selected.IpAddress = ipAddress;
        }

        Result<MobileBankingSession> result = await _mobileBankingSessionService.UpdateAsync(selected);
        PrintResult(result, "Mobile banking session updated.", s => $"Device: {s.DeviceModel} ({s.DeviceId}) - IP address: {s.IpAddress} - Login date: {s.LoginDate:yyyy-MM-dd HH:mm} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> LoginMobileBankingSessionAsync()
    {
        ConsoleHelper.PrintHeader("Login Mobile Banking Session");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (selected is null)
        {
            return true;
        }

        string deviceId = MenuHelper.ReadRequiredText("Device id");
        string deviceModel = MenuHelper.ReadRequiredText("Device model");
        string ipAddress = MenuHelper.ReadRequiredText("IP address");
        Result<MobileBankingSession> result = await _mobileBankingSessionService.LoginAsync(selected.Id, deviceId, deviceModel, ipAddress);
        PrintResult(result, "Logged in. Previous active sessions ended.", s => $"Device: {s.DeviceModel} ({s.DeviceId}) - IP address: {s.IpAddress} - Login date: {s.LoginDate:yyyy-MM-dd HH:mm} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> ChangeMobileBankingSessionStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Mobile Banking Session Status");
        IReadOnlyList<MobileBankingSession> sessions = await _mobileBankingSessionService.ListAsync();
        MobileBankingSession? selected = MenuHelper.PickPaged(sessions, s => $"{s.DeviceModel} - {s.DeviceId} - {s.IpAddress} - {s.Status}", "mobile banking session");
        if (selected is null)
        {
            return true;
        }

        Result<MobileBankingSession> result = action switch
        {
            1 => await _mobileBankingSessionService.LogoutAsync(selected.Id),
            _ => await _mobileBankingSessionService.BlockAsync(selected.Id)
        };
        string successMessage = action switch
        {
            1 => "Mobile banking session logged out.",
            _ => "Mobile banking session blocked."
        };
        PrintResult(result, successMessage, s => $"Device: {s.DeviceModel} ({s.DeviceId}) - IP address: {s.IpAddress} - Login date: {s.LoginDate:yyyy-MM-dd HH:mm} - Status: {s.Status}");
        return true;
    }

    internal Menu BuildChequeBooksMenu()
    {
        return new Menu("Cheque Books", "Main > Digital Banking > Cheque Books", new List<MenuItem>
        {
            new("List cheque books (paged)", () => ShowListAsync("Cheque Books", () => _chequeBookService.ListAsync(), c => $"{c.ChequeBookNumber} - {c.Status} - {c.StartChequeNumber} to {c.EndChequeNumber}")),
            new("Search cheque books", SearchChequeBookAsync),
            new("Add cheque book", AddChequeBookAsync),
            new("View cheque book details", () => ViewEntityAsync("View Cheque Book", () => _chequeBookService.ListAsync(), c => $"{c.ChequeBookNumber} - {c.Status} - {c.StartChequeNumber} to {c.EndChequeNumber}", "cheque book", c => { System.Console.WriteLine($"Cheque book number: {c.ChequeBookNumber}"); System.Console.WriteLine($"Start cheque number: {c.StartChequeNumber}"); System.Console.WriteLine($"End cheque number: {c.EndChequeNumber}"); System.Console.WriteLine($"Cheque count: {c.EndChequeNumber - c.StartChequeNumber + 1}"); System.Console.WriteLine($"Issued date: {c.IssuedDate:yyyy-MM-dd}"); System.Console.WriteLine($"Status: {c.Status}"); })),
            new("Edit cheque book", EditChequeBookAsync),
            new("Delete cheque book", () => DeleteEntityAsync("Delete Cheque Book", () => _chequeBookService.ListAsync(), c => $"{c.ChequeBookNumber} - {c.Status} - {c.StartChequeNumber} to {c.EndChequeNumber}", "cheque book", id => _chequeBookService.DeleteAsync(id), "ChequeBook")),
            new("Restore cheque book", () => RestoreEntityAsync("Restore Cheque Book", id => _chequeBookService.RestoreAsync(id), "ChequeBook")),
            new("Activate book", () => ChangeChequeBookStatusAsync(1)),
            new("Mark exhausted", () => ChangeChequeBookStatusAsync(2)),
            new("Cancel book", () => ChangeChequeBookStatusAsync(3))
        });
    }

    private async Task<bool> SearchChequeBookAsync()
    {
        ConsoleHelper.PrintHeader("Search Cheque Books");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<ChequeBook> chequeBooks = await _chequeBookService.SearchAsync(term);
        MenuHelper.BrowsePaged(chequeBooks, c => $"{c.ChequeBookNumber} - {c.Status} - {c.StartChequeNumber} to {c.EndChequeNumber}", "Search results");
        return true;
    }

    private async Task<bool> AddChequeBookAsync()
    {
        ConsoleHelper.PrintHeader("Add Cheque Book");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        string chequeBookNumber = MenuHelper.ReadRequiredText("Cheque book number");
        int startChequeNumber = MenuHelper.ReadInt("Start cheque number", 1, int.MaxValue);
        int endChequeNumber = MenuHelper.ReadInt("End cheque number", 1, int.MaxValue);
        DateTime issuedDate = MenuHelper.ReadDate("Issued date");
        ChequeBookStatus status = MenuHelper.ReadEnum<ChequeBookStatus>("Status");
        ChequeBook chequeBook = new()
        {
            AccountId = account.Id,
            ChequeBookNumber = chequeBookNumber,
            StartChequeNumber = startChequeNumber,
            EndChequeNumber = endChequeNumber,
            IssuedDate = issuedDate,
            Status = status
        };
        Result<ChequeBook> result = await _chequeBookService.CreateAsync(chequeBook);
        PrintResult(result, "Cheque book added.", c => $"Cheque book: {c.ChequeBookNumber} - Cheques: {c.StartChequeNumber} to {c.EndChequeNumber} - Issued date: {c.IssuedDate:yyyy-MM-dd} - Status: {c.Status}");
        return true;
    }

    private async Task<bool> EditChequeBookAsync()
    {
        ConsoleHelper.PrintHeader("Edit Cheque Book");
        IReadOnlyList<ChequeBook> chequeBooks = await _chequeBookService.ListAsync();
        ChequeBook? selected = MenuHelper.PickPaged(chequeBooks, c => $"{c.ChequeBookNumber} - {c.Status} - {c.StartChequeNumber} to {c.EndChequeNumber}", "cheque book");
        if (selected is null)
        {
            return true;
        }

        string? chequeBookNumber = MenuHelper.ReadOptionalText($"Cheque book number [{selected.ChequeBookNumber}]");
        if (!string.IsNullOrWhiteSpace(chequeBookNumber))
        {
            selected.ChequeBookNumber = chequeBookNumber;
        }

        string? startText = MenuHelper.ReadOptionalText($"Start cheque number [{selected.StartChequeNumber}]");
        if (int.TryParse(startText, out int startChequeNumber))
        {
            selected.StartChequeNumber = startChequeNumber;
        }

        string? endText = MenuHelper.ReadOptionalText($"End cheque number [{selected.EndChequeNumber}]");
        if (int.TryParse(endText, out int endChequeNumber))
        {
            selected.EndChequeNumber = endChequeNumber;
        }

        DateTime? issuedDate = MenuHelper.ReadOptionalDate($"Issued date [{selected.IssuedDate:yyyy-MM-dd}]");
        if (issuedDate.HasValue)
        {
            selected.IssuedDate = issuedDate.Value;
        }

        Result<ChequeBook> result = await _chequeBookService.UpdateAsync(selected);
        PrintResult(result, "Cheque book updated.", c => $"Cheque book: {c.ChequeBookNumber} - Cheques: {c.StartChequeNumber} to {c.EndChequeNumber} - Issued date: {c.IssuedDate:yyyy-MM-dd} - Status: {c.Status}");
        return true;
    }

    private async Task<bool> ChangeChequeBookStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Cheque Book Status");
        IReadOnlyList<ChequeBook> chequeBooks = await _chequeBookService.ListAsync();
        ChequeBook? selected = MenuHelper.PickPaged(chequeBooks, c => $"{c.ChequeBookNumber} - {c.Status} - {c.StartChequeNumber} to {c.EndChequeNumber}", "cheque book");
        if (selected is null)
        {
            return true;
        }

        Result<ChequeBook> result = action switch
        {
            1 => await _chequeBookService.ActivateAsync(selected.Id),
            2 => await _chequeBookService.MarkExhaustedAsync(selected.Id),
            _ => await _chequeBookService.CancelAsync(selected.Id)
        };
        string successMessage = action switch
        {
            1 => "Cheque book activated.",
            2 => "Cheque book marked exhausted.",
            _ => "Cheque book cancelled."
        };
        PrintResult(result, successMessage, c => $"Cheque book: {c.ChequeBookNumber} - Cheques: {c.StartChequeNumber} to {c.EndChequeNumber} - Issued date: {c.IssuedDate:yyyy-MM-dd} - Status: {c.Status}");
        return true;
    }

    internal Menu BuildSupportTicketsMenu()
    {
        return new Menu("Support Tickets", "Main > Digital Banking > Support Tickets", new List<MenuItem>
        {
            new("List support tickets (paged)", () => ShowListAsync("Support Tickets", () => _supportTicketService.ListAsync(), t => $"{t.Subject} - {t.Category} - {t.Priority} - {t.Status}")),
            new("View support ticket details", () => ViewEntityAsync("View Support Ticket", () => _supportTicketService.ListAsync(), t => $"{t.Subject} - {t.Category} - {t.Priority} - {t.Status}", "support ticket", t => { System.Console.WriteLine($"Subject: {t.Subject}"); System.Console.WriteLine($"Category: {t.Category}"); System.Console.WriteLine($"Priority: {t.Priority}"); System.Console.WriteLine($"Status: {t.Status}"); System.Console.WriteLine($"Assigned to: {t.AssignedTo ?? "-"}"); System.Console.WriteLine($"Created date: {t.CreatedAt:yyyy-MM-dd}"); })),
            new("Open support ticket", OpenSupportTicketAsync),
            new("Reply to support ticket", ReplySupportTicketAsync),
            new("Assign support ticket", AssignSupportTicketAsync),
            new("Close support ticket", CloseSupportTicketAsync),
            new("Delete support ticket", () => DeleteEntityAsync("Delete Support Ticket", () => _supportTicketService.ListAsync(), t => $"{t.Subject} - {t.Category} - {t.Priority} - {t.Status}", "support ticket", id => _supportTicketService.DeleteAsync(id), "SupportTicket")),
            new("Restore support ticket", () => RestoreEntityAsync("Restore Support Ticket", id => _supportTicketService.RestoreAsync(id), "SupportTicket"))
        });
    }

    private async Task<bool> OpenSupportTicketAsync()
    {
        ConsoleHelper.PrintHeader("Open Support Ticket");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} - {c.Mobile}", "customer");
        if (selected is null)
        {
            return true;
        }

        string subject = MenuHelper.ReadRequiredText("Subject");
        SupportTicketCategory category = MenuHelper.ReadEnum<SupportTicketCategory>("Category");
        SupportTicketPriority priority = MenuHelper.ReadEnum<SupportTicketPriority>("Priority");
        SupportTicket ticket = new()
        {
            CustomerId = selected.Id,
            Subject = subject,
            Category = category,
            Priority = priority,
            Status = SupportTicketStatus.Open
        };
        Result<SupportTicket> result = await _supportTicketService.OpenAsync(ticket);
        PrintResult(result, "Support ticket opened.", t => $"Subject: {t.Subject} - Category: {t.Category} - Priority: {t.Priority} - Status: {t.Status}");
        return true;
    }

    private async Task<bool> ReplySupportTicketAsync()
    {
        ConsoleHelper.PrintHeader("Reply to Support Ticket");
        IReadOnlyList<SupportTicket> tickets = await _supportTicketService.ListAsync();
        SupportTicket? selected = MenuHelper.PickPaged(tickets, t => $"{t.Subject} - {t.Category} - {t.Priority} - {t.Status}", "support ticket");
        if (selected is null)
        {
            return true;
        }

        string text = MenuHelper.ReadRequiredText("Your reply");
        Result<SupportTicketMessage> result = await _supportTicketService.ReplyAsync(selected.Id, CurrentUser.FullName, text, true);
        PrintResult(result, "Reply sent.", m => $"Ticket: {selected.Subject} - Reply by: {m.SenderName} - Sent at: {m.SentAt:yyyy-MM-dd HH:mm} - Reply: {m.MessageText}");
        return true;
    }

    private async Task<bool> AssignSupportTicketAsync()
    {
        ConsoleHelper.PrintHeader("Assign Support Ticket");
        IReadOnlyList<SupportTicket> tickets = await _supportTicketService.ListAsync();
        SupportTicket? selected = MenuHelper.PickPaged(tickets, t => $"{t.Subject} - {t.Category} - {t.Priority} - {t.Status}", "support ticket");
        if (selected is null)
        {
            return true;
        }

        string assignedTo = MenuHelper.ReadRequiredText("Assigned staff name");
        Result<SupportTicket> result = await _supportTicketService.AssignAsync(selected.Id, assignedTo);
        PrintResult(result, "Support ticket assigned.", t => $"Subject: {t.Subject} - Assigned to: {t.AssignedTo ?? "-"} - Category: {t.Category} - Priority: {t.Priority} - Status: {t.Status}");
        return true;
    }

    private async Task<bool> CloseSupportTicketAsync()
    {
        ConsoleHelper.PrintHeader("Close Support Ticket");
        IReadOnlyList<SupportTicket> tickets = await _supportTicketService.ListAsync();
        SupportTicket? selected = MenuHelper.PickPaged(tickets, t => $"{t.Subject} - {t.Category} - {t.Priority} - {t.Status}", "support ticket");
        if (selected is null)
        {
            return true;
        }

        Result<SupportTicket> result = await _supportTicketService.CloseAsync(selected.Id);
        PrintResult(result, "Support ticket closed.", t => $"Subject: {t.Subject} - Category: {t.Category} - Priority: {t.Priority} - Status: {t.Status}");
        return true;
    }
}
