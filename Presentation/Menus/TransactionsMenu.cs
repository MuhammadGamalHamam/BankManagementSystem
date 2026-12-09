using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class TransactionsMenu : SectionMenuBase
{
    private readonly IAccountService _accountService;
    private readonly ITransactionService _transactionService;
    private readonly ITransferService _transferService;
    private readonly IFeeService _feeService;
    private readonly IInterestService _interestService;
    private readonly IExchangeService _exchangeService;
    private readonly IForeignExchangeService _foreignExchangeService;
    private readonly IConditionalPaymentService _conditionalPaymentService;

    public TransactionsMenu(IAuditService auditService,
        IAccountService accountService,
        ITransactionService transactionService,
        ITransferService transferService,
        IFeeService feeService,
        IInterestService interestService,
        IExchangeService exchangeService,
        IForeignExchangeService foreignExchangeService,
        IConditionalPaymentService conditionalPaymentService) : base(auditService)
    {
        _accountService = accountService;
        _transactionService = transactionService;
        _transferService = transferService;
        _feeService = feeService;
        _interestService = interestService;
        _exchangeService = exchangeService;
        _foreignExchangeService = foreignExchangeService;
        _conditionalPaymentService = conditionalPaymentService;
    }

    internal Menu BuildTransactionsMenu()
    {
        return new Menu("Transactions", "Main > Transactions", new List<MenuItem>
        {
            new("List transactions (paged)", () => ShowListAsync("Transactions", () => _transactionService.ListAsync(), t => $"{t.TransactionDate:yyyy-MM-dd HH:mm} - {t.TransactionType} - {t.Amount.Amount:0.00} - balance after {t.BalanceAfter.Amount:0.00} - {t.Reference}")),
            new("List transactions by account", ListTransactionsByAccountAsync),
            new("Deposit", DepositAsync),
            new("Withdraw", WithdrawAsync),
            new("Transfers", () => RunSubmenuAsync(BuildTransfersMenu())),
            new("Fees", () => RunSubmenuAsync(BuildFeesMenu())),
            new("Interest accruals", () => RunSubmenuAsync(BuildInterestMenu())),
            new("Exchange rates", () => RunSubmenuAsync(BuildExchangeMenu())),
            new("Foreign exchange transactions", () => RunSubmenuAsync(BuildForeignExchangeMenu())),
            new("Conditional scheduled payments", () => RunSubmenuAsync(BuildConditionalPaymentsMenu()))
        });
    }

    private async Task<bool> ListTransactionsByAccountAsync()
    {
        ConsoleHelper.PrintHeader("Transactions by Account");
        IReadOnlyList<Account> accounts = await _accountService.ListAsync();
        Account? selected = MenuHelper.PickPaged(accounts, a => $"{a.AccountNumber} - balance {a.Balance.Amount:0.00}", "account");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<Transaction> transactions = await _transactionService.ListByAccountAsync(selected.Id);
        MenuHelper.BrowsePaged(transactions, t => $"{t.TransactionDate:yyyy-MM-dd HH:mm} - {t.TransactionType} - {t.Amount.Amount:0.00} - balance after {t.BalanceAfter.Amount:0.00} - {t.Reference}", "Account transactions");
        return true;
    }

    internal async Task<bool> DepositAsync()
    {
        ConsoleHelper.PrintHeader("Deposit");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        string description = MenuHelper.ReadRequiredText("Description");
        Result<Transaction> result = await _transactionService.DepositAsync(account.Id, amount, description);
        if (PrintResult(result, $"Deposit completed. New balance: {result.Value?.BalanceAfter.Amount:0.00}.", t => $"Reference: {t.Reference} - Amount: {t.Amount.Amount:0.00} {t.Amount.Currency} - Date: {t.TransactionDate:yyyy-MM-dd HH:mm}"))
        {
            await LogAuditAsync("Transaction", result.Value!.Id, "Created", $"Deposit {amount:0.00} to account {account.AccountNumber}.");
        }

        return true;
    }

    internal async Task<bool> WithdrawAsync()
    {
        ConsoleHelper.PrintHeader("Withdraw");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        string description = MenuHelper.ReadRequiredText("Description");
        Result<Transaction> result = await _transactionService.WithdrawAsync(account.Id, amount, description);
        if (PrintResult(result, $"Withdrawal completed. New balance: {result.Value?.BalanceAfter.Amount:0.00}.", t => $"Reference: {t.Reference} - Amount: {t.Amount.Amount:0.00} {t.Amount.Currency} - Date: {t.TransactionDate:yyyy-MM-dd HH:mm}"))
        {
            await LogAuditAsync("Transaction", result.Value!.Id, "Created", $"Withdrawal {amount:0.00} from account {account.AccountNumber}.");
        }

        return true;
    }

    internal Menu BuildTransfersMenu()
    {
        return new Menu("Transfers", "Main > Transactions > Transfers", new List<MenuItem>
        {
            new("List transfers (paged)", () => ShowListAsync("Transfers", () => _transferService.ListAsync(), t => $"{t.Reference} - {t.Amount.Amount:0.00} - {t.Status} - {t.TransferDate:yyyy-MM-dd HH:mm}")),
            new("Make transfer", MakeTransferAsync),
            new("View transfer details", () => ViewEntityAsync("View Transfer", () => _transferService.ListAsync(), t => $"{t.Reference} - {t.Amount.Amount:0.00} - {t.Status} - {t.TransferDate:yyyy-MM-dd HH:mm}", "transfer", t => { System.Console.WriteLine($"Reference: {t.Reference}"); System.Console.WriteLine($"Amount: {t.Amount.Amount:0.00}"); System.Console.WriteLine($"Status: {t.Status}"); System.Console.WriteLine($"Transfer date: {t.TransferDate:yyyy-MM-dd HH:mm}"); }))
        });
    }

    private async Task<bool> MakeTransferAsync()
    {
        ConsoleHelper.PrintHeader("Make Transfer");
        System.Console.WriteLine("Source account:");
        Account? fromAccount = await PickAccountAsync(_accountService);
        if (fromAccount is null)
        {
            return true;
        }

        System.Console.WriteLine("Destination account:");
        Account? toAccount = await PickAccountAsync(_accountService);
        if (toAccount is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        string reference = MenuHelper.ReadRequiredText("Reference");
        Result<Transfer> result = await _transferService.TransferAsync(fromAccount.Id, toAccount.Id, amount, reference);
        if (PrintResult(result, "Transfer completed.", t => $"Reference: {t.Reference} - Amount: {t.Amount.Amount:0.00} {t.Amount.Currency} - From: {fromAccount.AccountNumber} - To: {toAccount.AccountNumber} - Status: {t.Status} - Date: {t.TransferDate:yyyy-MM-dd HH:mm}"))
        {
            await LogAuditAsync("Transfer", result.Value!.Id, "Created", $"Transfer {amount:0.00} from {fromAccount.AccountNumber} to {toAccount.AccountNumber}.");
        }

        return true;
    }

    internal Menu BuildFeesMenu()
    {
        return new Menu("Fees", "Main > Transactions > Fees", new List<MenuItem>
        {
            new("List fees (paged)", () => ShowListAsync("Fees", () => _feeService.ListAsync(), f => $"{f.FeeType} - {f.Amount:0.00} - {f.FeeDate:yyyy-MM-dd} - {f.Description}")),
            new("List fees by account", ListFeesByAccountAsync),
            new("Add fee", AddFeeAsync),
            new("View fee details", () => ViewEntityAsync("View Fee", () => _feeService.ListAsync(), f => $"{f.FeeType} - {f.Amount:0.00} - {f.FeeDate:yyyy-MM-dd} - {f.Description}", "fee", f => { System.Console.WriteLine($"Type: {f.FeeType}"); System.Console.WriteLine($"Amount: {f.Amount:0.00}"); System.Console.WriteLine($"Fee date: {f.FeeDate:yyyy-MM-dd}"); System.Console.WriteLine($"Description: {f.Description}"); })),
            new("Delete fee", () => DeleteEntityAsync("Delete Fee", () => _feeService.ListAsync(), f => $"{f.FeeType} - {f.Amount:0.00} - {f.FeeDate:yyyy-MM-dd} - {f.Description}", "fee", id => _feeService.DeleteAsync(id), "Fee")),
            new("Restore fee", () => RestoreEntityAsync("Restore Fee", id => _feeService.RestoreAsync(id), "Fee"))
        });
    }

    private async Task<bool> ListFeesByAccountAsync()
    {
        ConsoleHelper.PrintHeader("Fees by Account");
        Account? selected = await PickAccountAsync(_accountService);
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<Fee> fees = await _feeService.ListByAccountAsync(selected.Id);
        MenuHelper.BrowsePaged(fees, f => $"{f.FeeType} - {f.Amount:0.00} - {f.FeeDate:yyyy-MM-dd} - {f.Description}", "Account fees");
        return true;
    }

    private async Task<bool> AddFeeAsync()
    {
        ConsoleHelper.PrintHeader("Add Fee");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        FeeType feeType = MenuHelper.ReadEnum<FeeType>("Fee type");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        DateTime feeDate = MenuHelper.ReadDate("Fee date");
        string description = MenuHelper.ReadRequiredText("Description");
        Fee fee = new()
        {
            AccountId = account.Id,
            FeeType = feeType,
            Amount = amount,
            FeeDate = feeDate,
            Description = description
        };
        Result<Fee> result = await _feeService.CreateAsync(fee);
        PrintResult(result, "Fee added.", f => $"Type: {f.FeeType} - Amount: {f.Amount:0.00} - Date: {f.FeeDate:yyyy-MM-dd} - Description: {f.Description}");
        return true;
    }

    internal Menu BuildInterestMenu()
    {
        return new Menu("Interest Accruals", "Main > Transactions > Interest Accruals", new List<MenuItem>
        {
            new("List interest accruals (paged)", () => ShowListAsync("Interest Accruals", () => _interestService.ListAsync(), a => $"{a.Period} - rate {a.Rate:0.00} - {a.Amount:0.00} - posted {a.PostedAt:yyyy-MM-dd}")),
            new("List interest accruals by account", ListInterestByAccountAsync),
            new("Accrue monthly interest", AccrueMonthlyInterestAsync),
            new("Total interest for period", TotalInterestAsync)
        });
    }

    private async Task<bool> ListInterestByAccountAsync()
    {
        ConsoleHelper.PrintHeader("Interest Accruals by Account");
        Account? selected = await PickAccountAsync(_accountService);
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<InterestAccrual> accruals = await _interestService.ListByAccountAsync(selected.Id);
        MenuHelper.BrowsePaged(accruals, a => $"{a.Period} - rate {a.Rate:0.00} - {a.Amount:0.00} - posted {a.PostedAt:yyyy-MM-dd}", "Account interest accruals");
        return true;
    }

    private async Task<bool> AccrueMonthlyInterestAsync()
    {
        ConsoleHelper.PrintHeader("Accrue Monthly Interest");
        string period = MenuHelper.ReadRequiredText("Period (YYYY-MM)");
        int count = await _interestService.AccrueMonthlyAsync(period);
        decimal total = await _interestService.TotalInterestAsync(period);
        if (count == 0)
        {
            ConsoleHelper.PrintSuccess($"No interest accruals created for period {period} (no eligible savings accounts or already accrued). Total interest for {period}: {total:0.00}.");
        }
        else
        {
            ConsoleHelper.PrintSuccess($"{count} interest accruals created for period {period}.");
            ConsoleHelper.PrintDetails($"Total interest for {period}: {total:0.00}.");
        }
        return true;
    }

    private async Task<bool> TotalInterestAsync()
    {
        ConsoleHelper.PrintHeader("Total Interest for Period");
        string period = MenuHelper.ReadRequiredText("Period (YYYY-MM)");
        decimal total = await _interestService.TotalInterestAsync(period);
        System.Console.WriteLine($"Total interest for {period}: {total:0.00}");
        MenuHelper.Pause();
        return true;
    }

    internal Menu BuildExchangeMenu()
    {
        return new Menu("Exchange Rates", "Main > Transactions > Exchange Rates", new List<MenuItem>
        {
            new("List exchange rates (paged)", () => ShowListAsync("Exchange Rates", () => _exchangeService.ListAsync(), r => $"{r.CurrencyFrom} -> {r.CurrencyTo} : {r.Rate:0.000000} - {r.EffectiveDate:yyyy-MM-dd}")),
            new("Add exchange rate", AddExchangeRateAsync),
            new("View exchange rate details", () => ViewEntityAsync("View Exchange Rate", () => _exchangeService.ListAsync(), r => $"{r.CurrencyFrom} -> {r.CurrencyTo} : {r.Rate:0.000000} - {r.EffectiveDate:yyyy-MM-dd}", "exchange rate", r => { System.Console.WriteLine($"From: {r.CurrencyFrom}"); System.Console.WriteLine($"To: {r.CurrencyTo}"); System.Console.WriteLine($"Rate: {r.Rate:0.000000}"); System.Console.WriteLine($"Effective date: {r.EffectiveDate:yyyy-MM-dd}"); })),
            new("Edit exchange rate", EditExchangeRateAsync),
            new("Get exchange rate", GetExchangeRateAsync),
            new("Convert amount", ConvertAmountAsync),
            new("Delete exchange rate", () => DeleteEntityAsync("Delete Exchange Rate", () => _exchangeService.ListAsync(), r => $"{r.CurrencyFrom} -> {r.CurrencyTo} : {r.Rate:0.000000} - {r.EffectiveDate:yyyy-MM-dd}", "exchange rate", id => _exchangeService.DeleteAsync(id), "ExchangeRate")),
            new("Restore exchange rate", () => RestoreEntityAsync("Restore Exchange Rate", id => _exchangeService.RestoreAsync(id), "ExchangeRate"))
        });
    }

    private async Task<bool> AddExchangeRateAsync()
    {
        ConsoleHelper.PrintHeader("Add Exchange Rate");
        string currencyFrom = MenuHelper.ReadRequiredText("Currency from (e.g. EGP)");
        string currencyTo = MenuHelper.ReadRequiredText("Currency to (e.g. USD)");
        decimal rate = MenuHelper.ReadDecimal("Rate");
        DateTime effectiveDate = MenuHelper.ReadDate("Effective date");
        ExchangeRate exchangeRate = new()
        {
            CurrencyFrom = currencyFrom,
            CurrencyTo = currencyTo,
            Rate = rate,
            EffectiveDate = effectiveDate
        };
        Result<ExchangeRate> result = await _exchangeService.CreateAsync(exchangeRate);
        PrintResult(result, "Exchange rate added.", r => $"Pair: {r.CurrencyFrom} -> {r.CurrencyTo} - Rate: {r.Rate:0.000000} - Effective date: {r.EffectiveDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> EditExchangeRateAsync()
    {
        ConsoleHelper.PrintHeader("Edit Exchange Rate");
        IReadOnlyList<ExchangeRate> rates = await _exchangeService.ListAsync();
        ExchangeRate? selected = MenuHelper.PickPaged(rates, r => $"{r.CurrencyFrom} -> {r.CurrencyTo} : {r.Rate:0.000000} - {r.EffectiveDate:yyyy-MM-dd}", "exchange rate");
        if (selected is null)
        {
            return true;
        }

        decimal rate = MenuHelper.ReadDecimalOrDefault("Rate", selected.Rate);
        selected.Rate = rate;
        Result<ExchangeRate> result = await _exchangeService.UpdateAsync(selected);
        PrintResult(result, "Exchange rate updated.", r => $"Pair: {r.CurrencyFrom} -> {r.CurrencyTo} - Rate: {r.Rate:0.000000} - Effective date: {r.EffectiveDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> GetExchangeRateAsync()
    {
        ConsoleHelper.PrintHeader("Get Exchange Rate");
        string currencyFrom = MenuHelper.ReadRequiredText("Currency from");
        string currencyTo = MenuHelper.ReadRequiredText("Currency to");
        DateTime date = MenuHelper.ReadDate("Date");
        Result<decimal> result = await _exchangeService.GetRateAsync(currencyFrom, currencyTo, date);
        if (result.IsSuccess)
        {
            System.Console.WriteLine($"Rate {currencyFrom} -> {currencyTo} on {date:yyyy-MM-dd}: {result.Value:0.000000}");
        }
        else
        {
            ConsoleHelper.PrintError(result.Error ?? "No exchange rate found.");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> ConvertAmountAsync()
    {
        ConsoleHelper.PrintHeader("Convert Amount");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        string currencyFrom = MenuHelper.ReadRequiredText("Currency from");
        string currencyTo = MenuHelper.ReadRequiredText("Currency to");
        DateTime date = MenuHelper.ReadDate("Date");
        Result<decimal> result = await _exchangeService.ConvertAsync(amount, currencyFrom, currencyTo, date);
        if (result.IsSuccess)
        {
            System.Console.WriteLine($"{amount:0.00} {currencyFrom} = {result.Value:0.00} {currencyTo}");
        }
        else
        {
            ConsoleHelper.PrintError(result.Error ?? "Conversion failed.");
        }

        MenuHelper.Pause();
        return true;
    }

    internal Menu BuildForeignExchangeMenu()
    {
        return new Menu("Foreign Exchange Transactions", "Main > Transactions > Foreign Exchange Transactions", new List<MenuItem>
        {
            new("List FX transactions (paged)", () => ShowListAsync("Foreign Exchange Transactions", () => _foreignExchangeService.ListAsync(), f => $"{f.FromCurrency} -> {f.ToCurrency} : {f.Rate:0.000000} - {f.Amount:0.00} = {f.ConvertedAmount:0.00}")),
            new("Search FX transactions", SearchForeignExchangeAsync),
            new("Add FX transaction", AddForeignExchangeAsync),
            new("View FX transaction details", () => ViewEntityAsync("View FX Transaction", () => _foreignExchangeService.ListAsync(), f => $"{f.FromCurrency} -> {f.ToCurrency} : {f.Rate:0.000000} - {f.Amount:0.00} = {f.ConvertedAmount:0.00}", "FX transaction", f => { System.Console.WriteLine($"From: {f.FromCurrency}"); System.Console.WriteLine($"To: {f.ToCurrency}"); System.Console.WriteLine($"Rate: {f.Rate:0.000000}"); System.Console.WriteLine($"Amount: {f.Amount:0.00}"); System.Console.WriteLine($"Converted amount: {f.ConvertedAmount:0.00}"); System.Console.WriteLine($"Transaction date: {f.TransactionDate:yyyy-MM-dd HH:mm}"); })),
            new("Edit FX transaction", EditForeignExchangeAsync),
            new("Get latest exchange rate", GetLatestFxRateAsync),
            new("Delete FX transaction", () => DeleteEntityAsync("Delete FX Transaction", () => _foreignExchangeService.ListAsync(), f => $"{f.FromCurrency} -> {f.ToCurrency} : {f.Rate:0.000000} - {f.Amount:0.00} = {f.ConvertedAmount:0.00}", "FX transaction", id => _foreignExchangeService.DeleteAsync(id), "ForeignExchangeTransaction")),
            new("Restore FX transaction", () => RestoreEntityAsync("Restore FX Transaction", id => _foreignExchangeService.RestoreAsync(id), "ForeignExchangeTransaction"))
        });
    }

    private async Task<bool> SearchForeignExchangeAsync()
    {
        ConsoleHelper.PrintHeader("Search FX Transactions");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<ForeignExchangeTransaction> fxTransactions = await _foreignExchangeService.SearchAsync(term);
        MenuHelper.BrowsePaged(fxTransactions, f => $"{f.FromCurrency} -> {f.ToCurrency} : {f.Rate:0.000000} - {f.Amount:0.00} = {f.ConvertedAmount:0.00}", "Search results");
        return true;
    }

    private async Task<bool> AddForeignExchangeAsync()
    {
        ConsoleHelper.PrintHeader("Add FX Transaction");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        string fromCurrency = MenuHelper.ReadRequiredText("From currency (e.g. EGP)");
        string toCurrency = MenuHelper.ReadRequiredText("To currency (e.g. USD)");
        decimal rate = MenuHelper.ReadDecimal("Rate");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        ForeignExchangeTransaction fxTransaction = new()
        {
            AccountId = account.Id,
            FromCurrency = fromCurrency,
            ToCurrency = toCurrency,
            Rate = rate,
            Amount = amount,
            TransactionDate = DateTime.UtcNow
        };
        Result<ForeignExchangeTransaction> result = await _foreignExchangeService.CreateAsync(fxTransaction);
        PrintResult(result, "FX transaction added.", f => $"Pair: {f.FromCurrency} -> {f.ToCurrency} - Rate: {f.Rate:0.000000} - Amount: {f.Amount:0.00} - Converted amount: {f.ConvertedAmount:0.00} - Date: {f.TransactionDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> EditForeignExchangeAsync()
    {
        ConsoleHelper.PrintHeader("Edit FX Transaction");
        IReadOnlyList<ForeignExchangeTransaction> fxTransactions = await _foreignExchangeService.ListAsync();
        ForeignExchangeTransaction? selected = MenuHelper.PickPaged(fxTransactions, f => $"{f.FromCurrency} -> {f.ToCurrency} : {f.Rate:0.000000} - {f.Amount:0.00} = {f.ConvertedAmount:0.00}", "FX transaction");
        if (selected is null)
        {
            return true;
        }

        decimal rate = MenuHelper.ReadDecimalOrDefault("Rate", selected.Rate);
        selected.Rate = rate;
        decimal amount = MenuHelper.ReadDecimalOrDefault("Amount", selected.Amount);
        selected.Amount = amount;
        Result<ForeignExchangeTransaction> result = await _foreignExchangeService.UpdateAsync(selected);
        PrintResult(result, "FX transaction updated.", f => $"Pair: {f.FromCurrency} -> {f.ToCurrency} - Rate: {f.Rate:0.000000} - Amount: {f.Amount:0.00} - Converted amount: {f.ConvertedAmount:0.00} - Date: {f.TransactionDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> GetLatestFxRateAsync()
    {
        ConsoleHelper.PrintHeader("Latest Exchange Rate");
        string fromCurrency = MenuHelper.ReadRequiredText("From currency");
        string toCurrency = MenuHelper.ReadRequiredText("To currency");
        Result<decimal> result = await _foreignExchangeService.GetLatestRateAsync(fromCurrency, toCurrency);
        if (result.IsSuccess)
        {
            System.Console.WriteLine($"Latest rate {fromCurrency} -> {toCurrency}: {result.Value:0.000000}");
        }
        else
        {
            ConsoleHelper.PrintError(result.Error ?? "No exchange rate found.");
        }

        MenuHelper.Pause();
        return true;
    }

    internal Menu BuildConditionalPaymentsMenu()
    {
        return new Menu("Conditional Scheduled Payments", "Main > Transactions > Conditional Scheduled Payments", new List<MenuItem>
        {
            new("List conditional scheduled payments (paged)", () => ShowListAsync("Conditional Scheduled Payments", () => _conditionalPaymentService.ListAsync(), p => $"{p.PayeeName} - {p.Amount:0.00} - {p.ConditionType} {p.ConditionValue:0.00} - next {p.NextRunDate:yyyy-MM-dd} - {p.Status}")),
            new("Search conditional scheduled payments", SearchConditionalPaymentAsync),
            new("Add conditional scheduled payment", AddConditionalPaymentAsync),
            new("View conditional scheduled payment details", () => ViewEntityAsync("View Conditional Scheduled Payment", () => _conditionalPaymentService.ListAsync(), p => $"{p.PayeeName} - {p.Amount:0.00} - {p.ConditionType} {p.ConditionValue:0.00} - next {p.NextRunDate:yyyy-MM-dd} - {p.Status}", "conditional payment", PrintConditionalPaymentDetails)),
            new("Edit conditional scheduled payment", EditConditionalPaymentAsync),
            new("Delete conditional scheduled payment", () => DeleteEntityAsync("Delete Conditional Scheduled Payment", () => _conditionalPaymentService.ListAsync(), p => $"{p.PayeeName} - {p.Amount:0.00} - {p.ConditionType} {p.ConditionValue:0.00} - next {p.NextRunDate:yyyy-MM-dd} - {p.Status}", "conditional payment", id => _conditionalPaymentService.DeleteAsync(id), "ConditionalScheduledPayment")),
            new("Restore conditional scheduled payment", () => RestoreEntityAsync("Restore Conditional Scheduled Payment", id => _conditionalPaymentService.RestoreAsync(id), "ConditionalScheduledPayment")),
            new("Execute due conditional payments", ExecuteConditionalPaymentsAsync)
        });
    }

    private static void PrintConditionalPaymentDetails(ConditionalScheduledPayment payment)
    {
        System.Console.WriteLine($"Payee: {payment.PayeeName}");
        System.Console.WriteLine($"Amount: {payment.Amount:0.00}");
        System.Console.WriteLine($"Condition type: {payment.ConditionType}");
        System.Console.WriteLine($"Condition value: {payment.ConditionValue:0.00}");
        System.Console.WriteLine($"Next run date: {payment.NextRunDate:yyyy-MM-dd}");
        System.Console.WriteLine($"Status: {payment.Status}");
        System.Console.WriteLine($"Last run date: {payment.LastRunDate:yyyy-MM-dd}");
        System.Console.WriteLine($"Last run result: {payment.LastRunResult ?? "-"}");
    }

    private async Task<bool> SearchConditionalPaymentAsync()
    {
        ConsoleHelper.PrintHeader("Search Conditional Scheduled Payments");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<ConditionalScheduledPayment> payments = await _conditionalPaymentService.ListAsync();
        IReadOnlyList<ConditionalScheduledPayment> matched = payments.Where(p => p.PayeeName.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(matched, p => $"{p.PayeeName} - {p.Amount:0.00} - {p.ConditionType} {p.ConditionValue:0.00} - next {p.NextRunDate:yyyy-MM-dd} - {p.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddConditionalPaymentAsync()
    {
        ConsoleHelper.PrintHeader("Add Conditional Scheduled Payment");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        string payeeName = MenuHelper.ReadRequiredText("Payee name");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        ConditionalType conditionType = MenuHelper.ReadEnum<ConditionalType>("Condition type");
        decimal conditionValue = MenuHelper.ReadDecimal("Condition value");
        DateTime nextRunDate = MenuHelper.ReadDate("Next run date");
        ConditionalScheduledPayment payment = new()
        {
            AccountId = account.Id,
            PayeeName = payeeName,
            Amount = amount,
            ConditionType = conditionType,
            ConditionValue = conditionValue,
            NextRunDate = nextRunDate
        };
        Result<ConditionalScheduledPayment> result = await _conditionalPaymentService.CreateAsync(payment);
        PrintResult(result, "Conditional scheduled payment added.", p => $"Payee: {p.PayeeName} - Amount: {p.Amount:0.00} - Condition: {p.ConditionType} {p.ConditionValue:0.00} - Next run: {p.NextRunDate:yyyy-MM-dd} - Status: {p.Status}");
        return true;
    }

    private async Task<bool> EditConditionalPaymentAsync()
    {
        ConsoleHelper.PrintHeader("Edit Conditional Scheduled Payment");
        IReadOnlyList<ConditionalScheduledPayment> payments = await _conditionalPaymentService.ListAsync();
        ConditionalScheduledPayment? selected = MenuHelper.PickPaged(payments, p => $"{p.PayeeName} - {p.Amount:0.00} - {p.ConditionType} {p.ConditionValue:0.00} - next {p.NextRunDate:yyyy-MM-dd} - {p.Status}", "conditional payment");
        if (selected is null)
        {
            return true;
        }

        string? payeeName = MenuHelper.ReadOptionalText($"Payee name [{selected.PayeeName}]");
        if (!string.IsNullOrWhiteSpace(payeeName))
        {
            selected.PayeeName = payeeName;
        }

        selected.Amount = MenuHelper.ReadDecimalOrDefault("Amount", selected.Amount);
        selected.ConditionValue = MenuHelper.ReadDecimalOrDefault("Condition value", selected.ConditionValue);
        selected.NextRunDate = MenuHelper.ReadDate("Next run date");
        Result<ConditionalScheduledPayment> result = await _conditionalPaymentService.UpdateAsync(selected);
        PrintResult(result, "Conditional scheduled payment updated.", p => $"Payee: {p.PayeeName} - Amount: {p.Amount:0.00} - Condition: {p.ConditionType} {p.ConditionValue:0.00} - Next run: {p.NextRunDate:yyyy-MM-dd} - Status: {p.Status}");
        return true;
    }

    private async Task<bool> ExecuteConditionalPaymentsAsync()
    {
        ConsoleHelper.PrintHeader("Execute Due Conditional Payments");
        IReadOnlyList<ConditionalScheduledPayment> allPayments = await _conditionalPaymentService.ListAsync();
        IReadOnlyList<ConditionalScheduledPayment> duePayments = allPayments
            .Where(p => p.Status == ConditionalPaymentStatus.Active && p.NextRunDate.Date <= DateTime.Today)
            .ToList();
        int count = await _conditionalPaymentService.ExecuteDueAsync();
        if (count == 0)
        {
            ConsoleHelper.PrintSuccess("No conditional payments executed (none due or no condition met).");
        }
        else
        {
            ConsoleHelper.PrintSuccess($"{count} conditional payments executed.");
            IReadOnlyList<ConditionalScheduledPayment> updatedPayments = await _conditionalPaymentService.ListAsync();
            foreach (ConditionalScheduledPayment payment in updatedPayments)
            {
                bool wasDue = duePayments.Any(p => p.Id == payment.Id);
                bool wasExecuted = payment.LastRunDate?.Date == DateTime.Today && payment.LastRunResult == "Paid";
                if (wasDue && wasExecuted)
                {
                    ConsoleHelper.PrintDetails($"Paid: {payment.PayeeName} - {payment.Amount:0.00}");
                }
            }
        }
        return true;
    }

}
