using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class ReportingService : IReportingService
{
    private readonly IRepository<Transaction> _transactions;
    private readonly IAccountRepository _accounts;
    private readonly IRepository<Branch> _branches;
    private readonly IRepository<Loan> _loans;
    private readonly IRepository<Card> _cards;
    private readonly IRepository<Fee> _fees;
    private readonly IRepository<InterestAccrual> _accruals;
    private readonly IRepository<CustomerComplaint> _complaints;
    private readonly IRepository<ATMTransaction> _atmTransactions;
    private readonly IRepository<VaultTransaction> _vault;
    private readonly ICustomerRepository _customers;
    private readonly IRepository<LoanPayment> _loanPayments;
    private readonly IRepository<ATM> _atms;
    private readonly IRepository<BankGuarantee> _guarantees;
    private readonly IRepository<CardDispute> _disputes;
    private readonly IRepository<ForeignExchangeTransaction> _fxTransactions;
    private readonly IRepository<CustomerSegmentAssignment> _segmentAssignments;
    private readonly IRepository<CustomerSegment> _segments;
    private readonly IRepository<SafeDepositBox> _safeBoxes;
    private readonly IRepository<LoanRestructure> _restructures;
    private readonly IRepository<KYCReview> _kycReviews;
    private readonly IRepository<InternationalTransfer> _internationalTransfers;
    private readonly IRepository<AccountStatement> _accountStatements;
    private readonly IRepository<FraudAlert> _fraudAlerts;
    private readonly IRepository<LoanApplication> _loanApplications;
    private readonly IRepository<DirectDebit> _directDebits;
    private readonly IRepository<TaxDeduction> _taxDeductions;
    private readonly IRepository<BranchTarget> _branchTargets;
    private readonly IRepository<WireTransfer> _wireTransfers;
    private readonly IRepository<MobileBankingSession> _mobileSessions;

    private readonly IUnitOfWork _unitOfWork;

    public ReportingService(IRepository<Transaction> transactions, IAccountRepository accounts, IRepository<Branch> branches, IRepository<Loan> loans, IRepository<Card> cards, IRepository<Fee> fees, IRepository<InterestAccrual> accruals, IRepository<CustomerComplaint> complaints, IRepository<ATMTransaction> atmTransactions, IRepository<VaultTransaction> vault, ICustomerRepository customers, IRepository<LoanPayment> loanPayments, IRepository<ATM> atms, IRepository<BankGuarantee> guarantees, IRepository<CardDispute> disputes, IRepository<ForeignExchangeTransaction> fxTransactions, IRepository<CustomerSegmentAssignment> segmentAssignments, IRepository<CustomerSegment> segments, IRepository<SafeDepositBox> safeBoxes, IRepository<LoanRestructure> restructures, IRepository<KYCReview> kycReviews, IRepository<InternationalTransfer> internationalTransfers, IRepository<AccountStatement> accountStatements, IRepository<FraudAlert> fraudAlerts, IRepository<LoanApplication> loanApplications, IRepository<DirectDebit> directDebits, IRepository<TaxDeduction> taxDeductions, IRepository<BranchTarget> branchTargets, IRepository<WireTransfer> wireTransfers, IRepository<MobileBankingSession> mobileSessions, IUnitOfWork unitOfWork)
    {
        _transactions = transactions;
        _accounts = accounts;
        _branches = branches;
        _loans = loans;
        _cards = cards;
        _fees = fees;
        _accruals = accruals;
        _complaints = complaints;
        _atmTransactions = atmTransactions;
        _vault = vault;
        _customers = customers;
        _loanPayments = loanPayments;
        _atms = atms;
        _guarantees = guarantees;
        _disputes = disputes;
        _fxTransactions = fxTransactions;
        _segmentAssignments = segmentAssignments;
        _segments = segments;
        _safeBoxes = safeBoxes;
        _restructures = restructures;
        _kycReviews = kycReviews;
        _internationalTransfers = internationalTransfers;
        _accountStatements = accountStatements;
        _fraudAlerts = fraudAlerts;
        _loanApplications = loanApplications;
        _directDebits = directDebits;
        _taxDeductions = taxDeductions;
        _branchTargets = branchTargets;
        _wireTransfers = wireTransfers;
        _mobileSessions = mobileSessions;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<(TransactionType Type, int Count, decimal Total)>> TransactionsByTypeAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Transaction> transactions = await _transactions.GetAllAsync(cancellationToken);
        return transactions
            .GroupBy(t => t.TransactionType)
            .Select(g => (g.Key, g.Count(), g.Sum(t => t.Amount.Amount)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(string BranchName, decimal TotalBalance, int AccountCount)>> BalanceByBranchAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Account> accounts = await _accounts.GetAllAsync(cancellationToken);
        IReadOnlyList<Branch> branches = await _branches.GetAllAsync(cancellationToken);
        Dictionary<Guid, string> branchNames = branches.ToDictionary(b => b.Id, b => b.Name);
        return accounts
            .GroupBy(a => a.BranchId)
            .Select(g => (branchNames.GetValueOrDefault(g.Key, "Unknown"), g.Sum(a => a.Balance.Amount), g.Count()))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(LoanStatus Status, int Count, decimal Total)>> LoansByStatusAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Loan> loans = await _loans.GetAllAsync(cancellationToken);
        return loans
            .GroupBy(l => l.Status)
            .Select(g => (g.Key, g.Count(), g.Sum(l => l.Amount)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(LoanType Type, int Count, decimal Total)>> LoansByTypeAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Loan> loans = await _loans.GetAllAsync(cancellationToken);
        return loans
            .GroupBy(l => l.LoanType)
            .Select(g => (g.Key, g.Count(), g.Sum(l => l.Amount)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(CardStatus Status, int Count)>> CardsByStatusAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Card> cards = await _cards.GetAllAsync(cancellationToken);
        return cards
            .GroupBy(c => c.Status)
            .Select(g => (g.Key, g.Count()))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(string Month, decimal Total, int Count)>> FeesByMonthAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Fee> fees = await _fees.GetAllAsync(cancellationToken);
        return fees
            .GroupBy(f => f.FeeDate.ToString("yyyy-MM"))
            .Select(g => (g.Key, g.Sum(f => f.Amount), g.Count()))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(string Month, decimal Total, int Count)>> InterestByMonthAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InterestAccrual> accruals = await _accruals.GetAllAsync(cancellationToken);
        return accruals
            .GroupBy(a => a.Period)
            .Select(g => (g.Key, g.Sum(a => a.Amount), g.Count()))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(ComplaintStatus Status, int Count)>> ComplaintsByStatusAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerComplaint> complaints = await _complaints.GetAllAsync(cancellationToken);
        return complaints
            .GroupBy(c => c.Status)
            .Select(g => (g.Key, g.Count()))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(string Location, int Count, decimal Total)>> ATMUsageAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ATMTransaction> transactions = await _atmTransactions.GetAllAsync(cancellationToken);
        IReadOnlyList<ATM> atms = await _atms.GetAllAsync(cancellationToken);
        Dictionary<Guid, string> locations = atms.ToDictionary(a => a.Id, a => a.Location);
        return transactions
            .GroupBy(t => locations.GetValueOrDefault(t.ATMId, "Unknown"))
            .Select(g => (g.Key, g.Count(), g.Sum(t => t.Amount)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(string BranchName, decimal CashIn, decimal CashOut, decimal Position)>> VaultByBranchAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<VaultTransaction> transactions = await _vault.GetAllAsync(cancellationToken);
        IReadOnlyList<Branch> branches = await _branches.GetAllAsync(cancellationToken);
        Dictionary<Guid, string> branchNames = branches.ToDictionary(b => b.Id, b => b.Name);
        return transactions
            .GroupBy(t => t.BranchId)
            .Select(g => (
                branchNames.GetValueOrDefault(g.Key, "Unknown"),
                g.Where(t => t.TransactionType == VaultTransactionType.CashIn).Sum(t => t.Amount),
                g.Where(t => t.TransactionType == VaultTransactionType.CashOut).Sum(t => t.Amount),
                g.Where(t => t.TransactionType == VaultTransactionType.CashIn).Sum(t => t.Amount) - g.Where(t => t.TransactionType == VaultTransactionType.CashOut).Sum(t => t.Amount)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(KYCStatus Status, int Count)>> CustomersByKYCAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Customer> customers = await _customers.GetAllAsync(cancellationToken);
        return customers
            .GroupBy(c => c.KYCStatus)
            .Select(g => (g.Key, g.Count()))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<Transaction>> ListTodayTransactionsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Transaction> transactions = await _transactions.FindAsync(t => t.TransactionDate.Date == DateTime.Today, cancellationToken);
        return transactions.OrderByDescending(t => t.TransactionDate).ToList();
    }

    public async Task<IReadOnlyList<(GuaranteeStatus Status, int Count, decimal Total)>> GuaranteesByStatusAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BankGuarantee> guarantees = await _guarantees.GetAllAsync(cancellationToken);
        return guarantees
            .GroupBy(g => g.Status)
            .Select(g => (g.Key, g.Count(), g.Sum(x => x.Amount)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(DisputeReason Reason, int Count, decimal Total)>> DisputesByReasonAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CardDispute> disputes = await _disputes.GetAllAsync(cancellationToken);
        return disputes
            .GroupBy(d => d.Reason)
            .Select(g => (g.Key, g.Count(), g.Sum(x => x.Amount)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(string Currency, int Count, decimal Total)>> FxVolumeByCurrencyAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ForeignExchangeTransaction> fxTransactions = await _fxTransactions.GetAllAsync(cancellationToken);
        return fxTransactions
            .GroupBy(f => f.FromCurrency)
            .Select(g => (g.Key, g.Count(), g.Sum(x => x.Amount)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(string SegmentName, int Count)>> SegmentsDistributionAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CustomerSegmentAssignment> assignments = await _segmentAssignments.GetAllAsync(cancellationToken);
        IReadOnlyList<CustomerSegment> segments = await _segments.GetAllAsync(cancellationToken);
        Dictionary<Guid, string> segmentNames = segments.ToDictionary(s => s.Id, s => s.Name);
        return assignments
            .GroupBy(a => segmentNames.GetValueOrDefault(a.SegmentId, "Unknown"))
            .Select(g => (g.Key, g.Count()))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(string BranchName, int Rented, int Total)>> SafeBoxOccupancyAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<SafeDepositBox> boxes = await _safeBoxes.GetAllAsync(cancellationToken);
        IReadOnlyList<Branch> branches = await _branches.GetAllAsync(cancellationToken);
        Dictionary<Guid, string> branchNames = branches.ToDictionary(b => b.Id, b => b.Name);
        return boxes
            .GroupBy(b => branchNames.GetValueOrDefault(b.BranchId, "Unknown"))
            .Select(g => (g.Key, g.Count(b => b.Status == BoxStatus.Rented), g.Count()))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(RestructureStatus Status, int Count)>> RestructuresByStatusAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LoanRestructure> restructures = await _restructures.GetAllAsync(cancellationToken);
        return restructures
            .GroupBy(r => r.Status)
            .Select(g => (g.Key, g.Count()))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<(int TotalCustomers, int ReviewedCustomers, double CompletionRate)> KycCompletionRateAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Customer> customers = await _customers.GetAllAsync(cancellationToken);
        IReadOnlyList<KYCReview> reviews = await _kycReviews.GetAllAsync(cancellationToken);
        HashSet<Guid> reviewedIds = reviews
            .Where(r => r.Status == KYCReviewStatus.Approved)
            .Select(r => r.CustomerId)
            .ToHashSet();
        int total = customers.Count;
        int reviewed = customers.Count(c => reviewedIds.Contains(c.Id));
        double rate = total == 0 ? 0 : 100.0 * reviewed / total;
        return (total, reviewed, rate);
    }

    public async Task<IReadOnlyList<(string Country, int Count, decimal Total)>> InternationalTransfersByCountryAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<InternationalTransfer> transfers = await _internationalTransfers.GetAllAsync(cancellationToken);
        return transfers
            .GroupBy(t => t.Country)
            .Select(g => (g.Key, g.Count(), g.Sum(x => x.Amount.Amount)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(Guid AccountId, int Count, decimal TotalCredits, decimal TotalDebits)>> StatementsByAccountAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AccountStatement> statements = await _accountStatements.GetAllAsync(cancellationToken);
        return statements
            .GroupBy(s => s.AccountId)
            .Select(g => (g.Key, g.Count(), g.Sum(x => x.TotalCredits), g.Sum(x => x.TotalDebits)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(string RiskLevel, int Count)>> FraudAlertsByRiskLevelAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<FraudAlert> alerts = await _fraudAlerts.GetAllAsync(cancellationToken);
        static string RiskLevel(int score) => score < 40 ? "Low" : score < 70 ? "Medium" : "High";
        return alerts
            .GroupBy(a => RiskLevel(a.RiskScore))
            .Select(g => (g.Key, g.Count()))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(LoanApplicationStatus Status, int Count, decimal Total)>> LoanApplicationsByStatusAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LoanApplication> applications = await _loanApplications.GetAllAsync(cancellationToken);
        return applications
            .GroupBy(a => a.Status)
            .Select(g => (g.Key, g.Count(), g.Sum(x => x.RequestedAmount)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<DirectDebit>> DirectDebitsDueListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<DirectDebit> debits = await _directDebits.FindAsync(d => d.Status == DirectDebitStatus.Active && d.NextDebitDate.Date <= DateTime.Today, cancellationToken);
        return debits.OrderBy(d => d.NextDebitDate).ToList();
    }

    public async Task<IReadOnlyList<(int TaxYear, int Count, decimal Total)>> TaxDeductionsByYearAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TaxDeduction> deductions = await _taxDeductions.GetAllAsync(cancellationToken);
        return deductions
            .GroupBy(t => t.TaxYear)
            .Select(g => (g.Key, g.Count(), g.Sum(x => x.TaxAmount)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(string BranchName, DateTime TargetMonth, decimal TargetDeposits, decimal ActualDeposits, double DepositAchievement, decimal TargetLoans, decimal ActualLoans, double LoanAchievement)>> BranchTargetsVsActualAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BranchTarget> targets = await _branchTargets.GetAllAsync(cancellationToken);
        IReadOnlyList<Branch> branches = await _branches.GetAllAsync(cancellationToken);
        static double Achievement(decimal actual, decimal target) => target == 0 ? 0 : 100.0 * (double)actual / (double)target;
        return targets
            .Select(t => (
                BranchName: branches.FirstOrDefault(b => b.Id == t.BranchId)?.Name ?? t.BranchId.ToString(),
                t.TargetMonth,
                t.TargetDeposits,
                t.ActualDeposits,
                DepositAchievement: Achievement(t.ActualDeposits, t.TargetDeposits),
                t.TargetLoans,
                t.ActualLoans,
                LoanAchievement: Achievement(t.ActualLoans, t.TargetLoans)))
            .OrderBy(r => r.BranchName)
            .ThenBy(r => r.TargetMonth)
            .ToList();
    }

    public async Task<IReadOnlyList<(WireTransferStatus Status, int Count, decimal Total)>> WireTransfersByStatusAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<WireTransfer> transfers = await _wireTransfers.GetAllAsync(cancellationToken);
        return transfers
            .GroupBy(t => t.Status)
            .Select(g => (g.Key, g.Count(), g.Sum(x => x.Amount.Amount)))
            .OrderBy(r => r.Item1)
            .ToList();
    }

    public async Task<IReadOnlyList<(Guid CustomerId, string CustomerName, int Count)>> MobileSessionsByCustomerAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MobileBankingSession> sessions = await _mobileSessions.GetAllAsync(cancellationToken);
        IReadOnlyList<Customer> customers = await _customers.GetAllAsync(cancellationToken);
        return sessions
            .GroupBy(s => s.CustomerId)
            .Select(g => (g.Key, customers.FirstOrDefault(c => c.Id == g.Key)?.FullName ?? g.Key.ToString(), g.Count()))
            .OrderBy(r => r.Item2)
            .ToList();
    }
public async Task<IReadOnlyList<(MortgageStatus Status, int Count, decimal Total)>> MortgagesByStatusAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<Mortgage> mortgages = await _unitOfWork.Mortgages.GetAllAsync(cancellationToken);
    return mortgages
        .GroupBy(m => m.Status)
        .Select(g => (g.Key, g.Count(), g.Sum(m => m.LoanAmount)))
        .OrderBy(r => r.Item1)
        .ToList();
}

public async Task<IReadOnlyList<(CreditCardStatus Status, int Count)>> CreditCardsByStatusAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<CreditCard> cards = await _unitOfWork.CreditCards.GetAllAsync(cancellationToken);
    return cards
        .GroupBy(c => c.Status)
        .Select(g => (g.Key, g.Count()))
        .OrderBy(r => r.Item1)
        .ToList();
}

public async Task<IReadOnlyList<(string FundCode, int Count, decimal TotalValue)>> FundHoldingsByFundAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<InvestmentFund> funds = await _unitOfWork.InvestmentFunds.GetAllAsync(cancellationToken);
    IReadOnlyList<FundHolding> holdings = await _unitOfWork.FundHoldings.GetAllAsync(cancellationToken);
    return holdings
        .GroupBy(h => h.FundId)
        .Select(g => (funds.FirstOrDefault(f => f.Id == g.Key)?.FundCode ?? "Unknown", g.Count(), g.Sum(h => h.CurrentValue)))
        .OrderBy(r => r.Item1)
        .ToList();
}

public async Task<IReadOnlyList<(InstantPaymentStatus Status, int Count, decimal Total)>> InstantPaymentsByStatusAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<InstantPayment> payments = await _unitOfWork.InstantPayments.GetAllAsync(cancellationToken);
    return payments
        .GroupBy(p => p.Status)
        .Select(g => (g.Key, g.Count(), g.Sum(x => x.Amount)))
        .OrderBy(r => r.Item1)
        .ToList();
}

public async Task<IReadOnlyList<(EWalletTransactionType Type, int Count, decimal Total)>> EWalletTransactionsByTypeAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<EWalletTransaction> transactions = await _unitOfWork.EWalletTransactions.GetAllAsync(cancellationToken);
    return transactions
        .GroupBy(t => t.Type)
        .Select(g => (g.Key, g.Count(), g.Sum(x => x.Amount)))
        .OrderBy(r => r.Item1)
        .ToList();
}

public async Task<IReadOnlyList<(CardlessWithdrawalStatus Status, int Count, decimal Total)>> CardlessWithdrawalsByStatusAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<CardlessWithdrawal> withdrawals = await _unitOfWork.CardlessWithdrawals.GetAllAsync(cancellationToken);
    return withdrawals
        .GroupBy(w => w.Status)
        .Select(g => (g.Key, g.Count(), g.Sum(x => x.Amount)))
        .OrderBy(r => r.Item1)
        .ToList();
}

public async Task<IReadOnlyList<(string RuleName, int TriggeredCount, int TotalCount)>> FraudEvaluationsByRuleAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<FraudRule> rules = await _unitOfWork.FraudRules.GetAllAsync(cancellationToken);
    IReadOnlyList<FraudRuleEvaluation> evaluations = await _unitOfWork.FraudRuleEvaluations.GetAllAsync(cancellationToken);
    List<(string RuleName, int TriggeredCount, int TotalCount)> rows = rules
        .Select(r => (r.Name, TriggeredCount: evaluations.Count(e => e.FraudRuleId == r.Id && e.Triggered), TotalCount: evaluations.Count(e => e.FraudRuleId == r.Id)))
        .Where(row => row.TotalCount > 0)
        .OrderByDescending(row => row.TriggeredCount)
        .ToList();
    return rows;
}

public async Task<IReadOnlyList<(RiskLevel RiskLevel, int Count, decimal TotalAmount)>> AmlAlertsByRiskLevelAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<AmlAlert> alerts = await _unitOfWork.AmlAlerts.GetAllAsync(cancellationToken);
    List<(RiskLevel RiskLevel, int Count, decimal TotalAmount)> rows = alerts
        .GroupBy(a => a.RiskLevel)
        .Select(g => (g.Key, Count: g.Count(), TotalAmount: g.Sum(a => a.Amount)))
        .OrderBy(row => row.Key)
        .ToList();
    return rows;
}

public async Task<IReadOnlyList<(AmlAlertStatus Status, int Count, decimal TotalAmount)>> AmlAlertsByStatusAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<AmlAlert> alerts = await _unitOfWork.AmlAlerts.GetAllAsync(cancellationToken);
    List<(AmlAlertStatus Status, int Count, decimal TotalAmount)> rows = alerts
        .GroupBy(a => a.Status)
        .Select(g => (g.Key, Count: g.Count(), TotalAmount: g.Sum(a => a.Amount)))
        .OrderBy(row => row.Key)
        .ToList();
    return rows;
}

public async Task<IReadOnlyList<(FinancialStatementType Type, int Count, decimal TotalIncome, decimal TotalExpenses, decimal NetResult)>> FinancialStatementsByTypeAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<FinancialStatement> statements = await _unitOfWork.FinancialStatements.GetAllAsync(cancellationToken);
    return statements
        .GroupBy(s => s.StatementType)
        .Select(g => (g.Key, g.Count(), g.Sum(s => s.TotalIncome), g.Sum(s => s.TotalExpenses), g.Sum(s => s.NetResult)))
        .OrderBy(r => r.Item1)
        .ToList();
}

public async Task<IReadOnlyList<(int ChurnRisk, int Count, double AvgActivityScore, decimal TotalVolume)>> CustomerAnalyticsByChurnRiskAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<CustomerAnalytics> analytics = await _unitOfWork.CustomerAnalytics.GetAllAsync(cancellationToken);
    return analytics
        .GroupBy(a => a.ChurnRisk)
        .Select(g => (g.Key, g.Count(), g.Average(a => a.ActivityScore), g.Sum(a => a.TotalVolume)))
        .OrderBy(r => r.Item1)
        .ToList();
}

public async Task<IReadOnlyList<(string BranchName, decimal ExpectedInflows, decimal ExpectedOutflows, decimal NetCash)>> LiquidityForecastsByBranchAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<LiquidityForecast> forecasts = await _unitOfWork.LiquidityForecasts.GetAllAsync(cancellationToken);
    IReadOnlyList<Branch> branches = await _unitOfWork.Branches.GetAllAsync(cancellationToken);
    return forecasts
        .GroupBy(f => f.BranchId)
        .Select(g => (branches.FirstOrDefault(b => b.Id == g.Key)?.Name ?? "Unknown", g.Sum(f => f.ExpectedInflows), g.Sum(f => f.ExpectedOutflows), g.Sum(f => f.NetCash)))
        .OrderBy(r => r.Item1)
        .ToList();
}

public async Task<IReadOnlyList<(RegulatoryReportStatus Status, int Count, decimal TotalAmount)>> RegulatoryReportsByStatusAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<RegulatoryReport> reports = await _unitOfWork.RegulatoryReports.GetAllAsync(cancellationToken);
    return reports
        .GroupBy(r => r.Status)
        .Select(g => (g.Key, g.Count(), g.Sum(r => r.TotalAmount)))
        .OrderBy(r => r.Item1)
        .ToList();
}

public async Task<IReadOnlyList<(SupportTicketStatus Status, int Count)>> SupportTicketsByStatusAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<SupportTicket> tickets = await _unitOfWork.SupportTickets.GetAllAsync(cancellationToken);
    return tickets
        .GroupBy(t => t.Status)
        .Select(g => (g.Key, g.Count()))
        .OrderBy(r => r.Item1)
        .ToList();
}

public async Task<IReadOnlyList<(SmartAlertType Type, int Count, int UnreadCount)>> SmartAlertsByTypeAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<SmartAlert> alerts = await _unitOfWork.SmartAlerts.GetAllAsync(cancellationToken);
    return alerts
        .GroupBy(a => a.AlertType)
        .Select(g => (g.Key, g.Count(), g.Count(a => !a.IsRead)))
        .OrderBy(r => r.Item1)
        .ToList();
}

public async Task<IReadOnlyList<(ApprovalRequestStatus Status, int Count, decimal TotalAmount)>> ApprovalRequestsByStatusAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<ApprovalRequest> requests = await _unitOfWork.ApprovalRequests.GetAllAsync(cancellationToken);
    List<(ApprovalRequestStatus Status, int Count, decimal TotalAmount)> rows = requests
        .GroupBy(r => r.Status)
        .OrderBy(g => (int)g.Key)
        .Select(g => (g.Key, g.Count(), g.Sum(r => r.Amount ?? 0m)))
        .ToList();
    return rows;
}

public async Task<IReadOnlyList<(string ScoreBand, int Count, double AverageScore)>> EmployeePerformanceByScoreAsync(CancellationToken cancellationToken = default)
{
    IReadOnlyList<EmployeePerformanceReview> reviews = await _unitOfWork.EmployeePerformanceReviews.GetAllAsync(cancellationToken);
    List<(string ScoreBand, int Count, double AverageScore)> rows = reviews
        .GroupBy(r => r.Score >= 90 ? "Excellent" : r.Score >= 75 ? "Good" : "Average")
        .OrderByDescending(g => g.Average(r => r.Score))
        .Select(g => (g.Key, g.Count(), g.Average(r => r.Score)))
        .ToList();
    return rows;
}

}
