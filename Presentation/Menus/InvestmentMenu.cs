using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class InvestmentMenu : SectionMenuBase
{
    private readonly ICustomerService _customerService;
    private readonly IAccountService _accountService;
    private readonly ILoanService _loanService;
    private readonly ITermDepositRateTierService _rateTierService;
    private readonly IMortgageService _mortgageService;
    private readonly IInvestmentFundService _fundService;
    private readonly IInsuranceService _insuranceService;

    public InvestmentMenu(IAuditService auditService,
        ICustomerService customerService,
        IAccountService accountService,
        ILoanService loanService,
        ITermDepositRateTierService rateTierService,
        IMortgageService mortgageService,
        IInvestmentFundService fundService,
        IInsuranceService insuranceService) : base(auditService)
    {
        _customerService = customerService;
        _accountService = accountService;
        _loanService = loanService;
        _rateTierService = rateTierService;
        _mortgageService = mortgageService;
        _fundService = fundService;
        _insuranceService = insuranceService;
    }

    internal Menu BuildInvestmentMenu()
    {
        return new Menu("Investment & Insurance", "Main > Investment & Insurance", new List<MenuItem>
        {
            new("Investment funds", () => RunSubmenuAsync(BuildInvestmentFundsMenu())),
            new("Insurance policies", () => RunSubmenuAsync(BuildInsurancePoliciesMenu())),
            new("Mortgages", () => RunSubmenuAsync(BuildMortgagesMenu())),
            new("Term deposit rate tiers", () => RunSubmenuAsync(BuildRateTiersMenu()))
        });
    }

    internal Menu BuildInvestmentFundsMenu()
    {
        return new Menu("Investment Funds", "Main > Investment & Insurance > Investment Funds", new List<MenuItem>
        {
            new("List investment funds (paged)", () => ShowListAsync("Investment Funds", () => _fundService.ListAsync(), f => $"{f.FundCode} - {f.Name} - {f.RiskLevel} - unit price {f.UnitPrice:0.00} {f.Currency} - {f.Status}")),
            new("Search investment funds", SearchFundAsync),
            new("Add investment fund", AddFundAsync),
            new("View investment fund details", () => ViewEntityAsync("View Investment Fund", () => _fundService.ListAsync(), f => $"{f.FundCode} - {f.Name} - {f.RiskLevel} - unit price {f.UnitPrice:0.00} {f.Currency} - {f.Status}", "fund", PrintFundDetails)),
            new("Edit investment fund", EditFundAsync),
            new("Delete investment fund", () => DeleteEntityAsync("Delete Investment Fund", () => _fundService.ListAsync(), f => $"{f.FundCode} - {f.Name} - {f.RiskLevel} - unit price {f.UnitPrice:0.00} {f.Currency} - {f.Status}", "fund", id => _fundService.DeleteAsync(id), "InvestmentFund")),
            new("Restore investment fund", () => RestoreEntityAsync("Restore Investment Fund", id => _fundService.RestoreAsync(id), "InvestmentFund")),
            new("Buy fund units", BuyFundUnitsAsync),
            new("Sell fund units", SellFundUnitsAsync),
            new("Update unit price", UpdateUnitPriceAsync),
            new("List fund holdings by customer", ListFundHoldingsAsync)
        });
    }

    internal Menu BuildInsurancePoliciesMenu()
    {
        return new Menu("Insurance Policies", "Main > Investment & Insurance > Insurance Policies", new List<MenuItem>
        {
            new("List insurance policies (paged)", () => ShowListAsync("Insurance Policies", () => _insuranceService.ListAsync(), p => $"{p.PolicyNumber} - {p.PolicyType} - coverage {p.CoverageAmount:0.00} - premium {p.PremiumAmount:0.00} - {p.Status}")),
            new("Search insurance policies", SearchPolicyAsync),
            new("Add insurance policy", AddPolicyAsync),
            new("View insurance policy details", () => ViewEntityAsync("View Insurance Policy", () => _insuranceService.ListAsync(), p => $"{p.PolicyNumber} - {p.PolicyType} - coverage {p.CoverageAmount:0.00} - premium {p.PremiumAmount:0.00} - {p.Status}", "policy", PrintPolicyDetails)),
            new("Edit insurance policy", EditPolicyAsync),
            new("Delete insurance policy", () => DeleteEntityAsync("Delete Insurance Policy", () => _insuranceService.ListAsync(), p => $"{p.PolicyNumber} - {p.PolicyType} - coverage {p.CoverageAmount:0.00} - premium {p.PremiumAmount:0.00} - {p.Status}", "policy", id => _insuranceService.DeleteAsync(id), "InsurancePolicy")),
            new("Restore insurance policy", () => RestoreEntityAsync("Restore Insurance Policy", id => _insuranceService.RestoreAsync(id), "InsurancePolicy")),
            new("Pay insurance premium", PayPremiumAsync),
            new("File insurance claim", FileClaimAsync),
            new("Decide insurance claim", DecideClaimAsync),
            new("List premiums by policy", ListPremiumsAsync),
            new("List claims by policy", ListClaimsAsync)
        });
    }

    internal Menu BuildMortgagesMenu()
    {
        return new Menu("Mortgages", "Main > Investment & Insurance > Mortgages", new List<MenuItem>
        {
            new("List mortgages (paged)", () => ShowListAsync("Mortgages", () => _mortgageService.ListAsync(), m => $"{m.PropertyAddress} - loan {m.LoanAmount:0.00} - installment {m.MonthlyPayment:0.00} - {m.Status}")),
            new("Search mortgages", SearchMortgageAsync),
            new("Add mortgage", AddMortgageAsync),
            new("View mortgage details", () => ViewEntityAsync("View Mortgage", () => _mortgageService.ListAsync(), m => $"{m.PropertyAddress} - {m.LoanAmount:0.00} - installment {m.MonthlyPayment:0.00} - {m.Status}", "mortgage", PrintMortgageDetails)),
            new("Edit mortgage", EditMortgageAsync),
            new("Delete mortgage", () => DeleteEntityAsync("Delete Mortgage", () => _mortgageService.ListAsync(), m => $"{m.PropertyAddress} - {m.LoanAmount:0.00} - installment {m.MonthlyPayment:0.00} - {m.Status}", "mortgage", id => _mortgageService.DeleteAsync(id), "Mortgage")),
            new("Restore mortgage", () => RestoreEntityAsync("Restore Mortgage", id => _mortgageService.RestoreAsync(id), "Mortgage")),
            new("Approve mortgage", ApproveMortgageAsync),
            new("Apply mortgage payment", ApplyMortgagePaymentAsync),
            new("List mortgage payments", ListMortgagePaymentsAsync)
        });
    }

    internal Menu BuildRateTiersMenu()
    {
        return new Menu("Term Deposit Rate Tiers", "Main > Investment & Insurance > Term Deposit Rate Tiers", new List<MenuItem>
        {
            new("List term deposit rate tiers (paged)", () => ShowListAsync("Term Deposit Rate Tiers", () => _rateTierService.ListAsync(), t => $"{t.MinAmount:0.00} - {t.MaxAmount?.ToString("0.00") ?? "no max"} - {t.MinTermMonths} to {t.MaxTermMonths?.ToString() ?? "no max"} months - rate {t.InterestRate:0.00} - active: {t.IsActive}")),
            new("Search term deposit rate tiers", SearchRateTierAsync),
            new("Add term deposit rate tier", AddRateTierAsync),
            new("View term deposit rate tier details", () => ViewEntityAsync("View Term Deposit Rate Tier", () => _rateTierService.ListAsync(), t => $"{t.MinAmount:0.00} - {t.MaxAmount?.ToString("0.00") ?? "no max"} - {t.MinTermMonths} to {t.MaxTermMonths?.ToString() ?? "no max"} months - rate {t.InterestRate:0.00} - active: {t.IsActive}", "rate tier", PrintRateTierDetails)),
            new("Edit term deposit rate tier", EditRateTierAsync),
            new("Delete term deposit rate tier", () => DeleteEntityAsync("Delete Term Deposit Rate Tier", () => _rateTierService.ListAsync(), t => $"{t.MinAmount:0.00} - {t.MaxAmount?.ToString("0.00") ?? "no max"} - {t.MinTermMonths} to {t.MaxTermMonths?.ToString() ?? "no max"} months - rate {t.InterestRate:0.00} - active: {t.IsActive}", "rate tier", id => _rateTierService.DeleteAsync(id), "TermDepositRateTier")),
            new("Restore term deposit rate tier", () => RestoreEntityAsync("Restore Term Deposit Rate Tier", id => _rateTierService.RestoreAsync(id), "TermDepositRateTier")),
            new("Get rate for amount and term", GetRateForAsync)
        });
    }

    private static void PrintFundDetails(InvestmentFund fund)
    {
        System.Console.WriteLine($"Fund code: {fund.FundCode}");
        System.Console.WriteLine($"Name: {fund.Name}");
        System.Console.WriteLine($"Risk level: {fund.RiskLevel}");
        System.Console.WriteLine($"Unit price: {fund.UnitPrice:0.00} {fund.Currency}");
        System.Console.WriteLine($"Status: {fund.Status}");
    }

    private static void PrintPolicyDetails(InsurancePolicy policy)
    {
        System.Console.WriteLine($"Policy number: {policy.PolicyNumber}");
        System.Console.WriteLine($"Type: {policy.PolicyType}");
        System.Console.WriteLine($"Coverage amount: {policy.CoverageAmount:0.00}");
        System.Console.WriteLine($"Premium amount: {policy.PremiumAmount:0.00}");
        System.Console.WriteLine($"Premium frequency: {policy.PremiumFrequency}");
        System.Console.WriteLine($"Start date: {policy.StartDate:yyyy-MM-dd}");
        System.Console.WriteLine($"End date: {policy.EndDate:yyyy-MM-dd}");
        System.Console.WriteLine($"Status: {policy.Status}");
    }

    private static void PrintMortgageDetails(Mortgage mortgage)
    {
        System.Console.WriteLine($"Property address: {mortgage.PropertyAddress}");
        System.Console.WriteLine($"Property value: {mortgage.PropertyValue:0.00}");
        System.Console.WriteLine($"Loan amount: {mortgage.LoanAmount:0.00}");
        System.Console.WriteLine($"Interest rate: {mortgage.InterestRate:0.00}");
        System.Console.WriteLine($"Term months: {mortgage.TermMonths}");
        System.Console.WriteLine($"Monthly payment: {mortgage.MonthlyPayment:0.00}");
        System.Console.WriteLine($"Status: {mortgage.Status}");
        System.Console.WriteLine($"Start date: {mortgage.StartDate:yyyy-MM-dd}");
        System.Console.WriteLine($"End date: {mortgage.EndDate:yyyy-MM-dd}");
    }

    private static void PrintRateTierDetails(TermDepositRateTier tier)
    {
        System.Console.WriteLine($"Minimum amount: {tier.MinAmount:0.00}");
        System.Console.WriteLine($"Maximum amount: {(tier.MaxAmount.HasValue ? tier.MaxAmount.Value.ToString("0.00") : "no maximum")}");
        System.Console.WriteLine($"Minimum term months: {tier.MinTermMonths}");
        System.Console.WriteLine($"Maximum term months: {(tier.MaxTermMonths.HasValue ? tier.MaxTermMonths.Value.ToString() : "no maximum")}");
        System.Console.WriteLine($"Interest rate: {tier.InterestRate:0.00}");
        System.Console.WriteLine($"Is active: {tier.IsActive}");
    }

    private async Task<bool> SearchFundAsync()
    {
        ConsoleHelper.PrintHeader("Search Investment Funds");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<InvestmentFund> funds = await _fundService.ListAsync();
        IReadOnlyList<InvestmentFund> matched = funds.Where(f => f.FundCode.Contains(term, StringComparison.OrdinalIgnoreCase) || f.Name.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(matched, f => $"{f.FundCode} - {f.Name} - {f.RiskLevel} - unit price {f.UnitPrice:0.00} {f.Currency} - {f.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddFundAsync()
    {
        ConsoleHelper.PrintHeader("Add Investment Fund");
        string fundCode = MenuHelper.ReadRequiredText("Fund code");
        string name = MenuHelper.ReadRequiredText("Fund name");
        FundRiskLevel riskLevel = MenuHelper.ReadEnum<FundRiskLevel>("Risk level");
        decimal unitPrice = MenuHelper.ReadDecimal("Unit price");
        string currency = MenuHelper.ReadRequiredText("Currency");
        InvestmentFund fund = new()
        {
            FundCode = fundCode,
            Name = name,
            RiskLevel = riskLevel,
            UnitPrice = unitPrice,
            Currency = currency
        };
        Result<InvestmentFund> result = await _fundService.CreateAsync(fund);
        PrintResult(result, "Investment fund added.", f => $"Fund code: {f.FundCode} - Name: {f.Name} - Risk level: {f.RiskLevel} - Unit price: {f.UnitPrice:0.00} {f.Currency} - Status: {f.Status}");
        return true;
    }

    private async Task<bool> EditFundAsync()
    {
        ConsoleHelper.PrintHeader("Edit Investment Fund");
        IReadOnlyList<InvestmentFund> funds = await _fundService.ListAsync();
        InvestmentFund? selected = MenuHelper.PickPaged(funds, f => $"{f.FundCode} - {f.Name} - {f.RiskLevel} - unit price {f.UnitPrice:0.00} {f.Currency} - {f.Status}", "fund");
        if (selected is null)
        {
            return true;
        }

        string? fundCode = MenuHelper.ReadOptionalText($"Fund code [{selected.FundCode}]");
        if (!string.IsNullOrWhiteSpace(fundCode))
        {
            selected.FundCode = fundCode;
        }

        string? name = MenuHelper.ReadOptionalText($"Fund name [{selected.Name}]");
        if (!string.IsNullOrWhiteSpace(name))
        {
            selected.Name = name;
        }

        selected.UnitPrice = MenuHelper.ReadDecimalOrDefault("Unit price", selected.UnitPrice);
        string? currency = MenuHelper.ReadOptionalText($"Currency [{selected.Currency}]");
        if (!string.IsNullOrWhiteSpace(currency))
        {
            selected.Currency = currency;
        }

        Result<InvestmentFund> result = await _fundService.UpdateAsync(selected);
        PrintResult(result, "Investment fund updated.", f => $"Fund code: {f.FundCode} - Name: {f.Name} - Risk level: {f.RiskLevel} - Unit price: {f.UnitPrice:0.00} {f.Currency} - Status: {f.Status}");
        return true;
    }

    private async Task<bool> BuyFundUnitsAsync()
    {
        ConsoleHelper.PrintHeader("Buy Fund Units");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (customer is null)
        {
            return true;
        }

        IReadOnlyList<InvestmentFund> funds = await _fundService.ListAsync();
        InvestmentFund? fund = MenuHelper.PickPaged(funds, f => $"{f.FundCode} - {f.Name} - {f.RiskLevel} - unit price {f.UnitPrice:0.00} {f.Currency} - {f.Status}", "fund");
        if (fund is null)
        {
            return true;
        }

        decimal units = MenuHelper.ReadDecimal("Units");
        decimal unitPrice = MenuHelper.ReadDecimalOrDefault("Unit price", fund.UnitPrice);
        Result<FundHolding> result = await _fundService.BuyAsync(customer.Id, fund.Id, units, unitPrice);
        PrintResult(result, "Fund units purchased.", h => $"Fund: {fund.FundCode} - {fund.Name} - Units bought: {units:0.0000} - Unit price: {unitPrice:0.00} - Total cost: {units * unitPrice:0.00} - Total units: {h.Units:0.0000} - Average cost: {h.AverageCost:0.00} - Current value: {h.CurrentValue:0.00}");
        return true;
    }

    private async Task<bool> SellFundUnitsAsync()
    {
        ConsoleHelper.PrintHeader("Sell Fund Units");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (customer is null)
        {
            return true;
        }

        IReadOnlyList<FundHolding> holdings = await _fundService.ListHoldingsAsync(customer.Id);
        IReadOnlyList<InvestmentFund> funds = await _fundService.ListAsync();
        Dictionary<Guid, string> fundLabels = funds.ToDictionary(f => f.Id, f => $"{f.FundCode} - {f.Name}");
        FundHolding? holding = MenuHelper.PickPaged(holdings, h => $"{(fundLabels.ContainsKey(h.FundId) ? fundLabels[h.FundId] + " - " : string.Empty)}Units {h.Units:0.0000} - average cost {h.AverageCost:0.00} - value {h.CurrentValue:0.00}", "holding");
        if (holding is null)
        {
            return true;
        }

        decimal units = MenuHelper.ReadDecimal("Units");
        decimal unitPrice = MenuHelper.ReadDecimal("Unit price");
        Result<FundHolding> result = await _fundService.SellAsync(holding.Id, units, unitPrice);
        PrintResult(result, "Fund units sold.", h => $"Fund: {(fundLabels.ContainsKey(h.FundId) ? fundLabels[h.FundId] : "-")} - Units sold: {units:0.0000} - Unit price: {unitPrice:0.00} - Sale proceeds: {units * unitPrice:0.00} - Remaining units: {h.Units:0.0000} - Average cost: {h.AverageCost:0.00} - Remaining value: {h.CurrentValue:0.00}");
        return true;
    }

    private async Task<bool> UpdateUnitPriceAsync()
    {
        ConsoleHelper.PrintHeader("Update Unit Price");
        IReadOnlyList<InvestmentFund> funds = await _fundService.ListAsync();
        InvestmentFund? fund = MenuHelper.PickPaged(funds, f => $"{f.FundCode} - {f.Name} - {f.RiskLevel} - unit price {f.UnitPrice:0.00} {f.Currency} - {f.Status}", "fund");
        if (fund is null)
        {
            return true;
        }

        decimal newPrice = MenuHelper.ReadDecimal("New unit price");
        Result<InvestmentFund> result = await _fundService.UpdateUnitPriceAsync(fund.Id, newPrice);
        PrintResult(result, "Unit price updated.", f => $"Fund code: {f.FundCode} - Name: {f.Name} - Risk level: {f.RiskLevel} - Unit price: {f.UnitPrice:0.00} {f.Currency} - Status: {f.Status}");
        return true;
    }

    private async Task<bool> ListFundHoldingsAsync()
    {
        ConsoleHelper.PrintHeader("Fund Holdings by Customer");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<FundHolding> holdings = await _fundService.ListHoldingsAsync(selected.Id);
        IReadOnlyList<InvestmentFund> funds = await _fundService.ListAsync();
        Dictionary<Guid, string> fundLabels = funds.ToDictionary(f => f.Id, f => $"{f.FundCode} - {f.Name}");
        MenuHelper.BrowsePaged(holdings, h => $"{(fundLabels.ContainsKey(h.FundId) ? fundLabels[h.FundId] + " - " : string.Empty)}Units {h.Units:0.0000} - average cost {h.AverageCost:0.00} - value {h.CurrentValue:0.00}", "Customer holdings");
        return true;
    }

    private async Task<bool> SearchPolicyAsync()
    {
        ConsoleHelper.PrintHeader("Search Insurance Policies");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<InsurancePolicy> policies = await _insuranceService.ListAsync();
        IReadOnlyList<InsurancePolicy> matched = policies.Where(p => p.PolicyNumber.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(matched, p => $"{p.PolicyNumber} - {p.PolicyType} - coverage {p.CoverageAmount:0.00} - premium {p.PremiumAmount:0.00} - {p.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddPolicyAsync()
    {
        ConsoleHelper.PrintHeader("Add Insurance Policy");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (customer is null)
        {
            return true;
        }

        IReadOnlyList<Loan> loans = await _loanService.ListAsync();
        Loan? loan = MenuHelper.PickPaged(loans, l => $"{l.LoanType} - {l.Amount:0.00}", "loan (optional)");
        string policyNumber = MenuHelper.ReadRequiredText("Policy number");
        InsurancePolicyType policyType = MenuHelper.ReadEnum<InsurancePolicyType>("Policy type");
        decimal coverageAmount = MenuHelper.ReadDecimal("Coverage amount");
        decimal premiumAmount = MenuHelper.ReadDecimal("Premium amount");
        InsurancePremiumFrequency frequency = MenuHelper.ReadEnum<InsurancePremiumFrequency>("Premium frequency");
        DateTime startDate = MenuHelper.ReadDate("Start date");
        DateTime endDate = MenuHelper.ReadDate("End date");
        InsurancePolicy policy = new()
        {
            CustomerId = customer.Id,
            LoanId = loan?.Id,
            PolicyNumber = policyNumber,
            PolicyType = policyType,
            CoverageAmount = coverageAmount,
            PremiumAmount = premiumAmount,
            PremiumFrequency = frequency,
            StartDate = startDate,
            EndDate = endDate
        };
        Result<InsurancePolicy> result = await _insuranceService.CreateAsync(policy);
        PrintResult(result, "Insurance policy added.", p => $"Policy number: {p.PolicyNumber} - Type: {p.PolicyType} - Coverage amount: {p.CoverageAmount:0.00} - Premium amount: {p.PremiumAmount:0.00} - Status: {p.Status}");
        return true;
    }

    private async Task<bool> EditPolicyAsync()
    {
        ConsoleHelper.PrintHeader("Edit Insurance Policy");
        IReadOnlyList<InsurancePolicy> policies = await _insuranceService.ListAsync();
        InsurancePolicy? selected = MenuHelper.PickPaged(policies, p => $"{p.PolicyNumber} - {p.PolicyType} - coverage {p.CoverageAmount:0.00} - premium {p.PremiumAmount:0.00} - {p.Status}", "policy");
        if (selected is null)
        {
            return true;
        }

        selected.CoverageAmount = MenuHelper.ReadDecimalOrDefault("Coverage amount", selected.CoverageAmount);
        selected.PremiumAmount = MenuHelper.ReadDecimalOrDefault("Premium amount", selected.PremiumAmount);
        selected.EndDate = MenuHelper.ReadDate("End date");
        Result<InsurancePolicy> result = await _insuranceService.UpdateAsync(selected);
        PrintResult(result, "Insurance policy updated.", p => $"Policy number: {p.PolicyNumber} - Type: {p.PolicyType} - Coverage amount: {p.CoverageAmount:0.00} - Premium amount: {p.PremiumAmount:0.00} - Status: {p.Status}");
        return true;
    }

    private async Task<bool> PayPremiumAsync()
    {
        ConsoleHelper.PrintHeader("Pay Insurance Premium");
        IReadOnlyList<InsurancePolicy> policies = await _insuranceService.ListAsync();
        InsurancePolicy? policy = MenuHelper.PickPaged(policies, p => $"{p.PolicyNumber} - {p.PolicyType} - coverage {p.CoverageAmount:0.00} - premium {p.PremiumAmount:0.00} - {p.Status}", "policy");
        if (policy is null)
        {
            return true;
        }

        IReadOnlyList<InsurancePremium> premiums = await _insuranceService.ListPremiumsAsync(policy.Id);
        InsurancePremium? premium = MenuHelper.PickPaged(premiums, p => $"{p.DueDate:yyyy-MM-dd} - {p.Amount:0.00} - {p.Status}", "premium");
        if (premium is null)
        {
            return true;
        }

        Result<InsurancePremium> result = await _insuranceService.PayPremiumAsync(policy.Id, premium.Id);
        PrintResult(result, "Insurance premium paid.", p => $"Due date: {p.DueDate:yyyy-MM-dd} - Amount: {p.Amount:0.00} - Status: {p.Status} - Paid date: {(p.PaidDate.HasValue ? p.PaidDate.Value.ToString("yyyy-MM-dd") : "-")}");
        return true;
    }

    private async Task<bool> FileClaimAsync()
    {
        ConsoleHelper.PrintHeader("File Insurance Claim");
        IReadOnlyList<InsurancePolicy> policies = await _insuranceService.ListAsync();
        InsurancePolicy? policy = MenuHelper.PickPaged(policies, p => $"{p.PolicyNumber} - {p.PolicyType} - coverage {p.CoverageAmount:0.00} - premium {p.PremiumAmount:0.00} - {p.Status}", "policy");
        if (policy is null)
        {
            return true;
        }

        decimal claimAmount = MenuHelper.ReadDecimal("Claim amount");
        string description = MenuHelper.ReadRequiredText("Claim description");
        Result<InsuranceClaim> result = await _insuranceService.FileClaimAsync(policy.Id, claimAmount, description);
        PrintResult(result, "Insurance claim filed.", c => $"Claim number: {c.ClaimNumber} - Amount: {c.ClaimAmount:0.00} - Status: {c.Status} - Description: {c.Description}");
        return true;
    }

    private async Task<bool> DecideClaimAsync()
    {
        ConsoleHelper.PrintHeader("Decide Insurance Claim");
        IReadOnlyList<InsurancePolicy> policies = await _insuranceService.ListAsync();
        InsurancePolicy? policy = MenuHelper.PickPaged(policies, p => $"{p.PolicyNumber} - {p.PolicyType} - coverage {p.CoverageAmount:0.00} - premium {p.PremiumAmount:0.00} - {p.Status}", "policy");
        if (policy is null)
        {
            return true;
        }

        IReadOnlyList<InsuranceClaim> claims = await _insuranceService.ListClaimsAsync(policy.Id);
        InsuranceClaim? claim = MenuHelper.PickPaged(claims, c => $"{c.ClaimNumber} - {c.ClaimAmount:0.00} - {c.Status} - {c.Description} - {c.ClaimDate:yyyy-MM-dd}", "claim");
        if (claim is null)
        {
            return true;
        }

        bool approve = MenuHelper.Confirm($"Approve claim {claim.ClaimNumber} - amount {claim.ClaimAmount:0.00} - {claim.Description}?");
        Result<InsuranceClaim> result = await _insuranceService.DecideClaimAsync(claim.Id, approve);
        PrintResult(result, approve ? "Insurance claim approved." : "Insurance claim rejected.", c => $"Claim number: {c.ClaimNumber} - Amount: {c.ClaimAmount:0.00} - Decision: {c.Status} - Decided date: {(c.DecidedDate.HasValue ? c.DecidedDate.Value.ToString("yyyy-MM-dd") : "-")} - Description: {c.Description}");
        return true;
    }

    private async Task<bool> ListPremiumsAsync()
    {
        ConsoleHelper.PrintHeader("Insurance Premiums by Policy");
        IReadOnlyList<InsurancePolicy> policies = await _insuranceService.ListAsync();
        InsurancePolicy? selected = MenuHelper.PickPaged(policies, p => $"{p.PolicyNumber} - {p.PolicyType} - coverage {p.CoverageAmount:0.00} - premium {p.PremiumAmount:0.00} - {p.Status}", "policy");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<InsurancePremium> premiums = await _insuranceService.ListPremiumsAsync(selected.Id);
        MenuHelper.BrowsePaged(premiums, p => $"{p.DueDate:yyyy-MM-dd} - {p.Amount:0.00} - {p.Status}", "Policy premiums");
        return true;
    }

    private async Task<bool> ListClaimsAsync()
    {
        ConsoleHelper.PrintHeader("Insurance Claims by Policy");
        IReadOnlyList<InsurancePolicy> policies = await _insuranceService.ListAsync();
        InsurancePolicy? selected = MenuHelper.PickPaged(policies, p => $"{p.PolicyNumber} - {p.PolicyType} - coverage {p.CoverageAmount:0.00} - premium {p.PremiumAmount:0.00} - {p.Status}", "policy");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<InsuranceClaim> claims = await _insuranceService.ListClaimsAsync(selected.Id);
        MenuHelper.BrowsePaged(claims, c => $"{c.ClaimNumber} - {c.ClaimAmount:0.00} - {c.Status} - {c.Description} - {c.ClaimDate:yyyy-MM-dd}", "Policy claims");
        return true;
    }

    private async Task<bool> SearchMortgageAsync()
    {
        ConsoleHelper.PrintHeader("Search Mortgages");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<Mortgage> mortgages = await _mortgageService.ListAsync();
        IReadOnlyList<Mortgage> matched = mortgages.Where(m => m.PropertyAddress.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(matched, m => $"{m.PropertyAddress} - {m.LoanAmount:0.00} - installment {m.MonthlyPayment:0.00} - {m.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddMortgageAsync()
    {
        ConsoleHelper.PrintHeader("Add Mortgage");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (customer is null)
        {
            return true;
        }

        Account? account = await PickAccountAsync(_accountService);
        string propertyAddress = MenuHelper.ReadRequiredText("Property address");
        decimal propertyValue = MenuHelper.ReadDecimal("Property value");
        decimal loanAmount = MenuHelper.ReadDecimal("Loan amount");
        decimal interestRate = MenuHelper.ReadDecimal("Interest rate");
        int termMonths = MenuHelper.ReadInt("Term months", 1);
        DateTime startDate = MenuHelper.ReadDate("Start date");
        Mortgage mortgage = new()
        {
            CustomerId = customer.Id,
            AccountId = account?.Id,
            PropertyAddress = propertyAddress,
            PropertyValue = propertyValue,
            LoanAmount = loanAmount,
            InterestRate = interestRate,
            TermMonths = termMonths,
            StartDate = startDate,
            EndDate = startDate.AddMonths(termMonths)
        };
        Result<Mortgage> result = await _mortgageService.CreateAsync(mortgage);
        PrintResult(result, "Mortgage added.", m => $"Property address: {m.PropertyAddress} - Property value: {m.PropertyValue:0.00} - Loan amount: {m.LoanAmount:0.00} - Monthly payment: {m.MonthlyPayment:0.00} - Term months: {m.TermMonths} - Status: {m.Status}");
        return true;
    }

    private async Task<bool> EditMortgageAsync()
    {
        ConsoleHelper.PrintHeader("Edit Mortgage");
        IReadOnlyList<Mortgage> mortgages = await _mortgageService.ListAsync();
        Mortgage? selected = MenuHelper.PickPaged(mortgages, m => $"{m.PropertyAddress} - {m.LoanAmount:0.00} - installment {m.MonthlyPayment:0.00} - {m.Status}", "mortgage");
        if (selected is null)
        {
            return true;
        }

        string? propertyAddress = MenuHelper.ReadOptionalText($"Property address [{selected.PropertyAddress}]");
        if (!string.IsNullOrWhiteSpace(propertyAddress))
        {
            selected.PropertyAddress = propertyAddress;
        }

        selected.PropertyValue = MenuHelper.ReadDecimalOrDefault("Property value", selected.PropertyValue);
        selected.LoanAmount = MenuHelper.ReadDecimalOrDefault("Loan amount", selected.LoanAmount);
        selected.InterestRate = MenuHelper.ReadDecimalOrDefault("Interest rate", selected.InterestRate);
        selected.MonthlyPayment = Math.Round(selected.LoanAmount * (1 + selected.InterestRate * selected.TermMonths / 12 / 100) / selected.TermMonths, 2, MidpointRounding.AwayFromZero);
        Result<Mortgage> result = await _mortgageService.UpdateAsync(selected);
        PrintResult(result, "Mortgage updated.", m => $"Property address: {m.PropertyAddress} - Loan amount: {m.LoanAmount:0.00} - Monthly payment: {m.MonthlyPayment:0.00} - Interest rate: {m.InterestRate:0.00} - Status: {m.Status}");
        return true;
    }

    private async Task<bool> ApproveMortgageAsync()
    {
        ConsoleHelper.PrintHeader("Approve Mortgage");
        IReadOnlyList<Mortgage> mortgages = await _mortgageService.ListAsync();
        Mortgage? selected = MenuHelper.PickPaged(mortgages, m => $"{m.PropertyAddress} - {m.LoanAmount:0.00} - installment {m.MonthlyPayment:0.00} - {m.Status}", "mortgage");
        if (selected is null)
        {
            return true;
        }

        Result<Mortgage> result = await _mortgageService.ApproveAsync(selected.Id);
        PrintResult(result, "Mortgage approved and payment schedule created.", m => $"Property address: {m.PropertyAddress} - Loan amount: {m.LoanAmount:0.00} - Monthly payment: {m.MonthlyPayment:0.00} - Payments created: {m.TermMonths} - First installment due: {m.StartDate.AddMonths(1):yyyy-MM-dd} - Status: {m.Status}");
        return true;
    }

    private async Task<bool> ApplyMortgagePaymentAsync()
    {
        ConsoleHelper.PrintHeader("Apply Mortgage Payment");
        IReadOnlyList<Mortgage> mortgages = await _mortgageService.ListAsync();
        Mortgage? selected = MenuHelper.PickPaged(mortgages, m => $"{m.PropertyAddress} - {m.LoanAmount:0.00} - installment {m.MonthlyPayment:0.00} - {m.Status}", "mortgage");
        if (selected is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Payment amount");
        Result<Mortgage> result = await _mortgageService.ApplyPaymentAsync(selected.Id, amount);
        PrintResult(result, "Mortgage payment applied.", m => $"Payment amount: {amount:0.00} - Remaining loan amount: {m.LoanAmount:0.00} - Monthly payment: {m.MonthlyPayment:0.00} - Status: {m.Status}");
        return true;
    }

    private async Task<bool> ListMortgagePaymentsAsync()
    {
        ConsoleHelper.PrintHeader("Mortgage Payments");
        IReadOnlyList<Mortgage> mortgages = await _mortgageService.ListAsync();
        Mortgage? selected = MenuHelper.PickPaged(mortgages, m => $"{m.PropertyAddress} - {m.LoanAmount:0.00} - installment {m.MonthlyPayment:0.00} - {m.Status}", "mortgage");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<MortgagePayment> payments = await _mortgageService.ListPaymentsAsync(selected.Id);
        MenuHelper.BrowsePaged(payments, p => $"{p.DueDate:yyyy-MM-dd} - {p.Amount:0.00} - paid {p.PaidAmount:0.00} - {p.Status}", "Mortgage payments");
        return true;
    }

    private async Task<bool> SearchRateTierAsync()
    {
        ConsoleHelper.PrintHeader("Search Term Deposit Rate Tiers");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<TermDepositRateTier> tiers = await _rateTierService.ListAsync();
        IReadOnlyList<TermDepositRateTier> matched = tiers.Where(t => t.InterestRate.ToString("0.00").Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(matched, t => $"{t.MinAmount:0.00} - {t.MaxAmount?.ToString("0.00") ?? "no max"} - {t.MinTermMonths} to {t.MaxTermMonths?.ToString() ?? "no max"} months - rate {t.InterestRate:0.00} - active: {t.IsActive}", "Search results");
        return true;
    }

    private async Task<bool> AddRateTierAsync()
    {
        ConsoleHelper.PrintHeader("Add Term Deposit Rate Tier");
        decimal minAmount = MenuHelper.ReadDecimal("Minimum amount");
        decimal maxAmount = MenuHelper.ReadDecimalOrDefault("Maximum amount (0 for none)", 0);
        int minTermMonths = MenuHelper.ReadInt("Minimum term months", 1);
        int maxTermMonths = MenuHelper.ReadInt("Maximum term months (0 for none)", 0);
        decimal interestRate = MenuHelper.ReadDecimal("Interest rate");
        bool isActive = MenuHelper.Confirm("Is this tier active?");
        TermDepositRateTier tier = new()
        {
            MinAmount = minAmount,
            MaxAmount = maxAmount == 0 ? null : maxAmount,
            MinTermMonths = minTermMonths,
            MaxTermMonths = maxTermMonths == 0 ? null : maxTermMonths,
            InterestRate = interestRate,
            IsActive = isActive
        };
        Result<TermDepositRateTier> result = await _rateTierService.CreateAsync(tier);
        PrintResult(result, "Term deposit rate tier added.", t => $"Minimum amount: {t.MinAmount:0.00} - Maximum amount: {(t.MaxAmount.HasValue ? t.MaxAmount.Value.ToString("0.00") : "no maximum")} - Term: {t.MinTermMonths} to {(t.MaxTermMonths.HasValue ? t.MaxTermMonths.Value.ToString() : "no maximum")} months - Interest rate: {t.InterestRate:0.00} - Is active: {t.IsActive}");
        return true;
    }

    private async Task<bool> EditRateTierAsync()
    {
        ConsoleHelper.PrintHeader("Edit Term Deposit Rate Tier");
        IReadOnlyList<TermDepositRateTier> tiers = await _rateTierService.ListAsync();
        TermDepositRateTier? selected = MenuHelper.PickPaged(tiers, t => $"{t.MinAmount:0.00} - {t.MaxAmount?.ToString("0.00") ?? "no max"} - {t.MinTermMonths} to {t.MaxTermMonths?.ToString() ?? "no max"} months - rate {t.InterestRate:0.00} - active: {t.IsActive}", "rate tier");
        if (selected is null)
        {
            return true;
        }

        selected.MinAmount = MenuHelper.ReadDecimalOrDefault("Minimum amount", selected.MinAmount);
        decimal maxAmount = MenuHelper.ReadDecimalOrDefault("Maximum amount (0 for none)", selected.MaxAmount ?? 0);
        selected.MaxAmount = maxAmount == 0 ? null : maxAmount;
        selected.InterestRate = MenuHelper.ReadDecimalOrDefault("Interest rate", selected.InterestRate);
        Result<TermDepositRateTier> result = await _rateTierService.UpdateAsync(selected);
        PrintResult(result, "Term deposit rate tier updated.", t => $"Minimum amount: {t.MinAmount:0.00} - Maximum amount: {(t.MaxAmount.HasValue ? t.MaxAmount.Value.ToString("0.00") : "no maximum")} - Term: {t.MinTermMonths} to {(t.MaxTermMonths.HasValue ? t.MaxTermMonths.Value.ToString() : "no maximum")} months - Interest rate: {t.InterestRate:0.00} - Is active: {t.IsActive}");
        return true;
    }

    private async Task<bool> GetRateForAsync()
    {
        ConsoleHelper.PrintHeader("Get Rate for Amount and Term");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        int termMonths = MenuHelper.ReadInt("Term months", 1);
        Result<decimal> result = await _rateTierService.GetRateForAsync(amount, termMonths);
        if (result.IsSuccess)
        {
            ConsoleHelper.PrintSuccess($"Matching rate: {result.Value:0.00}%");
        }
        else
        {
            ConsoleHelper.PrintError(result.Error ?? "No matching rate tier found.");
        }

        MenuHelper.Pause();
        return true;
    }

}
