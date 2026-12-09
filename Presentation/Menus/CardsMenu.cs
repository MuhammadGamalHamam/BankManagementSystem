using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class CardsMenu : SectionMenuBase
{
    private readonly IBranchService _branchService;
    private readonly ICustomerService _customerService;
    private readonly IAccountService _accountService;
    private readonly ITransactionService _transactionService;
    private readonly ICardService _cardService;
    private readonly IATMService _atmService;
    private readonly IDisputeService _disputeService;
    private readonly ICreditCardService _creditCardService;
    private readonly IUnitOfWork _unitOfWork;

    public CardsMenu(IAuditService auditService,
        IBranchService branchService,
        ICustomerService customerService,
        IAccountService accountService,
        ITransactionService transactionService,
        ICardService cardService,
        IATMService atmService,
        IDisputeService disputeService,
        ICreditCardService creditCardService,
        IUnitOfWork unitOfWork) : base(auditService)
    {
        _branchService = branchService;
        _customerService = customerService;
        _accountService = accountService;
        _transactionService = transactionService;
        _cardService = cardService;
        _atmService = atmService;
        _disputeService = disputeService;
        _creditCardService = creditCardService;
        _unitOfWork = unitOfWork;
    }

    internal Menu BuildCardsMenu()
    {
        return new Menu("Cards & ATMs", "Main > Cards & ATMs", new List<MenuItem>
        {
            new("List cards (paged)", () => ShowListAsync("Cards", () => _cardService.ListAsync(), c => $"{c.CardNumber} - {c.CardType} - {c.Status} - expiry {c.ExpiryDate:yyyy-MM-dd}")),
            new("List cards by customer", ListCardsByCustomerAsync),
            new("Add card", AddCardAsync),
            new("View card details", () => ViewEntityAsync("View Card", () => _cardService.ListAsync(), c => $"{c.CardNumber} - {c.CardType} - {c.Status} - expiry {c.ExpiryDate:yyyy-MM-dd}", "card", PrintCardDetails)),
            new("Edit card", EditCardAsync),
            new("Block card", () => ChangeCardStatusAsync(1)),
            new("Unblock card", () => ChangeCardStatusAsync(2)),
            new("Delete card", () => DeleteEntityAsync("Delete Card", () => _cardService.ListAsync(), c => $"{c.CardNumber} - {c.CardType} - {c.Status} - expiry {c.ExpiryDate:yyyy-MM-dd}", "card", id => _cardService.DeleteAsync(id), "Card")),
            new("Restore card", () => RestoreEntityAsync("Restore Card", id => _cardService.RestoreAsync(id), "Card")),
            new("ATMs", () => RunSubmenuAsync(BuildATMsMenu())),
            new("ATM transactions", () => RunSubmenuAsync(BuildATMTransactionsMenu())),
            new("Card disputes", () => RunSubmenuAsync(BuildDisputesMenu())),
            new("Credit cards", () => RunSubmenuAsync(BuildCreditCardsMenu()))
        });
    }

    private static void PrintCardDetails(Card card)
    {
        System.Console.WriteLine($"Card number: {card.CardNumber}");
        System.Console.WriteLine($"Type: {card.CardType}");
        System.Console.WriteLine($"Expiry date: {card.ExpiryDate:yyyy-MM-dd}");
        System.Console.WriteLine($"Status: {card.Status}");
        System.Console.WriteLine($"Daily limit: {card.DailyLimit:0.00}");
        System.Console.WriteLine($"Credit limit: {(card.CreditLimit.HasValue ? card.CreditLimit.Value.ToString("0.00") : "-")}");
    }

    private async Task<bool> ListCardsByCustomerAsync()
    {
        ConsoleHelper.PrintHeader("Cards by Customer");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<Card> cards = await _cardService.ListByCustomerAsync(selected.Id);
        MenuHelper.BrowsePaged(cards, c => $"{c.CardNumber} - {c.CardType} - {c.Status} - expiry {c.ExpiryDate:yyyy-MM-dd}", "Customer cards");
        return true;
    }

    private async Task<bool> AddCardAsync()
    {
        ConsoleHelper.PrintHeader("Add Card");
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

        string cardNumber = MenuHelper.ReadRequiredText("Card number");
        CardType cardType = MenuHelper.ReadEnum<CardType>("Card type");
        DateTime expiryDate = MenuHelper.ReadDate("Expiry date");
        decimal dailyLimit = MenuHelper.ReadDecimal("Daily limit");
        decimal creditLimitInput = MenuHelper.ReadDecimalOrDefault("Credit limit (0 for none)", 0);
        Card card = new()
        {
            AccountId = account.Id,
            CustomerId = customer.Id,
            CardNumber = cardNumber,
            CardType = cardType,
            ExpiryDate = expiryDate,
            Status = CardStatus.Active,
            DailyLimit = dailyLimit,
            CreditLimit = creditLimitInput > 0 ? creditLimitInput : null
        };
        Result<Card> result = await _cardService.CreateAsync(card);
        PrintResult(result, "Card added.", c => $"Card number: {c.CardNumber} - Type: {c.CardType} - Expiry date: {c.ExpiryDate:yyyy-MM-dd} - Daily limit: {c.DailyLimit:0.00}");
        return true;
    }

    private async Task<bool> EditCardAsync()
    {
        ConsoleHelper.PrintHeader("Edit Card");
        IReadOnlyList<Card> cards = await _cardService.ListAsync();
        Card? selected = MenuHelper.PickPaged(cards, c => $"{c.CardNumber} - {c.CardType} - {c.Status} - expiry {c.ExpiryDate:yyyy-MM-dd}", "card");
        if (selected is null)
        {
            return true;
        }

        decimal dailyLimit = MenuHelper.ReadDecimalOrDefault("Daily limit", selected.DailyLimit);
        selected.DailyLimit = dailyLimit;
        decimal creditLimitInput = MenuHelper.ReadDecimalOrDefault("Credit limit (0 for none)", selected.CreditLimit ?? 0);
        selected.CreditLimit = creditLimitInput > 0 ? creditLimitInput : null;
        Result<Card> result = await _cardService.UpdateAsync(selected);
        PrintResult(result, "Card updated.", c => $"Card number: {c.CardNumber} - Daily limit: {c.DailyLimit:0.00} - Credit limit: {(c.CreditLimit.HasValue ? c.CreditLimit.Value.ToString("0.00") : "-")}");
        return true;
    }

    private async Task<bool> ChangeCardStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Card Status");
        IReadOnlyList<Card> cards = await _cardService.ListAsync();
        Card? selected = MenuHelper.PickPaged(cards, c => $"{c.CardNumber} - {c.CardType} - {c.Status} - expiry {c.ExpiryDate:yyyy-MM-dd}", "card");
        if (selected is null)
        {
            return true;
        }

        Result<Card> result = action == 1
            ? await _cardService.BlockAsync(selected.Id)
            : await _cardService.UnblockAsync(selected.Id);
        PrintResult(result, action == 1 ? "Card blocked." : "Card unblocked.", c => $"Card number: {c.CardNumber} - Status: {c.Status}");
        return true;
    }

    internal Menu BuildATMsMenu()
    {
        return new Menu("ATMs", "Main > Cards & ATMs > ATMs", new List<MenuItem>
        {
            new("List ATMs (paged)", () => ShowListAsync("ATMs", () => _atmService.ListAsync(), a => $"{a.Location} - {a.Status} - cash {a.CashAvailable:0.00}")),
            new("Add ATM", AddATMAsync),
            new("View ATM details", () => ViewEntityAsync("View ATM", () => _atmService.ListAsync(), a => $"{a.Location} - {a.Status} - cash {a.CashAvailable:0.00}", "ATM", a => { System.Console.WriteLine($"Location: {a.Location}"); System.Console.WriteLine($"Status: {a.Status}"); System.Console.WriteLine($"Cash available: {a.CashAvailable:0.00}"); })),
            new("Edit ATM", EditATMAsync),
            new("Delete ATM", () => DeleteEntityAsync("Delete ATM", () => _atmService.ListAsync(), a => $"{a.Location} - {a.Status} - cash {a.CashAvailable:0.00}", "ATM", id => _atmService.DeleteAsync(id), "ATM")),
            new("Restore ATM", () => RestoreEntityAsync("Restore ATM", id => _atmService.RestoreAsync(id), "ATM"))
        });
    }

    private async Task<bool> AddATMAsync()
    {
        ConsoleHelper.PrintHeader("Add ATM");
        IReadOnlyList<Branch> branches = await _branchService.ListAsync();
        Branch? branch = MenuHelper.PickPaged(branches, b => $"{b.Name} - {b.City}", "branch");
        if (branch is null)
        {
            return true;
        }

        string location = MenuHelper.ReadRequiredText("Location");
        decimal cashAvailable = MenuHelper.ReadDecimal("Cash available");
        ATM atm = new()
        {
            BranchId = branch.Id,
            Location = location,
            Status = ATMStatus.Active,
            CashAvailable = cashAvailable
        };
        Result<ATM> result = await _atmService.CreateAsync(atm);
        PrintResult(result, "ATM added.", a => $"Location: {a.Location} - Status: {a.Status} - Cash available: {a.CashAvailable:0.00}");
        return true;
    }

    private async Task<bool> EditATMAsync()
    {
        ConsoleHelper.PrintHeader("Edit ATM");
        IReadOnlyList<ATM> atms = await _atmService.ListAsync();
        ATM? selected = MenuHelper.PickPaged(atms, a => $"{a.Location} - {a.Status} - cash {a.CashAvailable:0.00}", "ATM");
        if (selected is null)
        {
            return true;
        }

        string? location = MenuHelper.ReadOptionalText($"Location [{selected.Location}]");
        if (!string.IsNullOrWhiteSpace(location))
        {
            selected.Location = location;
        }

        decimal cashAvailable = MenuHelper.ReadDecimalOrDefault("Cash available", selected.CashAvailable);
        selected.CashAvailable = cashAvailable;
        Result<ATM> result = await _atmService.UpdateAsync(selected);
        PrintResult(result, "ATM updated.", a => $"Location: {a.Location} - Status: {a.Status} - Cash available: {a.CashAvailable:0.00}");
        return true;
    }

    internal Menu BuildATMTransactionsMenu()
    {
        return new Menu("ATM Transactions", "Main > Cards & ATMs > ATM Transactions", new List<MenuItem>
        {
            new("List ATM transactions (paged)", () => ShowListAsync("ATM Transactions", async () => await _unitOfWork.ATMTransactions.GetAllAsync(), t => $"{t.TransactionType} - {t.Amount:0.00} - {t.TransactionDate:yyyy-MM-dd HH:mm}")),
            new("ATM withdraw", ATMWithdrawAsync),
            new("ATM deposit", ATMDepositAsync)
        });
    }

    private async Task<ATM?> PickATMAsync()
    {
        IReadOnlyList<ATM> atms = await _atmService.ListAsync();
        return MenuHelper.PickPaged(atms, a => $"{a.Location} - {a.Status} - cash {a.CashAvailable:0.00}", "ATM");
    }

    private async Task<Card?> PickCardAsync()
    {
        IReadOnlyList<Card> cards = await _cardService.ListAsync();
        return MenuHelper.PickPaged(cards, c => $"{c.CardNumber} - {c.CardType} - {c.Status} - expiry {c.ExpiryDate:yyyy-MM-dd}", "card");
    }

    private async Task<bool> ATMWithdrawAsync()
    {
        ConsoleHelper.PrintHeader("ATM Withdraw");
        ATM? atm = await PickATMAsync();
        if (atm is null)
        {
            return true;
        }

        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        Card? card = await PickCardAsync();
        if (card is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        Result<ATMTransaction> result = await _atmService.WithdrawAsync(atm.Id, account.Id, card.Id, amount);
        PrintResult(result, "ATM withdrawal completed.", t => $"Amount: {t.Amount:0.00} - ATM location: {atm.Location} - New balance: {account.Balance.Amount - t.Amount:0.00}");
        return true;
    }

    private async Task<bool> ATMDepositAsync()
    {
        ConsoleHelper.PrintHeader("ATM Deposit");
        ATM? atm = await PickATMAsync();
        if (atm is null)
        {
            return true;
        }

        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        Card? card = await PickCardAsync();
        if (card is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        Result<ATMTransaction> result = await _atmService.DepositAsync(atm.Id, account.Id, card.Id, amount);
        PrintResult(result, "ATM deposit completed.", t => $"Amount: {t.Amount:0.00} - ATM location: {atm.Location} - New balance: {account.Balance.Amount + t.Amount:0.00}");
        return true;
    }

    internal Menu BuildDisputesMenu()
    {
        return new Menu("Card Disputes", "Main > Cards & ATMs > Card Disputes", new List<MenuItem>
        {
            new("List card disputes (paged)", () => ShowListAsync("Card Disputes", () => _disputeService.ListAsync(), d => $"{d.Reason} - {d.Amount:0.00} - {d.Status} - filed {d.FiledAt:yyyy-MM-dd}")),
            new("Search card disputes", SearchDisputeAsync),
            new("Add card dispute", AddDisputeAsync),
            new("View card dispute details", () => ViewEntityAsync("View Card Dispute", () => _disputeService.ListAsync(), d => $"{d.Reason} - {d.Amount:0.00} - {d.Status} - filed {d.FiledAt:yyyy-MM-dd}", "card dispute", d => { System.Console.WriteLine($"Reason: {d.Reason}"); System.Console.WriteLine($"Amount: {d.Amount:0.00}"); System.Console.WriteLine($"Status: {d.Status}"); System.Console.WriteLine($"Filed at: {d.FiledAt:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Resolved at: {d.ResolvedAt:yyyy-MM-dd HH:mm}"); })),
            new("Edit card dispute", EditDisputeAsync),
            new("Resolve card dispute", () => ChangeDisputeStatusAsync(1)),
            new("Close card dispute", () => ChangeDisputeStatusAsync(2)),
            new("Delete card dispute", () => DeleteEntityAsync("Delete Card Dispute", () => _disputeService.ListAsync(), d => $"{d.Reason} - {d.Amount:0.00} - {d.Status} - filed {d.FiledAt:yyyy-MM-dd}", "card dispute", id => _disputeService.DeleteAsync(id), "CardDispute")),
            new("Restore card dispute", () => RestoreEntityAsync("Restore Card Dispute", id => _disputeService.RestoreAsync(id), "CardDispute"))
        });
    }

    private async Task<bool> SearchDisputeAsync()
    {
        ConsoleHelper.PrintHeader("Search Card Disputes");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<CardDispute> disputes = await _disputeService.SearchAsync(term);
        MenuHelper.BrowsePaged(disputes, d => $"{d.Reason} - {d.Amount:0.00} - {d.Status} - filed {d.FiledAt:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddDisputeAsync()
    {
        ConsoleHelper.PrintHeader("Add Card Dispute");
        Card? card = await PickCardAsync();
        if (card is null)
        {
            return true;
        }

        bool linkTransaction = MenuHelper.Confirm("Link a transaction?");
        Guid? transactionId = null;
        if (linkTransaction)
        {
            IReadOnlyList<Transaction> transactions = await _transactionService.ListAsync();
            Transaction? transaction = MenuHelper.PickPaged(transactions, t => $"{t.TransactionDate:yyyy-MM-dd HH:mm} - {t.TransactionType} - {t.Amount.Amount:0.00} - {t.Reference} - balance after {t.BalanceAfter.Amount:0.00}", "transaction");
            if (transaction is not null)
            {
                transactionId = transaction.Id;
            }
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        DisputeReason reason = MenuHelper.ReadEnum<DisputeReason>("Reason");
        CardDispute dispute = new()
        {
            CardId = card.Id,
            TransactionId = transactionId,
            Amount = amount,
            Reason = reason,
            Status = DisputeStatus.Open,
            FiledAt = DateTime.UtcNow
        };
        Result<CardDispute> result = await _disputeService.CreateAsync(dispute);
        PrintResult(result, "Card dispute added.", d => $"Card number: {card.CardNumber} - Reason: {d.Reason} - Amount: {d.Amount:0.00} - Status: {d.Status}" + (d.TransactionId is null ? " - No transaction linked." : " - Transaction linked."));
        return true;
    }

    private async Task<bool> EditDisputeAsync()
    {
        ConsoleHelper.PrintHeader("Edit Card Dispute");
        IReadOnlyList<CardDispute> disputes = await _disputeService.ListAsync();
        CardDispute? selected = MenuHelper.PickPaged(disputes, d => $"{d.Reason} - {d.Amount:0.00} - {d.Status} - filed {d.FiledAt:yyyy-MM-dd}", "card dispute");
        if (selected is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimalOrDefault("Amount", selected.Amount);
        selected.Amount = amount;
        Result<CardDispute> result = await _disputeService.UpdateAsync(selected);
        PrintResult(result, "Card dispute updated.", d => $"Reason: {d.Reason} - Amount: {d.Amount:0.00} - Status: {d.Status}");
        return true;
    }

    private async Task<bool> ChangeDisputeStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Card Dispute Status");
        IReadOnlyList<CardDispute> disputes = await _disputeService.ListAsync();
        CardDispute? selected = MenuHelper.PickPaged(disputes, d => $"{d.Reason} - {d.Amount:0.00} - {d.Status} - filed {d.FiledAt:yyyy-MM-dd}", "card dispute");
        if (selected is null)
        {
            return true;
        }

        Result<CardDispute> result = action == 1
            ? await _disputeService.ResolveAsync(selected.Id)
            : await _disputeService.CloseAsync(selected.Id);
        PrintResult(result, action == 1 ? "Card dispute resolved." : "Card dispute closed.", d => $"Reason: {d.Reason} - Amount: {d.Amount:0.00} - Status: {d.Status}");
        return true;
    }
    internal Menu BuildCreditCardsMenu()
    {
        return new Menu("Credit Cards", "Main > Cards & ATMs > Credit Cards", new List<MenuItem>
        {
            new("List credit cards (paged)", () => ShowListAsync("Credit Cards", () => _creditCardService.ListAsync(), c => $"{c.CardNumber} - limit {c.CreditLimit:0.00} - available {c.AvailableCredit:0.00} - used {c.UsedCredit:0.00} - {c.Status}")),
            new("Search credit cards", SearchCreditCardAsync),
            new("Add credit card", AddCreditCardAsync),
            new("View credit card details", () => ViewEntityAsync("View Credit Card", () => _creditCardService.ListAsync(), c => $"{c.CardNumber} - limit {c.CreditLimit:0.00} - available {c.AvailableCredit:0.00} - used {c.UsedCredit:0.00} - {c.Status}", "credit card", PrintCreditCardDetails)),
            new("Edit credit card", EditCreditCardAsync),
            new("Delete credit card", () => DeleteEntityAsync("Delete Credit Card", () => _creditCardService.ListAsync(), c => $"{c.CardNumber} - limit {c.CreditLimit:0.00} - available {c.AvailableCredit:0.00} - used {c.UsedCredit:0.00} - {c.Status}", "credit card", id => _creditCardService.DeleteAsync(id), "CreditCard")),
            new("Restore credit card", () => RestoreEntityAsync("Restore Credit Card", id => _creditCardService.RestoreAsync(id), "CreditCard")),
            new("Purchase with credit card", PurchaseCreditCardAsync),
            new("Reverse credit card purchase", ReverseCreditCardAsync),
            new("Pay credit card bill", PayCreditCardBillAsync),
            new("List credit card transactions", ListCreditCardTransactionsAsync)
        });
    }

    private static void PrintCreditCardDetails(CreditCard card)
    {
        System.Console.WriteLine($"Card number: {card.CardNumber}");
        System.Console.WriteLine($"Credit limit: {card.CreditLimit:0.00}");
        System.Console.WriteLine($"Available credit: {card.AvailableCredit:0.00}");
        System.Console.WriteLine($"Used credit: {card.UsedCredit:0.00}");
        System.Console.WriteLine($"Interest rate: {card.InterestRate:0.00}");
        System.Console.WriteLine($"Minimum due: {card.MinimumDue:0.00}");
        System.Console.WriteLine($"Due date: {card.DueDate:yyyy-MM-dd}");
        System.Console.WriteLine($"Status: {card.Status}");
        System.Console.WriteLine($"Expiry date: {card.ExpiryDate:yyyy-MM-dd}");
    }

    private async Task<bool> SearchCreditCardAsync()
    {
        ConsoleHelper.PrintHeader("Search Credit Cards");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<CreditCard> cards = await _creditCardService.ListAsync();
        IReadOnlyList<CreditCard> matched = cards.Where(c => c.CardNumber.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(matched, c => $"{c.CardNumber} - limit {c.CreditLimit:0.00} - available {c.AvailableCredit:0.00} - used {c.UsedCredit:0.00} - {c.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddCreditCardAsync()
    {
        ConsoleHelper.PrintHeader("Add Credit Card");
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

        string cardNumber = MenuHelper.ReadRequiredText("Card number");
        decimal creditLimit = MenuHelper.ReadDecimal("Credit limit");
        decimal usedCredit = MenuHelper.ReadDecimalOrDefault("Used credit", 0);
        decimal interestRate = MenuHelper.ReadDecimal("Interest rate");
        decimal minimumDue = MenuHelper.ReadDecimal("Minimum due");
        DateTime dueDate = MenuHelper.ReadDate("Due date");
        DateTime expiryDate = MenuHelper.ReadDate("Expiry date");
        CreditCard card = new()
        {
            CustomerId = customer.Id,
            AccountId = account.Id,
            CardNumber = cardNumber,
            CreditLimit = creditLimit,
            UsedCredit = usedCredit,
            InterestRate = interestRate,
            MinimumDue = minimumDue,
            DueDate = dueDate,
            ExpiryDate = expiryDate
        };
        Result<CreditCard> result = await _creditCardService.CreateAsync(card);
        PrintResult(result, "Credit card added.", c => $"Card number: {c.CardNumber} - Credit limit: {c.CreditLimit:0.00} - Available credit: {c.AvailableCredit:0.00}");
        return true;
    }

    private async Task<bool> EditCreditCardAsync()
    {
        ConsoleHelper.PrintHeader("Edit Credit Card");
        IReadOnlyList<CreditCard> cards = await _creditCardService.ListAsync();
        CreditCard? selected = MenuHelper.PickPaged(cards, c => $"{c.CardNumber} - limit {c.CreditLimit:0.00} - available {c.AvailableCredit:0.00} - used {c.UsedCredit:0.00} - {c.Status}", "credit card");
        if (selected is null)
        {
            return true;
        }

        selected.CreditLimit = MenuHelper.ReadDecimalOrDefault("Credit limit", selected.CreditLimit);
        selected.AvailableCredit = selected.CreditLimit - selected.UsedCredit;
        selected.InterestRate = MenuHelper.ReadDecimalOrDefault("Interest rate", selected.InterestRate);
        selected.MinimumDue = MenuHelper.ReadDecimalOrDefault("Minimum due", selected.MinimumDue);
        selected.DueDate = MenuHelper.ReadDate("Due date");
        Result<CreditCard> result = await _creditCardService.UpdateAsync(selected);
        PrintResult(result, "Credit card updated.", c => $"Card number: {c.CardNumber} - Credit limit: {c.CreditLimit:0.00} - Available credit: {c.AvailableCredit:0.00} - Used credit: {c.UsedCredit:0.00}");
        return true;
    }

    private async Task<bool> PurchaseCreditCardAsync()
    {
        ConsoleHelper.PrintHeader("Purchase with Credit Card");
        IReadOnlyList<CreditCard> cards = await _creditCardService.ListAsync();
        CreditCard? selected = MenuHelper.PickPaged(cards, c => $"{c.CardNumber} - limit {c.CreditLimit:0.00} - available {c.AvailableCredit:0.00} - used {c.UsedCredit:0.00} - {c.Status}", "credit card");
        if (selected is null)
        {
            return true;
        }

        string merchant = MenuHelper.ReadRequiredText("Merchant name");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        Result<CreditCardTransaction> result = await _creditCardService.PurchaseAsync(selected.Id, merchant, amount);
        PrintResult(result, "Purchase completed.", t => $"Merchant: {t.MerchantName} - Amount: {t.Amount:0.00} - Available credit: {selected.AvailableCredit - t.Amount:0.00}");
        return true;
    }

    private async Task<bool> ReverseCreditCardAsync()
    {
        ConsoleHelper.PrintHeader("Reverse Credit Card Purchase");
        IReadOnlyList<CreditCard> cards = await _creditCardService.ListAsync();
        CreditCard? selected = MenuHelper.PickPaged(cards, c => $"{c.CardNumber} - limit {c.CreditLimit:0.00} - available {c.AvailableCredit:0.00} - used {c.UsedCredit:0.00} - {c.Status}", "credit card");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<CreditCardTransaction> transactions = await _creditCardService.ListTransactionsAsync(selected.Id);
        CreditCardTransaction? transaction = MenuHelper.PickPaged(transactions, t => $"{t.TransactionDate:yyyy-MM-dd HH:mm} - {t.MerchantName} - {t.Amount:0.00} - {t.Type} - {t.Status}", "transaction");
        if (transaction is null)
        {
            return true;
        }

        Result<CreditCardTransaction> result = await _creditCardService.ReverseAsync(selected.Id, transaction.Id);
        PrintResult(result, "Purchase reversed.", t => $"Merchant: {t.MerchantName} - Amount: {t.Amount:0.00} - Available credit: {selected.AvailableCredit + t.Amount:0.00}");
        return true;
    }

    private async Task<bool> PayCreditCardBillAsync()
    {
        ConsoleHelper.PrintHeader("Pay Credit Card Bill");
        IReadOnlyList<CreditCard> cards = await _creditCardService.ListAsync();
        CreditCard? selected = MenuHelper.PickPaged(cards, c => $"{c.CardNumber} - limit {c.CreditLimit:0.00} - available {c.AvailableCredit:0.00} - used {c.UsedCredit:0.00} - {c.Status}", "credit card");
        if (selected is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Payment amount");
        Result<CreditCardTransaction> result = await _creditCardService.PayBillAsync(selected.Id, amount);
        PrintResult(result, "Credit card bill paid.", t => $"Amount paid: {t.Amount:0.00} - Available credit: {selected.AvailableCredit + t.Amount:0.00} - Used credit: {selected.UsedCredit - t.Amount:0.00}");
        return true;
    }

    private async Task<bool> ListCreditCardTransactionsAsync()
    {
        ConsoleHelper.PrintHeader("Credit Card Transactions");
        IReadOnlyList<CreditCard> cards = await _creditCardService.ListAsync();
        CreditCard? selected = MenuHelper.PickPaged(cards, c => $"{c.CardNumber} - limit {c.CreditLimit:0.00} - available {c.AvailableCredit:0.00} - used {c.UsedCredit:0.00} - {c.Status}", "credit card");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<CreditCardTransaction> transactions = await _creditCardService.ListTransactionsAsync(selected.Id);
        MenuHelper.BrowsePaged(transactions, t => $"{t.TransactionDate:yyyy-MM-dd HH:mm} - {t.MerchantName} - {t.Amount:0.00} - {t.Type} - {t.Status}", "Card transactions");
        return true;
    }

}
