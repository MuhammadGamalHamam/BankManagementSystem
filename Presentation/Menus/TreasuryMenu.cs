using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class TreasuryMenu : SectionMenuBase
{
    private readonly IEmployeeService _employeeService;
    private readonly IAccountService _accountService;
    private readonly IInternationalTransferService _internationalTransferService;
    private readonly IRateTierService _rateTierService;
    private readonly IInterestRateChangeService _interestRateChangeService;
    private readonly ITransferTrackingService _transferTrackingService;
    private readonly ReportsMenu _reportsMenu;

    public TreasuryMenu(IAuditService auditService,
        IEmployeeService employeeService,
        IAccountService accountService,
        IInternationalTransferService internationalTransferService,
        IRateTierService rateTierService,
        IInterestRateChangeService interestRateChangeService,
        ITransferTrackingService transferTrackingService,
        ReportsMenu reportsMenu) : base(auditService)
    {
        _employeeService = employeeService;
        _accountService = accountService;
        _internationalTransferService = internationalTransferService;
        _rateTierService = rateTierService;
        _interestRateChangeService = interestRateChangeService;
        _transferTrackingService = transferTrackingService;
        _reportsMenu = reportsMenu;
    }

    internal Menu BuildTreasuryMenu()
    {
        return new Menu("Treasury & International", "Main > Treasury & International", new List<MenuItem>
        {
            new("International transfers", () => RunSubmenuAsync(BuildInternationalTransfersMenu())),
            new("Transfer tracking", () => RunSubmenuAsync(BuildTransferTrackingMenu())),
            new("Interest rate tiers", () => RunSubmenuAsync(BuildRateTiersMenu())),
            new("Interest rate changes", () => RunSubmenuAsync(BuildInterestRateChangesMenu())),
            new("FX summary by currency", _reportsMenu.FxVolumeByCurrencyReportAsync)
        });
    }

    internal Menu BuildInternationalTransfersMenu()
    {
        return new Menu("International Transfers", "Main > Treasury & International > International Transfers", new List<MenuItem>
        {
            new("List international transfers (paged)", () => ShowListAsync("International Transfers", () => _internationalTransferService.ListAsync(), t => $"{t.BeneficiaryName} - {t.Country} - {t.Amount.Amount:0.00} {t.Currency} - Fee: {t.Fee:0.00} - {t.Status}")),
            new("Search international transfers", SearchInternationalTransferAsync),
            new("Add international transfer", AddInternationalTransferAsync),
            new("View international transfer details", () => ViewEntityAsync("View International Transfer", () => _internationalTransferService.ListAsync(), t => $"{t.BeneficiaryName} - {t.Country} - {t.Amount.Amount:0.00} {t.Currency} - Fee: {t.Fee:0.00} - {t.Status}", "international transfer", t => { System.Console.WriteLine($"Beneficiary: {t.BeneficiaryName}"); System.Console.WriteLine($"Country: {t.Country}"); System.Console.WriteLine($"SWIFT code: {t.SwiftCode}"); System.Console.WriteLine($"Currency: {t.Currency}"); System.Console.WriteLine($"Amount: {t.Amount.Amount:0.00}"); System.Console.WriteLine($"Fee: {t.Fee:0.00}"); System.Console.WriteLine($"Status: {t.Status}"); System.Console.WriteLine($"Transfer date: {t.TransferDate:yyyy-MM-dd HH:mm}"); })),
            new("Edit international transfer", EditInternationalTransferAsync),
            new("Approve international transfer", () => ChangeInternationalTransferStatusAsync(1)),
            new("Reject international transfer", () => ChangeInternationalTransferStatusAsync(2)),
            new("Complete international transfer", () => ChangeInternationalTransferStatusAsync(3)),
            new("Delete international transfer", () => DeleteEntityAsync("Delete International Transfer", () => _internationalTransferService.ListAsync(), t => $"{t.BeneficiaryName} - {t.Country} - {t.Amount.Amount:0.00} {t.Currency} - Fee: {t.Fee:0.00} - {t.Status}", "international transfer", id => _internationalTransferService.DeleteAsync(id), "InternationalTransfer")),
            new("Restore international transfer", () => RestoreEntityAsync("Restore International Transfer", id => _internationalTransferService.RestoreAsync(id), "InternationalTransfer"))
        });
    }

    private async Task<bool> SearchInternationalTransferAsync()
    {
        ConsoleHelper.PrintHeader("Search International Transfers");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<InternationalTransfer> transfers = await _internationalTransferService.SearchAsync(term);
        MenuHelper.BrowsePaged(transfers, t => $"{t.BeneficiaryName} - {t.Country} - {t.Amount.Amount:0.00} {t.Currency} - Fee: {t.Fee:0.00} - {t.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddInternationalTransferAsync()
    {
        ConsoleHelper.PrintHeader("Add International Transfer");
        Account? account = await PickAccountAsync(_accountService);
        if (account is null)
        {
            return true;
        }

        string beneficiaryName = MenuHelper.ReadRequiredText("Beneficiary name");
        string country = MenuHelper.ReadRequiredText("Country");
        string swiftCode = MenuHelper.ReadRequiredText("SWIFT code");
        string currency = MenuHelper.ReadRequiredText("Currency (e.g. USD)");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        InternationalTransfer transfer = new()
        {
            FromAccountId = account.Id,
            BeneficiaryName = beneficiaryName,
            Country = country,
            SwiftCode = swiftCode,
            Currency = currency,
            Amount = new Money(amount, currency),
            Status = InternationalTransferStatus.Pending,
            TransferDate = DateTime.UtcNow
        };
        Result<InternationalTransfer> result = await _internationalTransferService.CreateAsync(transfer);
        PrintResult(result, "International transfer added.", t => $"Beneficiary: {t.BeneficiaryName} - Country: {t.Country} - Amount: {t.Amount.Amount:0.00} {t.Currency} - Fee: {t.Fee:0.00} - Total debit: {t.Amount.Amount + t.Fee:0.00} {t.Currency} - Status: {t.Status}");
        return true;
    }

    private async Task<bool> EditInternationalTransferAsync()
    {
        ConsoleHelper.PrintHeader("Edit International Transfer");
        IReadOnlyList<InternationalTransfer> transfers = await _internationalTransferService.ListAsync();
        InternationalTransfer? selected = MenuHelper.PickPaged(transfers, t => $"{t.BeneficiaryName} - {t.Country} - {t.Amount.Amount:0.00} {t.Currency} - Fee: {t.Fee:0.00} - {t.Status}", "international transfer");
        if (selected is null)
        {
            return true;
        }

        string? beneficiaryName = MenuHelper.ReadOptionalText($"Beneficiary name [{selected.BeneficiaryName}]");
        if (!string.IsNullOrWhiteSpace(beneficiaryName))
        {
            selected.BeneficiaryName = beneficiaryName;
        }

        string? country = MenuHelper.ReadOptionalText($"Country [{selected.Country}]");
        if (!string.IsNullOrWhiteSpace(country))
        {
            selected.Country = country;
        }

        string? swiftCode = MenuHelper.ReadOptionalText($"SWIFT code [{selected.SwiftCode}]");
        if (!string.IsNullOrWhiteSpace(swiftCode))
        {
            selected.SwiftCode = swiftCode;
        }

        Result<InternationalTransfer> result = await _internationalTransferService.UpdateAsync(selected);
        PrintResult(result, "International transfer updated.", t => $"Beneficiary: {t.BeneficiaryName} - Country: {t.Country} - Amount: {t.Amount.Amount:0.00} {t.Currency} - Fee: {t.Fee:0.00} - Status: {t.Status}");
        return true;
    }

    private async Task<bool> ChangeInternationalTransferStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change International Transfer Status");
        IReadOnlyList<InternationalTransfer> transfers = await _internationalTransferService.ListAsync();
        InternationalTransfer? selected = MenuHelper.PickPaged(transfers, t => $"{t.BeneficiaryName} - {t.Country} - {t.Amount.Amount:0.00} {t.Currency} - Fee: {t.Fee:0.00} - {t.Status}", "international transfer");
        if (selected is null)
        {
            return true;
        }

        Result<InternationalTransfer> result = action switch
        {
            1 => await _internationalTransferService.ApproveAsync(selected.Id),
            2 => await _internationalTransferService.RejectAsync(selected.Id),
            _ => await _internationalTransferService.CompleteAsync(selected.Id)
        };
        string actionName = action switch
        {
            1 => "approved",
            2 => "rejected",
            _ => "completed"
        };
        PrintResult(result, $"International transfer {actionName}.", t => $"Beneficiary: {t.BeneficiaryName} - Country: {t.Country} - Amount: {t.Amount.Amount:0.00} {t.Currency} - Fee: {t.Fee:0.00} - Status: {t.Status}");
        return true;
    }

    internal Menu BuildRateTiersMenu()
    {
        return new Menu("Interest Rate Tiers", "Main > Treasury & International > Interest Rate Tiers", new List<MenuItem>
        {
            new("List interest rate tiers (paged)", () => ShowListAsync("Interest Rate Tiers", () => _rateTierService.ListAsync(), t => $"{t.AccountType} - {t.MinBalance:0.00} to {(t.MaxBalance.HasValue ? t.MaxBalance.Value.ToString("0.00") : "-")} - rate {t.Rate:0.00} - active: {t.IsActive}")),
            new("Search interest rate tiers", SearchRateTierAsync),
            new("Add interest rate tier", AddRateTierAsync),
            new("View interest rate tier details", () => ViewEntityAsync("View Interest Rate Tier", () => _rateTierService.ListAsync(), t => $"{t.AccountType} - {t.MinBalance:0.00} to {(t.MaxBalance.HasValue ? t.MaxBalance.Value.ToString("0.00") : "-")} - rate {t.Rate:0.00} - active: {t.IsActive}", "interest rate tier", t => { System.Console.WriteLine($"Account type: {t.AccountType}"); System.Console.WriteLine($"Min balance: {t.MinBalance:0.00}"); System.Console.WriteLine($"Max balance: {(t.MaxBalance.HasValue ? t.MaxBalance.Value.ToString("0.00") : "-")}"); System.Console.WriteLine($"Rate: {t.Rate:0.00}"); System.Console.WriteLine($"Effective from: {t.EffectiveFrom:yyyy-MM-dd}"); System.Console.WriteLine($"Effective to: {t.EffectiveTo:yyyy-MM-dd}"); System.Console.WriteLine($"Active: {t.IsActive}"); })),
            new("Edit interest rate tier", EditRateTierAsync),
            new("Delete interest rate tier", () => DeleteEntityAsync("Delete Interest Rate Tier", () => _rateTierService.ListAsync(), t => $"{t.AccountType} - {t.MinBalance:0.00} to {(t.MaxBalance.HasValue ? t.MaxBalance.Value.ToString("0.00") : "-")} - rate {t.Rate:0.00} - active: {t.IsActive}", "interest rate tier", id => _rateTierService.DeleteAsync(id), "InterestRateTier")),
            new("Restore interest rate tier", () => RestoreEntityAsync("Restore Interest Rate Tier", id => _rateTierService.RestoreAsync(id), "InterestRateTier"))
        });
    }

    private async Task<bool> SearchRateTierAsync()
    {
        ConsoleHelper.PrintHeader("Search Interest Rate Tiers");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<InterestRateTier> tiers = await _rateTierService.SearchAsync(term);
        MenuHelper.BrowsePaged(tiers, t => $"{t.AccountType} - {t.MinBalance:0.00} to {(t.MaxBalance.HasValue ? t.MaxBalance.Value.ToString("0.00") : "-")} - rate {t.Rate:0.00} - active: {t.IsActive}", "Search results");
        return true;
    }

    private async Task<bool> AddRateTierAsync()
    {
        ConsoleHelper.PrintHeader("Add Interest Rate Tier");
        AccountType accountType = MenuHelper.ReadEnum<AccountType>("Account type");
        decimal minBalance = MenuHelper.ReadDecimal("Min balance");
        decimal maxBalanceInput = MenuHelper.ReadDecimalOrDefault("Max balance (0 for no maximum)", 0);
        decimal rate = MenuHelper.ReadDecimal("Rate");
        DateTime effectiveFrom = MenuHelper.ReadDate("Effective from");
        DateTime? effectiveTo = MenuHelper.ReadOptionalDate("Effective to");
        InterestRateTier tier = new()
        {
            AccountType = accountType,
            MinBalance = minBalance,
            MaxBalance = maxBalanceInput > 0 ? maxBalanceInput : null,
            Rate = rate,
            EffectiveFrom = effectiveFrom,
            EffectiveTo = effectiveTo,
            IsActive = true
        };
        Result<InterestRateTier> result = await _rateTierService.CreateAsync(tier);
        PrintResult(result, "Interest rate tier added.", t => $"Account type: {t.AccountType} - Balance: {t.MinBalance:0.00} to {(t.MaxBalance.HasValue ? t.MaxBalance.Value.ToString("0.00") : "-")} - Rate: {t.Rate:0.00} - Effective: {t.EffectiveFrom:yyyy-MM-dd} to {(t.EffectiveTo.HasValue ? t.EffectiveTo.Value.ToString("yyyy-MM-dd") : "-")} - Active: {t.IsActive}");
        return true;
    }

    private async Task<bool> EditRateTierAsync()
    {
        ConsoleHelper.PrintHeader("Edit Interest Rate Tier");
        IReadOnlyList<InterestRateTier> tiers = await _rateTierService.ListAsync();
        InterestRateTier? selected = MenuHelper.PickPaged(tiers, t => $"{t.AccountType} - {t.MinBalance:0.00} to {(t.MaxBalance.HasValue ? t.MaxBalance.Value.ToString("0.00") : "-")} - rate {t.Rate:0.00} - active: {t.IsActive}", "interest rate tier");
        if (selected is null)
        {
            return true;
        }

        decimal minBalance = MenuHelper.ReadDecimalOrDefault("Min balance", selected.MinBalance);
        selected.MinBalance = minBalance;
        decimal rate = MenuHelper.ReadDecimalOrDefault("Rate", selected.Rate);
        selected.Rate = rate;
        Result<InterestRateTier> result = await _rateTierService.UpdateAsync(selected);
        PrintResult(result, "Interest rate tier updated.", t => $"Account type: {t.AccountType} - Balance: {t.MinBalance:0.00} to {(t.MaxBalance.HasValue ? t.MaxBalance.Value.ToString("0.00") : "-")} - Rate: {t.Rate:0.00} - Effective: {t.EffectiveFrom:yyyy-MM-dd} to {(t.EffectiveTo.HasValue ? t.EffectiveTo.Value.ToString("yyyy-MM-dd") : "-")} - Active: {t.IsActive}");
        return true;
    }

    internal Menu BuildInterestRateChangesMenu()
    {
        return new Menu("Interest Rate Changes", "Main > Treasury & International > Interest Rate Changes", new List<MenuItem>
        {
            new("List interest rate changes (paged)", () => ShowListAsync("Interest Rate Changes", () => _interestRateChangeService.ListAsync(), c => $"{c.RateType} - {c.OldRate:0.00} to {c.NewRate:0.00} - effective {c.EffectiveDate:yyyy-MM-dd} - {c.Reason}")),
            new("Search interest rate changes", SearchInterestRateChangeAsync),
            new("Add interest rate change", AddInterestRateChangeAsync),
            new("View interest rate change details", () => ViewEntityAsync("View Interest Rate Change", () => _interestRateChangeService.ListAsync(), c => $"{c.RateType} - {c.OldRate:0.00} to {c.NewRate:0.00} - effective {c.EffectiveDate:yyyy-MM-dd} - {c.Reason}", "interest rate change", c => { System.Console.WriteLine($"Rate type: {c.RateType}"); System.Console.WriteLine($"Old rate: {c.OldRate:0.00}"); System.Console.WriteLine($"New rate: {c.NewRate:0.00}"); System.Console.WriteLine($"Effective date: {c.EffectiveDate:yyyy-MM-dd}"); System.Console.WriteLine($"Changed by: {c.ChangedBy}"); System.Console.WriteLine($"Reason: {c.Reason}"); })),
            new("Edit interest rate change", EditInterestRateChangeAsync),
            new("Delete interest rate change", () => DeleteEntityAsync("Delete Interest Rate Change", () => _interestRateChangeService.ListAsync(), c => $"{c.RateType} - {c.OldRate:0.00} to {c.NewRate:0.00} - effective {c.EffectiveDate:yyyy-MM-dd} - {c.Reason}", "interest rate change", id => _interestRateChangeService.DeleteAsync(id), "InterestRateChange")),
            new("Restore interest rate change", () => RestoreEntityAsync("Restore Interest Rate Change", id => _interestRateChangeService.RestoreAsync(id), "InterestRateChange"))
        });
    }

    private async Task<bool> SearchInterestRateChangeAsync()
    {
        ConsoleHelper.PrintHeader("Search Interest Rate Changes");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<InterestRateChange> changes = await _interestRateChangeService.SearchAsync(term);
        MenuHelper.BrowsePaged(changes, c => $"{c.RateType} - {c.OldRate:0.00} to {c.NewRate:0.00} - effective {c.EffectiveDate:yyyy-MM-dd} - {c.Reason}", "Search results");
        return true;
    }

    private async Task<bool> AddInterestRateChangeAsync()
    {
        ConsoleHelper.PrintHeader("Add Interest Rate Change");
        IReadOnlyList<Employee> employees = await _employeeService.ListAsync();
        Employee? selected = MenuHelper.PickPaged(employees, e => $"{e.FullName} ({e.Mobile})", "employee");
        if (selected is null)
        {
            return true;
        }

        InterestRateChangeType rateType = MenuHelper.ReadEnum<InterestRateChangeType>("Rate type");
        decimal oldRate = MenuHelper.ReadDecimal("Old rate");
        decimal newRate = MenuHelper.ReadDecimal("New rate");
        DateTime effectiveDate = MenuHelper.ReadDate("Effective date");
        string reason = MenuHelper.ReadRequiredText("Reason");
        InterestRateChange change = new()
        {
            RateType = rateType,
            OldRate = oldRate,
            NewRate = newRate,
            EffectiveDate = effectiveDate,
            ChangedBy = selected.Id,
            Reason = reason
        };
        Result<InterestRateChange> result = await _interestRateChangeService.CreateAsync(change);
        PrintResult(result, "Interest rate change added.", c => $"Rate type: {c.RateType} - Old rate: {c.OldRate:0.00} - New rate: {c.NewRate:0.00} - Effective date: {c.EffectiveDate:yyyy-MM-dd} - Reason: {c.Reason}");
        return true;
    }

    private async Task<bool> EditInterestRateChangeAsync()
    {
        ConsoleHelper.PrintHeader("Edit Interest Rate Change");
        IReadOnlyList<InterestRateChange> changes = await _interestRateChangeService.ListAsync();
        InterestRateChange? selected = MenuHelper.PickPaged(changes, c => $"{c.RateType} - {c.OldRate:0.00} to {c.NewRate:0.00} - effective {c.EffectiveDate:yyyy-MM-dd} - {c.Reason}", "interest rate change");
        if (selected is null)
        {
            return true;
        }

        decimal oldRate = MenuHelper.ReadDecimalOrDefault("Old rate", selected.OldRate);
        selected.OldRate = oldRate;
        decimal newRate = MenuHelper.ReadDecimalOrDefault("New rate", selected.NewRate);
        selected.NewRate = newRate;
        DateTime? effectiveDate = MenuHelper.ReadOptionalDate("Effective date");
        if (effectiveDate.HasValue)
        {
            selected.EffectiveDate = effectiveDate.Value;
        }

        string? reason = MenuHelper.ReadOptionalText($"Reason [{selected.Reason}]");
        if (!string.IsNullOrWhiteSpace(reason))
        {
            selected.Reason = reason;
        }

        Result<InterestRateChange> result = await _interestRateChangeService.UpdateAsync(selected);
        PrintResult(result, "Interest rate change updated.", c => $"Rate type: {c.RateType} - Old rate: {c.OldRate:0.00} - New rate: {c.NewRate:0.00} - Effective date: {c.EffectiveDate:yyyy-MM-dd} - Reason: {c.Reason}");
        return true;
    }

    internal Menu BuildTransferTrackingMenu()
    {
        return new Menu("Transfer Tracking", "Main > Treasury & International > Transfer Tracking", new List<MenuItem>
        {
            new("List tracking events (paged)", () => ShowListAsync("Transfer Tracking Events", () => _transferTrackingService.ListAsync(), e => $"{e.EventStatus} - {e.Location} - {e.EventDate:yyyy-MM-dd HH:mm}")),
            new("Search tracking events", SearchTransferTrackingEventAsync),
            new("Add tracking event", AddTransferTrackingEventAsync),
            new("View tracking event details", () => ViewEntityAsync("View Tracking Event", () => _transferTrackingService.ListAsync(), e => $"{e.EventStatus} - {e.Location} - {e.EventDate:yyyy-MM-dd HH:mm}", "tracking event", e => { System.Console.WriteLine($"Status: {e.EventStatus}"); System.Console.WriteLine($"Location: {e.Location}"); System.Console.WriteLine($"Event date: {e.EventDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Notes: {e.Notes ?? "-"}"); })),
            new("Edit tracking event", EditTransferTrackingEventAsync),
            new("Add event to transfer", AddTransferTrackingEventToTransferAsync),
            new("View transfer timeline", ViewTransferTimelineAsync),
            new("Delete tracking event", () => DeleteEntityAsync("Delete Tracking Event", () => _transferTrackingService.ListAsync(), e => $"{e.EventStatus} - {e.Location} - {e.EventDate:yyyy-MM-dd HH:mm}", "tracking event", id => _transferTrackingService.DeleteAsync(id), "TransferTrackingEvent")),
            new("Restore tracking event", () => RestoreEntityAsync("Restore Tracking Event", id => _transferTrackingService.RestoreAsync(id), "TransferTrackingEvent"))
        });
    }

    private async Task<bool> SearchTransferTrackingEventAsync()
    {
        ConsoleHelper.PrintHeader("Search Tracking Events");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<TransferTrackingEvent> events = await _transferTrackingService.SearchAsync(term);
        MenuHelper.BrowsePaged(events, e => $"{e.EventStatus} - {e.Location} - {e.EventDate:yyyy-MM-dd HH:mm}", "Search results");
        return true;
    }

    private async Task<bool> AddTransferTrackingEventAsync()
    {
        ConsoleHelper.PrintHeader("Add Tracking Event");
        IReadOnlyList<InternationalTransfer> transfers = await _internationalTransferService.ListAsync();
        InternationalTransfer? transfer = MenuHelper.PickPaged(transfers, t => $"{t.BeneficiaryName} - {t.Country} - {t.Amount.Amount:0.00} {t.Currency} - Fee: {t.Fee:0.00} - {t.Status}", "international transfer");
        if (transfer is null)
        {
            return true;
        }

        TransferTrackingStatus status = MenuHelper.ReadEnum<TransferTrackingStatus>("Status");
        string location = MenuHelper.ReadRequiredText("Location");
        string? notes = MenuHelper.ReadOptionalText("Notes");
        DateTime eventDate = MenuHelper.ReadDateTime("Event date");
        TransferTrackingEvent trackingEvent = new()
        {
            InternationalTransferId = transfer.Id,
            EventStatus = status,
            Location = location,
            EventDate = eventDate,
            Notes = notes
        };
        Result<TransferTrackingEvent> result = await _transferTrackingService.CreateAsync(trackingEvent);
        PrintResult(result, "Tracking event added.", e => $"Transfer: {transfer.BeneficiaryName} - {transfer.Country} - Status: {e.EventStatus} - Location: {e.Location} - Event date: {e.EventDate:yyyy-MM-dd HH:mm} - Notes: {e.Notes ?? "-"}");
        return true;
    }

    private async Task<bool> EditTransferTrackingEventAsync()
    {
        ConsoleHelper.PrintHeader("Edit Tracking Event");
        IReadOnlyList<TransferTrackingEvent> events = await _transferTrackingService.ListAsync();
        TransferTrackingEvent? selected = MenuHelper.PickPaged(events, e => $"{e.EventStatus} - {e.Location} - {e.EventDate:yyyy-MM-dd HH:mm}", "tracking event");
        if (selected is null)
        {
            return true;
        }

        TransferTrackingStatus status = MenuHelper.ReadEnum<TransferTrackingStatus>("Status");
        selected.EventStatus = status;
        string? location = MenuHelper.ReadOptionalText($"Location [{selected.Location}]");
        if (!string.IsNullOrWhiteSpace(location))
        {
            selected.Location = location;
        }

        string? notes = MenuHelper.ReadOptionalText("Notes");
        if (!string.IsNullOrWhiteSpace(notes))
        {
            selected.Notes = notes;
        }

        DateTime eventDate = MenuHelper.ReadDateTime("Event date");
        selected.EventDate = eventDate;
        Result<TransferTrackingEvent> result = await _transferTrackingService.UpdateAsync(selected);
        PrintResult(result, "Tracking event updated.", e => $"Status: {e.EventStatus} - Location: {e.Location} - Event date: {e.EventDate:yyyy-MM-dd HH:mm} - Notes: {e.Notes ?? "-"}");
        return true;
    }

    private async Task<bool> AddTransferTrackingEventToTransferAsync()
    {
        ConsoleHelper.PrintHeader("Add Event to Transfer");
        IReadOnlyList<InternationalTransfer> transfers = await _internationalTransferService.ListAsync();
        InternationalTransfer? transfer = MenuHelper.PickPaged(transfers, t => $"{t.BeneficiaryName} - {t.Country} - {t.Amount.Amount:0.00} {t.Currency} - Fee: {t.Fee:0.00} - {t.Status}", "international transfer");
        if (transfer is null)
        {
            return true;
        }

        TransferTrackingStatus status = MenuHelper.ReadEnum<TransferTrackingStatus>("Status");
        string location = MenuHelper.ReadRequiredText("Location");
        Result<TransferTrackingEvent> result = await _transferTrackingService.AddEventAsync(transfer.Id, status, location);
        PrintResult(result, "Tracking event added to transfer.", e => $"Transfer: {transfer.BeneficiaryName} - {transfer.Country} - Status: {e.EventStatus} - Location: {e.Location} - Event date: {e.EventDate:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> ViewTransferTimelineAsync()
    {
        ConsoleHelper.PrintHeader("Transfer Timeline");
        IReadOnlyList<InternationalTransfer> transfers = await _internationalTransferService.ListAsync();
        InternationalTransfer? transfer = MenuHelper.PickPaged(transfers, t => $"{t.BeneficiaryName} - {t.Country} - {t.Amount.Amount:0.00} {t.Currency} - Fee: {t.Fee:0.00} - {t.Status}", "international transfer");
        if (transfer is null)
        {
            return true;
        }

        IReadOnlyList<TransferTrackingEvent> timeline = await _transferTrackingService.GetTimelineAsync(transfer.Id);
        MenuHelper.BrowsePaged(timeline, e => $"{e.EventStatus} - {e.Location} - {e.EventDate:yyyy-MM-dd HH:mm}", "Transfer timeline");
        return true;
    }
}
