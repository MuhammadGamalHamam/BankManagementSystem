using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class LoansMenu : SectionMenuBase
{
    private readonly IBranchService _branchService;
    private readonly ICustomerService _customerService;
    private readonly ILoanService _loanService;
    private readonly ICollateralService _collateralService;
    private readonly IGuaranteeService _guaranteeService;
    private readonly IRestructureService _restructureService;
    private readonly ILoanApplicationService _loanApplicationService;
    private readonly ISalaryDeductionService _salaryDeductionService;
    private readonly IUnitOfWork _unitOfWork;

    public LoansMenu(IAuditService auditService,
        IBranchService branchService,
        ICustomerService customerService,
        ILoanService loanService,
        ICollateralService collateralService,
        IGuaranteeService guaranteeService,
        IRestructureService restructureService,
        ILoanApplicationService loanApplicationService,
        ISalaryDeductionService salaryDeductionService,
        IUnitOfWork unitOfWork) : base(auditService)
    {
        _branchService = branchService;
        _customerService = customerService;
        _loanService = loanService;
        _collateralService = collateralService;
        _guaranteeService = guaranteeService;
        _restructureService = restructureService;
        _loanApplicationService = loanApplicationService;
        _salaryDeductionService = salaryDeductionService;
        _unitOfWork = unitOfWork;
    }

    internal Menu BuildLoansMenu()
    {
        return new Menu("Loans", "Main > Loans", new List<MenuItem>
        {
            new("List loans (paged)", () => ShowListAsync("Loans", () => _loanService.ListAsync(), l => $"{l.LoanType} - {l.Amount:0.00} - {l.Status} - installment {l.MonthlyInstallment:0.00}")),
            new("List loans by customer", ListLoansByCustomerAsync),
            new("Apply for loan", ApplyLoanAsync),
            new("View loan details", () => ViewEntityAsync("View Loan", () => _loanService.ListAsync(), l => $"{l.LoanType} - {l.Amount:0.00} - {l.Status} - installment {l.MonthlyInstallment:0.00}", "loan", PrintLoanDetails)),
            new("Approve loan", () => ChangeLoanStatusAsync(1)),
            new("Reject loan", () => ChangeLoanStatusAsync(2)),
            new("Delete loan", () => DeleteEntityAsync("Delete Loan", () => _loanService.ListAsync(), l => $"{l.LoanType} - {l.Amount:0.00} - {l.Status} - installment {l.MonthlyInstallment:0.00}", "loan", id => _loanService.DeleteAsync(id), "Loan")),
            new("Restore loan", () => RestoreEntityAsync("Restore Loan", id => _loanService.RestoreAsync(id), "Loan")),
            new("Loan payments", () => RunSubmenuAsync(BuildLoanPaymentsMenu())),
            new("Loan collaterals", () => RunSubmenuAsync(BuildCollateralsMenu())),
            new("Loan restructures", () => RunSubmenuAsync(BuildRestructuresMenu())),
            new("Bank guarantees", () => RunSubmenuAsync(BuildGuaranteesMenu())),
            new("Loan applications", () => RunSubmenuAsync(BuildLoanApplicationsMenu())),
            new("Salary deductions", () => RunSubmenuAsync(BuildSalaryDeductionsMenu())),
        });
    }

    private static void PrintLoanDetails(Loan loan)
    {
        System.Console.WriteLine($"Type: {loan.LoanType}");
        System.Console.WriteLine($"Amount: {loan.Amount:0.00}");
        System.Console.WriteLine($"Interest rate: {loan.InterestRate:0.00}");
        System.Console.WriteLine($"Term months: {loan.TermMonths}");
        System.Console.WriteLine($"Status: {loan.Status}");
        System.Console.WriteLine($"Start date: {loan.StartDate:yyyy-MM-dd}");
        System.Console.WriteLine($"End date: {loan.EndDate:yyyy-MM-dd}");
        System.Console.WriteLine($"Monthly installment: {loan.MonthlyInstallment:0.00}");
    }

    private async Task<bool> ListLoansByCustomerAsync()
    {
        ConsoleHelper.PrintHeader("Loans by Customer");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<Loan> loans = await _loanService.ListByCustomerAsync(selected.Id);
        MenuHelper.BrowsePaged(loans, l => $"{l.LoanType} - {l.Amount:0.00} - {l.Status} - installment {l.MonthlyInstallment:0.00}", "Customer loans");
        return true;
    }

    private async Task<bool> ApplyLoanAsync()
    {
        ConsoleHelper.PrintHeader("Apply for Loan");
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

        LoanType loanType = MenuHelper.ReadEnum<LoanType>("Loan type");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        decimal interestRate = MenuHelper.ReadDecimal("Interest rate");
        int termMonths = MenuHelper.ReadInt("Term months", 1, 360);
        Loan loan = new()
        {
            CustomerId = customer.Id,
            BranchId = branch.Id,
            LoanType = loanType,
            Amount = amount,
            InterestRate = interestRate,
            TermMonths = termMonths,
            Status = LoanStatus.Pending
        };
        Result<Loan> result = await _loanService.ApplyAsync(loan);
        if (PrintResult(result, $"Loan application submitted. Monthly installment: {result.Value?.MonthlyInstallment:0.00}.",
            l => $"Loan type: {l.LoanType} - Amount: {l.Amount:0.00} - Status: {l.Status}"))
        {
            await LogAuditAsync("Loan", result.Value!.Id, "Created", $"Loan application {result.Value.Amount:0.00} for customer {customer.FullName}.");
        }

        return true;
    }

    private async Task<bool> ChangeLoanStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Loan Status");
        IReadOnlyList<Loan> loans = await _loanService.ListAsync();
        Loan? selected = MenuHelper.PickPaged(loans, l => $"{l.LoanType} - {l.Amount:0.00} - {l.Status} - installment {l.MonthlyInstallment:0.00}", "loan");
        if (selected is null)
        {
            return true;
        }

        Result<Loan> result = action == 1
            ? await _loanService.ApproveAsync(selected.Id)
            : await _loanService.RejectAsync(selected.Id);
        PrintResult(result, action == 1 ? "Loan approved." : "Loan rejected.",
            l => $"Loan type: {l.LoanType} - Amount: {l.Amount:0.00} - Status: {l.Status} - Monthly installment: {l.MonthlyInstallment:0.00}");
        return true;
    }

    internal Menu BuildLoanPaymentsMenu()
    {
        return new Menu("Loan Payments", "Main > Loans > Loan Payments", new List<MenuItem>
        {
            new("List loan payments (paged)", () => ShowListAsync("Loan Payments", async () => await _unitOfWork.LoanPayments.GetAllAsync(), p => $"Due {p.DueDate:yyyy-MM-dd} - {p.Amount:0.00} - paid {p.PaidAmount:0.00} - {p.Status}")),
            new("List overdue installments", ListOverdueInstallmentsAsync),
            new("Pay installment", PayInstallmentAsync)
        });
    }

    private async Task<bool> ListOverdueInstallmentsAsync()
    {
        ConsoleHelper.PrintHeader("Overdue Installments");
        IReadOnlyList<LoanPayment> payments = await _loanService.ListOverdueAsync();
        MenuHelper.BrowsePaged(payments, p => $"Due {p.DueDate:yyyy-MM-dd} - {p.Amount:0.00} - paid {p.PaidAmount:0.00} - {p.Status}", "Overdue installments");
        return true;
    }

    private async Task<bool> PayInstallmentAsync()
    {
        ConsoleHelper.PrintHeader("Pay Installment");
        IReadOnlyList<LoanPayment> payments = await _unitOfWork.LoanPayments.GetAllAsync();
        LoanPayment? selected = MenuHelper.PickPaged(payments, p => $"Due {p.DueDate:yyyy-MM-dd} - {p.Amount:0.00} - paid {p.PaidAmount:0.00} - {p.Status}", "loan payment");
        if (selected is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        Result<LoanPayment> result = await _loanService.PayInstallmentAsync(selected.Id, amount);
        PrintResult(result, "Installment payment recorded.",
            p => $"Paid amount: {amount:0.00} - Total paid: {p.PaidAmount:0.00} - Remaining: {p.Amount - p.PaidAmount:0.00} - Due date: {p.DueDate:yyyy-MM-dd} - Status: {p.Status}");
        return true;
    }

    internal Menu BuildCollateralsMenu()
    {
        return new Menu("Loan Collaterals", "Main > Loans > Loan Collaterals", new List<MenuItem>
        {
            new("List loan collaterals (paged)", () => ShowListAsync("Loan Collaterals", () => _collateralService.ListAsync(), c => $"{c.CollateralType} - {c.EstimatedValue:0.00} - {c.Status}")),
            new("Search loan collaterals", SearchCollateralAsync),
            new("Add loan collateral", AddCollateralAsync),
            new("View loan collateral details", () => ViewEntityAsync("View Loan Collateral", () => _collateralService.ListAsync(), c => $"{c.CollateralType} - {c.EstimatedValue:0.00} - {c.Status}", "loan collateral", c => { System.Console.WriteLine($"Type: {c.CollateralType}"); System.Console.WriteLine($"Description: {c.Description}"); System.Console.WriteLine($"Estimated value: {c.EstimatedValue:0.00}"); System.Console.WriteLine($"Status: {c.Status}"); })),
            new("Edit loan collateral", EditCollateralAsync),
            new("Release collateral", () => ChangeCollateralStatusAsync(1)),
            new("Seize collateral", () => ChangeCollateralStatusAsync(2)),
            new("Delete loan collateral", () => DeleteEntityAsync("Delete Loan Collateral", () => _collateralService.ListAsync(), c => $"{c.CollateralType} - {c.EstimatedValue:0.00} - {c.Status}", "loan collateral", id => _collateralService.DeleteAsync(id), "LoanCollateral")),
            new("Restore loan collateral", () => RestoreEntityAsync("Restore Loan Collateral", id => _collateralService.RestoreAsync(id), "LoanCollateral"))
        });
    }

    private async Task<bool> SearchCollateralAsync()
    {
        ConsoleHelper.PrintHeader("Search Loan Collaterals");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<LoanCollateral> collaterals = await _collateralService.SearchAsync(term);
        MenuHelper.BrowsePaged(collaterals, c => $"{c.CollateralType} - {c.EstimatedValue:0.00} - {c.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddCollateralAsync()
    {
        ConsoleHelper.PrintHeader("Add Loan Collateral");
        IReadOnlyList<Loan> loans = await _loanService.ListAsync();
        Loan? loan = MenuHelper.PickPaged(loans, l => $"{l.LoanType} - {l.Amount:0.00} - {l.Status} - installment {l.MonthlyInstallment:0.00}", "loan");
        if (loan is null)
        {
            return true;
        }

        CollateralType collateralType = MenuHelper.ReadEnum<CollateralType>("Collateral type");
        string description = MenuHelper.ReadRequiredText("Description");
        decimal estimatedValue = MenuHelper.ReadDecimal("Estimated value");
        LoanCollateral collateral = new()
        {
            LoanId = loan.Id,
            CollateralType = collateralType,
            Description = description,
            EstimatedValue = estimatedValue,
            Status = CollateralStatus.Active
        };
        Result<LoanCollateral> result = await _collateralService.CreateAsync(collateral);
        PrintResult(result, "Loan collateral added.",
            c => $"Collateral type: {c.CollateralType} - Estimated value: {c.EstimatedValue:0.00} - Status: {c.Status} - Description: {c.Description}");
        return true;
    }

    private async Task<bool> EditCollateralAsync()
    {
        ConsoleHelper.PrintHeader("Edit Loan Collateral");
        IReadOnlyList<LoanCollateral> collaterals = await _collateralService.ListAsync();
        LoanCollateral? selected = MenuHelper.PickPaged(collaterals, c => $"{c.CollateralType} - {c.EstimatedValue:0.00} - {c.Status}", "loan collateral");
        if (selected is null)
        {
            return true;
        }

        string? description = MenuHelper.ReadOptionalText($"Description [{selected.Description}]");
        if (!string.IsNullOrWhiteSpace(description))
        {
            selected.Description = description;
        }

        decimal estimatedValue = MenuHelper.ReadDecimalOrDefault("Estimated value", selected.EstimatedValue);
        selected.EstimatedValue = estimatedValue;
        Result<LoanCollateral> result = await _collateralService.UpdateAsync(selected);
        PrintResult(result, "Loan collateral updated.",
            c => $"Collateral type: {c.CollateralType} - Estimated value: {c.EstimatedValue:0.00} - Status: {c.Status} - Description: {c.Description}");
        return true;
    }

    private async Task<bool> ChangeCollateralStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Collateral Status");
        IReadOnlyList<LoanCollateral> collaterals = await _collateralService.ListAsync();
        LoanCollateral? selected = MenuHelper.PickPaged(collaterals, c => $"{c.CollateralType} - {c.EstimatedValue:0.00} - {c.Status}", "loan collateral");
        if (selected is null)
        {
            return true;
        }

        Result<LoanCollateral> result = action == 1
            ? await _collateralService.ReleaseAsync(selected.Id)
            : await _collateralService.SeizeAsync(selected.Id);
        PrintResult(result, action == 1 ? "Collateral released." : "Collateral seized.",
            c => $"Collateral type: {c.CollateralType} - Estimated value: {c.EstimatedValue:0.00} - Status: {c.Status}");
        return true;
    }

    internal Menu BuildRestructuresMenu()
    {
        return new Menu("Loan Restructures", "Main > Loans > Loan Restructures", new List<MenuItem>
        {
            new("List loan restructures (paged)", () => ShowListAsync("Loan Restructures", () => _restructureService.ListAsync(), r => $"{r.OldTermMonths} -> {r.NewTermMonths} months - {r.OldRate:0.00} -> {r.NewRate:0.00} - {r.Status}")),
            new("Search loan restructures", SearchRestructureAsync),
            new("Add loan restructure", AddRestructureAsync),
            new("View loan restructure details", () => ViewEntityAsync("View Loan Restructure", () => _restructureService.ListAsync(), r => $"{r.OldTermMonths} -> {r.NewTermMonths} months - {r.OldRate:0.00} -> {r.NewRate:0.00} - {r.Status}", "loan restructure", r => { System.Console.WriteLine($"Old term months: {r.OldTermMonths}"); System.Console.WriteLine($"New term months: {r.NewTermMonths}"); System.Console.WriteLine($"Old rate: {r.OldRate:0.00}"); System.Console.WriteLine($"New rate: {r.NewRate:0.00}"); System.Console.WriteLine($"Reason: {r.Reason}"); System.Console.WriteLine($"Status: {r.Status}"); System.Console.WriteLine($"Request date: {r.RequestDate:yyyy-MM-dd}"); System.Console.WriteLine($"Approved at: {r.ApprovedAt:yyyy-MM-dd HH:mm}"); })),
            new("Edit loan restructure", EditRestructureAsync),
            new("Approve loan restructure", () => ChangeRestructureStatusAsync(1)),
            new("Reject loan restructure", () => ChangeRestructureStatusAsync(2)),
            new("Delete loan restructure", () => DeleteEntityAsync("Delete Loan Restructure", () => _restructureService.ListAsync(), r => $"{r.OldTermMonths} -> {r.NewTermMonths} months - {r.OldRate:0.00} -> {r.NewRate:0.00} - {r.Status}", "loan restructure", id => _restructureService.DeleteAsync(id), "LoanRestructure")),
            new("Restore loan restructure", () => RestoreEntityAsync("Restore Loan Restructure", id => _restructureService.RestoreAsync(id), "LoanRestructure"))
        });
    }

    private async Task<bool> SearchRestructureAsync()
    {
        ConsoleHelper.PrintHeader("Search Loan Restructures");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<LoanRestructure> restructures = await _restructureService.SearchAsync(term);
        MenuHelper.BrowsePaged(restructures, r => $"{r.OldTermMonths} -> {r.NewTermMonths} months - {r.OldRate:0.00} -> {r.NewRate:0.00} - {r.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddRestructureAsync()
    {
        ConsoleHelper.PrintHeader("Add Loan Restructure");
        IReadOnlyList<Loan> loans = await _loanService.ListAsync();
        Loan? loan = MenuHelper.PickPaged(loans, l => $"{l.LoanType} - {l.Amount:0.00} - {l.Status} - installment {l.MonthlyInstallment:0.00}", "loan");
        if (loan is null)
        {
            return true;
        }

        int oldTermMonths = MenuHelper.ReadInt("Old term months", 1, 360);
        int newTermMonths = MenuHelper.ReadInt("New term months", 1, 360);
        decimal oldRate = MenuHelper.ReadDecimal("Old rate");
        decimal newRate = MenuHelper.ReadDecimal("New rate");
        string reason = MenuHelper.ReadRequiredText("Reason");
        LoanRestructure restructure = new()
        {
            LoanId = loan.Id,
            OldTermMonths = oldTermMonths,
            NewTermMonths = newTermMonths,
            OldRate = oldRate,
            NewRate = newRate,
            Reason = reason,
            Status = RestructureStatus.Pending,
            RequestDate = DateTime.Today
        };
        Result<LoanRestructure> result = await _restructureService.CreateAsync(restructure);
        PrintResult(result, "Loan restructure added.",
            r => $"Old term: {r.OldTermMonths} months - New term: {r.NewTermMonths} months - Old rate: {r.OldRate:0.00} - New rate: {r.NewRate:0.00} - Status: {r.Status} - Reason: {r.Reason}");
        return true;
    }

    private async Task<bool> EditRestructureAsync()
    {
        ConsoleHelper.PrintHeader("Edit Loan Restructure");
        IReadOnlyList<LoanRestructure> restructures = await _restructureService.ListAsync();
        LoanRestructure? selected = MenuHelper.PickPaged(restructures, r => $"{r.OldTermMonths} -> {r.NewTermMonths} months - {r.OldRate:0.00} -> {r.NewRate:0.00} - {r.Status}", "loan restructure");
        if (selected is null)
        {
            return true;
        }

        string? newTermText = MenuHelper.ReadOptionalText($"New term months [{selected.NewTermMonths}]");
        if (int.TryParse(newTermText, out int newTermMonths) && newTermMonths >= 1 && newTermMonths <= 360)
        {
            selected.NewTermMonths = newTermMonths;
        }

        decimal newRate = MenuHelper.ReadDecimalOrDefault("New rate", selected.NewRate);
        selected.NewRate = newRate;
        string? reason = MenuHelper.ReadOptionalText($"Reason [{selected.Reason}]");
        if (!string.IsNullOrWhiteSpace(reason))
        {
            selected.Reason = reason;
        }

        Result<LoanRestructure> result = await _restructureService.UpdateAsync(selected);
        PrintResult(result, "Loan restructure updated.",
            r => $"Old term: {r.OldTermMonths} months - New term: {r.NewTermMonths} months - Old rate: {r.OldRate:0.00} - New rate: {r.NewRate:0.00} - Status: {r.Status} - Reason: {r.Reason}");
        return true;
    }

    private async Task<bool> ChangeRestructureStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Loan Restructure Status");
        IReadOnlyList<LoanRestructure> restructures = await _restructureService.ListAsync();
        LoanRestructure? selected = MenuHelper.PickPaged(restructures, r => $"{r.OldTermMonths} -> {r.NewTermMonths} months - {r.OldRate:0.00} -> {r.NewRate:0.00} - {r.Status}", "loan restructure");
        if (selected is null)
        {
            return true;
        }

        Result<LoanRestructure> result = action == 1
            ? await _restructureService.ApproveAsync(selected.Id)
            : await _restructureService.RejectAsync(selected.Id);
        PrintResult(result, action == 1 ? "Loan restructure approved." : "Loan restructure rejected.",
            r => $"Old term: {r.OldTermMonths} months - New term: {r.NewTermMonths} months - Old rate: {r.OldRate:0.00} - New rate: {r.NewRate:0.00} - Status: {r.Status} - Reason: {r.Reason}");
        return true;
    }

    internal Menu BuildGuaranteesMenu()
    {
        return new Menu("Bank Guarantees", "Main > Loans > Bank Guarantees", new List<MenuItem>
        {
            new("List bank guarantees (paged)", () => ShowListAsync("Bank Guarantees", () => _guaranteeService.ListAsync(), g => $"{g.GuaranteeType} - {g.Amount:0.00} - {g.Status} - expiry {g.ExpiryDate:yyyy-MM-dd}")),
            new("Search bank guarantees", SearchGuaranteeAsync),
            new("Add bank guarantee", AddGuaranteeAsync),
            new("View bank guarantee details", () => ViewEntityAsync("View Bank Guarantee", () => _guaranteeService.ListAsync(), g => $"{g.GuaranteeType} - {g.Amount:0.00} - {g.Status} - expiry {g.ExpiryDate:yyyy-MM-dd}", "bank guarantee", g => { System.Console.WriteLine($"Type: {g.GuaranteeType}"); System.Console.WriteLine($"Amount: {g.Amount:0.00}"); System.Console.WriteLine($"Issue date: {g.IssueDate:yyyy-MM-dd}"); System.Console.WriteLine($"Expiry date: {g.ExpiryDate:yyyy-MM-dd}"); System.Console.WriteLine($"Status: {g.Status}"); System.Console.WriteLine($"Beneficiary: {g.Beneficiary}"); })),
            new("Edit bank guarantee", EditGuaranteeAsync),
            new("Call bank guarantee", () => ChangeGuaranteeStatusAsync(1)),
            new("Release bank guarantee", () => ChangeGuaranteeStatusAsync(2)),
            new("Delete bank guarantee", () => DeleteEntityAsync("Delete Bank Guarantee", () => _guaranteeService.ListAsync(), g => $"{g.GuaranteeType} - {g.Amount:0.00} - {g.Status} - expiry {g.ExpiryDate:yyyy-MM-dd}", "bank guarantee", id => _guaranteeService.DeleteAsync(id), "BankGuarantee")),
            new("Restore bank guarantee", () => RestoreEntityAsync("Restore Bank Guarantee", id => _guaranteeService.RestoreAsync(id), "BankGuarantee"))
        });
    }

    private async Task<bool> SearchGuaranteeAsync()
    {
        ConsoleHelper.PrintHeader("Search Bank Guarantees");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<BankGuarantee> guarantees = await _guaranteeService.SearchAsync(term);
        MenuHelper.BrowsePaged(guarantees, g => $"{g.GuaranteeType} - {g.Amount:0.00} - {g.Status} - expiry {g.ExpiryDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddGuaranteeAsync()
    {
        ConsoleHelper.PrintHeader("Add Bank Guarantee");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (customer is null)
        {
            return true;
        }

        GuaranteeType guaranteeType = MenuHelper.ReadEnum<GuaranteeType>("Guarantee type");
        decimal amount = MenuHelper.ReadDecimal("Amount");
        DateTime issueDate = MenuHelper.ReadDate("Issue date");
        DateTime expiryDate = MenuHelper.ReadDate("Expiry date");
        string beneficiary = MenuHelper.ReadRequiredText("Beneficiary");
        BankGuarantee guarantee = new()
        {
            CustomerId = customer.Id,
            GuaranteeType = guaranteeType,
            Amount = amount,
            IssueDate = issueDate,
            ExpiryDate = expiryDate,
            Status = GuaranteeStatus.Active,
            Beneficiary = beneficiary
        };
        Result<BankGuarantee> result = await _guaranteeService.CreateAsync(guarantee);
        PrintResult(result, "Bank guarantee added.",
            g => $"Guarantee type: {g.GuaranteeType} - Amount: {g.Amount:0.00} - Expiry date: {g.ExpiryDate:yyyy-MM-dd} - Status: {g.Status} - Beneficiary: {g.Beneficiary}");
        return true;
    }

    private async Task<bool> EditGuaranteeAsync()
    {
        ConsoleHelper.PrintHeader("Edit Bank Guarantee");
        IReadOnlyList<BankGuarantee> guarantees = await _guaranteeService.ListAsync();
        BankGuarantee? selected = MenuHelper.PickPaged(guarantees, g => $"{g.GuaranteeType} - {g.Amount:0.00} - {g.Status} - expiry {g.ExpiryDate:yyyy-MM-dd}", "bank guarantee");
        if (selected is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimalOrDefault("Amount", selected.Amount);
        selected.Amount = amount;
        DateTime expiryDate = MenuHelper.ReadDate("Expiry date");
        selected.ExpiryDate = expiryDate;
        string? beneficiary = MenuHelper.ReadOptionalText($"Beneficiary [{selected.Beneficiary}]");
        if (!string.IsNullOrWhiteSpace(beneficiary))
        {
            selected.Beneficiary = beneficiary;
        }

        Result<BankGuarantee> result = await _guaranteeService.UpdateAsync(selected);
        PrintResult(result, "Bank guarantee updated.",
            g => $"Guarantee type: {g.GuaranteeType} - Amount: {g.Amount:0.00} - Expiry date: {g.ExpiryDate:yyyy-MM-dd} - Status: {g.Status} - Beneficiary: {g.Beneficiary}");
        return true;
    }

    private async Task<bool> ChangeGuaranteeStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Bank Guarantee Status");
        IReadOnlyList<BankGuarantee> guarantees = await _guaranteeService.ListAsync();
        BankGuarantee? selected = MenuHelper.PickPaged(guarantees, g => $"{g.GuaranteeType} - {g.Amount:0.00} - {g.Status} - expiry {g.ExpiryDate:yyyy-MM-dd}", "bank guarantee");
        if (selected is null)
        {
            return true;
        }

        Result<BankGuarantee> result = action == 1
            ? await _guaranteeService.CallAsync(selected.Id)
            : await _guaranteeService.ReleaseAsync(selected.Id);
        PrintResult(result, action == 1 ? "Bank guarantee called." : "Bank guarantee released.",
            g => $"Guarantee type: {g.GuaranteeType} - Amount: {g.Amount:0.00} - Expiry date: {g.ExpiryDate:yyyy-MM-dd} - Status: {g.Status} - Beneficiary: {g.Beneficiary}");
        return true;
    }

    internal Menu BuildLoanApplicationsMenu()
    {
        return new Menu("Loan Applications", "Main > Loans > Loan Applications", new List<MenuItem>
        {
            new("List loan applications (paged)", () => ShowListAsync("Loan Applications", () => _loanApplicationService.ListAsync(), a => $"{a.LoanType} - {a.RequestedAmount:0.00} - {a.TermMonths} months - {a.Status}")),
            new("Search loan applications", SearchLoanApplicationAsync),
            new("Add loan application", AddLoanApplicationAsync),
            new("View loan application details", () => ViewEntityAsync("View Loan Application", () => _loanApplicationService.ListAsync(), a => $"{a.LoanType} - {a.RequestedAmount:0.00} - {a.TermMonths} months - {a.Status}", "loan application", a => { System.Console.WriteLine($"Loan type: {a.LoanType}"); System.Console.WriteLine($"Requested amount: {a.RequestedAmount:0.00}"); System.Console.WriteLine($"Term months: {a.TermMonths}"); System.Console.WriteLine($"Interest rate: {a.InterestRate:0.00}"); System.Console.WriteLine($"Monthly income: {a.MonthlyIncome:0.00}"); System.Console.WriteLine($"Status: {a.Status}"); System.Console.WriteLine($"Applied date: {a.AppliedDate:yyyy-MM-dd}"); System.Console.WriteLine($"Decision date: {a.DecisionDate:yyyy-MM-dd}"); })),
            new("Edit loan application", EditLoanApplicationAsync),
            new("Delete loan application", () => DeleteEntityAsync("Delete Loan Application", () => _loanApplicationService.ListAsync(), a => $"{a.LoanType} - {a.RequestedAmount:0.00} - {a.TermMonths} months - {a.Status}", "loan application", id => _loanApplicationService.DeleteAsync(id), "LoanApplication")),
            new("Restore loan application", () => RestoreEntityAsync("Restore Loan Application", id => _loanApplicationService.RestoreAsync(id), "LoanApplication")),
            new("Approve application", () => ChangeLoanApplicationStatusAsync(1)),
            new("Reject application", () => ChangeLoanApplicationStatusAsync(2))
        });
    }

    private async Task<bool> SearchLoanApplicationAsync()
    {
        ConsoleHelper.PrintHeader("Search Loan Applications");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<LoanApplication> applications = await _loanApplicationService.SearchAsync(term);
        MenuHelper.BrowsePaged(applications, a => $"{a.LoanType} - {a.RequestedAmount:0.00} - {a.TermMonths} months - {a.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddLoanApplicationAsync()
    {
        ConsoleHelper.PrintHeader("Add Loan Application");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (customer is null)
        {
            return true;
        }

        LoanType loanType = MenuHelper.ReadEnum<LoanType>("Loan type");
        decimal requestedAmount = MenuHelper.ReadDecimal("Requested amount");
        int termMonths = MenuHelper.ReadInt("Term months (1-360)", 1, 360);
        decimal interestRate = MenuHelper.ReadDecimal("Interest rate");
        decimal monthlyIncome = MenuHelper.ReadDecimal("Monthly income");
        LoanApplication application = new()
        {
            CustomerId = customer.Id,
            LoanType = loanType,
            RequestedAmount = requestedAmount,
            TermMonths = termMonths,
            InterestRate = interestRate,
            MonthlyIncome = monthlyIncome,
            Status = LoanApplicationStatus.Submitted,
            AppliedDate = DateTime.UtcNow
        };
        Result<LoanApplication> result = await _loanApplicationService.CreateAsync(application);
        PrintResult(result, "Loan application added.",
            a => $"Loan type: {a.LoanType} - Requested amount: {a.RequestedAmount:0.00} - Term months: {a.TermMonths} - Interest rate: {a.InterestRate:0.00} - Monthly income: {a.MonthlyIncome:0.00} - Status: {a.Status}");
        return true;
    }

    private async Task<bool> EditLoanApplicationAsync()
    {
        ConsoleHelper.PrintHeader("Edit Loan Application");
        IReadOnlyList<LoanApplication> applications = await _loanApplicationService.ListAsync();
        LoanApplication? selected = MenuHelper.PickPaged(applications, a => $"{a.LoanType} - {a.RequestedAmount:0.00} - {a.TermMonths} months - {a.Status}", "loan application");
        if (selected is null)
        {
            return true;
        }

        decimal requestedAmount = MenuHelper.ReadDecimalOrDefault("Requested amount", selected.RequestedAmount);
        selected.RequestedAmount = requestedAmount;
        int termMonths = MenuHelper.ReadInt("Term months (1-360)", 1, 360);
        selected.TermMonths = termMonths;
        decimal interestRate = MenuHelper.ReadDecimalOrDefault("Interest rate", selected.InterestRate);
        selected.InterestRate = interestRate;
        decimal monthlyIncome = MenuHelper.ReadDecimalOrDefault("Monthly income", selected.MonthlyIncome);
        selected.MonthlyIncome = monthlyIncome;
        Result<LoanApplication> result = await _loanApplicationService.UpdateAsync(selected);
        PrintResult(result, "Loan application updated.",
            a => $"Loan type: {a.LoanType} - Requested amount: {a.RequestedAmount:0.00} - Term months: {a.TermMonths} - Interest rate: {a.InterestRate:0.00} - Monthly income: {a.MonthlyIncome:0.00} - Status: {a.Status}");
        return true;
    }

    private async Task<bool> ChangeLoanApplicationStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader(action == 1 ? "Approve Loan Application" : "Reject Loan Application");
        IReadOnlyList<LoanApplication> applications = await _loanApplicationService.ListAsync();
        LoanApplication? selected = MenuHelper.PickPaged(applications, a => $"{a.LoanType} - {a.RequestedAmount:0.00} - {a.TermMonths} months - {a.Status}", "loan application");
        if (selected is null)
        {
            return true;
        }

        Result<LoanApplication> result = action switch
        {
            1 => await _loanApplicationService.ApproveAsync(selected.Id),
            _ => await _loanApplicationService.RejectAsync(selected.Id)
        };
        PrintResult(result, action == 1 ? "Loan application approved." : "Loan application rejected.",
            a => $"Loan type: {a.LoanType} - Requested amount: {a.RequestedAmount:0.00} - Term months: {a.TermMonths} - Status: {a.Status}");
        return true;
    }
    internal Menu BuildSalaryDeductionsMenu()
    {
        return new Menu("Salary Deductions", "Main > Loans > Salary Deductions", new List<MenuItem>
        {
            new("List salary deductions (paged)", () => ShowListAsync("Salary Deductions", () => _salaryDeductionService.ListAsync(), s => $"{s.EmployerName} - salary {s.MonthlySalary:0.00} - deduction {s.DeductionAmount:0.00} - day {s.DeductionDay} - {s.Status}")),
            new("Search salary deductions", SearchSalaryDeductionAsync),
            new("Add salary deduction", AddSalaryDeductionAsync),
            new("View salary deduction details", () => ViewEntityAsync("View Salary Deduction", () => _salaryDeductionService.ListAsync(), s => $"{s.EmployerName} - salary {s.MonthlySalary:0.00} - deduction {s.DeductionAmount:0.00} - day {s.DeductionDay} - {s.Status}", "salary deduction", PrintSalaryDeductionDetails)),
            new("Edit salary deduction", EditSalaryDeductionAsync),
            new("Delete salary deduction", () => DeleteEntityAsync("Delete Salary Deduction", () => _salaryDeductionService.ListAsync(), s => $"{s.EmployerName} - salary {s.MonthlySalary:0.00} - deduction {s.DeductionAmount:0.00} - day {s.DeductionDay} - {s.Status}", "salary deduction", id => _salaryDeductionService.DeleteAsync(id), "SalaryDeductionSchedule")),
            new("Restore salary deduction", () => RestoreEntityAsync("Restore Salary Deduction", id => _salaryDeductionService.RestoreAsync(id), "SalaryDeductionSchedule")),
            new("Process due deductions", ProcessDueDeductionsAsync)
        });
    }

    private static void PrintSalaryDeductionDetails(SalaryDeductionSchedule schedule)
    {
        System.Console.WriteLine($"Employer: {schedule.EmployerName}");
        System.Console.WriteLine($"Monthly salary: {schedule.MonthlySalary:0.00}");
        System.Console.WriteLine($"Deduction amount: {schedule.DeductionAmount:0.00}");
        System.Console.WriteLine($"Deduction day: {schedule.DeductionDay}");
        System.Console.WriteLine($"Status: {schedule.Status}");
        System.Console.WriteLine($"Start date: {schedule.StartDate:yyyy-MM-dd}");
        System.Console.WriteLine($"End date: {schedule.EndDate:yyyy-MM-dd}");
    }

    private async Task<bool> SearchSalaryDeductionAsync()
    {
        ConsoleHelper.PrintHeader("Search Salary Deductions");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<SalaryDeductionSchedule> schedules = await _salaryDeductionService.ListAsync();
        IReadOnlyList<SalaryDeductionSchedule> matched = schedules.Where(s => s.EmployerName.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(matched, s => $"{s.EmployerName} - salary {s.MonthlySalary:0.00} - deduction {s.DeductionAmount:0.00} - day {s.DeductionDay} - {s.Status}", "Search results");
        return true;
    }

    private async Task<bool> AddSalaryDeductionAsync()
    {
        ConsoleHelper.PrintHeader("Add Salary Deduction");
        IReadOnlyList<Loan> loans = await _loanService.ListAsync();
        Loan? loan = MenuHelper.PickPaged(loans, l => $"{l.LoanType} - {l.Amount:0.00} - {l.Status} - installment {l.MonthlyInstallment:0.00}", "loan");
        if (loan is null)
        {
            return true;
        }

        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile})", "customer");
        if (customer is null)
        {
            return true;
        }

        string employerName = MenuHelper.ReadRequiredText("Employer name");
        decimal monthlySalary = MenuHelper.ReadDecimal("Monthly salary");
        decimal deductionAmount = MenuHelper.ReadDecimal("Deduction amount");
        int deductionDay = MenuHelper.ReadInt("Deduction day", 1, 31);
        DateTime startDate = MenuHelper.ReadDate("Start date");
        DateTime? endDate = MenuHelper.ReadOptionalDate("End date (empty for none)");
        SalaryDeductionSchedule schedule = new()
        {
            LoanId = loan.Id,
            CustomerId = customer.Id,
            EmployerName = employerName,
            MonthlySalary = monthlySalary,
            DeductionAmount = deductionAmount,
            DeductionDay = deductionDay,
            StartDate = startDate,
            EndDate = endDate
        };
        Result<SalaryDeductionSchedule> result = await _salaryDeductionService.CreateAsync(schedule);
        PrintResult(result, "Salary deduction added.",
            s => $"Employer: {s.EmployerName} - Monthly salary: {s.MonthlySalary:0.00} - Deduction amount: {s.DeductionAmount:0.00} - Deduction day: {s.DeductionDay} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> EditSalaryDeductionAsync()
    {
        ConsoleHelper.PrintHeader("Edit Salary Deduction");
        IReadOnlyList<SalaryDeductionSchedule> schedules = await _salaryDeductionService.ListAsync();
        SalaryDeductionSchedule? selected = MenuHelper.PickPaged(schedules, s => $"{s.EmployerName} - salary {s.MonthlySalary:0.00} - deduction {s.DeductionAmount:0.00} - day {s.DeductionDay} - {s.Status}", "salary deduction");
        if (selected is null)
        {
            return true;
        }

        string? employerName = MenuHelper.ReadOptionalText($"Employer name [{selected.EmployerName}]");
        if (!string.IsNullOrWhiteSpace(employerName))
        {
            selected.EmployerName = employerName;
        }

        selected.MonthlySalary = MenuHelper.ReadDecimalOrDefault("Monthly salary", selected.MonthlySalary);
        selected.DeductionAmount = MenuHelper.ReadDecimalOrDefault("Deduction amount", selected.DeductionAmount);
        Result<SalaryDeductionSchedule> result = await _salaryDeductionService.UpdateAsync(selected);
        PrintResult(result, "Salary deduction updated.",
            s => $"Employer: {s.EmployerName} - Monthly salary: {s.MonthlySalary:0.00} - Deduction amount: {s.DeductionAmount:0.00} - Deduction day: {s.DeductionDay} - Status: {s.Status}");
        return true;
    }

    private async Task<bool> ProcessDueDeductionsAsync()
    {
        ConsoleHelper.PrintHeader("Process Due Deductions");
        int count = await _salaryDeductionService.ProcessDueAsync();
        if (count == 0)
        {
            ConsoleHelper.PrintSuccess("No salary deductions were due today.");
        }
        else
        {
            ConsoleHelper.PrintSuccess(count == 1 ? "1 salary deduction processed." : $"{count} salary deductions processed.");
        }
        return true;
    }

}
