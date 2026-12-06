using System.Reflection;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BankManagementSystem.Presentation;

public static class ReportExporter
{
    static ReportExporter()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public static async Task<IReadOnlyList<string>> ExportAllCsvAsync(IUnitOfWork unitOfWork, string folder = "data/exports", CancellationToken cancellationToken = default)
    {
        string fullFolder = Path.GetFullPath(folder);
        Directory.CreateDirectory(fullFolder);
        List<string> writtenPaths = new();

        IReadOnlyList<Branch> branches = await unitOfWork.Branches.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(branches, Path.Combine(fullFolder, "Branches.csv"), cancellationToken));
        IReadOnlyList<Employee> employees = await unitOfWork.Employees.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(employees, Path.Combine(fullFolder, "Employees.csv"), cancellationToken));
        IReadOnlyList<Customer> customers = await unitOfWork.Customers.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(customers, Path.Combine(fullFolder, "Customers.csv"), cancellationToken));
        IReadOnlyList<Account> accounts = await unitOfWork.Accounts.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(accounts, Path.Combine(fullFolder, "Accounts.csv"), cancellationToken));
        IReadOnlyList<Transaction> transactions = await unitOfWork.Transactions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(transactions, Path.Combine(fullFolder, "Transactions.csv"), cancellationToken));
        IReadOnlyList<Transfer> transfers = await unitOfWork.Transfers.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(transfers, Path.Combine(fullFolder, "Transfers.csv"), cancellationToken));
        IReadOnlyList<Card> cards = await unitOfWork.Cards.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(cards, Path.Combine(fullFolder, "Cards.csv"), cancellationToken));
        IReadOnlyList<Loan> loans = await unitOfWork.Loans.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(loans, Path.Combine(fullFolder, "Loans.csv"), cancellationToken));
        IReadOnlyList<LoanPayment> loanPayments = await unitOfWork.LoanPayments.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(loanPayments, Path.Combine(fullFolder, "LoanPayments.csv"), cancellationToken));
        IReadOnlyList<TermDeposit> termDeposits = await unitOfWork.TermDeposits.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(termDeposits, Path.Combine(fullFolder, "TermDeposits.csv"), cancellationToken));
        IReadOnlyList<Beneficiary> beneficiaries = await unitOfWork.Beneficiaries.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(beneficiaries, Path.Combine(fullFolder, "Beneficiaries.csv"), cancellationToken));
        IReadOnlyList<StandingOrder> standingOrders = await unitOfWork.StandingOrders.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(standingOrders, Path.Combine(fullFolder, "StandingOrders.csv"), cancellationToken));
        IReadOnlyList<Cheque> cheques = await unitOfWork.Cheques.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(cheques, Path.Combine(fullFolder, "Cheques.csv"), cancellationToken));
        IReadOnlyList<Fee> fees = await unitOfWork.Fees.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(fees, Path.Combine(fullFolder, "Fees.csv"), cancellationToken));
        IReadOnlyList<AppUser> appUsers = await unitOfWork.AppUsers.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(appUsers, Path.Combine(fullFolder, "AppUsers.csv"), cancellationToken));
        IReadOnlyList<CustomerDocument> customerDocuments = await unitOfWork.CustomerDocuments.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(customerDocuments, Path.Combine(fullFolder, "CustomerDocuments.csv"), cancellationToken));
        IReadOnlyList<InterestAccrual> interestAccruals = await unitOfWork.InterestAccruals.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(interestAccruals, Path.Combine(fullFolder, "InterestAccruals.csv"), cancellationToken));
        IReadOnlyList<ExchangeRate> exchangeRates = await unitOfWork.ExchangeRates.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(exchangeRates, Path.Combine(fullFolder, "ExchangeRates.csv"), cancellationToken));
        IReadOnlyList<ATM> atms = await unitOfWork.ATMs.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(atms, Path.Combine(fullFolder, "ATMs.csv"), cancellationToken));
        IReadOnlyList<ATMTransaction> atmTransactions = await unitOfWork.ATMTransactions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(atmTransactions, Path.Combine(fullFolder, "ATMTransactions.csv"), cancellationToken));
        IReadOnlyList<CustomerComplaint> customerComplaints = await unitOfWork.CustomerComplaints.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(customerComplaints, Path.Combine(fullFolder, "CustomerComplaints.csv"), cancellationToken));
        IReadOnlyList<ServiceRequest> serviceRequests = await unitOfWork.ServiceRequests.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(serviceRequests, Path.Combine(fullFolder, "ServiceRequests.csv"), cancellationToken));
        IReadOnlyList<VaultTransaction> vaultTransactions = await unitOfWork.VaultTransactions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(vaultTransactions, Path.Combine(fullFolder, "VaultTransactions.csv"), cancellationToken));
        IReadOnlyList<StaffLeave> staffLeaves = await unitOfWork.StaffLeaves.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(staffLeaves, Path.Combine(fullFolder, "StaffLeaves.csv"), cancellationToken));
        IReadOnlyList<Payroll> payrolls = await unitOfWork.Payrolls.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(payrolls, Path.Combine(fullFolder, "Payrolls.csv"), cancellationToken));
        IReadOnlyList<AuditLog> auditLogs = await unitOfWork.AuditLogs.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(auditLogs, Path.Combine(fullFolder, "AuditLogs.csv"), cancellationToken));
        IReadOnlyList<Notification> notifications = await unitOfWork.Notifications.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(notifications, Path.Combine(fullFolder, "Notifications.csv"), cancellationToken));
        IReadOnlyList<Message> messages = await unitOfWork.Messages.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(messages, Path.Combine(fullFolder, "Messages.csv"), cancellationToken));

        IReadOnlyList<LoanCollateral> collaterals = await unitOfWork.LoanCollaterals.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(collaterals, Path.Combine(fullFolder, "LoanCollaterals.csv"), cancellationToken));
        IReadOnlyList<CreditScore> creditScores = await unitOfWork.CreditScores.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(creditScores, Path.Combine(fullFolder, "CreditScores.csv"), cancellationToken));
        IReadOnlyList<JointAccount> jointAccounts = await unitOfWork.JointAccounts.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(jointAccounts, Path.Combine(fullFolder, "JointAccounts.csv"), cancellationToken));
        IReadOnlyList<ScheduledPayment> scheduledPayments = await unitOfWork.ScheduledPayments.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(scheduledPayments, Path.Combine(fullFolder, "ScheduledPayments.csv"), cancellationToken));
        IReadOnlyList<InternationalTransfer> internationalTransfers = await unitOfWork.InternationalTransfers.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(internationalTransfers, Path.Combine(fullFolder, "InternationalTransfers.csv"), cancellationToken));
        IReadOnlyList<ForeignExchangeTransaction> fxTransactions = await unitOfWork.ForeignExchangeTransactions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(fxTransactions, Path.Combine(fullFolder, "ForeignExchangeTransactions.csv"), cancellationToken));
        IReadOnlyList<BankGuarantee> guarantees = await unitOfWork.BankGuarantees.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(guarantees, Path.Combine(fullFolder, "BankGuarantees.csv"), cancellationToken));
        IReadOnlyList<SafeDepositBox> safeBoxes = await unitOfWork.SafeDepositBoxes.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(safeBoxes, Path.Combine(fullFolder, "SafeDepositBoxes.csv"), cancellationToken));
        IReadOnlyList<DebitAuthorization> debitAuthorizations = await unitOfWork.DebitAuthorizations.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(debitAuthorizations, Path.Combine(fullFolder, "DebitAuthorizations.csv"), cancellationToken));
        IReadOnlyList<KYCReview> kycReviews = await unitOfWork.KYCReviews.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(kycReviews, Path.Combine(fullFolder, "KYCReviews.csv"), cancellationToken));
        IReadOnlyList<LoanRestructure> restructures = await unitOfWork.LoanRestructures.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(restructures, Path.Combine(fullFolder, "LoanRestructures.csv"), cancellationToken));
        IReadOnlyList<CardDispute> disputes = await unitOfWork.CardDisputes.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(disputes, Path.Combine(fullFolder, "CardDisputes.csv"), cancellationToken));
        IReadOnlyList<InterestRateTier> rateTiers = await unitOfWork.InterestRateTiers.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(rateTiers, Path.Combine(fullFolder, "InterestRateTiers.csv"), cancellationToken));
        IReadOnlyList<BranchCashLimit> cashLimits = await unitOfWork.BranchCashLimits.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(cashLimits, Path.Combine(fullFolder, "BranchCashLimits.csv"), cancellationToken));
        IReadOnlyList<CustomerSegment> segments = await unitOfWork.CustomerSegments.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(segments, Path.Combine(fullFolder, "CustomerSegments.csv"), cancellationToken));
        IReadOnlyList<CustomerSegmentAssignment> segmentAssignments = await unitOfWork.CustomerSegmentAssignments.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(segmentAssignments, Path.Combine(fullFolder, "CustomerSegmentAssignments.csv"), cancellationToken));
        IReadOnlyList<AccountStatement> accountStatements = await unitOfWork.AccountStatements.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(accountStatements, Path.Combine(fullFolder, "AccountStatements.csv"), cancellationToken));
        IReadOnlyList<DirectDebit> directDebits = await unitOfWork.DirectDebits.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(directDebits, Path.Combine(fullFolder, "DirectDebits.csv"), cancellationToken));
        IReadOnlyList<OverdraftFacility> overdraftFacilities = await unitOfWork.OverdraftFacilities.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(overdraftFacilities, Path.Combine(fullFolder, "OverdraftFacilities.csv"), cancellationToken));
        IReadOnlyList<LoanApplication> loanApplications = await unitOfWork.LoanApplications.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(loanApplications, Path.Combine(fullFolder, "LoanApplications.csv"), cancellationToken));
        IReadOnlyList<CardTransaction> cardTransactions = await unitOfWork.CardTransactions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(cardTransactions, Path.Combine(fullFolder, "CardTransactions.csv"), cancellationToken));
        IReadOnlyList<WireTransfer> wireTransfers = await unitOfWork.WireTransfers.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(wireTransfers, Path.Combine(fullFolder, "WireTransfers.csv"), cancellationToken));
        IReadOnlyList<MobileBankingSession> mobileSessions = await unitOfWork.MobileBankingSessions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(mobileSessions, Path.Combine(fullFolder, "MobileBankingSessions.csv"), cancellationToken));
        IReadOnlyList<AccountFreeze> accountFreezes = await unitOfWork.AccountFreezes.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(accountFreezes, Path.Combine(fullFolder, "AccountFreezes.csv"), cancellationToken));
        IReadOnlyList<FraudAlert> fraudAlerts = await unitOfWork.FraudAlerts.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(fraudAlerts, Path.Combine(fullFolder, "FraudAlerts.csv"), cancellationToken));
        IReadOnlyList<InterestRateChange> interestRateChanges = await unitOfWork.InterestRateChanges.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(interestRateChanges, Path.Combine(fullFolder, "InterestRateChanges.csv"), cancellationToken));
        IReadOnlyList<BranchTarget> branchTargets = await unitOfWork.BranchTargets.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(branchTargets, Path.Combine(fullFolder, "BranchTargets.csv"), cancellationToken));
        IReadOnlyList<CustomerNote> customerNotes = await unitOfWork.CustomerNotes.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(customerNotes, Path.Combine(fullFolder, "CustomerNotes.csv"), cancellationToken));
        IReadOnlyList<DocumentVerification> documentVerifications = await unitOfWork.DocumentVerifications.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(documentVerifications, Path.Combine(fullFolder, "DocumentVerifications.csv"), cancellationToken));
        IReadOnlyList<SmsLog> smsLogs = await unitOfWork.SmsLogs.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(smsLogs, Path.Combine(fullFolder, "SmsLogs.csv"), cancellationToken));
        IReadOnlyList<ChequeBook> chequeBooks = await unitOfWork.ChequeBooks.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(chequeBooks, Path.Combine(fullFolder, "ChequeBooks.csv"), cancellationToken));
        IReadOnlyList<TaxDeduction> taxDeductions = await unitOfWork.TaxDeductions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesCsvAsync(taxDeductions, Path.Combine(fullFolder, "TaxDeductions.csv"), cancellationToken));
        return writtenPaths;
    }

    public static async Task<IReadOnlyList<string>> ExportAllExcelAsync(IUnitOfWork unitOfWork, string folder = "data/exports", CancellationToken cancellationToken = default)
    {
        string fullFolder = Path.GetFullPath(folder);
        Directory.CreateDirectory(fullFolder);
        List<string> writtenPaths = new();

        IReadOnlyList<Branch> branches = await unitOfWork.Branches.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(branches, Path.Combine(fullFolder, "Branches.xlsx"), cancellationToken));
        IReadOnlyList<Employee> employees = await unitOfWork.Employees.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(employees, Path.Combine(fullFolder, "Employees.xlsx"), cancellationToken));
        IReadOnlyList<Customer> customers = await unitOfWork.Customers.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(customers, Path.Combine(fullFolder, "Customers.xlsx"), cancellationToken));
        IReadOnlyList<Account> accounts = await unitOfWork.Accounts.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(accounts, Path.Combine(fullFolder, "Accounts.xlsx"), cancellationToken));
        IReadOnlyList<Transaction> transactions = await unitOfWork.Transactions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(transactions, Path.Combine(fullFolder, "Transactions.xlsx"), cancellationToken));
        IReadOnlyList<Transfer> transfers = await unitOfWork.Transfers.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(transfers, Path.Combine(fullFolder, "Transfers.xlsx"), cancellationToken));
        IReadOnlyList<Card> cards = await unitOfWork.Cards.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(cards, Path.Combine(fullFolder, "Cards.xlsx"), cancellationToken));
        IReadOnlyList<Loan> loans = await unitOfWork.Loans.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(loans, Path.Combine(fullFolder, "Loans.xlsx"), cancellationToken));
        IReadOnlyList<LoanPayment> loanPayments = await unitOfWork.LoanPayments.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(loanPayments, Path.Combine(fullFolder, "LoanPayments.xlsx"), cancellationToken));
        IReadOnlyList<TermDeposit> termDeposits = await unitOfWork.TermDeposits.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(termDeposits, Path.Combine(fullFolder, "TermDeposits.xlsx"), cancellationToken));
        IReadOnlyList<Beneficiary> beneficiaries = await unitOfWork.Beneficiaries.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(beneficiaries, Path.Combine(fullFolder, "Beneficiaries.xlsx"), cancellationToken));
        IReadOnlyList<StandingOrder> standingOrders = await unitOfWork.StandingOrders.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(standingOrders, Path.Combine(fullFolder, "StandingOrders.xlsx"), cancellationToken));
        IReadOnlyList<Cheque> cheques = await unitOfWork.Cheques.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(cheques, Path.Combine(fullFolder, "Cheques.xlsx"), cancellationToken));
        IReadOnlyList<Fee> fees = await unitOfWork.Fees.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(fees, Path.Combine(fullFolder, "Fees.xlsx"), cancellationToken));
        IReadOnlyList<AppUser> appUsers = await unitOfWork.AppUsers.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(appUsers, Path.Combine(fullFolder, "AppUsers.xlsx"), cancellationToken));
        IReadOnlyList<CustomerDocument> customerDocuments = await unitOfWork.CustomerDocuments.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(customerDocuments, Path.Combine(fullFolder, "CustomerDocuments.xlsx"), cancellationToken));
        IReadOnlyList<InterestAccrual> interestAccruals = await unitOfWork.InterestAccruals.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(interestAccruals, Path.Combine(fullFolder, "InterestAccruals.xlsx"), cancellationToken));
        IReadOnlyList<ExchangeRate> exchangeRates = await unitOfWork.ExchangeRates.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(exchangeRates, Path.Combine(fullFolder, "ExchangeRates.xlsx"), cancellationToken));
        IReadOnlyList<ATM> atms = await unitOfWork.ATMs.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(atms, Path.Combine(fullFolder, "ATMs.xlsx"), cancellationToken));
        IReadOnlyList<ATMTransaction> atmTransactions = await unitOfWork.ATMTransactions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(atmTransactions, Path.Combine(fullFolder, "ATMTransactions.xlsx"), cancellationToken));
        IReadOnlyList<CustomerComplaint> customerComplaints = await unitOfWork.CustomerComplaints.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(customerComplaints, Path.Combine(fullFolder, "CustomerComplaints.xlsx"), cancellationToken));
        IReadOnlyList<ServiceRequest> serviceRequests = await unitOfWork.ServiceRequests.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(serviceRequests, Path.Combine(fullFolder, "ServiceRequests.xlsx"), cancellationToken));
        IReadOnlyList<VaultTransaction> vaultTransactions = await unitOfWork.VaultTransactions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(vaultTransactions, Path.Combine(fullFolder, "VaultTransactions.xlsx"), cancellationToken));
        IReadOnlyList<StaffLeave> staffLeaves = await unitOfWork.StaffLeaves.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(staffLeaves, Path.Combine(fullFolder, "StaffLeaves.xlsx"), cancellationToken));
        IReadOnlyList<Payroll> payrolls = await unitOfWork.Payrolls.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(payrolls, Path.Combine(fullFolder, "Payrolls.xlsx"), cancellationToken));
        IReadOnlyList<AuditLog> auditLogs = await unitOfWork.AuditLogs.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(auditLogs, Path.Combine(fullFolder, "AuditLogs.xlsx"), cancellationToken));
        IReadOnlyList<Notification> notifications = await unitOfWork.Notifications.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(notifications, Path.Combine(fullFolder, "Notifications.xlsx"), cancellationToken));
        IReadOnlyList<Message> messages = await unitOfWork.Messages.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(messages, Path.Combine(fullFolder, "Messages.xlsx"), cancellationToken));
        IReadOnlyList<LoanCollateral> collaterals = await unitOfWork.LoanCollaterals.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(collaterals, Path.Combine(fullFolder, "LoanCollaterals.xlsx"), cancellationToken));
        IReadOnlyList<CreditScore> creditScores = await unitOfWork.CreditScores.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(creditScores, Path.Combine(fullFolder, "CreditScores.xlsx"), cancellationToken));
        IReadOnlyList<JointAccount> jointAccounts = await unitOfWork.JointAccounts.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(jointAccounts, Path.Combine(fullFolder, "JointAccounts.xlsx"), cancellationToken));
        IReadOnlyList<ScheduledPayment> scheduledPayments = await unitOfWork.ScheduledPayments.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(scheduledPayments, Path.Combine(fullFolder, "ScheduledPayments.xlsx"), cancellationToken));
        IReadOnlyList<InternationalTransfer> internationalTransfers = await unitOfWork.InternationalTransfers.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(internationalTransfers, Path.Combine(fullFolder, "InternationalTransfers.xlsx"), cancellationToken));
        IReadOnlyList<ForeignExchangeTransaction> fxTransactions = await unitOfWork.ForeignExchangeTransactions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(fxTransactions, Path.Combine(fullFolder, "ForeignExchangeTransactions.xlsx"), cancellationToken));
        IReadOnlyList<BankGuarantee> guarantees = await unitOfWork.BankGuarantees.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(guarantees, Path.Combine(fullFolder, "BankGuarantees.xlsx"), cancellationToken));
        IReadOnlyList<SafeDepositBox> safeBoxes = await unitOfWork.SafeDepositBoxes.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(safeBoxes, Path.Combine(fullFolder, "SafeDepositBoxes.xlsx"), cancellationToken));
        IReadOnlyList<DebitAuthorization> debitAuthorizations = await unitOfWork.DebitAuthorizations.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(debitAuthorizations, Path.Combine(fullFolder, "DebitAuthorizations.xlsx"), cancellationToken));
        IReadOnlyList<KYCReview> kycReviews = await unitOfWork.KYCReviews.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(kycReviews, Path.Combine(fullFolder, "KYCReviews.xlsx"), cancellationToken));
        IReadOnlyList<LoanRestructure> restructures = await unitOfWork.LoanRestructures.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(restructures, Path.Combine(fullFolder, "LoanRestructures.xlsx"), cancellationToken));
        IReadOnlyList<CardDispute> disputes = await unitOfWork.CardDisputes.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(disputes, Path.Combine(fullFolder, "CardDisputes.xlsx"), cancellationToken));
        IReadOnlyList<InterestRateTier> rateTiers = await unitOfWork.InterestRateTiers.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(rateTiers, Path.Combine(fullFolder, "InterestRateTiers.xlsx"), cancellationToken));
        IReadOnlyList<BranchCashLimit> cashLimits = await unitOfWork.BranchCashLimits.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(cashLimits, Path.Combine(fullFolder, "BranchCashLimits.xlsx"), cancellationToken));
        IReadOnlyList<CustomerSegment> segments = await unitOfWork.CustomerSegments.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(segments, Path.Combine(fullFolder, "CustomerSegments.xlsx"), cancellationToken));
        IReadOnlyList<CustomerSegmentAssignment> segmentAssignments = await unitOfWork.CustomerSegmentAssignments.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(segmentAssignments, Path.Combine(fullFolder, "CustomerSegmentAssignments.xlsx"), cancellationToken));
        IReadOnlyList<AccountStatement> accountStatements = await unitOfWork.AccountStatements.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(accountStatements, Path.Combine(fullFolder, "AccountStatements.xlsx"), cancellationToken));
        IReadOnlyList<DirectDebit> directDebits = await unitOfWork.DirectDebits.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(directDebits, Path.Combine(fullFolder, "DirectDebits.xlsx"), cancellationToken));
        IReadOnlyList<OverdraftFacility> overdraftFacilities = await unitOfWork.OverdraftFacilities.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(overdraftFacilities, Path.Combine(fullFolder, "OverdraftFacilities.xlsx"), cancellationToken));
        IReadOnlyList<LoanApplication> loanApplications = await unitOfWork.LoanApplications.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(loanApplications, Path.Combine(fullFolder, "LoanApplications.xlsx"), cancellationToken));
        IReadOnlyList<CardTransaction> cardTransactions = await unitOfWork.CardTransactions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(cardTransactions, Path.Combine(fullFolder, "CardTransactions.xlsx"), cancellationToken));
        IReadOnlyList<WireTransfer> wireTransfers = await unitOfWork.WireTransfers.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(wireTransfers, Path.Combine(fullFolder, "WireTransfers.xlsx"), cancellationToken));
        IReadOnlyList<MobileBankingSession> mobileSessions = await unitOfWork.MobileBankingSessions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(mobileSessions, Path.Combine(fullFolder, "MobileBankingSessions.xlsx"), cancellationToken));
        IReadOnlyList<AccountFreeze> accountFreezes = await unitOfWork.AccountFreezes.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(accountFreezes, Path.Combine(fullFolder, "AccountFreezes.xlsx"), cancellationToken));
        IReadOnlyList<FraudAlert> fraudAlerts = await unitOfWork.FraudAlerts.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(fraudAlerts, Path.Combine(fullFolder, "FraudAlerts.xlsx"), cancellationToken));
        IReadOnlyList<InterestRateChange> interestRateChanges = await unitOfWork.InterestRateChanges.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(interestRateChanges, Path.Combine(fullFolder, "InterestRateChanges.xlsx"), cancellationToken));
        IReadOnlyList<BranchTarget> branchTargets = await unitOfWork.BranchTargets.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(branchTargets, Path.Combine(fullFolder, "BranchTargets.xlsx"), cancellationToken));
        IReadOnlyList<CustomerNote> customerNotes = await unitOfWork.CustomerNotes.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(customerNotes, Path.Combine(fullFolder, "CustomerNotes.xlsx"), cancellationToken));
        IReadOnlyList<DocumentVerification> documentVerifications = await unitOfWork.DocumentVerifications.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(documentVerifications, Path.Combine(fullFolder, "DocumentVerifications.xlsx"), cancellationToken));
        IReadOnlyList<SmsLog> smsLogs = await unitOfWork.SmsLogs.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(smsLogs, Path.Combine(fullFolder, "SmsLogs.xlsx"), cancellationToken));
        IReadOnlyList<ChequeBook> chequeBooks = await unitOfWork.ChequeBooks.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(chequeBooks, Path.Combine(fullFolder, "ChequeBooks.xlsx"), cancellationToken));
        IReadOnlyList<TaxDeduction> taxDeductions = await unitOfWork.TaxDeductions.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(taxDeductions, Path.Combine(fullFolder, "TaxDeductions.xlsx"), cancellationToken));
        IReadOnlyList<NotificationPreference> notificationPreferences = await unitOfWork.NotificationPreferences.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(notificationPreferences, Path.Combine(fullFolder, "NotificationPreferences.xlsx"), cancellationToken));
        IReadOnlyList<SupportTicket> supportTickets = await unitOfWork.SupportTickets.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(supportTickets, Path.Combine(fullFolder, "SupportTickets.xlsx"), cancellationToken));
        IReadOnlyList<SupportTicketMessage> supportTicketMessages = await unitOfWork.SupportTicketMessages.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(supportTicketMessages, Path.Combine(fullFolder, "SupportTicketMessages.xlsx"), cancellationToken));
        IReadOnlyList<SmartAlert> smartAlerts = await unitOfWork.SmartAlerts.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(smartAlerts, Path.Combine(fullFolder, "SmartAlerts.xlsx"), cancellationToken));
        IReadOnlyList<FinancialStatement> financialStatements = await unitOfWork.FinancialStatements.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(financialStatements, Path.Combine(fullFolder, "FinancialStatements.xlsx"), cancellationToken));
        IReadOnlyList<CustomerAnalytics> customerAnalytics = await unitOfWork.CustomerAnalytics.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(customerAnalytics, Path.Combine(fullFolder, "CustomerAnalytics.xlsx"), cancellationToken));
        IReadOnlyList<LiquidityForecast> liquidityForecasts = await unitOfWork.LiquidityForecasts.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(liquidityForecasts, Path.Combine(fullFolder, "LiquidityForecasts.xlsx"), cancellationToken));
        IReadOnlyList<RegulatoryReport> regulatoryReports = await unitOfWork.RegulatoryReports.GetAllAsync(cancellationToken);
        writtenPaths.Add(await ExportEntitiesExcelAsync(regulatoryReports, Path.Combine(fullFolder, "RegulatoryReports.xlsx"), cancellationToken));
        return writtenPaths;
    }

    public static async Task<string> ExportEntitiesExcelAsync<T>(IEnumerable<T> entities, string fullPath, CancellationToken cancellationToken = default)
    {
        string resolvedPath = Path.GetFullPath(fullPath);
        string? directory = Path.GetDirectoryName(resolvedPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        List<T> rows = entities.ToList();
        using XLWorkbook workbook = new();
        IXLWorksheet sheet = workbook.Worksheets.Add(typeof(T).Name);
        for (int column = 0; column < properties.Length; column++)
        {
            sheet.Cell(1, column + 1).Value = properties[column].Name;
            sheet.Cell(1, column + 1).Style.Font.Bold = true;
        }

        for (int row = 0; row < rows.Count; row++)
        {
            for (int column = 0; column < properties.Length; column++)
            {
                sheet.Cell(row + 2, column + 1).Value = FormatValue(properties[column].GetValue(rows[row]));
            }
        }

        sheet.Columns().AdjustToContents();
        workbook.SaveAs(resolvedPath);
        await Task.CompletedTask.WaitAsync(cancellationToken);
        return resolvedPath;
    }

    public static async Task<IReadOnlyList<string>> ExportAllPdfAsync(IUnitOfWork unitOfWork, string folder = "data/exports", CancellationToken cancellationToken = default)
    {
        string fullFolder = Path.GetFullPath(folder);
        Directory.CreateDirectory(fullFolder);
        List<string> writtenPaths = new();

        IReadOnlyList<Customer> customers = await unitOfWork.Customers.GetAllAsync(cancellationToken);
        IReadOnlyList<Account> accounts = await unitOfWork.Accounts.GetAllAsync(cancellationToken);
        decimal totalBalance = accounts.Sum(a => a.Balance.Amount);
        writtenPaths.Add(await WriteSummaryPdfAsync("Customers Summary", new List<(string, string)>
        {
            ("Customers", customers.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Accounts", accounts.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Total balance", totalBalance.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)),
            ("Active customers", customers.Count(c => c.IsActive).ToString(System.Globalization.CultureInfo.InvariantCulture))
        }, Path.Combine(fullFolder, "CustomersSummary.pdf"), cancellationToken));
        IReadOnlyList<Transaction> transactions = await unitOfWork.Transactions.GetAllAsync(cancellationToken);
        IReadOnlyList<Transfer> transfers = await unitOfWork.Transfers.GetAllAsync(cancellationToken);
        decimal depositsTotal = transactions.Where(t => t.TransactionType == TransactionType.Deposit).Sum(t => t.Amount.Amount);
        decimal withdrawalsTotal = transactions.Where(t => t.TransactionType == TransactionType.Withdrawal).Sum(t => t.Amount.Amount);
        writtenPaths.Add(await WriteSummaryPdfAsync("Transactions Summary", new List<(string, string)>
        {
            ("Transactions", transactions.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Deposits total", depositsTotal.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)),
            ("Withdrawals total", withdrawalsTotal.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)),
            ("Transfers", transfers.Count.ToString(System.Globalization.CultureInfo.InvariantCulture))
        }, Path.Combine(fullFolder, "TransactionsSummary.pdf"), cancellationToken));
        IReadOnlyList<Loan> loans = await unitOfWork.Loans.GetAllAsync(cancellationToken);
        IReadOnlyList<LoanPayment> loanPayments = await unitOfWork.LoanPayments.GetAllAsync(cancellationToken);
        decimal loansTotal = loans.Sum(l => l.Amount);
        int overduePayments = loanPayments.Count(p => p.Status == LoanPaymentStatus.Overdue);
        writtenPaths.Add(await WriteSummaryPdfAsync("Loans Summary", new List<(string, string)>
        {
            ("Loans", loans.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Loans total", loansTotal.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)),
            ("Active loans", loans.Count(l => l.Status == LoanStatus.Active).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Overdue installments", overduePayments.ToString(System.Globalization.CultureInfo.InvariantCulture))
        }, Path.Combine(fullFolder, "LoansSummary.pdf"), cancellationToken));
        IReadOnlyList<SupportTicket> supportTickets = await unitOfWork.SupportTickets.GetAllAsync(cancellationToken);
        IReadOnlyList<SmartAlert> smartAlerts = await unitOfWork.SmartAlerts.GetAllAsync(cancellationToken);
        IReadOnlyList<NotificationPreference> notificationPreferences = await unitOfWork.NotificationPreferences.GetAllAsync(cancellationToken);
        writtenPaths.Add(await WriteSummaryPdfAsync("Digital Banking Summary", new List<(string, string)>
        {
            ("Support tickets", supportTickets.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Open support tickets", supportTickets.Count(t => t.Status == SupportTicketStatus.Open).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Smart alerts", smartAlerts.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Unread smart alerts", smartAlerts.Count(a => !a.IsRead).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Notification preferences", notificationPreferences.Count.ToString(System.Globalization.CultureInfo.InvariantCulture))
        }, Path.Combine(fullFolder, "DigitalBankingSummary.pdf"), cancellationToken));
        IReadOnlyList<FinancialStatement> financialStatements = await unitOfWork.FinancialStatements.GetAllAsync(cancellationToken);
        IReadOnlyList<RegulatoryReport> regulatoryReports = await unitOfWork.RegulatoryReports.GetAllAsync(cancellationToken);
        IReadOnlyList<CustomerAnalytics> customerAnalytics = await unitOfWork.CustomerAnalytics.GetAllAsync(cancellationToken);
        IReadOnlyList<LiquidityForecast> liquidityForecasts = await unitOfWork.LiquidityForecasts.GetAllAsync(cancellationToken);
        decimal statementsIncome = financialStatements.Sum(s => s.TotalIncome);
        decimal statementsExpenses = financialStatements.Sum(s => s.TotalExpenses);
        writtenPaths.Add(await WriteSummaryPdfAsync("Financial Summary", new List<(string, string)>
        {
            ("Financial statements", financialStatements.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Total income", statementsIncome.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)),
            ("Total expenses", statementsExpenses.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)),
            ("Net result", (statementsIncome - statementsExpenses).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)),
            ("Regulatory reports", regulatoryReports.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Submitted regulatory reports", regulatoryReports.Count(r => r.Status == RegulatoryReportStatus.Submitted).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("High churn risk customers", customerAnalytics.Count(a => a.ChurnRisk == 2).ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Liquidity forecasts", liquidityForecasts.Count.ToString(System.Globalization.CultureInfo.InvariantCulture))
        }, Path.Combine(fullFolder, "FinancialSummary.pdf"), cancellationToken));
        IReadOnlyList<AuditLog> auditLogs = await unitOfWork.AuditLogs.GetAllAsync(cancellationToken);
        IReadOnlyList<Notification> notifications = await unitOfWork.Notifications.GetAllAsync(cancellationToken);
        writtenPaths.Add(await WriteSummaryPdfAsync("Compliance Summary", new List<(string, string)>
        {
            ("Audit log entries", auditLogs.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Notifications", notifications.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            ("Unread notifications", notifications.Count(n => !n.IsRead).ToString(System.Globalization.CultureInfo.InvariantCulture))
        }, Path.Combine(fullFolder, "ComplianceSummary.pdf"), cancellationToken));
        return writtenPaths;
    }

    private static async Task<string> WriteSummaryPdfAsync(string title, IReadOnlyList<(string Label, string Value)> rows, string fullPath, CancellationToken cancellationToken = default)
    {
        string resolvedPath = Path.GetFullPath(fullPath);
        string? directory = Path.GetDirectoryName(resolvedPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.Header().Text(title).SemiBold().FontSize(20);
                page.Content().Column(column =>
                {
                    column.Item().Text($"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC").FontSize(10);
                    column.Item().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                        });
                        table.Header(header =>
                        {
                            header.Cell().Text("Item").SemiBold();
                            header.Cell().Text("Value").SemiBold();
                        });
                        foreach ((string label, string value) in rows)
                        {
                            table.Cell().Text(label);
                            table.Cell().Text(value);
                        }
                    });
                });
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Page ");
                    text.CurrentPageNumber();
                });
            });
        }).GeneratePdf(resolvedPath);
        await Task.CompletedTask.WaitAsync(cancellationToken);
        return resolvedPath;
    }

    public static async Task<string> ExportStatementPdfAsync(IUnitOfWork unitOfWork, Guid accountId, string folder = "data/exports", CancellationToken cancellationToken = default)
    {
        string fullFolder = Path.GetFullPath(folder);
        Directory.CreateDirectory(fullFolder);
        Account? account = await unitOfWork.Accounts.GetByIdAsync(accountId, cancellationToken);
        if (account is null)
        {
            throw new InvalidOperationException("Account not found.");
        }

        IReadOnlyList<Transaction> transactions = await unitOfWork.Transactions.FindAsync(t => t.AccountId == accountId, cancellationToken);
        List<Transaction> ordered = transactions.OrderBy(t => t.TransactionDate).ToList();
        decimal totalCredits = ordered
            .Where(t => t.TransactionType == TransactionType.Deposit || t.TransactionType == TransactionType.TransferIn || t.TransactionType == TransactionType.Interest)
            .Sum(t => t.Amount.Amount);
        decimal totalDebits = ordered
            .Where(t => t.TransactionType == TransactionType.Withdrawal || t.TransactionType == TransactionType.TransferOut || t.TransactionType == TransactionType.Fee)
            .Sum(t => t.Amount.Amount);
        decimal closingBalance = account.Balance.Amount;
        decimal openingBalance = closingBalance - totalCredits + totalDebits;
        string resolvedPath = Path.Combine(fullFolder, $"Statement-{account.AccountNumber.Value}.pdf");
        Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.Header().Text("Account Statement").SemiBold().FontSize(20);
                page.Content().Column(column =>
                {
                    column.Item().Text($"Account: {account.AccountNumber.Value}").FontSize(12);
                    column.Item().Text($"Currency: {account.Currency}").FontSize(12);
                    column.Item().Text($"Opening balance: {openingBalance:0.00}").FontSize(12);
                    column.Item().Text($"Closing balance: {closingBalance:0.00}").FontSize(12);
                    column.Item().Text($"Total credits: {totalCredits:0.00}").FontSize(12);
                    column.Item().Text($"Total debits: {totalDebits:0.00}").FontSize(12);
                    column.Item().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });
                        table.Header(header =>
                        {
                            header.Cell().Text("Date").SemiBold();
                            header.Cell().Text("Type").SemiBold();
                            header.Cell().Text("Amount").SemiBold();
                            header.Cell().Text("Balance").SemiBold();
                        });
                        foreach (Transaction transaction in ordered)
                        {
                            table.Cell().Text(transaction.TransactionDate.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture));
                            table.Cell().Text(transaction.TransactionType.ToString());
                            table.Cell().Text(transaction.Amount.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
                            table.Cell().Text(transaction.BalanceAfter.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
                        }
                    });
                });
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Page ");
                    text.CurrentPageNumber();
                });
            });
        }).GeneratePdf(resolvedPath);
        await Task.CompletedTask.WaitAsync(cancellationToken);
        return resolvedPath;
    }

    public static async Task<string> ExportEntitiesCsvAsync<T>(IEnumerable<T> entities, string fullPath, CancellationToken cancellationToken = default)
    {
        string resolvedPath = Path.GetFullPath(fullPath);
        string? directory = Path.GetDirectoryName(resolvedPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        await using StreamWriter writer = new(resolvedPath, append: false, System.Text.Encoding.UTF8);
        await writer.WriteLineAsync(string.Join(",", properties.Select(p => p.Name)));
        foreach (T entity in entities)
        {
            string[] values = properties.Select(p => EscapeCsv(FormatValue(p.GetValue(entity)))).ToArray();
            await writer.WriteLineAsync(string.Join(",", values));
        }

        return resolvedPath;
    }

    private static string FormatValue(object? value)
    {
        if (value is null)
        {
            return string.Empty;
        }

        if (value is DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        }

        if (value is decimal decimalValue)
        {
            return decimalValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        if (value is double doubleValue)
        {
            return doubleValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        return value.ToString() ?? string.Empty;
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        return value;
    }
}
