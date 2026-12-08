using Microsoft.Data.SqlClient;
using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Infrastructure.Repositories;

namespace BankManagementSystem.Infrastructure.Data;

public sealed class DatabaseInitializer
{
    private readonly SqlConnectionFactory _factory;

    public DatabaseInitializer(SqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseAsync(cancellationToken);
        await EnsureSchemaAsync(cancellationToken);
        await SeedAsync(cancellationToken);
    }

    private async Task EnsureDatabaseAsync(CancellationToken cancellationToken)
    {
        SqlConnectionStringBuilder builder = new(_factory.ConnectionString)
        {
            InitialCatalog = "master"
        };
        await using SqlConnection connection = new(builder.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using SqlCommand command = new(
            "IF DB_ID(N'BankManagementSystemDb') IS NULL CREATE DATABASE [BankManagementSystemDb];", connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task EnsureSchemaAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlCommand command = new(CreateTablesScript, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task SeedAsync(CancellationToken cancellationToken)
    {
        await SeedBranchesAsync(cancellationToken);
        await SeedEmployeesAsync(cancellationToken);
        await SeedCustomersAsync(cancellationToken);
        await SeedAccountsAsync(cancellationToken);
        await SeedTransactionsAsync(cancellationToken);
        await SeedTransfersAsync(cancellationToken);
        await SeedCardsAsync(cancellationToken);
        await SeedLoansAsync(cancellationToken);
        await SeedLoanPaymentsAsync(cancellationToken);
        await SeedTermDepositsAsync(cancellationToken);
        await SeedBeneficiariesAsync(cancellationToken);
        await SeedStandingOrdersAsync(cancellationToken);
        await SeedChequesAsync(cancellationToken);
        await SeedFeesAsync(cancellationToken);
        await SeedAppUsersAsync(cancellationToken);
        await SeedCustomerDocumentsAsync(cancellationToken);
        await SeedInterestAccrualsAsync(cancellationToken);
        await SeedExchangeRatesAsync(cancellationToken);
        await SeedATMsAsync(cancellationToken);
        await SeedATMTransactionsAsync(cancellationToken);
        await SeedCustomerComplaintsAsync(cancellationToken);
        await SeedServiceRequestsAsync(cancellationToken);
        await SeedVaultTransactionsAsync(cancellationToken);
        await SeedStaffLeavesAsync(cancellationToken);
        await SeedPayrollsAsync(cancellationToken);
        await SeedAuditLogsAsync(cancellationToken);
        await SeedNotificationsAsync(cancellationToken);
        await SeedMessagesAsync(cancellationToken);
        await SeedLoanCollateralsAsync(cancellationToken);
        await SeedCreditScoresAsync(cancellationToken);
        await SeedJointAccountsAsync(cancellationToken);
        await SeedScheduledPaymentsAsync(cancellationToken);
        await SeedInternationalTransfersAsync(cancellationToken);
        await SeedForeignExchangeTransactionsAsync(cancellationToken);
        await SeedBankGuaranteesAsync(cancellationToken);
        await SeedSafeDepositBoxesAsync(cancellationToken);
        await SeedDebitAuthorizationsAsync(cancellationToken);
        await SeedKYCReviewsAsync(cancellationToken);
        await SeedLoanRestructuresAsync(cancellationToken);
        await SeedCardDisputesAsync(cancellationToken);
        await SeedInterestRateTiersAsync(cancellationToken);
        await SeedBranchCashLimitsAsync(cancellationToken);
        await SeedCustomerSegmentsAsync(cancellationToken);
        await SeedCustomerSegmentAssignmentsAsync(cancellationToken);
        await SeedAccountStatementsAsync(cancellationToken);
        await SeedDirectDebitsAsync(cancellationToken);
        await SeedOverdraftFacilitiesAsync(cancellationToken);
        await SeedLoanApplicationsAsync(cancellationToken);
        await SeedCardTransactionsAsync(cancellationToken);
        await SeedWireTransfersAsync(cancellationToken);
        await SeedMobileBankingSessionsAsync(cancellationToken);
        await SeedAccountFreezesAsync(cancellationToken);
        await SeedFraudAlertsAsync(cancellationToken);
        await SeedInterestRateChangesAsync(cancellationToken);
        await SeedBranchTargetsAsync(cancellationToken);
        await SeedCustomerNotesAsync(cancellationToken);
        await SeedDocumentVerificationsAsync(cancellationToken);
        await SeedSmsLogsAsync(cancellationToken);
        await SeedChequeBooksAsync(cancellationToken);
        await SeedTaxDeductionsAsync(cancellationToken);
        await SeedTermDepositRateTiersAsync(cancellationToken);
        await SeedSalaryDeductionSchedulesAsync(cancellationToken);
        await SeedMortgagesAsync(cancellationToken);
        await SeedMortgagePaymentsAsync(cancellationToken);
        await SeedCreditCardsAsync(cancellationToken);
        await SeedCreditCardTransactionsAsync(cancellationToken);
        await SeedRewardPointsAsync(cancellationToken);
        await SeedJointAccountPermissionsAsync(cancellationToken);
        await SeedMinorAccountsAsync(cancellationToken);
        await SeedGuardianConsentsAsync(cancellationToken);
        await SeedConditionalScheduledPaymentsAsync(cancellationToken);
        await SeedInvestmentFundsAsync(cancellationToken);
        await SeedFundHoldingsAsync(cancellationToken);
        await SeedFundTransactionsAsync(cancellationToken);
        await SeedInsurancePoliciesAsync(cancellationToken);
        await SeedInsurancePremiumsAsync(cancellationToken);
        await SeedInsuranceClaimsAsync(cancellationToken);
        await EnsureInsuranceClaimSequenceAsync(cancellationToken);
        await SeedInstantPaymentsAsync(cancellationToken);
        await SeedPaymentLinksAsync(cancellationToken);
        await SeedMerchantDebitMandatesAsync(cancellationToken);
        await SeedBulkPayrollBatchesAsync(cancellationToken);
        await SeedBulkPayrollItemsAsync(cancellationToken);
        await SeedTransferTrackingEventsAsync(cancellationToken);
        await SeedEWalletsAsync(cancellationToken);
        await SeedEWalletTransactionsAsync(cancellationToken);
        await SeedCardlessWithdrawalsAsync(cancellationToken);
        await SeedOtpCodesAsync(cancellationToken);
        await SeedTrustedDevicesAsync(cancellationToken);
        await SeedFraudRulesAsync(cancellationToken);
        await SeedFraudRuleEvaluationsAsync(cancellationToken);
        await SeedAmlAlertsAsync(cancellationToken);
        await SeedAmlReportsAsync(cancellationToken);
        await SeedRiskProfilesAsync(cancellationToken);
        await SeedLoginAlertsAsync(cancellationToken);
        await SeedNotificationPreferencesAsync(cancellationToken);
        await SeedSupportTicketsAsync(cancellationToken);
        await SeedSupportTicketMessagesAsync(cancellationToken);
        await SeedSmartAlertsAsync(cancellationToken);
        await SeedFinancialStatementsAsync(cancellationToken);
        await SeedCustomerAnalyticsAsync(cancellationToken);
        await SeedLiquidityForecastsAsync(cancellationToken);
        await SeedRegulatoryReportsAsync(cancellationToken);
        await SeedPermissionsAsync(cancellationToken);
        await SeedRolePermissionsAsync(cancellationToken);
        await SeedApprovalWorkflowsAsync(cancellationToken);
        await SeedApprovalRequestsAsync(cancellationToken);
        await SeedBranchShiftsAsync(cancellationToken);
        await SeedBranchCashForecastsAsync(cancellationToken);
        await SeedComplaintEscalationsAsync(cancellationToken);
        await SeedDocumentExpiryAlertsAsync(cancellationToken);
        await SeedEmployeePerformanceReviewsAsync(cancellationToken);
        await SeedBackupJobsAsync(cancellationToken);
        await SeedBackupHistoryAsync(cancellationToken);
        await SeedSystemLogsAsync(cancellationToken);
        await SeedPerformanceMetricsAsync(cancellationToken);
















    }

    private async Task SeedBranchesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Branch branch in SeedData.CreateBranches())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Branches) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Branches WHERE Id = @Id) " +
                "INSERT INTO dbo.Branches (Id, BranchCode, Name, City, Address, Phone, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BranchCode, @Name, @City, @Address, @Phone, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", branch.Id);
            command.Parameters.AddWithValue("@BranchCode", branch.BranchCode);
            command.Parameters.AddWithValue("@Name", branch.Name);
            command.Parameters.AddWithValue("@City", branch.City);
            command.Parameters.AddWithValue("@Address", branch.Address);
            command.Parameters.AddWithValue("@Phone", branch.Phone);
            command.Parameters.AddWithValue("@CreatedAt", branch.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)branch.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", branch.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedEmployeesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Employee employee in SeedData.CreateEmployees())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Employees) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE Id = @Id) " +
                "INSERT INTO dbo.Employees (Id, BranchId, FullName, JobTitle, Salary, HireDate, Mobile, Email, IsActive, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BranchId, @FullName, @JobTitle, @Salary, @HireDate, @Mobile, @Email, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", employee.Id);
            command.Parameters.AddWithValue("@BranchId", employee.BranchId);
            command.Parameters.AddWithValue("@FullName", employee.FullName);
            command.Parameters.AddWithValue("@JobTitle", (int)employee.JobTitle);
            command.Parameters.AddWithValue("@Salary", employee.Salary);
            command.Parameters.AddWithValue("@HireDate", employee.HireDate);
            command.Parameters.AddWithValue("@Mobile", employee.Mobile);
            command.Parameters.AddWithValue("@Email", employee.Email);
            command.Parameters.AddWithValue("@IsActive", employee.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", employee.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)employee.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", employee.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedCustomersAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Customer customer in SeedData.CreateCustomers())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Customers) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE Id = @Id) " +
                "INSERT INTO dbo.Customers (Id, CustomerType, FullName, NationalId, Mobile, Email, Address, DateOfBirth, KYCStatus, IsActive, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerType, @FullName, @NationalId, @Mobile, @Email, @Address, @DateOfBirth, @KYCStatus, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", customer.Id);
            command.Parameters.AddWithValue("@CustomerType", (int)customer.CustomerType);
            command.Parameters.AddWithValue("@FullName", customer.FullName);
            command.Parameters.AddWithValue("@NationalId", customer.NationalId);
            command.Parameters.AddWithValue("@Mobile", customer.Mobile);
            command.Parameters.AddWithValue("@Email", (object?)customer.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@Address", customer.Address);
            command.Parameters.AddWithValue("@DateOfBirth", (object?)customer.DateOfBirth ?? DBNull.Value);
            command.Parameters.AddWithValue("@KYCStatus", (int)customer.KYCStatus);
            command.Parameters.AddWithValue("@IsActive", customer.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", customer.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)customer.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", customer.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedAccountsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Account account in SeedData.CreateAccounts())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Accounts) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Accounts WHERE Id = @Id) " +
                "INSERT INTO dbo.Accounts (Id, CustomerId, BranchId, AccountNumber, AccountType, Currency, Balance, Status, OpenedDate, InterestRate, OverdraftLimit, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @BranchId, @AccountNumber, @AccountType, @Currency, @Balance, @Status, @OpenedDate, @InterestRate, @OverdraftLimit, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", account.Id);
            command.Parameters.AddWithValue("@CustomerId", account.CustomerId);
            command.Parameters.AddWithValue("@BranchId", account.BranchId);
            command.Parameters.AddWithValue("@AccountNumber", account.AccountNumber.Value);
            command.Parameters.AddWithValue("@AccountType", (int)account.AccountType);
            command.Parameters.AddWithValue("@Currency", account.Currency);
            command.Parameters.AddWithValue("@Balance", account.Balance.Amount);
            command.Parameters.AddWithValue("@Status", (int)account.Status);
            command.Parameters.AddWithValue("@OpenedDate", account.OpenedDate);
            command.Parameters.AddWithValue("@InterestRate", account.InterestRate);
            command.Parameters.AddWithValue("@OverdraftLimit", account.OverdraftLimit);
            command.Parameters.AddWithValue("@CreatedAt", account.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)account.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", account.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedTransactionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Transaction transaction in SeedData.CreateTransactions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Transactions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Transactions WHERE Id = @Id) " +
                "INSERT INTO dbo.Transactions (Id, AccountId, TransactionType, Amount, BalanceAfter, Reference, Description, TransactionDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @TransactionType, @Amount, @BalanceAfter, @Reference, @Description, @TransactionDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", transaction.Id);
            command.Parameters.AddWithValue("@AccountId", transaction.AccountId);
            command.Parameters.AddWithValue("@TransactionType", (int)transaction.TransactionType);
            command.Parameters.AddWithValue("@Amount", transaction.Amount.Amount);
            command.Parameters.AddWithValue("@BalanceAfter", transaction.BalanceAfter.Amount);
            command.Parameters.AddWithValue("@Reference", transaction.Reference);
            command.Parameters.AddWithValue("@Description", transaction.Description);
            command.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate);
            command.Parameters.AddWithValue("@CreatedAt", transaction.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)transaction.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", transaction.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedTransfersAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Transfer transfer in SeedData.CreateTransfers())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Transfers) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Transfers WHERE Id = @Id) " +
                "INSERT INTO dbo.Transfers (Id, FromAccountId, ToAccountId, Amount, Status, TransferDate, Reference, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @FromAccountId, @ToAccountId, @Amount, @Status, @TransferDate, @Reference, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", transfer.Id);
            command.Parameters.AddWithValue("@FromAccountId", transfer.FromAccountId);
            command.Parameters.AddWithValue("@ToAccountId", transfer.ToAccountId);
            command.Parameters.AddWithValue("@Amount", transfer.Amount.Amount);
            command.Parameters.AddWithValue("@Status", (int)transfer.Status);
            command.Parameters.AddWithValue("@TransferDate", transfer.TransferDate);
            command.Parameters.AddWithValue("@Reference", transfer.Reference);
            command.Parameters.AddWithValue("@CreatedAt", transfer.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)transfer.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", transfer.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedCardsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Card card in SeedData.CreateCards())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Cards) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Cards WHERE Id = @Id) " +
                "INSERT INTO dbo.Cards (Id, AccountId, CustomerId, CardNumber, CardType, ExpiryDate, Status, DailyLimit, CreditLimit, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @CustomerId, @CardNumber, @CardType, @ExpiryDate, @Status, @DailyLimit, @CreditLimit, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", card.Id);
            command.Parameters.AddWithValue("@AccountId", card.AccountId);
            command.Parameters.AddWithValue("@CustomerId", card.CustomerId);
            command.Parameters.AddWithValue("@CardNumber", card.CardNumber);
            command.Parameters.AddWithValue("@CardType", (int)card.CardType);
            command.Parameters.AddWithValue("@ExpiryDate", card.ExpiryDate);
            command.Parameters.AddWithValue("@Status", (int)card.Status);
            command.Parameters.AddWithValue("@DailyLimit", card.DailyLimit);
            command.Parameters.AddWithValue("@CreditLimit", (object?)card.CreditLimit ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", card.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)card.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", card.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedLoansAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Loan loan in SeedData.CreateLoans())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Loans) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Loans WHERE Id = @Id) " +
                "INSERT INTO dbo.Loans (Id, CustomerId, AccountId, BranchId, LoanType, Amount, InterestRate, TermMonths, Status, StartDate, EndDate, MonthlyInstallment, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @AccountId, @BranchId, @LoanType, @Amount, @InterestRate, @TermMonths, @Status, @StartDate, @EndDate, @MonthlyInstallment, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", loan.Id);
            command.Parameters.AddWithValue("@CustomerId", loan.CustomerId);
            command.Parameters.AddWithValue("@AccountId", (object?)loan.AccountId ?? DBNull.Value);
            command.Parameters.AddWithValue("@BranchId", loan.BranchId);
            command.Parameters.AddWithValue("@LoanType", (int)loan.LoanType);
            command.Parameters.AddWithValue("@Amount", loan.Amount);
            command.Parameters.AddWithValue("@InterestRate", loan.InterestRate);
            command.Parameters.AddWithValue("@TermMonths", loan.TermMonths);
            command.Parameters.AddWithValue("@Status", (int)loan.Status);
            command.Parameters.AddWithValue("@StartDate", (object?)loan.StartDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@EndDate", (object?)loan.EndDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@MonthlyInstallment", loan.MonthlyInstallment);
            command.Parameters.AddWithValue("@CreatedAt", loan.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)loan.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", loan.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedLoanPaymentsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (LoanPayment loanPayment in SeedData.CreateLoanPayments())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.LoanPayments) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.LoanPayments WHERE Id = @Id) " +
                "INSERT INTO dbo.LoanPayments (Id, LoanId, DueDate, Amount, PaidAmount, Status, PaidAt, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @LoanId, @DueDate, @Amount, @PaidAmount, @Status, @PaidAt, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", loanPayment.Id);
            command.Parameters.AddWithValue("@LoanId", loanPayment.LoanId);
            command.Parameters.AddWithValue("@DueDate", loanPayment.DueDate);
            command.Parameters.AddWithValue("@Amount", loanPayment.Amount);
            command.Parameters.AddWithValue("@PaidAmount", loanPayment.PaidAmount);
            command.Parameters.AddWithValue("@Status", (int)loanPayment.Status);
            command.Parameters.AddWithValue("@PaidAt", (object?)loanPayment.PaidAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", loanPayment.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)loanPayment.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", loanPayment.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedTermDepositsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (TermDeposit termDeposit in SeedData.CreateTermDeposits())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.TermDeposits) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.TermDeposits WHERE Id = @Id) " +
                "INSERT INTO dbo.TermDeposits (Id, AccountId, Principal, InterestRate, StartDate, MaturityDate, Status, MaturityAmount, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @Principal, @InterestRate, @StartDate, @MaturityDate, @Status, @MaturityAmount, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", termDeposit.Id);
            command.Parameters.AddWithValue("@AccountId", termDeposit.AccountId);
            command.Parameters.AddWithValue("@Principal", termDeposit.Principal);
            command.Parameters.AddWithValue("@InterestRate", termDeposit.InterestRate);
            command.Parameters.AddWithValue("@StartDate", termDeposit.StartDate);
            command.Parameters.AddWithValue("@MaturityDate", termDeposit.MaturityDate);
            command.Parameters.AddWithValue("@Status", (int)termDeposit.Status);
            command.Parameters.AddWithValue("@MaturityAmount", termDeposit.MaturityAmount);
            command.Parameters.AddWithValue("@CreatedAt", termDeposit.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)termDeposit.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", termDeposit.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedBeneficiariesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Beneficiary beneficiary in SeedData.CreateBeneficiaries())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Beneficiaries) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Beneficiaries WHERE Id = @Id) " +
                "INSERT INTO dbo.Beneficiaries (Id, CustomerId, Name, AccountNumber, BankName, IsActive, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @Name, @AccountNumber, @BankName, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", beneficiary.Id);
            command.Parameters.AddWithValue("@CustomerId", beneficiary.CustomerId);
            command.Parameters.AddWithValue("@Name", beneficiary.Name);
            command.Parameters.AddWithValue("@AccountNumber", beneficiary.AccountNumber);
            command.Parameters.AddWithValue("@BankName", beneficiary.BankName);
            command.Parameters.AddWithValue("@IsActive", beneficiary.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", beneficiary.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)beneficiary.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", beneficiary.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedStandingOrdersAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (StandingOrder standingOrder in SeedData.CreateStandingOrders())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.StandingOrders) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.StandingOrders WHERE Id = @Id) " +
                "INSERT INTO dbo.StandingOrders (Id, AccountId, BeneficiaryId, Amount, Frequency, NextRunDate, IsActive, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @BeneficiaryId, @Amount, @Frequency, @NextRunDate, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", standingOrder.Id);
            command.Parameters.AddWithValue("@AccountId", standingOrder.AccountId);
            command.Parameters.AddWithValue("@BeneficiaryId", standingOrder.BeneficiaryId);
            command.Parameters.AddWithValue("@Amount", standingOrder.Amount);
            command.Parameters.AddWithValue("@Frequency", (int)standingOrder.Frequency);
            command.Parameters.AddWithValue("@NextRunDate", standingOrder.NextRunDate);
            command.Parameters.AddWithValue("@IsActive", standingOrder.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", standingOrder.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)standingOrder.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", standingOrder.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedChequesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Cheque cheque in SeedData.CreateCheques())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Cheques) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Cheques WHERE Id = @Id) " +
                "INSERT INTO dbo.Cheques (Id, AccountId, ChequeNumber, Amount, Status, IssueDate, ClearDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @ChequeNumber, @Amount, @Status, @IssueDate, @ClearDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", cheque.Id);
            command.Parameters.AddWithValue("@AccountId", cheque.AccountId);
            command.Parameters.AddWithValue("@ChequeNumber", cheque.ChequeNumber);
            command.Parameters.AddWithValue("@Amount", cheque.Amount);
            command.Parameters.AddWithValue("@Status", (int)cheque.Status);
            command.Parameters.AddWithValue("@IssueDate", cheque.IssueDate);
            command.Parameters.AddWithValue("@ClearDate", (object?)cheque.ClearDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", cheque.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)cheque.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", cheque.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedFeesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Fee fee in SeedData.CreateFees())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Fees) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Fees WHERE Id = @Id) " +
                "INSERT INTO dbo.Fees (Id, AccountId, FeeType, Amount, FeeDate, Description, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @FeeType, @Amount, @FeeDate, @Description, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", fee.Id);
            command.Parameters.AddWithValue("@AccountId", fee.AccountId);
            command.Parameters.AddWithValue("@FeeType", (int)fee.FeeType);
            command.Parameters.AddWithValue("@Amount", fee.Amount);
            command.Parameters.AddWithValue("@FeeDate", fee.FeeDate);
            command.Parameters.AddWithValue("@Description", fee.Description);
            command.Parameters.AddWithValue("@CreatedAt", fee.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)fee.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", fee.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedAppUsersAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (AppUser user in SeedData.CreateAppUsers())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.AppUsers) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.AppUsers WHERE Id = @Id) " +
                "INSERT INTO dbo.AppUsers (Id, Username, PasswordHash, FullName, Email, Mobile, Role, IsLocked, LastLoginAt, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @Username, @PasswordHash, @FullName, @Email, @Mobile, @Role, @IsLocked, @LastLoginAt, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", user.Id);
            command.Parameters.AddWithValue("@Username", user.Username);
            string seedPassword = user.Username == "admin" ? "DemoAdmin123!" : "DemoUser123!";
            string seedPasswordHash = PasswordHasher.HashPasswordWithSeedSalt(seedPassword, user.Username);
            command.Parameters.AddWithValue("@PasswordHash", seedPasswordHash);
            command.Parameters.AddWithValue("@FullName", user.FullName);
            command.Parameters.AddWithValue("@Email", (object?)user.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@Mobile", user.Mobile);
            command.Parameters.AddWithValue("@Role", (int)user.Role);
            command.Parameters.AddWithValue("@IsLocked", user.IsLocked);
            command.Parameters.AddWithValue("@LastLoginAt", (object?)user.LastLoginAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)user.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", user.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedCustomerDocumentsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (CustomerDocument document in SeedData.CreateCustomerDocuments())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.CustomerDocuments) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.CustomerDocuments WHERE Id = @Id) " +
                "INSERT INTO dbo.CustomerDocuments (Id, CustomerId, DocumentType, FilePath, Status, VerifiedAt, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @DocumentType, @FilePath, @Status, @VerifiedAt, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", document.Id);
            command.Parameters.AddWithValue("@CustomerId", document.CustomerId);
            command.Parameters.AddWithValue("@DocumentType", (int)document.DocumentType);
            command.Parameters.AddWithValue("@FilePath", document.FilePath);
            command.Parameters.AddWithValue("@Status", (int)document.Status);
            command.Parameters.AddWithValue("@VerifiedAt", (object?)document.VerifiedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", document.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)document.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", document.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedInterestAccrualsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (InterestAccrual accrual in SeedData.CreateInterestAccruals())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.InterestAccruals) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.InterestAccruals WHERE Id = @Id) " +
                "INSERT INTO dbo.InterestAccruals (Id, AccountId, Period, Rate, Amount, PostedAt, AccrualFrequency, CompoundedAmount, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @Period, @Rate, @Amount, @PostedAt, @AccrualFrequency, @CompoundedAmount, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", accrual.Id);
            command.Parameters.AddWithValue("@AccountId", accrual.AccountId);
            command.Parameters.AddWithValue("@Period", accrual.Period);
            command.Parameters.AddWithValue("@Rate", accrual.Rate);
            command.Parameters.AddWithValue("@Amount", accrual.Amount);
            command.Parameters.AddWithValue("@PostedAt", accrual.PostedAt);
            command.Parameters.AddWithValue("@AccrualFrequency", (int)accrual.AccrualFrequency);
            command.Parameters.AddWithValue("@CompoundedAmount", accrual.CompoundedAmount);
            command.Parameters.AddWithValue("@CreatedAt", accrual.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)accrual.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", accrual.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedExchangeRatesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (ExchangeRate rate in SeedData.CreateExchangeRates())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.ExchangeRates) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.ExchangeRates WHERE Id = @Id) " +
                "INSERT INTO dbo.ExchangeRates (Id, CurrencyFrom, CurrencyTo, Rate, EffectiveDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CurrencyFrom, @CurrencyTo, @Rate, @EffectiveDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", rate.Id);
            command.Parameters.AddWithValue("@CurrencyFrom", rate.CurrencyFrom);
            command.Parameters.AddWithValue("@CurrencyTo", rate.CurrencyTo);
            command.Parameters.AddWithValue("@Rate", rate.Rate);
            command.Parameters.AddWithValue("@EffectiveDate", rate.EffectiveDate);
            command.Parameters.AddWithValue("@CreatedAt", rate.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)rate.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", rate.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedATMsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (ATM atm in SeedData.CreateATMs())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.ATMs) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.ATMs WHERE Id = @Id) " +
                "INSERT INTO dbo.ATMs (Id, BranchId, Location, Status, CashAvailable, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BranchId, @Location, @Status, @CashAvailable, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", atm.Id);
            command.Parameters.AddWithValue("@BranchId", atm.BranchId);
            command.Parameters.AddWithValue("@Location", atm.Location);
            command.Parameters.AddWithValue("@Status", (int)atm.Status);
            command.Parameters.AddWithValue("@CashAvailable", atm.CashAvailable);
            command.Parameters.AddWithValue("@CreatedAt", atm.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)atm.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", atm.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedATMTransactionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (ATMTransaction atmTransaction in SeedData.CreateATMTransactions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.ATMTransactions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.ATMTransactions WHERE Id = @Id) " +
                "INSERT INTO dbo.ATMTransactions (Id, ATMId, AccountId, CardId, TransactionType, Amount, TransactionDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @ATMId, @AccountId, @CardId, @TransactionType, @Amount, @TransactionDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", atmTransaction.Id);
            command.Parameters.AddWithValue("@ATMId", atmTransaction.ATMId);
            command.Parameters.AddWithValue("@AccountId", atmTransaction.AccountId);
            command.Parameters.AddWithValue("@CardId", atmTransaction.CardId);
            command.Parameters.AddWithValue("@TransactionType", (int)atmTransaction.TransactionType);
            command.Parameters.AddWithValue("@Amount", atmTransaction.Amount);
            command.Parameters.AddWithValue("@TransactionDate", atmTransaction.TransactionDate);
            command.Parameters.AddWithValue("@CreatedAt", atmTransaction.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)atmTransaction.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", atmTransaction.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedCustomerComplaintsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (CustomerComplaint complaint in SeedData.CreateCustomerComplaints())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.CustomerComplaints) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.CustomerComplaints WHERE Id = @Id) " +
                "INSERT INTO dbo.CustomerComplaints (Id, CustomerId, Subject, Description, Status, ResolvedAt, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @Subject, @Description, @Status, @ResolvedAt, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", complaint.Id);
            command.Parameters.AddWithValue("@CustomerId", complaint.CustomerId);
            command.Parameters.AddWithValue("@Subject", complaint.Subject);
            command.Parameters.AddWithValue("@Description", complaint.Description);
            command.Parameters.AddWithValue("@Status", (int)complaint.Status);
            command.Parameters.AddWithValue("@ResolvedAt", (object?)complaint.ResolvedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", complaint.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)complaint.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", complaint.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedServiceRequestsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (ServiceRequest request in SeedData.CreateServiceRequests())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.ServiceRequests) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.ServiceRequests WHERE Id = @Id) " +
                "INSERT INTO dbo.ServiceRequests (Id, CustomerId, RequestType, Status, RequestDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @RequestType, @Status, @RequestDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", request.Id);
            command.Parameters.AddWithValue("@CustomerId", request.CustomerId);
            command.Parameters.AddWithValue("@RequestType", (int)request.RequestType);
            command.Parameters.AddWithValue("@Status", (int)request.Status);
            command.Parameters.AddWithValue("@RequestDate", request.RequestDate);
            command.Parameters.AddWithValue("@CreatedAt", request.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)request.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", request.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedVaultTransactionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (VaultTransaction vaultTransaction in SeedData.CreateVaultTransactions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.VaultTransactions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.VaultTransactions WHERE Id = @Id) " +
                "INSERT INTO dbo.VaultTransactions (Id, BranchId, TransactionType, Amount, TransactionDate, Description, Reference, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BranchId, @TransactionType, @Amount, @TransactionDate, @Description, @Reference, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", vaultTransaction.Id);
            command.Parameters.AddWithValue("@BranchId", vaultTransaction.BranchId);
            command.Parameters.AddWithValue("@TransactionType", (int)vaultTransaction.TransactionType);
            command.Parameters.AddWithValue("@Amount", vaultTransaction.Amount);
            command.Parameters.AddWithValue("@TransactionDate", vaultTransaction.TransactionDate);
            command.Parameters.AddWithValue("@Description", vaultTransaction.Description);
            command.Parameters.AddWithValue("@Reference", (object?)vaultTransaction.Reference ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", vaultTransaction.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)vaultTransaction.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", vaultTransaction.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedStaffLeavesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (StaffLeave leave in SeedData.CreateStaffLeaves())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.StaffLeaves) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.StaffLeaves WHERE Id = @Id) " +
                "INSERT INTO dbo.StaffLeaves (Id, EmployeeId, StartDate, EndDate, LeaveType, Status, Reason, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @EmployeeId, @StartDate, @EndDate, @LeaveType, @Status, @Reason, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", leave.Id);
            command.Parameters.AddWithValue("@EmployeeId", leave.EmployeeId);
            command.Parameters.AddWithValue("@StartDate", leave.StartDate);
            command.Parameters.AddWithValue("@EndDate", leave.EndDate);
            command.Parameters.AddWithValue("@LeaveType", (int)leave.LeaveType);
            command.Parameters.AddWithValue("@Status", (int)leave.Status);
            command.Parameters.AddWithValue("@Reason", leave.Reason);
            command.Parameters.AddWithValue("@CreatedAt", leave.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)leave.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", leave.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedPayrollsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Payroll payroll in SeedData.CreatePayrolls())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Payrolls) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Payrolls WHERE Id = @Id) " +
                "INSERT INTO dbo.Payrolls (Id, EmployeeId, Month, BaseSalary, Bonus, Deductions, PaidAt, IsPaid, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @EmployeeId, @Month, @BaseSalary, @Bonus, @Deductions, @PaidAt, @IsPaid, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", payroll.Id);
            command.Parameters.AddWithValue("@EmployeeId", payroll.EmployeeId);
            command.Parameters.AddWithValue("@Month", payroll.Month);
            command.Parameters.AddWithValue("@BaseSalary", payroll.BaseSalary);
            command.Parameters.AddWithValue("@Bonus", payroll.Bonus);
            command.Parameters.AddWithValue("@Deductions", payroll.Deductions);
            command.Parameters.AddWithValue("@PaidAt", (object?)payroll.PaidAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsPaid", payroll.IsPaid);
            command.Parameters.AddWithValue("@CreatedAt", payroll.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)payroll.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", payroll.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedAuditLogsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (AuditLog auditLog in SeedData.CreateAuditLogs())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.AuditLogs) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.AuditLogs WHERE Id = @Id) " +
                "INSERT INTO dbo.AuditLogs (Id, UserName, Action, EntityName, EntityId, Details, Timestamp, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @UserName, @Action, @EntityName, @EntityId, @Details, @Timestamp, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", auditLog.Id);
            command.Parameters.AddWithValue("@UserName", auditLog.UserName);
            command.Parameters.AddWithValue("@Action", auditLog.Action);
            command.Parameters.AddWithValue("@EntityName", auditLog.EntityName);
            command.Parameters.AddWithValue("@EntityId", (object?)auditLog.EntityId ?? DBNull.Value);
            command.Parameters.AddWithValue("@Details", auditLog.Details);
            command.Parameters.AddWithValue("@Timestamp", auditLog.Timestamp);
            command.Parameters.AddWithValue("@CreatedAt", auditLog.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)auditLog.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", auditLog.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedNotificationsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Notification notification in SeedData.CreateNotifications())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Notifications) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Notifications WHERE Id = @Id) " +
                "INSERT INTO dbo.Notifications (Id, UserId, Title, Message, IsRead, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @UserId, @Title, @Message, @IsRead, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", notification.Id);
            command.Parameters.AddWithValue("@UserId", (object?)notification.UserId ?? DBNull.Value);
            command.Parameters.AddWithValue("@Title", notification.Title);
            command.Parameters.AddWithValue("@Message", notification.Message);
            command.Parameters.AddWithValue("@IsRead", notification.IsRead);
            command.Parameters.AddWithValue("@CreatedAt", notification.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)notification.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", notification.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedMessagesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Message message in SeedData.CreateMessages())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Messages) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Messages WHERE Id = @Id) " +
                "INSERT INTO dbo.Messages (Id, SenderUserId, ReceiverUserId, Subject, Body, IsRead, SentAt, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @SenderUserId, @ReceiverUserId, @Subject, @Body, @IsRead, @SentAt, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", message.Id);
            command.Parameters.AddWithValue("@SenderUserId", message.SenderUserId);
            command.Parameters.AddWithValue("@ReceiverUserId", message.ReceiverUserId);
            command.Parameters.AddWithValue("@Subject", message.Subject);
            command.Parameters.AddWithValue("@Body", message.Body);
            command.Parameters.AddWithValue("@IsRead", message.IsRead);
            command.Parameters.AddWithValue("@SentAt", message.SentAt);
            command.Parameters.AddWithValue("@CreatedAt", message.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)message.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", message.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedLoanCollateralsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (LoanCollateral collateral in SeedData.CreateLoanCollaterals())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.LoanCollaterals) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.LoanCollaterals WHERE Id = @Id) " +
                "INSERT INTO dbo.LoanCollaterals (Id, LoanId, CollateralType, Description, EstimatedValue, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @LoanId, @CollateralType, @Description, @EstimatedValue, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", collateral.Id);
            command.Parameters.AddWithValue("@LoanId", collateral.LoanId);
            command.Parameters.AddWithValue("@CollateralType", (int)collateral.CollateralType);
            command.Parameters.AddWithValue("@Description", collateral.Description);
            command.Parameters.AddWithValue("@EstimatedValue", collateral.EstimatedValue);
            command.Parameters.AddWithValue("@Status", (int)collateral.Status);
            command.Parameters.AddWithValue("@CreatedAt", collateral.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)collateral.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", collateral.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedCreditScoresAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (CreditScore score in SeedData.CreateCreditScores())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.CreditScores) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.CreditScores WHERE Id = @Id) " +
                "INSERT INTO dbo.CreditScores (Id, CustomerId, Score, Provider, CheckedAt, Notes, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @Score, @Provider, @CheckedAt, @Notes, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", score.Id);
            command.Parameters.AddWithValue("@CustomerId", score.CustomerId);
            command.Parameters.AddWithValue("@Score", score.Score);
            command.Parameters.AddWithValue("@Provider", (int)score.Provider);
            command.Parameters.AddWithValue("@CheckedAt", score.CheckedAt);
            command.Parameters.AddWithValue("@Notes", (object?)score.Notes ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", score.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)score.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", score.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedJointAccountsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (JointAccount jointAccount in SeedData.CreateJointAccounts())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.JointAccounts) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.JointAccounts WHERE Id = @Id) " +
                "INSERT INTO dbo.JointAccounts (Id, AccountId, CustomerId, Relationship, CanWithdraw, AddedAt, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @CustomerId, @Relationship, @CanWithdraw, @AddedAt, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", jointAccount.Id);
            command.Parameters.AddWithValue("@AccountId", jointAccount.AccountId);
            command.Parameters.AddWithValue("@CustomerId", jointAccount.CustomerId);
            command.Parameters.AddWithValue("@Relationship", (int)jointAccount.Relationship);
            command.Parameters.AddWithValue("@CanWithdraw", jointAccount.CanWithdraw);
            command.Parameters.AddWithValue("@AddedAt", jointAccount.AddedAt);
            command.Parameters.AddWithValue("@CreatedAt", jointAccount.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)jointAccount.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", jointAccount.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedScheduledPaymentsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (ScheduledPayment payment in SeedData.CreateScheduledPayments())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.ScheduledPayments) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.ScheduledPayments WHERE Id = @Id) " +
                "INSERT INTO dbo.ScheduledPayments (Id, AccountId, BeneficiaryId, Amount, PaymentDate, Status, Description, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @BeneficiaryId, @Amount, @PaymentDate, @Status, @Description, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", payment.Id);
            command.Parameters.AddWithValue("@AccountId", payment.AccountId);
            command.Parameters.AddWithValue("@BeneficiaryId", payment.BeneficiaryId);
            command.Parameters.AddWithValue("@Amount", payment.Amount);
            command.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
            command.Parameters.AddWithValue("@Status", (int)payment.Status);
            command.Parameters.AddWithValue("@Description", (object?)payment.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", payment.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)payment.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", payment.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedInternationalTransfersAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (InternationalTransfer transfer in SeedData.CreateInternationalTransfers())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.InternationalTransfers) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.InternationalTransfers WHERE Id = @Id) " +
                "INSERT INTO dbo.InternationalTransfers (Id, FromAccountId, BeneficiaryName, Country, SwiftCode, Currency, Amount, Fee, Status, TransferDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @FromAccountId, @BeneficiaryName, @Country, @SwiftCode, @Currency, @Amount, @Fee, @Status, @TransferDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", transfer.Id);
            command.Parameters.AddWithValue("@FromAccountId", transfer.FromAccountId);
            command.Parameters.AddWithValue("@BeneficiaryName", transfer.BeneficiaryName);
            command.Parameters.AddWithValue("@Country", transfer.Country);
            command.Parameters.AddWithValue("@SwiftCode", transfer.SwiftCode);
            command.Parameters.AddWithValue("@Currency", transfer.Currency);
            command.Parameters.AddWithValue("@Amount", transfer.Amount.Amount);
            command.Parameters.AddWithValue("@Fee", transfer.Fee);
            command.Parameters.AddWithValue("@Status", (int)transfer.Status);
            command.Parameters.AddWithValue("@TransferDate", transfer.TransferDate);
            command.Parameters.AddWithValue("@CreatedAt", transfer.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)transfer.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", transfer.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedForeignExchangeTransactionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (ForeignExchangeTransaction transaction in SeedData.CreateForeignExchangeTransactions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.ForeignExchangeTransactions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.ForeignExchangeTransactions WHERE Id = @Id) " +
                "INSERT INTO dbo.ForeignExchangeTransactions (Id, AccountId, FromCurrency, ToCurrency, Rate, Amount, ConvertedAmount, TransactionDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @FromCurrency, @ToCurrency, @Rate, @Amount, @ConvertedAmount, @TransactionDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", transaction.Id);
            command.Parameters.AddWithValue("@AccountId", transaction.AccountId);
            command.Parameters.AddWithValue("@FromCurrency", transaction.FromCurrency);
            command.Parameters.AddWithValue("@ToCurrency", transaction.ToCurrency);
            command.Parameters.AddWithValue("@Rate", transaction.Rate);
            command.Parameters.AddWithValue("@Amount", transaction.Amount);
            command.Parameters.AddWithValue("@ConvertedAmount", transaction.ConvertedAmount);
            command.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate);
            command.Parameters.AddWithValue("@CreatedAt", transaction.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)transaction.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", transaction.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedBankGuaranteesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (BankGuarantee guarantee in SeedData.CreateBankGuarantees())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.BankGuarantees) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.BankGuarantees WHERE Id = @Id) " +
                "INSERT INTO dbo.BankGuarantees (Id, CustomerId, GuaranteeType, Amount, IssueDate, ExpiryDate, Status, Beneficiary, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @GuaranteeType, @Amount, @IssueDate, @ExpiryDate, @Status, @Beneficiary, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", guarantee.Id);
            command.Parameters.AddWithValue("@CustomerId", guarantee.CustomerId);
            command.Parameters.AddWithValue("@GuaranteeType", (int)guarantee.GuaranteeType);
            command.Parameters.AddWithValue("@Amount", guarantee.Amount);
            command.Parameters.AddWithValue("@IssueDate", guarantee.IssueDate);
            command.Parameters.AddWithValue("@ExpiryDate", guarantee.ExpiryDate);
            command.Parameters.AddWithValue("@Status", (int)guarantee.Status);
            command.Parameters.AddWithValue("@Beneficiary", guarantee.Beneficiary);
            command.Parameters.AddWithValue("@CreatedAt", guarantee.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)guarantee.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", guarantee.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedSafeDepositBoxesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (SafeDepositBox box in SeedData.CreateSafeDepositBoxes())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.SafeDepositBoxes) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.SafeDepositBoxes WHERE Id = @Id) " +
                "INSERT INTO dbo.SafeDepositBoxes (Id, BranchId, CustomerId, BoxNumber, Size, AnnualFee, Status, RentedFrom, RentedUntil, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BranchId, @CustomerId, @BoxNumber, @Size, @AnnualFee, @Status, @RentedFrom, @RentedUntil, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", box.Id);
            command.Parameters.AddWithValue("@BranchId", box.BranchId);
            command.Parameters.AddWithValue("@CustomerId", (object?)box.CustomerId ?? DBNull.Value);
            command.Parameters.AddWithValue("@BoxNumber", box.BoxNumber);
            command.Parameters.AddWithValue("@Size", (int)box.Size);
            command.Parameters.AddWithValue("@AnnualFee", box.AnnualFee);
            command.Parameters.AddWithValue("@Status", (int)box.Status);
            command.Parameters.AddWithValue("@RentedFrom", (object?)box.RentedFrom ?? DBNull.Value);
            command.Parameters.AddWithValue("@RentedUntil", (object?)box.RentedUntil ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", box.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)box.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", box.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedDebitAuthorizationsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (DebitAuthorization authorization in SeedData.CreateDebitAuthorizations())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.DebitAuthorizations) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.DebitAuthorizations WHERE Id = @Id) " +
                "INSERT INTO dbo.DebitAuthorizations (Id, AccountId, MerchantName, MaxAmount, Frequency, IsActive, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @MerchantName, @MaxAmount, @Frequency, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", authorization.Id);
            command.Parameters.AddWithValue("@AccountId", authorization.AccountId);
            command.Parameters.AddWithValue("@MerchantName", authorization.MerchantName);
            command.Parameters.AddWithValue("@MaxAmount", authorization.MaxAmount);
            command.Parameters.AddWithValue("@Frequency", (int)authorization.Frequency);
            command.Parameters.AddWithValue("@IsActive", authorization.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", authorization.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)authorization.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", authorization.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedKYCReviewsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (KYCReview review in SeedData.CreateKYCReviews())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.KYCReviews) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.KYCReviews WHERE Id = @Id) " +
                "INSERT INTO dbo.KYCReviews (Id, CustomerId, ReviewType, Status, ReviewedBy, ReviewDate, Notes, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @ReviewType, @Status, @ReviewedBy, @ReviewDate, @Notes, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", review.Id);
            command.Parameters.AddWithValue("@CustomerId", review.CustomerId);
            command.Parameters.AddWithValue("@ReviewType", (int)review.ReviewType);
            command.Parameters.AddWithValue("@Status", (int)review.Status);
            command.Parameters.AddWithValue("@ReviewedBy", (object?)review.ReviewedBy ?? DBNull.Value);
            command.Parameters.AddWithValue("@ReviewDate", (object?)review.ReviewDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@Notes", (object?)review.Notes ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", review.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)review.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", review.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedLoanRestructuresAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (LoanRestructure restructure in SeedData.CreateLoanRestructures())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.LoanRestructures) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.LoanRestructures WHERE Id = @Id) " +
                "INSERT INTO dbo.LoanRestructures (Id, LoanId, OldTermMonths, NewTermMonths, OldRate, NewRate, Reason, Status, RequestDate, ApprovedAt, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @LoanId, @OldTermMonths, @NewTermMonths, @OldRate, @NewRate, @Reason, @Status, @RequestDate, @ApprovedAt, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", restructure.Id);
            command.Parameters.AddWithValue("@LoanId", restructure.LoanId);
            command.Parameters.AddWithValue("@OldTermMonths", restructure.OldTermMonths);
            command.Parameters.AddWithValue("@NewTermMonths", restructure.NewTermMonths);
            command.Parameters.AddWithValue("@OldRate", restructure.OldRate);
            command.Parameters.AddWithValue("@NewRate", restructure.NewRate);
            command.Parameters.AddWithValue("@Reason", restructure.Reason);
            command.Parameters.AddWithValue("@Status", (int)restructure.Status);
            command.Parameters.AddWithValue("@RequestDate", restructure.RequestDate);
            command.Parameters.AddWithValue("@ApprovedAt", (object?)restructure.ApprovedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", restructure.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)restructure.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", restructure.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedCardDisputesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (CardDispute dispute in SeedData.CreateCardDisputes())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.CardDisputes) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.CardDisputes WHERE Id = @Id) " +
                "INSERT INTO dbo.CardDisputes (Id, CardId, TransactionId, Amount, Reason, Status, FiledAt, ResolvedAt, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CardId, @TransactionId, @Amount, @Reason, @Status, @FiledAt, @ResolvedAt, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", dispute.Id);
            command.Parameters.AddWithValue("@CardId", dispute.CardId);
            command.Parameters.AddWithValue("@TransactionId", (object?)dispute.TransactionId ?? DBNull.Value);
            command.Parameters.AddWithValue("@Amount", dispute.Amount);
            command.Parameters.AddWithValue("@Reason", (int)dispute.Reason);
            command.Parameters.AddWithValue("@Status", (int)dispute.Status);
            command.Parameters.AddWithValue("@FiledAt", dispute.FiledAt);
            command.Parameters.AddWithValue("@ResolvedAt", (object?)dispute.ResolvedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", dispute.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)dispute.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", dispute.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedInterestRateTiersAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (InterestRateTier tier in SeedData.CreateInterestRateTiers())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.InterestRateTiers) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.InterestRateTiers WHERE Id = @Id) " +
                "INSERT INTO dbo.InterestRateTiers (Id, AccountType, MinBalance, MaxBalance, Rate, EffectiveFrom, EffectiveTo, IsActive, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountType, @MinBalance, @MaxBalance, @Rate, @EffectiveFrom, @EffectiveTo, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", tier.Id);
            command.Parameters.AddWithValue("@AccountType", (int)tier.AccountType);
            command.Parameters.AddWithValue("@MinBalance", tier.MinBalance);
            command.Parameters.AddWithValue("@MaxBalance", (object?)tier.MaxBalance ?? DBNull.Value);
            command.Parameters.AddWithValue("@Rate", tier.Rate);
            command.Parameters.AddWithValue("@EffectiveFrom", tier.EffectiveFrom);
            command.Parameters.AddWithValue("@EffectiveTo", (object?)tier.EffectiveTo ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsActive", tier.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", tier.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)tier.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", tier.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedBranchCashLimitsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (BranchCashLimit limit in SeedData.CreateBranchCashLimits())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.BranchCashLimits) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.BranchCashLimits WHERE Id = @Id) " +
                "INSERT INTO dbo.BranchCashLimits (Id, BranchId, Currency, DailyLimit, CurrentUsage, LimitDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BranchId, @Currency, @DailyLimit, @CurrentUsage, @LimitDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", limit.Id);
            command.Parameters.AddWithValue("@BranchId", limit.BranchId);
            command.Parameters.AddWithValue("@Currency", limit.Currency);
            command.Parameters.AddWithValue("@DailyLimit", limit.DailyLimit);
            command.Parameters.AddWithValue("@CurrentUsage", limit.CurrentUsage);
            command.Parameters.AddWithValue("@LimitDate", limit.LimitDate);
            command.Parameters.AddWithValue("@CreatedAt", limit.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)limit.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", limit.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedCustomerSegmentsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (CustomerSegment segment in SeedData.CreateCustomerSegments())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.CustomerSegments) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.CustomerSegments WHERE Id = @Id) " +
                "INSERT INTO dbo.CustomerSegments (Id, SegmentCode, Name, MinBalance, Description, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @SegmentCode, @Name, @MinBalance, @Description, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", segment.Id);
            command.Parameters.AddWithValue("@SegmentCode", segment.SegmentCode);
            command.Parameters.AddWithValue("@Name", segment.Name);
            command.Parameters.AddWithValue("@MinBalance", segment.MinBalance);
            command.Parameters.AddWithValue("@Description", (object?)segment.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", segment.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)segment.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", segment.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedCustomerSegmentAssignmentsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (CustomerSegmentAssignment assignment in SeedData.CreateCustomerSegmentAssignments())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.CustomerSegmentAssignments) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.CustomerSegmentAssignments WHERE Id = @Id) " +
                "INSERT INTO dbo.CustomerSegmentAssignments (Id, CustomerId, SegmentId, AssignedAt, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @SegmentId, @AssignedAt, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", assignment.Id);
            command.Parameters.AddWithValue("@CustomerId", assignment.CustomerId);
            command.Parameters.AddWithValue("@SegmentId", assignment.SegmentId);
            command.Parameters.AddWithValue("@AssignedAt", assignment.AssignedAt);
            command.Parameters.AddWithValue("@CreatedAt", assignment.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)assignment.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", assignment.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedAccountStatementsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (AccountStatement statement in SeedData.CreateAccountStatements())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.AccountStatements) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.AccountStatements WHERE Id = @Id) " +
                "INSERT INTO dbo.AccountStatements (Id, AccountId, StatementMonth, OpeningBalance, ClosingBalance, TotalCredits, TotalDebits, TransactionCount, GeneratedDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @StatementMonth, @OpeningBalance, @ClosingBalance, @TotalCredits, @TotalDebits, @TransactionCount, @GeneratedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", statement.Id);
            command.Parameters.AddWithValue("@AccountId", statement.AccountId);
            command.Parameters.AddWithValue("@StatementMonth", statement.StatementMonth);
            command.Parameters.AddWithValue("@OpeningBalance", statement.OpeningBalance);
            command.Parameters.AddWithValue("@ClosingBalance", statement.ClosingBalance);
            command.Parameters.AddWithValue("@TotalCredits", statement.TotalCredits);
            command.Parameters.AddWithValue("@TotalDebits", statement.TotalDebits);
            command.Parameters.AddWithValue("@TransactionCount", statement.TransactionCount);
            command.Parameters.AddWithValue("@GeneratedDate", statement.GeneratedDate);
            command.Parameters.AddWithValue("@Status", (int)statement.Status);
            command.Parameters.AddWithValue("@CreatedAt", statement.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)statement.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", statement.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedDirectDebitsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (DirectDebit debit in SeedData.CreateDirectDebits())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.DirectDebits) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.DirectDebits WHERE Id = @Id) " +
                "INSERT INTO dbo.DirectDebits (Id, AccountId, CustomerId, PayeeName, Amount, Frequency, NextDebitDate, Status, CreatedDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @CustomerId, @PayeeName, @Amount, @Frequency, @NextDebitDate, @Status, @CreatedDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", debit.Id);
            command.Parameters.AddWithValue("@AccountId", debit.AccountId);
            command.Parameters.AddWithValue("@CustomerId", debit.CustomerId);
            command.Parameters.AddWithValue("@PayeeName", debit.PayeeName);
            command.Parameters.AddWithValue("@Amount", debit.Amount.Amount);
            command.Parameters.AddWithValue("@Frequency", (int)debit.Frequency);
            command.Parameters.AddWithValue("@NextDebitDate", debit.NextDebitDate);
            command.Parameters.AddWithValue("@Status", (int)debit.Status);
            command.Parameters.AddWithValue("@CreatedDate", debit.CreatedDate);
            command.Parameters.AddWithValue("@CreatedAt", debit.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)debit.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", debit.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedOverdraftFacilitiesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (OverdraftFacility facility in SeedData.CreateOverdraftFacilities())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.OverdraftFacilities) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.OverdraftFacilities WHERE Id = @Id) " +
                "INSERT INTO dbo.OverdraftFacilities (Id, AccountId, LimitAmount, InterestRate, StartDate, ExpiryDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @LimitAmount, @InterestRate, @StartDate, @ExpiryDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", facility.Id);
            command.Parameters.AddWithValue("@AccountId", facility.AccountId);
            command.Parameters.AddWithValue("@LimitAmount", facility.LimitAmount);
            command.Parameters.AddWithValue("@InterestRate", facility.InterestRate);
            command.Parameters.AddWithValue("@StartDate", facility.StartDate);
            command.Parameters.AddWithValue("@ExpiryDate", facility.ExpiryDate);
            command.Parameters.AddWithValue("@Status", (int)facility.Status);
            command.Parameters.AddWithValue("@CreatedAt", facility.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)facility.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", facility.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedLoanApplicationsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (LoanApplication application in SeedData.CreateLoanApplications())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.LoanApplications) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.LoanApplications WHERE Id = @Id) " +
                "INSERT INTO dbo.LoanApplications (Id, CustomerId, LoanType, RequestedAmount, TermMonths, InterestRate, MonthlyIncome, Status, AppliedDate, DecisionDate, ReviewedBy, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @LoanType, @RequestedAmount, @TermMonths, @InterestRate, @MonthlyIncome, @Status, @AppliedDate, @DecisionDate, @ReviewedBy, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", application.Id);
            command.Parameters.AddWithValue("@CustomerId", application.CustomerId);
            command.Parameters.AddWithValue("@LoanType", (int)application.LoanType);
            command.Parameters.AddWithValue("@RequestedAmount", application.RequestedAmount);
            command.Parameters.AddWithValue("@TermMonths", application.TermMonths);
            command.Parameters.AddWithValue("@InterestRate", application.InterestRate);
            command.Parameters.AddWithValue("@MonthlyIncome", application.MonthlyIncome);
            command.Parameters.AddWithValue("@Status", (int)application.Status);
            command.Parameters.AddWithValue("@AppliedDate", application.AppliedDate);
            command.Parameters.AddWithValue("@DecisionDate", (object?)application.DecisionDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@ReviewedBy", (object?)application.ReviewedBy ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", application.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)application.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", application.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedCardTransactionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (CardTransaction transaction in SeedData.CreateCardTransactions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.CardTransactions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.CardTransactions WHERE Id = @Id) " +
                "INSERT INTO dbo.CardTransactions (Id, CardId, MerchantName, Amount, Currency, TransactionDate, Status, Category, RefundedDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CardId, @MerchantName, @Amount, @Currency, @TransactionDate, @Status, @Category, @RefundedDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", transaction.Id);
            command.Parameters.AddWithValue("@CardId", transaction.CardId);
            command.Parameters.AddWithValue("@MerchantName", transaction.MerchantName);
            command.Parameters.AddWithValue("@Amount", transaction.Amount);
            command.Parameters.AddWithValue("@Currency", transaction.Currency);
            command.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate);
            command.Parameters.AddWithValue("@Status", (int)transaction.Status);
            command.Parameters.AddWithValue("@Category", transaction.Category);
            command.Parameters.AddWithValue("@RefundedDate", (object?)transaction.RefundedDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", transaction.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)transaction.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", transaction.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedWireTransfersAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (WireTransfer transfer in SeedData.CreateWireTransfers())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.WireTransfers) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.WireTransfers WHERE Id = @Id) " +
                "INSERT INTO dbo.WireTransfers (Id, FromAccountId, ToAccountId, Amount, Fee, Reference, Status, TransferDate, ValueDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @FromAccountId, @ToAccountId, @Amount, @Fee, @Reference, @Status, @TransferDate, @ValueDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", transfer.Id);
            command.Parameters.AddWithValue("@FromAccountId", transfer.FromAccountId);
            command.Parameters.AddWithValue("@ToAccountId", transfer.ToAccountId);
            command.Parameters.AddWithValue("@Amount", transfer.Amount.Amount);
            command.Parameters.AddWithValue("@Fee", transfer.Fee);
            command.Parameters.AddWithValue("@Reference", transfer.Reference);
            command.Parameters.AddWithValue("@Status", (int)transfer.Status);
            command.Parameters.AddWithValue("@TransferDate", transfer.TransferDate);
            command.Parameters.AddWithValue("@ValueDate", transfer.ValueDate);
            command.Parameters.AddWithValue("@CreatedAt", transfer.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)transfer.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", transfer.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedMobileBankingSessionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (MobileBankingSession session in SeedData.CreateMobileBankingSessions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.MobileBankingSessions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.MobileBankingSessions WHERE Id = @Id) " +
                "INSERT INTO dbo.MobileBankingSessions (Id, CustomerId, DeviceId, DeviceModel, IpAddress, LoginDate, LogoutDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @DeviceId, @DeviceModel, @IpAddress, @LoginDate, @LogoutDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", session.Id);
            command.Parameters.AddWithValue("@CustomerId", session.CustomerId);
            command.Parameters.AddWithValue("@DeviceId", session.DeviceId);
            command.Parameters.AddWithValue("@DeviceModel", session.DeviceModel);
            command.Parameters.AddWithValue("@IpAddress", session.IpAddress);
            command.Parameters.AddWithValue("@LoginDate", session.LoginDate);
            command.Parameters.AddWithValue("@LogoutDate", (object?)session.LogoutDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@Status", (int)session.Status);
            command.Parameters.AddWithValue("@CreatedAt", session.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)session.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", session.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedAccountFreezesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (AccountFreeze freeze in SeedData.CreateAccountFreezes())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.AccountFreezes) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.AccountFreezes WHERE Id = @Id) " +
                "INSERT INTO dbo.AccountFreezes (Id, AccountId, Reason, FrozenBy, FrozenDate, ReleasedDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @Reason, @FrozenBy, @FrozenDate, @ReleasedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", freeze.Id);
            command.Parameters.AddWithValue("@AccountId", freeze.AccountId);
            command.Parameters.AddWithValue("@Reason", freeze.Reason);
            command.Parameters.AddWithValue("@FrozenBy", freeze.FrozenBy);
            command.Parameters.AddWithValue("@FrozenDate", freeze.FrozenDate);
            command.Parameters.AddWithValue("@ReleasedDate", (object?)freeze.ReleasedDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@Status", (int)freeze.Status);
            command.Parameters.AddWithValue("@CreatedAt", freeze.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)freeze.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", freeze.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedFraudAlertsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (FraudAlert alert in SeedData.CreateFraudAlerts())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.FraudAlerts) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.FraudAlerts WHERE Id = @Id) " +
                "INSERT INTO dbo.FraudAlerts (Id, AccountId, AlertType, RiskScore, Description, Status, CreatedDate, ResolvedDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @AlertType, @RiskScore, @Description, @Status, @CreatedDate, @ResolvedDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", alert.Id);
            command.Parameters.AddWithValue("@AccountId", alert.AccountId);
            command.Parameters.AddWithValue("@AlertType", (int)alert.AlertType);
            command.Parameters.AddWithValue("@RiskScore", alert.RiskScore);
            command.Parameters.AddWithValue("@Description", alert.Description);
            command.Parameters.AddWithValue("@Status", (int)alert.Status);
            command.Parameters.AddWithValue("@CreatedDate", alert.CreatedDate);
            command.Parameters.AddWithValue("@ResolvedDate", (object?)alert.ResolvedDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", alert.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)alert.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", alert.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedInterestRateChangesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (InterestRateChange change in SeedData.CreateInterestRateChanges())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.InterestRateChanges) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.InterestRateChanges WHERE Id = @Id) " +
                "INSERT INTO dbo.InterestRateChanges (Id, RateType, OldRate, NewRate, EffectiveDate, ChangedBy, Reason, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @RateType, @OldRate, @NewRate, @EffectiveDate, @ChangedBy, @Reason, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", change.Id);
            command.Parameters.AddWithValue("@RateType", (int)change.RateType);
            command.Parameters.AddWithValue("@OldRate", change.OldRate);
            command.Parameters.AddWithValue("@NewRate", change.NewRate);
            command.Parameters.AddWithValue("@EffectiveDate", change.EffectiveDate);
            command.Parameters.AddWithValue("@ChangedBy", change.ChangedBy);
            command.Parameters.AddWithValue("@Reason", change.Reason);
            command.Parameters.AddWithValue("@CreatedAt", change.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)change.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", change.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedBranchTargetsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (BranchTarget target in SeedData.CreateBranchTargets())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.BranchTargets) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.BranchTargets WHERE Id = @Id) " +
                "INSERT INTO dbo.BranchTargets (Id, BranchId, TargetMonth, TargetDeposits, TargetLoans, ActualDeposits, ActualLoans, CreatedDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BranchId, @TargetMonth, @TargetDeposits, @TargetLoans, @ActualDeposits, @ActualLoans, @CreatedDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", target.Id);
            command.Parameters.AddWithValue("@BranchId", target.BranchId);
            command.Parameters.AddWithValue("@TargetMonth", target.TargetMonth);
            command.Parameters.AddWithValue("@TargetDeposits", target.TargetDeposits);
            command.Parameters.AddWithValue("@TargetLoans", target.TargetLoans);
            command.Parameters.AddWithValue("@ActualDeposits", target.ActualDeposits);
            command.Parameters.AddWithValue("@ActualLoans", target.ActualLoans);
            command.Parameters.AddWithValue("@CreatedDate", target.CreatedDate);
            command.Parameters.AddWithValue("@CreatedAt", target.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)target.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", target.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedCustomerNotesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (CustomerNote note in SeedData.CreateCustomerNotes())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.CustomerNotes) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.CustomerNotes WHERE Id = @Id) " +
                "INSERT INTO dbo.CustomerNotes (Id, CustomerId, EmployeeId, Note, Category, CreatedDate, IsPinned, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @EmployeeId, @Note, @Category, @CreatedDate, @IsPinned, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", note.Id);
            command.Parameters.AddWithValue("@CustomerId", note.CustomerId);
            command.Parameters.AddWithValue("@EmployeeId", note.EmployeeId);
            command.Parameters.AddWithValue("@Note", note.Note);
            command.Parameters.AddWithValue("@Category", (int)note.Category);
            command.Parameters.AddWithValue("@CreatedDate", note.CreatedDate);
            command.Parameters.AddWithValue("@IsPinned", note.IsPinned);
            command.Parameters.AddWithValue("@CreatedAt", note.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)note.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", note.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedDocumentVerificationsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (DocumentVerification verification in SeedData.CreateDocumentVerifications())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.DocumentVerifications) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.DocumentVerifications WHERE Id = @Id) " +
                "INSERT INTO dbo.DocumentVerifications (Id, CustomerDocumentId, VerifiedBy, VerificationDate, Status, Notes, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerDocumentId, @VerifiedBy, @VerificationDate, @Status, @Notes, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", verification.Id);
            command.Parameters.AddWithValue("@CustomerDocumentId", verification.CustomerDocumentId);
            command.Parameters.AddWithValue("@VerifiedBy", verification.VerifiedBy);
            command.Parameters.AddWithValue("@VerificationDate", verification.VerificationDate);
            command.Parameters.AddWithValue("@Status", (int)verification.Status);
            command.Parameters.AddWithValue("@Notes", verification.Notes);
            command.Parameters.AddWithValue("@CreatedAt", verification.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)verification.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", verification.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedSmsLogsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (SmsLog smsLog in SeedData.CreateSmsLogs())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.SmsLogs) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.SmsLogs WHERE Id = @Id) " +
                "INSERT INTO dbo.SmsLogs (Id, CustomerId, PhoneNumber, Message, SentDate, Status, Purpose, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @PhoneNumber, @Message, @SentDate, @Status, @Purpose, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", smsLog.Id);
            command.Parameters.AddWithValue("@CustomerId", smsLog.CustomerId);
            command.Parameters.AddWithValue("@PhoneNumber", smsLog.PhoneNumber);
            command.Parameters.AddWithValue("@Message", smsLog.Message);
            command.Parameters.AddWithValue("@SentDate", smsLog.SentDate);
            command.Parameters.AddWithValue("@Status", (int)smsLog.Status);
            command.Parameters.AddWithValue("@Purpose", (int)smsLog.Purpose);
            command.Parameters.AddWithValue("@CreatedAt", smsLog.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)smsLog.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", smsLog.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedChequeBooksAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (ChequeBook chequeBook in SeedData.CreateChequeBooks())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.ChequeBooks) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.ChequeBooks WHERE Id = @Id) " +
                "INSERT INTO dbo.ChequeBooks (Id, AccountId, ChequeBookNumber, StartChequeNumber, EndChequeNumber, IssuedDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @ChequeBookNumber, @StartChequeNumber, @EndChequeNumber, @IssuedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", chequeBook.Id);
            command.Parameters.AddWithValue("@AccountId", chequeBook.AccountId);
            command.Parameters.AddWithValue("@ChequeBookNumber", chequeBook.ChequeBookNumber);
            command.Parameters.AddWithValue("@StartChequeNumber", chequeBook.StartChequeNumber);
            command.Parameters.AddWithValue("@EndChequeNumber", chequeBook.EndChequeNumber);
            command.Parameters.AddWithValue("@IssuedDate", chequeBook.IssuedDate);
            command.Parameters.AddWithValue("@Status", (int)chequeBook.Status);
            command.Parameters.AddWithValue("@CreatedAt", chequeBook.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)chequeBook.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", chequeBook.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedTaxDeductionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (TaxDeduction taxDeduction in SeedData.CreateTaxDeductions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.TaxDeductions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.TaxDeductions WHERE Id = @Id) " +
                "INSERT INTO dbo.TaxDeductions (Id, AccountId, TaxYear, InterestAmount, TaxRate, TaxAmount, DeductedDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @TaxYear, @InterestAmount, @TaxRate, @TaxAmount, @DeductedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", taxDeduction.Id);
            command.Parameters.AddWithValue("@AccountId", taxDeduction.AccountId);
            command.Parameters.AddWithValue("@TaxYear", taxDeduction.TaxYear);
            command.Parameters.AddWithValue("@InterestAmount", taxDeduction.InterestAmount);
            command.Parameters.AddWithValue("@TaxRate", taxDeduction.TaxRate);
            command.Parameters.AddWithValue("@TaxAmount", taxDeduction.TaxAmount);
            command.Parameters.AddWithValue("@DeductedDate", taxDeduction.DeductedDate);
            command.Parameters.AddWithValue("@Status", (int)taxDeduction.Status);
            command.Parameters.AddWithValue("@CreatedAt", taxDeduction.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)taxDeduction.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", taxDeduction.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedTermDepositRateTiersAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (TermDepositRateTier termDepositRateTier in SeedData.CreateTermDepositRateTiers())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.TermDepositRateTiers) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.TermDepositRateTiers WHERE Id = @Id) " +
                "INSERT INTO dbo.TermDepositRateTiers (Id, MinAmount, MaxAmount, MinTermMonths, MaxTermMonths, InterestRate, IsActive, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @MinAmount, @MaxAmount, @MinTermMonths, @MaxTermMonths, @InterestRate, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", termDepositRateTier.Id);
            command.Parameters.AddWithValue("@MinAmount", termDepositRateTier.MinAmount);
            command.Parameters.AddWithValue("@MaxAmount", (object?)termDepositRateTier.MaxAmount ?? DBNull.Value);
            command.Parameters.AddWithValue("@MinTermMonths", termDepositRateTier.MinTermMonths);
            command.Parameters.AddWithValue("@MaxTermMonths", (object?)termDepositRateTier.MaxTermMonths ?? DBNull.Value);
            command.Parameters.AddWithValue("@InterestRate", termDepositRateTier.InterestRate);
            command.Parameters.AddWithValue("@IsActive", termDepositRateTier.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", termDepositRateTier.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)termDepositRateTier.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", termDepositRateTier.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedSalaryDeductionSchedulesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (SalaryDeductionSchedule salaryDeductionSchedule in SeedData.CreateSalaryDeductionSchedules())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.SalaryDeductionSchedules) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.SalaryDeductionSchedules WHERE Id = @Id) " +
                "INSERT INTO dbo.SalaryDeductionSchedules (Id, LoanId, CustomerId, EmployerName, MonthlySalary, DeductionAmount, DeductionDay, Status, StartDate, EndDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @LoanId, @CustomerId, @EmployerName, @MonthlySalary, @DeductionAmount, @DeductionDay, @Status, @StartDate, @EndDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", salaryDeductionSchedule.Id);
            command.Parameters.AddWithValue("@LoanId", salaryDeductionSchedule.LoanId);
            command.Parameters.AddWithValue("@CustomerId", salaryDeductionSchedule.CustomerId);
            command.Parameters.AddWithValue("@EmployerName", salaryDeductionSchedule.EmployerName);
            command.Parameters.AddWithValue("@MonthlySalary", salaryDeductionSchedule.MonthlySalary);
            command.Parameters.AddWithValue("@DeductionAmount", salaryDeductionSchedule.DeductionAmount);
            command.Parameters.AddWithValue("@DeductionDay", salaryDeductionSchedule.DeductionDay);
            command.Parameters.AddWithValue("@Status", (int)salaryDeductionSchedule.Status);
            command.Parameters.AddWithValue("@StartDate", salaryDeductionSchedule.StartDate);
            command.Parameters.AddWithValue("@EndDate", (object?)salaryDeductionSchedule.EndDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", salaryDeductionSchedule.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)salaryDeductionSchedule.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", salaryDeductionSchedule.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedMortgagesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Mortgage mortgage in SeedData.CreateMortgages())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Mortgages) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Mortgages WHERE Id = @Id) " +
                "INSERT INTO dbo.Mortgages (Id, CustomerId, AccountId, PropertyAddress, PropertyValue, LoanAmount, InterestRate, TermMonths, MonthlyPayment, Status, StartDate, EndDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @AccountId, @PropertyAddress, @PropertyValue, @LoanAmount, @InterestRate, @TermMonths, @MonthlyPayment, @Status, @StartDate, @EndDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", mortgage.Id);
            command.Parameters.AddWithValue("@CustomerId", mortgage.CustomerId);
            command.Parameters.AddWithValue("@AccountId", (object?)mortgage.AccountId ?? DBNull.Value);
            command.Parameters.AddWithValue("@PropertyAddress", mortgage.PropertyAddress);
            command.Parameters.AddWithValue("@PropertyValue", mortgage.PropertyValue);
            command.Parameters.AddWithValue("@LoanAmount", mortgage.LoanAmount);
            command.Parameters.AddWithValue("@InterestRate", mortgage.InterestRate);
            command.Parameters.AddWithValue("@TermMonths", mortgage.TermMonths);
            command.Parameters.AddWithValue("@MonthlyPayment", mortgage.MonthlyPayment);
            command.Parameters.AddWithValue("@Status", (int)mortgage.Status);
            command.Parameters.AddWithValue("@StartDate", mortgage.StartDate);
            command.Parameters.AddWithValue("@EndDate", (object?)mortgage.EndDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", mortgage.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)mortgage.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", mortgage.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedMortgagePaymentsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (MortgagePayment mortgagePayment in SeedData.CreateMortgagePayments())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.MortgagePayments) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.MortgagePayments WHERE Id = @Id) " +
                "INSERT INTO dbo.MortgagePayments (Id, MortgageId, DueDate, Amount, PaidAmount, PaidDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @MortgageId, @DueDate, @Amount, @PaidAmount, @PaidDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", mortgagePayment.Id);
            command.Parameters.AddWithValue("@MortgageId", mortgagePayment.MortgageId);
            command.Parameters.AddWithValue("@DueDate", mortgagePayment.DueDate);
            command.Parameters.AddWithValue("@Amount", mortgagePayment.Amount);
            command.Parameters.AddWithValue("@PaidAmount", mortgagePayment.PaidAmount);
            command.Parameters.AddWithValue("@PaidDate", (object?)mortgagePayment.PaidDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@Status", (int)mortgagePayment.Status);
            command.Parameters.AddWithValue("@CreatedAt", mortgagePayment.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)mortgagePayment.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", mortgagePayment.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedCreditCardsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (CreditCard creditCard in SeedData.CreateCreditCards())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.CreditCards) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.CreditCards WHERE Id = @Id) " +
                "INSERT INTO dbo.CreditCards (Id, CustomerId, AccountId, CardNumber, CreditLimit, AvailableCredit, UsedCredit, InterestRate, MinimumDue, DueDate, Status, ExpiryDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @AccountId, @CardNumber, @CreditLimit, @AvailableCredit, @UsedCredit, @InterestRate, @MinimumDue, @DueDate, @Status, @ExpiryDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", creditCard.Id);
            command.Parameters.AddWithValue("@CustomerId", creditCard.CustomerId);
            command.Parameters.AddWithValue("@AccountId", creditCard.AccountId);
            command.Parameters.AddWithValue("@CardNumber", creditCard.CardNumber);
            command.Parameters.AddWithValue("@CreditLimit", creditCard.CreditLimit);
            command.Parameters.AddWithValue("@AvailableCredit", creditCard.AvailableCredit);
            command.Parameters.AddWithValue("@UsedCredit", creditCard.UsedCredit);
            command.Parameters.AddWithValue("@InterestRate", creditCard.InterestRate);
            command.Parameters.AddWithValue("@MinimumDue", creditCard.MinimumDue);
            command.Parameters.AddWithValue("@DueDate", creditCard.DueDate);
            command.Parameters.AddWithValue("@Status", (int)creditCard.Status);
            command.Parameters.AddWithValue("@ExpiryDate", creditCard.ExpiryDate);
            command.Parameters.AddWithValue("@CreatedAt", creditCard.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)creditCard.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", creditCard.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedCreditCardTransactionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (CreditCardTransaction creditCardTransaction in SeedData.CreateCreditCardTransactions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.CreditCardTransactions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.CreditCardTransactions WHERE Id = @Id) " +
                "INSERT INTO dbo.CreditCardTransactions (Id, CreditCardId, MerchantName, Amount, TransactionDate, Type, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CreditCardId, @MerchantName, @Amount, @TransactionDate, @Type, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", creditCardTransaction.Id);
            command.Parameters.AddWithValue("@CreditCardId", creditCardTransaction.CreditCardId);
            command.Parameters.AddWithValue("@MerchantName", creditCardTransaction.MerchantName);
            command.Parameters.AddWithValue("@Amount", creditCardTransaction.Amount);
            command.Parameters.AddWithValue("@TransactionDate", creditCardTransaction.TransactionDate);
            command.Parameters.AddWithValue("@Type", (int)creditCardTransaction.Type);
            command.Parameters.AddWithValue("@Status", (int)creditCardTransaction.Status);
            command.Parameters.AddWithValue("@CreatedAt", creditCardTransaction.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)creditCardTransaction.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", creditCardTransaction.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedRewardPointsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (RewardPoint rewardPoint in SeedData.CreateRewardPoints())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.RewardPoints) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.RewardPoints WHERE Id = @Id) " +
                "INSERT INTO dbo.RewardPoints (Id, CustomerId, CreditCardId, Points, Source, EarnedDate, ExpiryDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @CreditCardId, @Points, @Source, @EarnedDate, @ExpiryDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", rewardPoint.Id);
            command.Parameters.AddWithValue("@CustomerId", rewardPoint.CustomerId);
            command.Parameters.AddWithValue("@CreditCardId", (object?)rewardPoint.CreditCardId ?? DBNull.Value);
            command.Parameters.AddWithValue("@Points", rewardPoint.Points);
            command.Parameters.AddWithValue("@Source", rewardPoint.Source);
            command.Parameters.AddWithValue("@EarnedDate", rewardPoint.EarnedDate);
            command.Parameters.AddWithValue("@ExpiryDate", (object?)rewardPoint.ExpiryDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@Status", (int)rewardPoint.Status);
            command.Parameters.AddWithValue("@CreatedAt", rewardPoint.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)rewardPoint.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", rewardPoint.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedJointAccountPermissionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (JointAccountPermission jointAccountPermission in SeedData.CreateJointAccountPermissions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.JointAccountPermissions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.JointAccountPermissions WHERE Id = @Id) " +
                "INSERT INTO dbo.JointAccountPermissions (Id, JointAccountId, AppUserId, PermissionLevel, MaxWithdrawal, RequiresCoApproval, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @JointAccountId, @AppUserId, @PermissionLevel, @MaxWithdrawal, @RequiresCoApproval, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", jointAccountPermission.Id);
            command.Parameters.AddWithValue("@JointAccountId", jointAccountPermission.JointAccountId);
            command.Parameters.AddWithValue("@AppUserId", jointAccountPermission.AppUserId);
            command.Parameters.AddWithValue("@PermissionLevel", (int)jointAccountPermission.PermissionLevel);
            command.Parameters.AddWithValue("@MaxWithdrawal", (object?)jointAccountPermission.MaxWithdrawal ?? DBNull.Value);
            command.Parameters.AddWithValue("@RequiresCoApproval", jointAccountPermission.RequiresCoApproval);
            command.Parameters.AddWithValue("@CreatedAt", jointAccountPermission.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)jointAccountPermission.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", jointAccountPermission.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedMinorAccountsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (MinorAccount minorAccount in SeedData.CreateMinorAccounts())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.MinorAccounts) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.MinorAccounts WHERE Id = @Id) " +
                "INSERT INTO dbo.MinorAccounts (Id, AccountId, GuardianCustomerId, MinorFullName, MinorBirthDate, DailyLimit, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @GuardianCustomerId, @MinorFullName, @MinorBirthDate, @DailyLimit, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", minorAccount.Id);
            command.Parameters.AddWithValue("@AccountId", minorAccount.AccountId);
            command.Parameters.AddWithValue("@GuardianCustomerId", minorAccount.GuardianCustomerId);
            command.Parameters.AddWithValue("@MinorFullName", minorAccount.MinorFullName);
            command.Parameters.AddWithValue("@MinorBirthDate", minorAccount.MinorBirthDate);
            command.Parameters.AddWithValue("@DailyLimit", minorAccount.DailyLimit);
            command.Parameters.AddWithValue("@Status", (int)minorAccount.Status);
            command.Parameters.AddWithValue("@CreatedAt", minorAccount.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)minorAccount.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", minorAccount.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedGuardianConsentsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (GuardianConsent guardianConsent in SeedData.CreateGuardianConsents())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.GuardianConsents) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.GuardianConsents WHERE Id = @Id) " +
                "INSERT INTO dbo.GuardianConsents (Id, MinorAccountId, GuardianCustomerId, Operation, Amount, Status, RequestedDate, DecidedDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @MinorAccountId, @GuardianCustomerId, @Operation, @Amount, @Status, @RequestedDate, @DecidedDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", guardianConsent.Id);
            command.Parameters.AddWithValue("@MinorAccountId", guardianConsent.MinorAccountId);
            command.Parameters.AddWithValue("@GuardianCustomerId", guardianConsent.GuardianCustomerId);
            command.Parameters.AddWithValue("@Operation", guardianConsent.Operation);
            command.Parameters.AddWithValue("@Amount", guardianConsent.Amount);
            command.Parameters.AddWithValue("@Status", (int)guardianConsent.Status);
            command.Parameters.AddWithValue("@RequestedDate", guardianConsent.RequestedDate);
            command.Parameters.AddWithValue("@DecidedDate", (object?)guardianConsent.DecidedDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", guardianConsent.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)guardianConsent.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", guardianConsent.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedConditionalScheduledPaymentsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (ConditionalScheduledPayment conditionalScheduledPayment in SeedData.CreateConditionalScheduledPayments())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.ConditionalScheduledPayments) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.ConditionalScheduledPayments WHERE Id = @Id) " +
                "INSERT INTO dbo.ConditionalScheduledPayments (Id, ScheduledPaymentId, AccountId, PayeeName, Amount, ConditionType, ConditionValue, NextRunDate, Status, LastRunDate, LastRunResult, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @ScheduledPaymentId, @AccountId, @PayeeName, @Amount, @ConditionType, @ConditionValue, @NextRunDate, @Status, @LastRunDate, @LastRunResult, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", conditionalScheduledPayment.Id);
            command.Parameters.AddWithValue("@ScheduledPaymentId", (object?)conditionalScheduledPayment.ScheduledPaymentId ?? DBNull.Value);
            command.Parameters.AddWithValue("@AccountId", conditionalScheduledPayment.AccountId);
            command.Parameters.AddWithValue("@PayeeName", conditionalScheduledPayment.PayeeName);
            command.Parameters.AddWithValue("@Amount", conditionalScheduledPayment.Amount);
            command.Parameters.AddWithValue("@ConditionType", (int)conditionalScheduledPayment.ConditionType);
            command.Parameters.AddWithValue("@ConditionValue", conditionalScheduledPayment.ConditionValue);
            command.Parameters.AddWithValue("@NextRunDate", conditionalScheduledPayment.NextRunDate);
            command.Parameters.AddWithValue("@Status", (int)conditionalScheduledPayment.Status);
            command.Parameters.AddWithValue("@LastRunDate", (object?)conditionalScheduledPayment.LastRunDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@LastRunResult", (object?)conditionalScheduledPayment.LastRunResult ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", conditionalScheduledPayment.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)conditionalScheduledPayment.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", conditionalScheduledPayment.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedInvestmentFundsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (InvestmentFund investmentFund in SeedData.CreateInvestmentFunds())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.InvestmentFunds) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.InvestmentFunds WHERE Id = @Id) " +
                "INSERT INTO dbo.InvestmentFunds (Id, FundCode, Name, RiskLevel, UnitPrice, Currency, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @FundCode, @Name, @RiskLevel, @UnitPrice, @Currency, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", investmentFund.Id);
            command.Parameters.AddWithValue("@FundCode", investmentFund.FundCode);
            command.Parameters.AddWithValue("@Name", investmentFund.Name);
            command.Parameters.AddWithValue("@RiskLevel", (int)investmentFund.RiskLevel);
            command.Parameters.AddWithValue("@UnitPrice", investmentFund.UnitPrice);
            command.Parameters.AddWithValue("@Currency", investmentFund.Currency);
            command.Parameters.AddWithValue("@Status", (int)investmentFund.Status);
            command.Parameters.AddWithValue("@CreatedAt", investmentFund.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)investmentFund.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", investmentFund.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedFundHoldingsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (FundHolding fundHolding in SeedData.CreateFundHoldings())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.FundHoldings) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.FundHoldings WHERE Id = @Id) " +
                "INSERT INTO dbo.FundHoldings (Id, CustomerId, FundId, Units, AverageCost, CurrentValue, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @FundId, @Units, @AverageCost, @CurrentValue, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", fundHolding.Id);
            command.Parameters.AddWithValue("@CustomerId", fundHolding.CustomerId);
            command.Parameters.AddWithValue("@FundId", fundHolding.FundId);
            command.Parameters.AddWithValue("@Units", fundHolding.Units);
            command.Parameters.AddWithValue("@AverageCost", fundHolding.AverageCost);
            command.Parameters.AddWithValue("@CurrentValue", fundHolding.CurrentValue);
            command.Parameters.AddWithValue("@CreatedAt", fundHolding.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)fundHolding.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", fundHolding.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedFundTransactionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (FundTransaction fundTransaction in SeedData.CreateFundTransactions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.FundTransactions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.FundTransactions WHERE Id = @Id) " +
                "INSERT INTO dbo.FundTransactions (Id, FundHoldingId, CustomerId, FundId, Type, Units, UnitPrice, Amount, TransactionDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @FundHoldingId, @CustomerId, @FundId, @Type, @Units, @UnitPrice, @Amount, @TransactionDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", fundTransaction.Id);
            command.Parameters.AddWithValue("@FundHoldingId", fundTransaction.FundHoldingId);
            command.Parameters.AddWithValue("@CustomerId", fundTransaction.CustomerId);
            command.Parameters.AddWithValue("@FundId", fundTransaction.FundId);
            command.Parameters.AddWithValue("@Type", (int)fundTransaction.Type);
            command.Parameters.AddWithValue("@Units", fundTransaction.Units);
            command.Parameters.AddWithValue("@UnitPrice", fundTransaction.UnitPrice);
            command.Parameters.AddWithValue("@Amount", fundTransaction.Amount);
            command.Parameters.AddWithValue("@TransactionDate", fundTransaction.TransactionDate);
            command.Parameters.AddWithValue("@Status", (int)fundTransaction.Status);
            command.Parameters.AddWithValue("@CreatedAt", fundTransaction.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)fundTransaction.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", fundTransaction.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedInsurancePoliciesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (InsurancePolicy insurancePolicy in SeedData.CreateInsurancePolicies())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.InsurancePolicies) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.InsurancePolicies WHERE Id = @Id) " +
                "INSERT INTO dbo.InsurancePolicies (Id, CustomerId, LoanId, PolicyNumber, PolicyType, CoverageAmount, PremiumAmount, PremiumFrequency, StartDate, EndDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @LoanId, @PolicyNumber, @PolicyType, @CoverageAmount, @PremiumAmount, @PremiumFrequency, @StartDate, @EndDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", insurancePolicy.Id);
            command.Parameters.AddWithValue("@CustomerId", insurancePolicy.CustomerId);
            command.Parameters.AddWithValue("@LoanId", (object?)insurancePolicy.LoanId ?? DBNull.Value);
            command.Parameters.AddWithValue("@PolicyNumber", insurancePolicy.PolicyNumber);
            command.Parameters.AddWithValue("@PolicyType", (int)insurancePolicy.PolicyType);
            command.Parameters.AddWithValue("@CoverageAmount", insurancePolicy.CoverageAmount);
            command.Parameters.AddWithValue("@PremiumAmount", insurancePolicy.PremiumAmount);
            command.Parameters.AddWithValue("@PremiumFrequency", (int)insurancePolicy.PremiumFrequency);
            command.Parameters.AddWithValue("@StartDate", insurancePolicy.StartDate);
            command.Parameters.AddWithValue("@EndDate", insurancePolicy.EndDate);
            command.Parameters.AddWithValue("@Status", (int)insurancePolicy.Status);
            command.Parameters.AddWithValue("@CreatedAt", insurancePolicy.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)insurancePolicy.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", insurancePolicy.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedInsurancePremiumsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (InsurancePremium insurancePremium in SeedData.CreateInsurancePremiums())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.InsurancePremiums) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.InsurancePremiums WHERE Id = @Id) " +
                "INSERT INTO dbo.InsurancePremiums (Id, PolicyId, DueDate, Amount, PaidDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @PolicyId, @DueDate, @Amount, @PaidDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", insurancePremium.Id);
            command.Parameters.AddWithValue("@PolicyId", insurancePremium.PolicyId);
            command.Parameters.AddWithValue("@DueDate", insurancePremium.DueDate);
            command.Parameters.AddWithValue("@Amount", insurancePremium.Amount);
            command.Parameters.AddWithValue("@PaidDate", (object?)insurancePremium.PaidDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@Status", (int)insurancePremium.Status);
            command.Parameters.AddWithValue("@CreatedAt", insurancePremium.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)insurancePremium.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", insurancePremium.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedInsuranceClaimsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (InsuranceClaim insuranceClaim in SeedData.CreateInsuranceClaims())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.InsuranceClaims) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.InsuranceClaims WHERE Id = @Id) " +
                "INSERT INTO dbo.InsuranceClaims (Id, PolicyId, ClaimNumber, ClaimAmount, ClaimDate, Description, Status, DecidedDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @PolicyId, @ClaimNumber, @ClaimAmount, @ClaimDate, @Description, @Status, @DecidedDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", insuranceClaim.Id);
            command.Parameters.AddWithValue("@PolicyId", insuranceClaim.PolicyId);
            command.Parameters.AddWithValue("@ClaimNumber", insuranceClaim.ClaimNumber);
            command.Parameters.AddWithValue("@ClaimAmount", insuranceClaim.ClaimAmount);
            command.Parameters.AddWithValue("@ClaimDate", insuranceClaim.ClaimDate);
            command.Parameters.AddWithValue("@Description", insuranceClaim.Description);
            command.Parameters.AddWithValue("@Status", (int)insuranceClaim.Status);
            command.Parameters.AddWithValue("@DecidedDate", (object?)insuranceClaim.DecidedDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", insuranceClaim.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)insuranceClaim.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", insuranceClaim.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task EnsureInsuranceClaimSequenceAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlCommand command = new(
            "IF NOT EXISTS (SELECT 1 FROM sys.sequences WHERE name = N'InsuranceClaimSeq' AND schema_id = SCHEMA_ID(N'dbo')) " +
            "BEGIN " +
            "DECLARE @NextClaimNumber INT = (SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(ClaimNumber, 5, 10) AS INT)), 0) + 1 FROM dbo.InsuranceClaims); " +
            "DECLARE @CreateSequenceSql NVARCHAR(MAX) = N'CREATE SEQUENCE dbo.InsuranceClaimSeq AS INT START WITH ' + CAST(@NextClaimNumber AS NVARCHAR(10)) + N' INCREMENT BY 1;'; " +
            "EXEC sp_executesql @CreateSequenceSql; " +
            "END;", connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task SeedInstantPaymentsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (InstantPayment instantPayment in SeedData.CreateInstantPayments())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.InstantPayments) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.InstantPayments WHERE Id = @Id) " +
                "INSERT INTO dbo.InstantPayments (Id, FromAccountId, ToAccountId, Amount, Fee, Reference, Status, PaymentDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @FromAccountId, @ToAccountId, @Amount, @Fee, @Reference, @Status, @PaymentDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", instantPayment.Id);
            command.Parameters.AddWithValue("@FromAccountId", instantPayment.FromAccountId);
            command.Parameters.AddWithValue("@ToAccountId", instantPayment.ToAccountId);
            command.Parameters.AddWithValue("@Amount", instantPayment.Amount);
            command.Parameters.AddWithValue("@Fee", instantPayment.Fee);
            command.Parameters.AddWithValue("@Reference", instantPayment.Reference);
            command.Parameters.AddWithValue("@Status", (int)instantPayment.Status);
            command.Parameters.AddWithValue("@PaymentDate", instantPayment.PaymentDate);
            command.Parameters.AddWithValue("@CreatedAt", instantPayment.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)instantPayment.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", instantPayment.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedPaymentLinksAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (PaymentLink paymentLink in SeedData.CreatePaymentLinks())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.PaymentLinks) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.PaymentLinks WHERE Id = @Id) " +
                "INSERT INTO dbo.PaymentLinks (Id, AccountId, Amount, Title, LinkCode, ExpiryDate, Status, PaidDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @Amount, @Title, @LinkCode, @ExpiryDate, @Status, @PaidDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", paymentLink.Id);
            command.Parameters.AddWithValue("@AccountId", paymentLink.AccountId);
            command.Parameters.AddWithValue("@Amount", paymentLink.Amount);
            command.Parameters.AddWithValue("@Title", paymentLink.Title);
            command.Parameters.AddWithValue("@LinkCode", paymentLink.LinkCode);
            command.Parameters.AddWithValue("@ExpiryDate", paymentLink.ExpiryDate);
            command.Parameters.AddWithValue("@Status", (int)paymentLink.Status);
            command.Parameters.AddWithValue("@PaidDate", (object?)paymentLink.PaidDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", paymentLink.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)paymentLink.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", paymentLink.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedMerchantDebitMandatesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (MerchantDebitMandate merchantDebitMandate in SeedData.CreateMerchantDebitMandates())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.MerchantDebitMandates) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.MerchantDebitMandates WHERE Id = @Id) " +
                "INSERT INTO dbo.MerchantDebitMandates (Id, CustomerId, AccountId, MerchantName, MaxAmount, Frequency, NextDebitDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @AccountId, @MerchantName, @MaxAmount, @Frequency, @NextDebitDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", merchantDebitMandate.Id);
            command.Parameters.AddWithValue("@CustomerId", merchantDebitMandate.CustomerId);
            command.Parameters.AddWithValue("@AccountId", merchantDebitMandate.AccountId);
            command.Parameters.AddWithValue("@MerchantName", merchantDebitMandate.MerchantName);
            command.Parameters.AddWithValue("@MaxAmount", merchantDebitMandate.MaxAmount);
            command.Parameters.AddWithValue("@Frequency", merchantDebitMandate.Frequency);
            command.Parameters.AddWithValue("@NextDebitDate", merchantDebitMandate.NextDebitDate);
            command.Parameters.AddWithValue("@Status", (int)merchantDebitMandate.Status);
            command.Parameters.AddWithValue("@CreatedAt", merchantDebitMandate.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)merchantDebitMandate.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", merchantDebitMandate.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedBulkPayrollBatchesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (BulkPayrollBatch bulkPayrollBatch in SeedData.CreateBulkPayrollBatches())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.BulkPayrollBatches) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.BulkPayrollBatches WHERE Id = @Id) " +
                "INSERT INTO dbo.BulkPayrollBatches (Id, BranchId, CompanyName, TotalAmount, EmployeeCount, PayDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BranchId, @CompanyName, @TotalAmount, @EmployeeCount, @PayDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", bulkPayrollBatch.Id);
            command.Parameters.AddWithValue("@BranchId", bulkPayrollBatch.BranchId);
            command.Parameters.AddWithValue("@CompanyName", bulkPayrollBatch.CompanyName);
            command.Parameters.AddWithValue("@TotalAmount", bulkPayrollBatch.TotalAmount);
            command.Parameters.AddWithValue("@EmployeeCount", bulkPayrollBatch.EmployeeCount);
            command.Parameters.AddWithValue("@PayDate", bulkPayrollBatch.PayDate);
            command.Parameters.AddWithValue("@Status", (int)bulkPayrollBatch.Status);
            command.Parameters.AddWithValue("@CreatedAt", bulkPayrollBatch.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)bulkPayrollBatch.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", bulkPayrollBatch.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedBulkPayrollItemsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (BulkPayrollItem bulkPayrollItem in SeedData.CreateBulkPayrollItems())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.BulkPayrollItems) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.BulkPayrollItems WHERE Id = @Id) " +
                "INSERT INTO dbo.BulkPayrollItems (Id, BatchId, EmployeeId, AccountId, Amount, Status, FailureReason, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BatchId, @EmployeeId, @AccountId, @Amount, @Status, @FailureReason, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", bulkPayrollItem.Id);
            command.Parameters.AddWithValue("@BatchId", bulkPayrollItem.BatchId);
            command.Parameters.AddWithValue("@EmployeeId", (object?)bulkPayrollItem.EmployeeId ?? DBNull.Value);
            command.Parameters.AddWithValue("@AccountId", bulkPayrollItem.AccountId);
            command.Parameters.AddWithValue("@Amount", bulkPayrollItem.Amount);
            command.Parameters.AddWithValue("@Status", (int)bulkPayrollItem.Status);
            command.Parameters.AddWithValue("@FailureReason", (object?)bulkPayrollItem.FailureReason ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", bulkPayrollItem.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)bulkPayrollItem.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", bulkPayrollItem.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedTransferTrackingEventsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (TransferTrackingEvent transferTrackingEvent in SeedData.CreateTransferTrackingEvents())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.TransferTrackingEvents) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.TransferTrackingEvents WHERE Id = @Id) " +
                "INSERT INTO dbo.TransferTrackingEvents (Id, InternationalTransferId, EventStatus, Location, EventDate, Notes, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @InternationalTransferId, @EventStatus, @Location, @EventDate, @Notes, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", transferTrackingEvent.Id);
            command.Parameters.AddWithValue("@InternationalTransferId", transferTrackingEvent.InternationalTransferId);
            command.Parameters.AddWithValue("@EventStatus", (int)transferTrackingEvent.EventStatus);
            command.Parameters.AddWithValue("@Location", transferTrackingEvent.Location);
            command.Parameters.AddWithValue("@EventDate", transferTrackingEvent.EventDate);
            command.Parameters.AddWithValue("@Notes", (object?)transferTrackingEvent.Notes ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", transferTrackingEvent.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)transferTrackingEvent.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", transferTrackingEvent.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedEWalletsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (EWallet eWallet in SeedData.CreateEWallets())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.EWallets) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.EWallets WHERE Id = @Id) " +
                "INSERT INTO dbo.EWallets (Id, CustomerId, WalletNumber, Balance, DailyLimit, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @WalletNumber, @Balance, @DailyLimit, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", eWallet.Id);
            command.Parameters.AddWithValue("@CustomerId", eWallet.CustomerId);
            command.Parameters.AddWithValue("@WalletNumber", eWallet.WalletNumber);
            command.Parameters.AddWithValue("@Balance", eWallet.Balance.Amount);
            command.Parameters.AddWithValue("@DailyLimit", eWallet.DailyLimit);
            command.Parameters.AddWithValue("@Status", (int)eWallet.Status);
            command.Parameters.AddWithValue("@CreatedAt", eWallet.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)eWallet.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", eWallet.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedEWalletTransactionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (EWalletTransaction eWalletTransaction in SeedData.CreateEWalletTransactions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.EWalletTransactions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.EWalletTransactions WHERE Id = @Id) " +
                "INSERT INTO dbo.EWalletTransactions (Id, WalletId, Type, Amount, BalanceAfter, Description, TransactionDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @WalletId, @Type, @Amount, @BalanceAfter, @Description, @TransactionDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", eWalletTransaction.Id);
            command.Parameters.AddWithValue("@WalletId", eWalletTransaction.WalletId);
            command.Parameters.AddWithValue("@Type", (int)eWalletTransaction.Type);
            command.Parameters.AddWithValue("@Amount", eWalletTransaction.Amount);
            command.Parameters.AddWithValue("@BalanceAfter", eWalletTransaction.BalanceAfter);
            command.Parameters.AddWithValue("@Description", eWalletTransaction.Description);
            command.Parameters.AddWithValue("@TransactionDate", eWalletTransaction.TransactionDate);
            command.Parameters.AddWithValue("@CreatedAt", eWalletTransaction.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)eWalletTransaction.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", eWalletTransaction.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedCardlessWithdrawalsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (CardlessWithdrawal cardlessWithdrawal in SeedData.CreateCardlessWithdrawals())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.CardlessWithdrawals) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.CardlessWithdrawals WHERE Id = @Id) " +
                "INSERT INTO dbo.CardlessWithdrawals (Id, AccountId, AtmId, Code, Amount, ExpiryDate, Status, WithdrawnDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AccountId, @AtmId, @Code, @Amount, @ExpiryDate, @Status, @WithdrawnDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", cardlessWithdrawal.Id);
            command.Parameters.AddWithValue("@AccountId", cardlessWithdrawal.AccountId);
            command.Parameters.AddWithValue("@AtmId", (object?)cardlessWithdrawal.AtmId ?? DBNull.Value);
            command.Parameters.AddWithValue("@Code", cardlessWithdrawal.Code);
            command.Parameters.AddWithValue("@Amount", cardlessWithdrawal.Amount);
            command.Parameters.AddWithValue("@ExpiryDate", cardlessWithdrawal.ExpiryDate);
            command.Parameters.AddWithValue("@Status", (int)cardlessWithdrawal.Status);
            command.Parameters.AddWithValue("@WithdrawnDate", (object?)cardlessWithdrawal.WithdrawnDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", cardlessWithdrawal.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)cardlessWithdrawal.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", cardlessWithdrawal.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedOtpCodesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (OtpCode otpCode in SeedData.CreateOtpCodes())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.OtpCodes) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.OtpCodes WHERE Id = @Id) " +
                "INSERT INTO dbo.OtpCodes (Id, AppUserId, Code, Purpose, ExpiryDate, IsUsed, Attempts, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AppUserId, @Code, @Purpose, @ExpiryDate, @IsUsed, @Attempts, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", otpCode.Id);
            command.Parameters.AddWithValue("@AppUserId", otpCode.AppUserId);
            command.Parameters.AddWithValue("@Code", otpCode.Code);
            command.Parameters.AddWithValue("@Purpose", otpCode.Purpose);
            command.Parameters.AddWithValue("@ExpiryDate", otpCode.ExpiryDate);
            command.Parameters.AddWithValue("@IsUsed", otpCode.IsUsed);
            command.Parameters.AddWithValue("@Attempts", otpCode.Attempts);
            command.Parameters.AddWithValue("@CreatedAt", otpCode.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)otpCode.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", otpCode.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedTrustedDevicesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (TrustedDevice trustedDevice in SeedData.CreateTrustedDevices())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.TrustedDevices) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.TrustedDevices WHERE Id = @Id) " +
                "INSERT INTO dbo.TrustedDevices (Id, AppUserId, DeviceName, DeviceFingerprint, LastUsedAt, IsTrusted, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AppUserId, @DeviceName, @DeviceFingerprint, @LastUsedAt, @IsTrusted, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", trustedDevice.Id);
            command.Parameters.AddWithValue("@AppUserId", trustedDevice.AppUserId);
            command.Parameters.AddWithValue("@DeviceName", trustedDevice.DeviceName);
            command.Parameters.AddWithValue("@DeviceFingerprint", trustedDevice.DeviceFingerprint);
            command.Parameters.AddWithValue("@LastUsedAt", trustedDevice.LastUsedAt);
            command.Parameters.AddWithValue("@IsTrusted", trustedDevice.IsTrusted);
            command.Parameters.AddWithValue("@CreatedAt", trustedDevice.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)trustedDevice.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", trustedDevice.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedFraudRulesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (FraudRule fraudRule in SeedData.CreateFraudRules())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.FraudRules) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.FraudRules WHERE Id = @Id) " +
                "INSERT INTO dbo.FraudRules (Id, RuleCode, Name, RuleType, ThresholdValue, RiskScore, IsActive, Action, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @RuleCode, @Name, @RuleType, @ThresholdValue, @RiskScore, @IsActive, @Action, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", fraudRule.Id);
            command.Parameters.AddWithValue("@RuleCode", fraudRule.RuleCode);
            command.Parameters.AddWithValue("@Name", fraudRule.Name);
            command.Parameters.AddWithValue("@RuleType", (int)fraudRule.RuleType);
            command.Parameters.AddWithValue("@ThresholdValue", fraudRule.ThresholdValue);
            command.Parameters.AddWithValue("@RiskScore", fraudRule.RiskScore);
            command.Parameters.AddWithValue("@IsActive", fraudRule.IsActive);
            command.Parameters.AddWithValue("@Action", (int)fraudRule.Action);
            command.Parameters.AddWithValue("@CreatedAt", fraudRule.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)fraudRule.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", fraudRule.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedFraudRuleEvaluationsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (FraudRuleEvaluation fraudRuleEvaluation in SeedData.CreateFraudRuleEvaluations())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.FraudRuleEvaluations) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.FraudRuleEvaluations WHERE Id = @Id) " +
                "INSERT INTO dbo.FraudRuleEvaluations (Id, FraudRuleId, AccountId, TransactionId, Score, Triggered, EvaluatedAt, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @FraudRuleId, @AccountId, @TransactionId, @Score, @Triggered, @EvaluatedAt, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", fraudRuleEvaluation.Id);
            command.Parameters.AddWithValue("@FraudRuleId", fraudRuleEvaluation.FraudRuleId);
            command.Parameters.AddWithValue("@AccountId", (object?)fraudRuleEvaluation.AccountId ?? DBNull.Value);
            command.Parameters.AddWithValue("@TransactionId", (object?)fraudRuleEvaluation.TransactionId ?? DBNull.Value);
            command.Parameters.AddWithValue("@Score", fraudRuleEvaluation.Score);
            command.Parameters.AddWithValue("@Triggered", fraudRuleEvaluation.Triggered);
            command.Parameters.AddWithValue("@EvaluatedAt", fraudRuleEvaluation.EvaluatedAt);
            command.Parameters.AddWithValue("@CreatedAt", fraudRuleEvaluation.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)fraudRuleEvaluation.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", fraudRuleEvaluation.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedAmlAlertsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (AmlAlert amlAlert in SeedData.CreateAmlAlerts())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.AmlAlerts) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.AmlAlerts WHERE Id = @Id) " +
                "INSERT INTO dbo.AmlAlerts (Id, CustomerId, AccountId, Amount, Reason, RiskLevel, Status, DetectedDate, ReviewedDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @AccountId, @Amount, @Reason, @RiskLevel, @Status, @DetectedDate, @ReviewedDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", amlAlert.Id);
            command.Parameters.AddWithValue("@CustomerId", amlAlert.CustomerId);
            command.Parameters.AddWithValue("@AccountId", (object?)amlAlert.AccountId ?? DBNull.Value);
            command.Parameters.AddWithValue("@Amount", amlAlert.Amount);
            command.Parameters.AddWithValue("@Reason", amlAlert.Reason);
            command.Parameters.AddWithValue("@RiskLevel", (int)amlAlert.RiskLevel);
            command.Parameters.AddWithValue("@Status", (int)amlAlert.Status);
            command.Parameters.AddWithValue("@DetectedDate", amlAlert.DetectedDate);
            command.Parameters.AddWithValue("@ReviewedDate", (object?)amlAlert.ReviewedDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", amlAlert.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)amlAlert.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", amlAlert.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedAmlReportsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (AmlReport amlReport in SeedData.CreateAmlReports())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.AmlReports) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.AmlReports WHERE Id = @Id) " +
                "INSERT INTO dbo.AmlReports (Id, ReportPeriod, TotalAlerts, ReportedAmount, GeneratedDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @ReportPeriod, @TotalAlerts, @ReportedAmount, @GeneratedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", amlReport.Id);
            command.Parameters.AddWithValue("@ReportPeriod", amlReport.ReportPeriod);
            command.Parameters.AddWithValue("@TotalAlerts", amlReport.TotalAlerts);
            command.Parameters.AddWithValue("@ReportedAmount", amlReport.ReportedAmount);
            command.Parameters.AddWithValue("@GeneratedDate", amlReport.GeneratedDate);
            command.Parameters.AddWithValue("@Status", amlReport.Status);
            command.Parameters.AddWithValue("@CreatedAt", amlReport.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)amlReport.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", amlReport.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedRiskProfilesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (RiskProfile riskProfile in SeedData.CreateRiskProfiles())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.RiskProfiles) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.RiskProfiles WHERE Id = @Id) " +
                "INSERT INTO dbo.RiskProfiles (Id, CustomerId, RiskLevel, DailyWithdrawalLimit, DailyTransferLimit, Score, ReviewDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @RiskLevel, @DailyWithdrawalLimit, @DailyTransferLimit, @Score, @ReviewDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", riskProfile.Id);
            command.Parameters.AddWithValue("@CustomerId", riskProfile.CustomerId);
            command.Parameters.AddWithValue("@RiskLevel", (int)riskProfile.RiskLevel);
            command.Parameters.AddWithValue("@DailyWithdrawalLimit", riskProfile.DailyWithdrawalLimit);
            command.Parameters.AddWithValue("@DailyTransferLimit", riskProfile.DailyTransferLimit);
            command.Parameters.AddWithValue("@Score", riskProfile.Score);
            command.Parameters.AddWithValue("@ReviewDate", riskProfile.ReviewDate);
            command.Parameters.AddWithValue("@CreatedAt", riskProfile.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)riskProfile.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", riskProfile.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedLoginAlertsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (LoginAlert loginAlert in SeedData.CreateLoginAlerts())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.LoginAlerts) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.LoginAlerts WHERE Id = @Id) " +
                "INSERT INTO dbo.LoginAlerts (Id, AppUserId, DeviceName, LoginAt, IpAddress, WasSuccessful, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AppUserId, @DeviceName, @LoginAt, @IpAddress, @WasSuccessful, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", loginAlert.Id);
            command.Parameters.AddWithValue("@AppUserId", loginAlert.AppUserId);
            command.Parameters.AddWithValue("@DeviceName", loginAlert.DeviceName);
            command.Parameters.AddWithValue("@LoginAt", loginAlert.LoginAt);
            command.Parameters.AddWithValue("@IpAddress", loginAlert.IpAddress);
            command.Parameters.AddWithValue("@WasSuccessful", loginAlert.WasSuccessful);
            command.Parameters.AddWithValue("@Status", (int)loginAlert.Status);
            command.Parameters.AddWithValue("@CreatedAt", loginAlert.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)loginAlert.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", loginAlert.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedNotificationPreferencesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (NotificationPreference notificationPreference in SeedData.CreateNotificationPreferences())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.NotificationPreferences) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.NotificationPreferences WHERE Id = @Id) " +
                "INSERT INTO dbo.NotificationPreferences (Id, AppUserId, EventType, ChannelSms, ChannelEmail, ChannelPush, IsEnabled, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @AppUserId, @EventType, @ChannelSms, @ChannelEmail, @ChannelPush, @IsEnabled, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", notificationPreference.Id);
            command.Parameters.AddWithValue("@AppUserId", notificationPreference.AppUserId);
            command.Parameters.AddWithValue("@EventType", notificationPreference.EventType);
            command.Parameters.AddWithValue("@ChannelSms", notificationPreference.ChannelSms);
            command.Parameters.AddWithValue("@ChannelEmail", notificationPreference.ChannelEmail);
            command.Parameters.AddWithValue("@ChannelPush", notificationPreference.ChannelPush);
            command.Parameters.AddWithValue("@IsEnabled", notificationPreference.IsEnabled);
            command.Parameters.AddWithValue("@CreatedAt", notificationPreference.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)notificationPreference.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", notificationPreference.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedSupportTicketsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (SupportTicket supportTicket in SeedData.CreateSupportTickets())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.SupportTickets) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.SupportTickets WHERE Id = @Id) " +
                "INSERT INTO dbo.SupportTickets (Id, CustomerId, Subject, Category, Priority, Status, AssignedTo, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @Subject, @Category, @Priority, @Status, @AssignedTo, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", supportTicket.Id);
            command.Parameters.AddWithValue("@CustomerId", supportTicket.CustomerId);
            command.Parameters.AddWithValue("@Subject", supportTicket.Subject);
            command.Parameters.AddWithValue("@Category", (int)supportTicket.Category);
            command.Parameters.AddWithValue("@Priority", (int)supportTicket.Priority);
            command.Parameters.AddWithValue("@Status", (int)supportTicket.Status);
            command.Parameters.AddWithValue("@AssignedTo", (object?)supportTicket.AssignedTo ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", supportTicket.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)supportTicket.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", supportTicket.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedSupportTicketMessagesAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (SupportTicketMessage supportTicketMessage in SeedData.CreateSupportTicketMessages())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.SupportTicketMessages) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.SupportTicketMessages WHERE Id = @Id) " +
                "INSERT INTO dbo.SupportTicketMessages (Id, TicketId, SenderName, MessageText, SentAt, IsStaff, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @TicketId, @SenderName, @MessageText, @SentAt, @IsStaff, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", supportTicketMessage.Id);
            command.Parameters.AddWithValue("@TicketId", supportTicketMessage.TicketId);
            command.Parameters.AddWithValue("@SenderName", supportTicketMessage.SenderName);
            command.Parameters.AddWithValue("@MessageText", supportTicketMessage.MessageText);
            command.Parameters.AddWithValue("@SentAt", supportTicketMessage.SentAt);
            command.Parameters.AddWithValue("@IsStaff", supportTicketMessage.IsStaff);
            command.Parameters.AddWithValue("@CreatedAt", supportTicketMessage.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)supportTicketMessage.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", supportTicketMessage.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedSmartAlertsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (SmartAlert smartAlert in SeedData.CreateSmartAlerts())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.SmartAlerts) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.SmartAlerts WHERE Id = @Id) " +
                "INSERT INTO dbo.SmartAlerts (Id, CustomerId, AccountId, AlertType, Message, TriggerValue, IsRead, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @AccountId, @AlertType, @Message, @TriggerValue, @IsRead, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", smartAlert.Id);
            command.Parameters.AddWithValue("@CustomerId", smartAlert.CustomerId);
            command.Parameters.AddWithValue("@AccountId", (object?)smartAlert.AccountId ?? DBNull.Value);
            command.Parameters.AddWithValue("@AlertType", (int)smartAlert.AlertType);
            command.Parameters.AddWithValue("@Message", smartAlert.Message);
            command.Parameters.AddWithValue("@TriggerValue", smartAlert.TriggerValue);
            command.Parameters.AddWithValue("@IsRead", smartAlert.IsRead);
            command.Parameters.AddWithValue("@CreatedAt", smartAlert.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)smartAlert.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", smartAlert.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedFinancialStatementsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (FinancialStatement financialStatement in SeedData.CreateFinancialStatements())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.FinancialStatements) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.FinancialStatements WHERE Id = @Id) " +
                "INSERT INTO dbo.FinancialStatements (Id, StatementType, Period, TotalIncome, TotalExpenses, NetResult, GeneratedDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @StatementType, @Period, @TotalIncome, @TotalExpenses, @NetResult, @GeneratedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", financialStatement.Id);
            command.Parameters.AddWithValue("@StatementType", (int)financialStatement.StatementType);
            command.Parameters.AddWithValue("@Period", financialStatement.Period);
            command.Parameters.AddWithValue("@TotalIncome", financialStatement.TotalIncome);
            command.Parameters.AddWithValue("@TotalExpenses", financialStatement.TotalExpenses);
            command.Parameters.AddWithValue("@NetResult", financialStatement.NetResult);
            command.Parameters.AddWithValue("@GeneratedDate", financialStatement.GeneratedDate);
            command.Parameters.AddWithValue("@Status", (int)financialStatement.Status);
            command.Parameters.AddWithValue("@CreatedAt", financialStatement.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)financialStatement.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", financialStatement.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedCustomerAnalyticsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (CustomerAnalytics customerAnalytics in SeedData.CreateCustomerAnalytics())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.CustomerAnalytics) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.CustomerAnalytics WHERE Id = @Id) " +
                "INSERT INTO dbo.CustomerAnalytics (Id, CustomerId, ActivityScore, ProfitabilityScore, ChurnRisk, TotalTransactions, TotalVolume, CalculatedDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @CustomerId, @ActivityScore, @ProfitabilityScore, @ChurnRisk, @TotalTransactions, @TotalVolume, @CalculatedDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", customerAnalytics.Id);
            command.Parameters.AddWithValue("@CustomerId", customerAnalytics.CustomerId);
            command.Parameters.AddWithValue("@ActivityScore", customerAnalytics.ActivityScore);
            command.Parameters.AddWithValue("@ProfitabilityScore", customerAnalytics.ProfitabilityScore);
            command.Parameters.AddWithValue("@ChurnRisk", customerAnalytics.ChurnRisk);
            command.Parameters.AddWithValue("@TotalTransactions", customerAnalytics.TotalTransactions);
            command.Parameters.AddWithValue("@TotalVolume", customerAnalytics.TotalVolume);
            command.Parameters.AddWithValue("@CalculatedDate", customerAnalytics.CalculatedDate);
            command.Parameters.AddWithValue("@CreatedAt", customerAnalytics.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)customerAnalytics.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", customerAnalytics.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedLiquidityForecastsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (LiquidityForecast liquidityForecast in SeedData.CreateLiquidityForecasts())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.LiquidityForecasts) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.LiquidityForecasts WHERE Id = @Id) " +
                "INSERT INTO dbo.LiquidityForecasts (Id, BranchId, ForecastDate, ExpectedInflows, ExpectedOutflows, NetCash, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BranchId, @ForecastDate, @ExpectedInflows, @ExpectedOutflows, @NetCash, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", liquidityForecast.Id);
            command.Parameters.AddWithValue("@BranchId", (object?)liquidityForecast.BranchId ?? DBNull.Value);
            command.Parameters.AddWithValue("@ForecastDate", liquidityForecast.ForecastDate);
            command.Parameters.AddWithValue("@ExpectedInflows", liquidityForecast.ExpectedInflows);
            command.Parameters.AddWithValue("@ExpectedOutflows", liquidityForecast.ExpectedOutflows);
            command.Parameters.AddWithValue("@NetCash", liquidityForecast.NetCash);
            command.Parameters.AddWithValue("@Status", (int)liquidityForecast.Status);
            command.Parameters.AddWithValue("@CreatedAt", liquidityForecast.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)liquidityForecast.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", liquidityForecast.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedRegulatoryReportsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (RegulatoryReport regulatoryReport in SeedData.CreateRegulatoryReports())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.RegulatoryReports) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.RegulatoryReports WHERE Id = @Id) " +
                "INSERT INTO dbo.RegulatoryReports (Id, ReportCode, ReportName, Period, TotalAmount, RecordCount, GeneratedDate, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @ReportCode, @ReportName, @Period, @TotalAmount, @RecordCount, @GeneratedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", regulatoryReport.Id);
            command.Parameters.AddWithValue("@ReportCode", regulatoryReport.ReportCode);
            command.Parameters.AddWithValue("@ReportName", regulatoryReport.ReportName);
            command.Parameters.AddWithValue("@Period", regulatoryReport.Period);
            command.Parameters.AddWithValue("@TotalAmount", regulatoryReport.TotalAmount);
            command.Parameters.AddWithValue("@RecordCount", regulatoryReport.RecordCount);
            command.Parameters.AddWithValue("@GeneratedDate", regulatoryReport.GeneratedDate);
            command.Parameters.AddWithValue("@Status", (int)regulatoryReport.Status);
            command.Parameters.AddWithValue("@CreatedAt", regulatoryReport.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)regulatoryReport.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", regulatoryReport.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedPermissionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (Permission permission in SeedData.CreatePermissions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.Permissions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Id = @Id) " +
                "INSERT INTO dbo.Permissions (Id, PermissionCode, Name, SectionKey, Description, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @PermissionCode, @Name, @SectionKey, @Description, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", permission.Id);
            command.Parameters.AddWithValue("@PermissionCode", permission.PermissionCode);
            command.Parameters.AddWithValue("@Name", permission.Name);
            command.Parameters.AddWithValue("@SectionKey", permission.SectionKey);
            command.Parameters.AddWithValue("@Description", (object?)permission.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", permission.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)permission.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", permission.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedRolePermissionsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (RolePermission rolePermission in SeedData.CreateRolePermissions())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.RolePermissions) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.RolePermissions WHERE Id = @Id) " +
                "INSERT INTO dbo.RolePermissions (Id, PermissionId, Role, IsGranted, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @PermissionId, @Role, @IsGranted, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", rolePermission.Id);
            command.Parameters.AddWithValue("@PermissionId", rolePermission.PermissionId);
            command.Parameters.AddWithValue("@Role", (int)rolePermission.Role);
            command.Parameters.AddWithValue("@IsGranted", rolePermission.IsGranted);
            command.Parameters.AddWithValue("@CreatedAt", rolePermission.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)rolePermission.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", rolePermission.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedApprovalWorkflowsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (ApprovalWorkflow approvalWorkflow in SeedData.CreateApprovalWorkflows())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.ApprovalWorkflows) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.ApprovalWorkflows WHERE Id = @Id) " +
                "INSERT INTO dbo.ApprovalWorkflows (Id, WorkflowCode, Name, OperationType, RequiredApprovals, IsActive, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @WorkflowCode, @Name, @OperationType, @RequiredApprovals, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", approvalWorkflow.Id);
            command.Parameters.AddWithValue("@WorkflowCode", approvalWorkflow.WorkflowCode);
            command.Parameters.AddWithValue("@Name", approvalWorkflow.Name);
            command.Parameters.AddWithValue("@OperationType", approvalWorkflow.OperationType);
            command.Parameters.AddWithValue("@RequiredApprovals", approvalWorkflow.RequiredApprovals);
            command.Parameters.AddWithValue("@IsActive", approvalWorkflow.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", approvalWorkflow.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)approvalWorkflow.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", approvalWorkflow.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedApprovalRequestsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (ApprovalRequest approvalRequest in SeedData.CreateApprovalRequests())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.ApprovalRequests) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.ApprovalRequests WHERE Id = @Id) " +
                "INSERT INTO dbo.ApprovalRequests (Id, WorkflowId, RequestedBy, OperationType, EntityName, EntityId, Amount, Status, ApprovalsCount, RequestedDate, DecidedDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @WorkflowId, @RequestedBy, @OperationType, @EntityName, @EntityId, @Amount, @Status, @ApprovalsCount, @RequestedDate, @DecidedDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", approvalRequest.Id);
            command.Parameters.AddWithValue("@WorkflowId", approvalRequest.WorkflowId);
            command.Parameters.AddWithValue("@RequestedBy", approvalRequest.RequestedBy);
            command.Parameters.AddWithValue("@OperationType", approvalRequest.OperationType);
            command.Parameters.AddWithValue("@EntityName", approvalRequest.EntityName);
            command.Parameters.AddWithValue("@EntityId", approvalRequest.EntityId);
            command.Parameters.AddWithValue("@Amount", (object?)approvalRequest.Amount ?? DBNull.Value);
            command.Parameters.AddWithValue("@Status", (int)approvalRequest.Status);
            command.Parameters.AddWithValue("@ApprovalsCount", approvalRequest.ApprovalsCount);
            command.Parameters.AddWithValue("@RequestedDate", approvalRequest.RequestedDate);
            command.Parameters.AddWithValue("@DecidedDate", (object?)approvalRequest.DecidedDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", approvalRequest.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)approvalRequest.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", approvalRequest.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedBranchShiftsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (BranchShift branchShift in SeedData.CreateBranchShifts())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.BranchShifts) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.BranchShifts WHERE Id = @Id) " +
                "INSERT INTO dbo.BranchShifts (Id, BranchId, EmployeeId, ShiftDate, ShiftType, StartTime, EndTime, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BranchId, @EmployeeId, @ShiftDate, @ShiftType, @StartTime, @EndTime, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", branchShift.Id);
            command.Parameters.AddWithValue("@BranchId", branchShift.BranchId);
            command.Parameters.AddWithValue("@EmployeeId", branchShift.EmployeeId);
            command.Parameters.AddWithValue("@ShiftDate", branchShift.ShiftDate);
            command.Parameters.AddWithValue("@ShiftType", (int)branchShift.ShiftType);
            command.Parameters.AddWithValue("@StartTime", branchShift.StartTime);
            command.Parameters.AddWithValue("@EndTime", branchShift.EndTime);
            command.Parameters.AddWithValue("@Status", (int)branchShift.Status);
            command.Parameters.AddWithValue("@CreatedAt", branchShift.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)branchShift.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", branchShift.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedBranchCashForecastsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (BranchCashForecast branchCashForecast in SeedData.CreateBranchCashForecasts())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.BranchCashForecasts) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.BranchCashForecasts WHERE Id = @Id) " +
                "INSERT INTO dbo.BranchCashForecasts (Id, BranchId, ForecastDate, ExpectedCashIn, ExpectedCashOut, RequiredCash, Status, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BranchId, @ForecastDate, @ExpectedCashIn, @ExpectedCashOut, @RequiredCash, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", branchCashForecast.Id);
            command.Parameters.AddWithValue("@BranchId", branchCashForecast.BranchId);
            command.Parameters.AddWithValue("@ForecastDate", branchCashForecast.ForecastDate);
            command.Parameters.AddWithValue("@ExpectedCashIn", branchCashForecast.ExpectedCashIn);
            command.Parameters.AddWithValue("@ExpectedCashOut", branchCashForecast.ExpectedCashOut);
            command.Parameters.AddWithValue("@RequiredCash", branchCashForecast.RequiredCash);
            command.Parameters.AddWithValue("@Status", branchCashForecast.Status);
            command.Parameters.AddWithValue("@CreatedAt", branchCashForecast.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)branchCashForecast.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", branchCashForecast.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedComplaintEscalationsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (ComplaintEscalation complaintEscalation in SeedData.CreateComplaintEscalations())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.ComplaintEscalations) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.ComplaintEscalations WHERE Id = @Id) " +
                "INSERT INTO dbo.ComplaintEscalations (Id, ComplaintId, FromLevel, ToLevel, Reason, EscalatedDate, EscalatedBy, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @ComplaintId, @FromLevel, @ToLevel, @Reason, @EscalatedDate, @EscalatedBy, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", complaintEscalation.Id);
            command.Parameters.AddWithValue("@ComplaintId", complaintEscalation.ComplaintId);
            command.Parameters.AddWithValue("@FromLevel", complaintEscalation.FromLevel);
            command.Parameters.AddWithValue("@ToLevel", complaintEscalation.ToLevel);
            command.Parameters.AddWithValue("@Reason", complaintEscalation.Reason);
            command.Parameters.AddWithValue("@EscalatedDate", complaintEscalation.EscalatedDate);
            command.Parameters.AddWithValue("@EscalatedBy", complaintEscalation.EscalatedBy);
            command.Parameters.AddWithValue("@CreatedAt", complaintEscalation.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)complaintEscalation.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", complaintEscalation.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedDocumentExpiryAlertsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (DocumentExpiryAlert documentExpiryAlert in SeedData.CreateDocumentExpiryAlerts())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.DocumentExpiryAlerts) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.DocumentExpiryAlerts WHERE Id = @Id) " +
                "INSERT INTO dbo.DocumentExpiryAlerts (Id, DocumentId, ExpiryDate, AlertDaysBefore, Status, NotifiedDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @DocumentId, @ExpiryDate, @AlertDaysBefore, @Status, @NotifiedDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", documentExpiryAlert.Id);
            command.Parameters.AddWithValue("@DocumentId", documentExpiryAlert.DocumentId);
            command.Parameters.AddWithValue("@ExpiryDate", documentExpiryAlert.ExpiryDate);
            command.Parameters.AddWithValue("@AlertDaysBefore", documentExpiryAlert.AlertDaysBefore);
            command.Parameters.AddWithValue("@Status", (int)documentExpiryAlert.Status);
            command.Parameters.AddWithValue("@NotifiedDate", (object?)documentExpiryAlert.NotifiedDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", documentExpiryAlert.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)documentExpiryAlert.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", documentExpiryAlert.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedEmployeePerformanceReviewsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (EmployeePerformanceReview employeePerformanceReview in SeedData.CreateEmployeePerformanceReviews())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.EmployeePerformanceReviews) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.EmployeePerformanceReviews WHERE Id = @Id) " +
                "INSERT INTO dbo.EmployeePerformanceReviews (Id, EmployeeId, ReviewPeriod, OperationsCompleted, ComplaintsResolved, ErrorsCount, Score, ReviewerName, ReviewDate, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @EmployeeId, @ReviewPeriod, @OperationsCompleted, @ComplaintsResolved, @ErrorsCount, @Score, @ReviewerName, @ReviewDate, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", employeePerformanceReview.Id);
            command.Parameters.AddWithValue("@EmployeeId", employeePerformanceReview.EmployeeId);
            command.Parameters.AddWithValue("@ReviewPeriod", employeePerformanceReview.ReviewPeriod);
            command.Parameters.AddWithValue("@OperationsCompleted", employeePerformanceReview.OperationsCompleted);
            command.Parameters.AddWithValue("@ComplaintsResolved", employeePerformanceReview.ComplaintsResolved);
            command.Parameters.AddWithValue("@ErrorsCount", employeePerformanceReview.ErrorsCount);
            command.Parameters.AddWithValue("@Score", employeePerformanceReview.Score);
            command.Parameters.AddWithValue("@ReviewerName", employeePerformanceReview.ReviewerName);
            command.Parameters.AddWithValue("@ReviewDate", employeePerformanceReview.ReviewDate);
            command.Parameters.AddWithValue("@CreatedAt", employeePerformanceReview.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)employeePerformanceReview.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", employeePerformanceReview.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedBackupJobsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (BackupJob backupJob in SeedData.CreateBackupJobs())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.BackupJobs) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.BackupJobs WHERE Id = @Id) " +
                "INSERT INTO dbo.BackupJobs (Id, JobName, DatabaseName, Schedule, LastRunDate, IsActive, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @JobName, @DatabaseName, @Schedule, @LastRunDate, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", backupJob.Id);
            command.Parameters.AddWithValue("@JobName", backupJob.JobName);
            command.Parameters.AddWithValue("@DatabaseName", backupJob.DatabaseName);
            command.Parameters.AddWithValue("@Schedule", backupJob.Schedule);
            command.Parameters.AddWithValue("@LastRunDate", (object?)backupJob.LastRunDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsActive", backupJob.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", backupJob.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)backupJob.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", backupJob.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedBackupHistoryAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (BackupHistory backupHistory in SeedData.CreateBackupHistory())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.BackupHistory) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.BackupHistory WHERE Id = @Id) " +
                "INSERT INTO dbo.BackupHistory (Id, BackupJobId, BackupFile, SizeBytes, Status, StartedAt, FinishedAt, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @BackupJobId, @BackupFile, @SizeBytes, @Status, @StartedAt, @FinishedAt, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", backupHistory.Id);
            command.Parameters.AddWithValue("@BackupJobId", backupHistory.BackupJobId);
            command.Parameters.AddWithValue("@BackupFile", backupHistory.BackupFile);
            command.Parameters.AddWithValue("@SizeBytes", backupHistory.SizeBytes);
            command.Parameters.AddWithValue("@Status", (int)backupHistory.Status);
            command.Parameters.AddWithValue("@StartedAt", backupHistory.StartedAt);
            command.Parameters.AddWithValue("@FinishedAt", (object?)backupHistory.FinishedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", backupHistory.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)backupHistory.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", backupHistory.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedSystemLogsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (SystemLog systemLog in SeedData.CreateSystemLogs())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.SystemLogs) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.SystemLogs WHERE Id = @Id) " +
                "INSERT INTO dbo.SystemLogs (Id, LogLevel, Source, Message, LoggedAt, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @LogLevel, @Source, @Message, @LoggedAt, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", systemLog.Id);
            command.Parameters.AddWithValue("@LogLevel", (int)systemLog.LogLevel);
            command.Parameters.AddWithValue("@Source", systemLog.Source);
            command.Parameters.AddWithValue("@Message", systemLog.Message);
            command.Parameters.AddWithValue("@LoggedAt", systemLog.LoggedAt);
            command.Parameters.AddWithValue("@CreatedAt", systemLog.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)systemLog.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", systemLog.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private async Task SeedPerformanceMetricsAsync(CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        foreach (PerformanceMetric performanceMetric in SeedData.CreatePerformanceMetrics())
        {
            await using SqlCommand command = new(
                "IF (SELECT COUNT(*) FROM dbo.PerformanceMetrics) < 100 AND NOT EXISTS (SELECT 1 FROM dbo.PerformanceMetrics WHERE Id = @Id) " +
                "INSERT INTO dbo.PerformanceMetrics (Id, OperationName, DurationMs, ExecutedAt, WasSlow, CreatedAt, UpdatedAt, IsDeleted) " +
                "VALUES (@Id, @OperationName, @DurationMs, @ExecutedAt, @WasSlow, @CreatedAt, @UpdatedAt, @IsDeleted);", connection);
            command.Parameters.AddWithValue("@Id", performanceMetric.Id);
            command.Parameters.AddWithValue("@OperationName", performanceMetric.OperationName);
            command.Parameters.AddWithValue("@DurationMs", performanceMetric.DurationMs);
            command.Parameters.AddWithValue("@ExecutedAt", performanceMetric.ExecutedAt);
            command.Parameters.AddWithValue("@WasSlow", performanceMetric.WasSlow);
            command.Parameters.AddWithValue("@CreatedAt", performanceMetric.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)performanceMetric.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", performanceMetric.IsDeleted);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
    private const string CreateTablesScript = """
        IF OBJECT_ID(N'dbo.Branches', N'U') IS NULL
        CREATE TABLE dbo.Branches (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            BranchCode NVARCHAR(10) NOT NULL,
            Name NVARCHAR(200) NOT NULL,
            City NVARCHAR(100) NOT NULL,
            Address NVARCHAR(500) NOT NULL,
            Phone NVARCHAR(20) NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.Employees', N'U') IS NULL
        CREATE TABLE dbo.Employees (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            BranchId UNIQUEIDENTIFIER NOT NULL,
            FullName NVARCHAR(200) NOT NULL,
            JobTitle INT NOT NULL DEFAULT 0,
            Salary DECIMAL(18,2) NOT NULL DEFAULT 0,
            HireDate DATE NOT NULL,
            Mobile NVARCHAR(20) NOT NULL,
            Email NVARCHAR(200) NOT NULL,
            IsActive BIT NOT NULL DEFAULT 1,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Employees_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (Id)
        );
        IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
        CREATE TABLE dbo.Customers (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerType INT NOT NULL DEFAULT 0,
            FullName NVARCHAR(200) NOT NULL,
            NationalId NVARCHAR(20) NOT NULL,
            Mobile NVARCHAR(20) NOT NULL,
            Email NVARCHAR(200) NULL,
            Address NVARCHAR(500) NOT NULL,
            DateOfBirth DATE NULL,
            KYCStatus INT NOT NULL DEFAULT 0,
            IsActive BIT NOT NULL DEFAULT 1,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Customers_NationalId' AND object_id = OBJECT_ID(N'dbo.Customers'))
        CREATE UNIQUE INDEX UX_Customers_NationalId ON dbo.Customers (NationalId);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Customers_Mobile' AND object_id = OBJECT_ID(N'dbo.Customers'))
        CREATE UNIQUE INDEX UX_Customers_Mobile ON dbo.Customers (Mobile);
        IF OBJECT_ID(N'dbo.Accounts', N'U') IS NULL
        CREATE TABLE dbo.Accounts (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            BranchId UNIQUEIDENTIFIER NOT NULL,
            AccountNumber NVARCHAR(20) NOT NULL,
            AccountType INT NOT NULL DEFAULT 0,
            Currency NVARCHAR(3) NOT NULL DEFAULT 'EGP',
            Balance DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            OpenedDate DATE NOT NULL,
            InterestRate DECIMAL(5,2) NOT NULL DEFAULT 0,
            OverdraftLimit DECIMAL(18,2) NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Accounts_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_Accounts_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (Id)
        );
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Accounts_Number' AND object_id = OBJECT_ID(N'dbo.Accounts'))
        CREATE UNIQUE INDEX UX_Accounts_Number ON dbo.Accounts (AccountNumber);
        IF OBJECT_ID(N'dbo.Transactions', N'U') IS NULL
        CREATE TABLE dbo.Transactions (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            TransactionType INT NOT NULL DEFAULT 0,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            BalanceAfter DECIMAL(18,2) NOT NULL DEFAULT 0,
            Reference NVARCHAR(50) NOT NULL,
            Description NVARCHAR(500) NOT NULL,
            TransactionDate DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Transactions_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.Transfers', N'U') IS NULL
        CREATE TABLE dbo.Transfers (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            FromAccountId UNIQUEIDENTIFIER NOT NULL,
            ToAccountId UNIQUEIDENTIFIER NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            TransferDate DATETIME2 NOT NULL,
            Reference NVARCHAR(50) NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Transfers_Accounts_From FOREIGN KEY (FromAccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_Transfers_Accounts_To FOREIGN KEY (ToAccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.Cards', N'U') IS NULL
        CREATE TABLE dbo.Cards (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            CardNumber NVARCHAR(19) NOT NULL,
            CardType INT NOT NULL DEFAULT 0,
            ExpiryDate DATE NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            DailyLimit DECIMAL(18,2) NOT NULL DEFAULT 0,
            CreditLimit DECIMAL(18,2) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Cards_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_Cards_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Cards_Number' AND object_id = OBJECT_ID(N'dbo.Cards'))
        CREATE UNIQUE INDEX UX_Cards_Number ON dbo.Cards (CardNumber);
        IF OBJECT_ID(N'dbo.Loans', N'U') IS NULL
        CREATE TABLE dbo.Loans (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            AccountId UNIQUEIDENTIFIER NULL,
            BranchId UNIQUEIDENTIFIER NOT NULL,
            LoanType INT NOT NULL DEFAULT 0,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            InterestRate DECIMAL(5,2) NOT NULL DEFAULT 0,
            TermMonths INT NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            StartDate DATE NULL,
            EndDate DATE NULL,
            MonthlyInstallment DECIMAL(18,2) NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Loans_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_Loans_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_Loans_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (Id)
        );
        IF OBJECT_ID(N'dbo.LoanPayments', N'U') IS NULL
        CREATE TABLE dbo.LoanPayments (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            LoanId UNIQUEIDENTIFIER NOT NULL,
            DueDate DATE NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            PaidAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            PaidAt DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_LoanPayments_Loans FOREIGN KEY (LoanId) REFERENCES dbo.Loans (Id)
        );
        IF OBJECT_ID(N'dbo.TermDeposits', N'U') IS NULL
        CREATE TABLE dbo.TermDeposits (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            Principal DECIMAL(18,2) NOT NULL DEFAULT 0,
            InterestRate DECIMAL(5,2) NOT NULL DEFAULT 0,
            StartDate DATE NOT NULL,
            MaturityDate DATE NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            MaturityAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_TermDeposits_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.Beneficiaries', N'U') IS NULL
        CREATE TABLE dbo.Beneficiaries (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            Name NVARCHAR(200) NOT NULL,
            AccountNumber NVARCHAR(20) NOT NULL,
            BankName NVARCHAR(100) NOT NULL,
            IsActive BIT NOT NULL DEFAULT 1,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Beneficiaries_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.StandingOrders', N'U') IS NULL
        CREATE TABLE dbo.StandingOrders (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            BeneficiaryId UNIQUEIDENTIFIER NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Frequency INT NOT NULL DEFAULT 0,
            NextRunDate DATE NOT NULL,
            IsActive BIT NOT NULL DEFAULT 1,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_StandingOrders_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_StandingOrders_Beneficiaries FOREIGN KEY (BeneficiaryId) REFERENCES dbo.Beneficiaries (Id)
        );
        IF OBJECT_ID(N'dbo.Cheques', N'U') IS NULL
        CREATE TABLE dbo.Cheques (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            ChequeNumber NVARCHAR(20) NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            IssueDate DATE NOT NULL,
            ClearDate DATE NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Cheques_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.Fees', N'U') IS NULL
        CREATE TABLE dbo.Fees (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            FeeType INT NOT NULL DEFAULT 0,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            FeeDate DATE NOT NULL,
            Description NVARCHAR(500) NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Fees_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.AppUsers', N'U') IS NULL
        CREATE TABLE dbo.AppUsers (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            Username NVARCHAR(100) NOT NULL,
            PasswordHash NVARCHAR(200) NOT NULL,
            FullName NVARCHAR(200) NOT NULL,
            Email NVARCHAR(200) NULL,
            Mobile NVARCHAR(20) NOT NULL,
            Role INT NOT NULL DEFAULT 0,
            IsLocked BIT NOT NULL DEFAULT 0,
            LastLoginAt DATETIME2 NULL,
            CustomerId UNIQUEIDENTIFIER NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_AppUsers_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_AppUsers_Username' AND object_id = OBJECT_ID(N'dbo.AppUsers'))
        CREATE UNIQUE INDEX UX_AppUsers_Username ON dbo.AppUsers (Username) WHERE IsDeleted = 0;
        IF OBJECT_ID(N'dbo.CustomerDocuments', N'U') IS NULL
        CREATE TABLE dbo.CustomerDocuments (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            DocumentType INT NOT NULL DEFAULT 0,
            FilePath NVARCHAR(500) NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            VerifiedAt DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_CustomerDocuments_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.InterestAccruals', N'U') IS NULL
        CREATE TABLE dbo.InterestAccruals (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            Period NVARCHAR(7) NOT NULL,
            Rate DECIMAL(5,2) NOT NULL DEFAULT 0,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            PostedAt DATETIME2 NOT NULL,
            AccrualFrequency INT NOT NULL DEFAULT 0,
            CompoundedAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_InterestAccruals_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.ExchangeRates', N'U') IS NULL
        CREATE TABLE dbo.ExchangeRates (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CurrencyFrom NVARCHAR(3) NOT NULL,
            CurrencyTo NVARCHAR(3) NOT NULL,
            Rate DECIMAL(18,6) NOT NULL DEFAULT 0,
            EffectiveDate DATE NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_ExchangeRates_PairDate' AND object_id = OBJECT_ID(N'dbo.ExchangeRates'))
        CREATE UNIQUE INDEX UX_ExchangeRates_PairDate ON dbo.ExchangeRates (CurrencyFrom, CurrencyTo, EffectiveDate);
        IF OBJECT_ID(N'dbo.ATMs', N'U') IS NULL
        CREATE TABLE dbo.ATMs (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            BranchId UNIQUEIDENTIFIER NOT NULL,
            Location NVARCHAR(200) NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CashAvailable DECIMAL(18,2) NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_ATMs_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (Id)
        );
        IF OBJECT_ID(N'dbo.ATMTransactions', N'U') IS NULL
        CREATE TABLE dbo.ATMTransactions (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            ATMId UNIQUEIDENTIFIER NOT NULL,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            CardId UNIQUEIDENTIFIER NOT NULL,
            TransactionType INT NOT NULL DEFAULT 0,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            TransactionDate DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_ATMTransactions_ATMs FOREIGN KEY (ATMId) REFERENCES dbo.ATMs (Id),
            CONSTRAINT FK_ATMTransactions_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_ATMTransactions_Cards FOREIGN KEY (CardId) REFERENCES dbo.Cards (Id)
        );
        IF OBJECT_ID(N'dbo.CustomerComplaints', N'U') IS NULL
        CREATE TABLE dbo.CustomerComplaints (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            Subject NVARCHAR(200) NOT NULL,
            Description NVARCHAR(1000) NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            ResolvedAt DATETIME2 NULL,
            SlaDueDate DATETIME2 NULL,
            EscalationLevel INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_CustomerComplaints_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.ServiceRequests', N'U') IS NULL
        CREATE TABLE dbo.ServiceRequests (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            RequestType INT NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            RequestDate DATE NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_ServiceRequests_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.VaultTransactions', N'U') IS NULL
        CREATE TABLE dbo.VaultTransactions (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            BranchId UNIQUEIDENTIFIER NOT NULL,
            TransactionType INT NOT NULL DEFAULT 0,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            TransactionDate DATETIME2 NOT NULL,
            Description NVARCHAR(500) NOT NULL,
            Reference NVARCHAR(50) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_VaultTransactions_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (Id)
        );
        IF OBJECT_ID(N'dbo.StaffLeaves', N'U') IS NULL
        CREATE TABLE dbo.StaffLeaves (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            EmployeeId UNIQUEIDENTIFIER NOT NULL,
            StartDate DATE NOT NULL,
            EndDate DATE NOT NULL,
            LeaveType INT NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            Reason NVARCHAR(500) NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_StaffLeaves_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees (Id)
        );
        IF OBJECT_ID(N'dbo.Payrolls', N'U') IS NULL
        CREATE TABLE dbo.Payrolls (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            EmployeeId UNIQUEIDENTIFIER NOT NULL,
            Month NVARCHAR(7) NOT NULL,
            BaseSalary DECIMAL(18,2) NOT NULL DEFAULT 0,
            Bonus DECIMAL(18,2) NOT NULL DEFAULT 0,
            Deductions DECIMAL(18,2) NOT NULL DEFAULT 0,
            PaidAt DATETIME2 NULL,
            IsPaid BIT NOT NULL DEFAULT 0,
            NetSalary AS (BaseSalary + Bonus - Deductions) PERSISTED,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Payrolls_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees (Id)
        );
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Payrolls_EmployeeMonth' AND object_id = OBJECT_ID(N'dbo.Payrolls'))
        CREATE UNIQUE INDEX UX_Payrolls_EmployeeMonth ON dbo.Payrolls (EmployeeId, Month);
        IF OBJECT_ID(N'dbo.AuditLogs', N'U') IS NULL
        CREATE TABLE dbo.AuditLogs (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            UserName NVARCHAR(100) NOT NULL,
            Action NVARCHAR(100) NOT NULL,
            EntityName NVARCHAR(100) NOT NULL,
            EntityId NVARCHAR(100) NULL,
            Details NVARCHAR(1000) NOT NULL,
            Timestamp DATETIME2 NOT NULL,
            PreviousHash NVARCHAR(128) NULL,
            Hash NVARCHAR(128) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.Notifications', N'U') IS NULL
        CREATE TABLE dbo.Notifications (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            UserId UNIQUEIDENTIFIER NULL,
            Title NVARCHAR(200) NOT NULL,
            Message NVARCHAR(1000) NOT NULL,
            IsRead BIT NOT NULL DEFAULT 0,
            Channel INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Notifications_AppUsers FOREIGN KEY (UserId) REFERENCES dbo.AppUsers (Id)
        );
        IF OBJECT_ID(N'dbo.Messages', N'U') IS NULL
        CREATE TABLE dbo.Messages (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            SenderUserId UNIQUEIDENTIFIER NOT NULL,
            ReceiverUserId UNIQUEIDENTIFIER NOT NULL,
            Subject NVARCHAR(200) NOT NULL,
            Body NVARCHAR(2000) NOT NULL,
            IsRead BIT NOT NULL DEFAULT 0,
            SentAt DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Messages_AppUsers_Sender FOREIGN KEY (SenderUserId) REFERENCES dbo.AppUsers (Id),
            CONSTRAINT FK_Messages_AppUsers_Receiver FOREIGN KEY (ReceiverUserId) REFERENCES dbo.AppUsers (Id)
        );
        IF OBJECT_ID(N'dbo.LoanCollaterals', N'U') IS NULL
        CREATE TABLE dbo.LoanCollaterals (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            LoanId UNIQUEIDENTIFIER NOT NULL,
            CollateralType INT NOT NULL DEFAULT 0,
            Description NVARCHAR(500) NOT NULL,
            EstimatedValue DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_LoanCollaterals_Loans FOREIGN KEY (LoanId) REFERENCES dbo.Loans (Id)
        );
        IF OBJECT_ID(N'dbo.CreditScores', N'U') IS NULL
        CREATE TABLE dbo.CreditScores (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            Score INT NOT NULL DEFAULT 0,
            Provider INT NOT NULL DEFAULT 0,
            CheckedAt DATETIME2 NOT NULL,
            Notes NVARCHAR(500) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_CreditScores_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.JointAccounts', N'U') IS NULL
        CREATE TABLE dbo.JointAccounts (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            Relationship INT NOT NULL DEFAULT 0,
            CanWithdraw BIT NOT NULL DEFAULT 0,
            AddedAt DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_JointAccounts_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_JointAccounts_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.ScheduledPayments', N'U') IS NULL
        CREATE TABLE dbo.ScheduledPayments (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            BeneficiaryId UNIQUEIDENTIFIER NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            PaymentDate DATE NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            Description NVARCHAR(500) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_ScheduledPayments_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_ScheduledPayments_Beneficiaries FOREIGN KEY (BeneficiaryId) REFERENCES dbo.Beneficiaries (Id)
        );
        IF OBJECT_ID(N'dbo.InternationalTransfers', N'U') IS NULL
        CREATE TABLE dbo.InternationalTransfers (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            FromAccountId UNIQUEIDENTIFIER NOT NULL,
            BeneficiaryName NVARCHAR(200) NOT NULL,
            Country NVARCHAR(100) NOT NULL,
            SwiftCode NVARCHAR(11) NOT NULL,
            Currency NVARCHAR(3) NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Fee DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            TransferDate DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_InternationalTransfers_Accounts FOREIGN KEY (FromAccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.ForeignExchangeTransactions', N'U') IS NULL
        CREATE TABLE dbo.ForeignExchangeTransactions (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            FromCurrency NVARCHAR(3) NOT NULL,
            ToCurrency NVARCHAR(3) NOT NULL,
            Rate DECIMAL(18,6) NOT NULL DEFAULT 0,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            ConvertedAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            TransactionDate DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_ForeignExchangeTransactions_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.BankGuarantees', N'U') IS NULL
        CREATE TABLE dbo.BankGuarantees (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            GuaranteeType INT NOT NULL DEFAULT 0,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            IssueDate DATETIME2 NOT NULL,
            ExpiryDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            Beneficiary NVARCHAR(200) NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_BankGuarantees_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.SafeDepositBoxes', N'U') IS NULL
        CREATE TABLE dbo.SafeDepositBoxes (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            BranchId UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NULL,
            BoxNumber NVARCHAR(20) NOT NULL,
            Size INT NOT NULL DEFAULT 0,
            AnnualFee DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            RentedFrom DATETIME2 NULL,
            RentedUntil DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_SafeDepositBoxes_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (Id),
            CONSTRAINT FK_SafeDepositBoxes_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_SafeDepositBoxes_BranchBox' AND object_id = OBJECT_ID(N'dbo.SafeDepositBoxes'))
        CREATE UNIQUE INDEX UX_SafeDepositBoxes_BranchBox ON dbo.SafeDepositBoxes (BranchId, BoxNumber);
        IF OBJECT_ID(N'dbo.DebitAuthorizations', N'U') IS NULL
        CREATE TABLE dbo.DebitAuthorizations (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            MerchantName NVARCHAR(200) NOT NULL,
            MaxAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Frequency INT NOT NULL DEFAULT 0,
            IsActive BIT NOT NULL DEFAULT 1,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_DebitAuthorizations_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_DebitAuthorizations_AccountMerchant' AND object_id = OBJECT_ID(N'dbo.DebitAuthorizations'))
        CREATE UNIQUE INDEX UX_DebitAuthorizations_AccountMerchant ON dbo.DebitAuthorizations (AccountId, MerchantName);
        IF OBJECT_ID(N'dbo.KYCReviews', N'U') IS NULL
        CREATE TABLE dbo.KYCReviews (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            ReviewType INT NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            ReviewedBy NVARCHAR(100) NULL,
            ReviewDate DATETIME2 NULL,
            Notes NVARCHAR(500) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_KYCReviews_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.LoanRestructures', N'U') IS NULL
        CREATE TABLE dbo.LoanRestructures (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            LoanId UNIQUEIDENTIFIER NOT NULL,
            OldTermMonths INT NOT NULL DEFAULT 0,
            NewTermMonths INT NOT NULL DEFAULT 0,
            OldRate DECIMAL(5,2) NOT NULL DEFAULT 0,
            NewRate DECIMAL(5,2) NOT NULL DEFAULT 0,
            Reason NVARCHAR(500) NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            RequestDate DATETIME2 NOT NULL,
            ApprovedAt DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_LoanRestructures_Loans FOREIGN KEY (LoanId) REFERENCES dbo.Loans (Id)
        );
        IF OBJECT_ID(N'dbo.CardDisputes', N'U') IS NULL
        CREATE TABLE dbo.CardDisputes (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CardId UNIQUEIDENTIFIER NOT NULL,
            TransactionId UNIQUEIDENTIFIER NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Reason INT NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            FiledAt DATETIME2 NOT NULL,
            ResolvedAt DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_CardDisputes_Cards FOREIGN KEY (CardId) REFERENCES dbo.Cards (Id),
            CONSTRAINT FK_CardDisputes_Transactions FOREIGN KEY (TransactionId) REFERENCES dbo.Transactions (Id)
        );
        IF OBJECT_ID(N'dbo.InterestRateTiers', N'U') IS NULL
        CREATE TABLE dbo.InterestRateTiers (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountType INT NOT NULL DEFAULT 0,
            MinBalance DECIMAL(18,2) NOT NULL DEFAULT 0,
            MaxBalance DECIMAL(18,2) NULL,
            Rate DECIMAL(5,2) NOT NULL DEFAULT 0,
            EffectiveFrom DATETIME2 NOT NULL,
            EffectiveTo DATETIME2 NULL,
            IsActive BIT NOT NULL DEFAULT 1,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.BranchCashLimits', N'U') IS NULL
        CREATE TABLE dbo.BranchCashLimits (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            BranchId UNIQUEIDENTIFIER NOT NULL,
            Currency NVARCHAR(3) NOT NULL,
            DailyLimit DECIMAL(18,2) NOT NULL DEFAULT 0,
            CurrentUsage DECIMAL(18,2) NOT NULL DEFAULT 0,
            LimitDate DATE NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_BranchCashLimits_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (Id)
        );
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_BranchCashLimits_BranchCurrencyDate' AND object_id = OBJECT_ID(N'dbo.BranchCashLimits'))
        CREATE UNIQUE INDEX UX_BranchCashLimits_BranchCurrencyDate ON dbo.BranchCashLimits (BranchId, Currency, LimitDate);
        IF OBJECT_ID(N'dbo.CustomerSegments', N'U') IS NULL
        CREATE TABLE dbo.CustomerSegments (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            SegmentCode NVARCHAR(20) NOT NULL,
            Name NVARCHAR(100) NOT NULL,
            MinBalance DECIMAL(18,2) NOT NULL DEFAULT 0,
            Description NVARCHAR(500) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_CustomerSegments_SegmentCode' AND object_id = OBJECT_ID(N'dbo.CustomerSegments'))
        CREATE UNIQUE INDEX UX_CustomerSegments_SegmentCode ON dbo.CustomerSegments (SegmentCode);
        IF OBJECT_ID(N'dbo.CustomerSegmentAssignments', N'U') IS NULL
        CREATE TABLE dbo.CustomerSegmentAssignments (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            SegmentId UNIQUEIDENTIFIER NOT NULL,
            AssignedAt DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_CustomerSegmentAssignments_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_CustomerSegmentAssignments_CustomerSegments FOREIGN KEY (SegmentId) REFERENCES dbo.CustomerSegments (Id)
        );
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_CustomerSegmentAssignments_Customer' AND object_id = OBJECT_ID(N'dbo.CustomerSegmentAssignments'))
        CREATE UNIQUE INDEX UX_CustomerSegmentAssignments_Customer ON dbo.CustomerSegmentAssignments (CustomerId);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_CreditCards_CardNumber' AND object_id = OBJECT_ID(N'dbo.CreditCards'))
        CREATE UNIQUE INDEX UX_CreditCards_CardNumber ON dbo.CreditCards (CardNumber);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_InvestmentFunds_FundCode' AND object_id = OBJECT_ID(N'dbo.InvestmentFunds'))
        CREATE UNIQUE INDEX UX_InvestmentFunds_FundCode ON dbo.InvestmentFunds (FundCode);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_InsurancePolicies_PolicyNumber' AND object_id = OBJECT_ID(N'dbo.InsurancePolicies'))
        CREATE UNIQUE INDEX UX_InsurancePolicies_PolicyNumber ON dbo.InsurancePolicies (PolicyNumber);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_InsuranceClaims_ClaimNumber' AND object_id = OBJECT_ID(N'dbo.InsuranceClaims'))
        CREATE UNIQUE INDEX UX_InsuranceClaims_ClaimNumber ON dbo.InsuranceClaims (ClaimNumber);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_PaymentLinks_LinkCode' AND object_id = OBJECT_ID(N'dbo.PaymentLinks'))
        CREATE UNIQUE INDEX UX_PaymentLinks_LinkCode ON dbo.PaymentLinks (LinkCode);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_EWallets_WalletNumber' AND object_id = OBJECT_ID(N'dbo.EWallets'))
        CREATE UNIQUE INDEX UX_EWallets_WalletNumber ON dbo.EWallets (WalletNumber);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_CardlessWithdrawals_Code' AND object_id = OBJECT_ID(N'dbo.CardlessWithdrawals'))
        CREATE UNIQUE INDEX UX_CardlessWithdrawals_Code ON dbo.CardlessWithdrawals (Code);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_FraudRules_RuleCode' AND object_id = OBJECT_ID(N'dbo.FraudRules'))
        CREATE UNIQUE INDEX UX_FraudRules_RuleCode ON dbo.FraudRules (RuleCode);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_RegulatoryReports_ReportCode' AND object_id = OBJECT_ID(N'dbo.RegulatoryReports'))
        CREATE UNIQUE INDEX UX_RegulatoryReports_ReportCode ON dbo.RegulatoryReports (ReportCode);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Permissions_PermissionCode' AND object_id = OBJECT_ID(N'dbo.Permissions'))
        CREATE UNIQUE INDEX UX_Permissions_PermissionCode ON dbo.Permissions (PermissionCode);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_ApprovalWorkflows_WorkflowCode' AND object_id = OBJECT_ID(N'dbo.ApprovalWorkflows'))
        CREATE UNIQUE INDEX UX_ApprovalWorkflows_WorkflowCode ON dbo.ApprovalWorkflows (WorkflowCode);
        IF OBJECT_ID(N'dbo.AccountStatements', N'U') IS NULL
        CREATE TABLE dbo.AccountStatements (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            StatementMonth DATETIME2 NOT NULL,
            OpeningBalance DECIMAL(18,2) NOT NULL DEFAULT 0,
            ClosingBalance DECIMAL(18,2) NOT NULL DEFAULT 0,
            TotalCredits DECIMAL(18,2) NOT NULL DEFAULT 0,
            TotalDebits DECIMAL(18,2) NOT NULL DEFAULT 0,
            TransactionCount INT NOT NULL DEFAULT 0,
            GeneratedDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_AccountStatements_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );

        IF OBJECT_ID(N'dbo.DirectDebits', N'U') IS NULL
        CREATE TABLE dbo.DirectDebits (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            PayeeName NVARCHAR(200) NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Frequency INT NOT NULL DEFAULT 0,
            NextDebitDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedDate DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_DirectDebits_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_DirectDebits_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );

        IF OBJECT_ID(N'dbo.OverdraftFacilities', N'U') IS NULL
        CREATE TABLE dbo.OverdraftFacilities (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            LimitAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            InterestRate DECIMAL(18,2) NOT NULL DEFAULT 0,
            StartDate DATETIME2 NOT NULL,
            ExpiryDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_OverdraftFacilities_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );

        IF OBJECT_ID(N'dbo.LoanApplications', N'U') IS NULL
        CREATE TABLE dbo.LoanApplications (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            LoanType INT NOT NULL DEFAULT 0,
            RequestedAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            TermMonths INT NOT NULL DEFAULT 0,
            InterestRate DECIMAL(18,2) NOT NULL DEFAULT 0,
            MonthlyIncome DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            AppliedDate DATETIME2 NOT NULL,
            DecisionDate DATETIME2 NULL,
            ReviewedBy UNIQUEIDENTIFIER NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_LoanApplications_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_LoanApplications_Employees FOREIGN KEY (ReviewedBy) REFERENCES dbo.Employees (Id)
        );

        IF OBJECT_ID(N'dbo.CardTransactions', N'U') IS NULL
        CREATE TABLE dbo.CardTransactions (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CardId UNIQUEIDENTIFIER NOT NULL,
            MerchantName NVARCHAR(200) NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Currency NVARCHAR(3) NOT NULL,
            TransactionDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            Category NVARCHAR(100) NOT NULL,
            RefundedDate DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_CardTransactions_Cards FOREIGN KEY (CardId) REFERENCES dbo.Cards (Id)
        );

        IF OBJECT_ID(N'dbo.WireTransfers', N'U') IS NULL
        CREATE TABLE dbo.WireTransfers (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            FromAccountId UNIQUEIDENTIFIER NOT NULL,
            ToAccountId UNIQUEIDENTIFIER NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Fee DECIMAL(18,2) NOT NULL DEFAULT 0,
            Reference NVARCHAR(50) NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            TransferDate DATETIME2 NOT NULL,
            ValueDate DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_WireTransfers_Accounts_From FOREIGN KEY (FromAccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_WireTransfers_Accounts_To FOREIGN KEY (ToAccountId) REFERENCES dbo.Accounts (Id)
        );

        IF OBJECT_ID(N'dbo.MobileBankingSessions', N'U') IS NULL
        CREATE TABLE dbo.MobileBankingSessions (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            DeviceId NVARCHAR(50) NOT NULL,
            DeviceModel NVARCHAR(100) NOT NULL,
            IpAddress NVARCHAR(45) NOT NULL,
            LoginDate DATETIME2 NOT NULL,
            LogoutDate DATETIME2 NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_MobileBankingSessions_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );

        IF OBJECT_ID(N'dbo.AccountFreezes', N'U') IS NULL
        CREATE TABLE dbo.AccountFreezes (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            Reason NVARCHAR(500) NOT NULL,
            FrozenBy UNIQUEIDENTIFIER NOT NULL,
            FrozenDate DATETIME2 NOT NULL,
            ReleasedDate DATETIME2 NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_AccountFreezes_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_AccountFreezes_Employees FOREIGN KEY (FrozenBy) REFERENCES dbo.Employees (Id)
        );

        IF OBJECT_ID(N'dbo.FraudAlerts', N'U') IS NULL
        CREATE TABLE dbo.FraudAlerts (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            AlertType INT NOT NULL DEFAULT 0,
            RiskScore INT NOT NULL DEFAULT 0,
            Description NVARCHAR(500) NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedDate DATETIME2 NOT NULL,
            ResolvedDate DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_FraudAlerts_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );

        IF OBJECT_ID(N'dbo.InterestRateChanges', N'U') IS NULL
        CREATE TABLE dbo.InterestRateChanges (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            RateType INT NOT NULL DEFAULT 0,
            OldRate DECIMAL(18,2) NOT NULL DEFAULT 0,
            NewRate DECIMAL(18,2) NOT NULL DEFAULT 0,
            EffectiveDate DATETIME2 NOT NULL,
            ChangedBy UNIQUEIDENTIFIER NOT NULL,
            Reason NVARCHAR(500) NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_InterestRateChanges_Employees FOREIGN KEY (ChangedBy) REFERENCES dbo.Employees (Id)
        );

        IF OBJECT_ID(N'dbo.BranchTargets', N'U') IS NULL
        CREATE TABLE dbo.BranchTargets (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            BranchId UNIQUEIDENTIFIER NOT NULL,
            TargetMonth DATE NOT NULL,
            TargetDeposits DECIMAL(18,2) NOT NULL DEFAULT 0,
            TargetLoans DECIMAL(18,2) NOT NULL DEFAULT 0,
            ActualDeposits DECIMAL(18,2) NOT NULL DEFAULT 0,
            ActualLoans DECIMAL(18,2) NOT NULL DEFAULT 0,
            CreatedDate DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_BranchTargets_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (Id)
        );

        IF OBJECT_ID(N'dbo.CustomerNotes', N'U') IS NULL
        CREATE TABLE dbo.CustomerNotes (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            EmployeeId UNIQUEIDENTIFIER NOT NULL,
            Note NVARCHAR(1000) NOT NULL,
            Category INT NOT NULL DEFAULT 0,
            CreatedDate DATETIME2 NOT NULL,
            IsPinned BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_CustomerNotes_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_CustomerNotes_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees (Id)
        );

        IF OBJECT_ID(N'dbo.DocumentVerifications', N'U') IS NULL
        CREATE TABLE dbo.DocumentVerifications (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerDocumentId UNIQUEIDENTIFIER NOT NULL,
            VerifiedBy UNIQUEIDENTIFIER NOT NULL,
            VerificationDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            Notes NVARCHAR(500) NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_DocumentVerifications_CustomerDocuments FOREIGN KEY (CustomerDocumentId) REFERENCES dbo.CustomerDocuments (Id),
            CONSTRAINT FK_DocumentVerifications_Employees FOREIGN KEY (VerifiedBy) REFERENCES dbo.Employees (Id)
        );

        IF OBJECT_ID(N'dbo.SmsLogs', N'U') IS NULL
        CREATE TABLE dbo.SmsLogs (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            PhoneNumber NVARCHAR(20) NOT NULL,
            Message NVARCHAR(500) NOT NULL,
            SentDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            Purpose INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_SmsLogs_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );

        IF OBJECT_ID(N'dbo.ChequeBooks', N'U') IS NULL
        CREATE TABLE dbo.ChequeBooks (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            ChequeBookNumber NVARCHAR(50) NOT NULL,
            StartChequeNumber INT NOT NULL,
            EndChequeNumber INT NOT NULL,
            IssuedDate DATE NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_ChequeBooks_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );

        IF OBJECT_ID(N'dbo.TaxDeductions', N'U') IS NULL
        CREATE TABLE dbo.TaxDeductions (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            TaxYear INT NOT NULL,
            InterestAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            TaxRate DECIMAL(18,2) NOT NULL DEFAULT 0,
            TaxAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            DeductedDate DATE NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_TaxDeductions_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );

        IF OBJECT_ID(N'dbo.TermDepositRateTiers', N'U') IS NULL
        CREATE TABLE dbo.TermDepositRateTiers (
            Id UNIQUEIDENTIFIER NOT NULL,
            MinAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            MaxAmount DECIMAL(18,2) NULL,
            MinTermMonths INT NOT NULL DEFAULT 0,
            MaxTermMonths INT NULL,
            InterestRate DECIMAL(18,2) NOT NULL DEFAULT 0,
            IsActive BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.SalaryDeductionSchedules', N'U') IS NULL
        CREATE TABLE dbo.SalaryDeductionSchedules (
            Id UNIQUEIDENTIFIER NOT NULL,
            LoanId UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            EmployerName NVARCHAR(200) NOT NULL,
            MonthlySalary DECIMAL(18,2) NOT NULL DEFAULT 0,
            DeductionAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            DeductionDay INT NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            StartDate DATE NOT NULL,
            EndDate DATE NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_SalaryDeductionSchedules_Loans FOREIGN KEY (LoanId) REFERENCES dbo.Loans (Id),
            CONSTRAINT FK_SalaryDeductionSchedules_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.Mortgages', N'U') IS NULL
        CREATE TABLE dbo.Mortgages (
            Id UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            AccountId UNIQUEIDENTIFIER NULL,
            PropertyAddress NVARCHAR(500) NOT NULL,
            PropertyValue DECIMAL(18,2) NOT NULL DEFAULT 0,
            LoanAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            InterestRate DECIMAL(18,2) NOT NULL DEFAULT 0,
            TermMonths INT NOT NULL DEFAULT 0,
            MonthlyPayment DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            StartDate DATE NOT NULL,
            EndDate DATE NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_Mortgages_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_Mortgages_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.MortgagePayments', N'U') IS NULL
        CREATE TABLE dbo.MortgagePayments (
            Id UNIQUEIDENTIFIER NOT NULL,
            MortgageId UNIQUEIDENTIFIER NOT NULL,
            DueDate DATE NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            PaidAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            PaidDate DATE NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_MortgagePayments_Mortgages FOREIGN KEY (MortgageId) REFERENCES dbo.Mortgages (Id)
        );
        IF OBJECT_ID(N'dbo.CreditCards', N'U') IS NULL
        CREATE TABLE dbo.CreditCards (
            Id UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            CardNumber NVARCHAR(20) NOT NULL,
            CreditLimit DECIMAL(18,2) NOT NULL DEFAULT 0,
            AvailableCredit DECIMAL(18,2) NOT NULL DEFAULT 0,
            UsedCredit DECIMAL(18,2) NOT NULL DEFAULT 0,
            InterestRate DECIMAL(18,2) NOT NULL DEFAULT 0,
            MinimumDue DECIMAL(18,2) NOT NULL DEFAULT 0,
            DueDate DATE NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            ExpiryDate DATE NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_CreditCards_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_CreditCards_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.CreditCardTransactions', N'U') IS NULL
        CREATE TABLE dbo.CreditCardTransactions (
            Id UNIQUEIDENTIFIER NOT NULL,
            CreditCardId UNIQUEIDENTIFIER NOT NULL,
            MerchantName NVARCHAR(200) NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            TransactionDate DATETIME2 NOT NULL,
            Type INT NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_CreditCardTransactions_CreditCards FOREIGN KEY (CreditCardId) REFERENCES dbo.CreditCards (Id)
        );
        IF OBJECT_ID(N'dbo.RewardPoints', N'U') IS NULL
        CREATE TABLE dbo.RewardPoints (
            Id UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            CreditCardId UNIQUEIDENTIFIER NULL,
            Points INT NOT NULL DEFAULT 0,
            Source NVARCHAR(200) NOT NULL,
            EarnedDate DATE NOT NULL,
            ExpiryDate DATE NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_RewardPoints_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_RewardPoints_CreditCards FOREIGN KEY (CreditCardId) REFERENCES dbo.CreditCards (Id)
        );
        IF OBJECT_ID(N'dbo.JointAccountPermissions', N'U') IS NULL
        CREATE TABLE dbo.JointAccountPermissions (
            Id UNIQUEIDENTIFIER NOT NULL,
            JointAccountId UNIQUEIDENTIFIER NOT NULL,
            AppUserId UNIQUEIDENTIFIER NOT NULL,
            PermissionLevel INT NOT NULL DEFAULT 0,
            MaxWithdrawal DECIMAL(18,2) NULL,
            RequiresCoApproval BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_JointAccountPermissions_JointAccounts FOREIGN KEY (JointAccountId) REFERENCES dbo.JointAccounts (Id),
            CONSTRAINT FK_JointAccountPermissions_AppUsers FOREIGN KEY (AppUserId) REFERENCES dbo.AppUsers (Id)
        );
        IF OBJECT_ID(N'dbo.MinorAccounts', N'U') IS NULL
        CREATE TABLE dbo.MinorAccounts (
            Id UNIQUEIDENTIFIER NOT NULL,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            GuardianCustomerId UNIQUEIDENTIFIER NOT NULL,
            MinorFullName NVARCHAR(200) NOT NULL,
            MinorBirthDate DATE NOT NULL,
            DailyLimit DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_MinorAccounts_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_MinorAccounts_Customers FOREIGN KEY (GuardianCustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.GuardianConsents', N'U') IS NULL
        CREATE TABLE dbo.GuardianConsents (
            Id UNIQUEIDENTIFIER NOT NULL,
            MinorAccountId UNIQUEIDENTIFIER NOT NULL,
            GuardianCustomerId UNIQUEIDENTIFIER NOT NULL,
            Operation NVARCHAR(200) NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            RequestedDate DATETIME2 NOT NULL,
            DecidedDate DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_GuardianConsents_MinorAccounts FOREIGN KEY (MinorAccountId) REFERENCES dbo.MinorAccounts (Id),
            CONSTRAINT FK_GuardianConsents_Customers FOREIGN KEY (GuardianCustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.ConditionalScheduledPayments', N'U') IS NULL
        CREATE TABLE dbo.ConditionalScheduledPayments (
            Id UNIQUEIDENTIFIER NOT NULL,
            ScheduledPaymentId UNIQUEIDENTIFIER NULL,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            PayeeName NVARCHAR(200) NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            ConditionType INT NOT NULL DEFAULT 0,
            ConditionValue DECIMAL(18,2) NOT NULL DEFAULT 0,
            NextRunDate DATE NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            LastRunDate DATE NULL,
            LastRunResult NVARCHAR(200) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_ConditionalScheduledPayments_ScheduledPayments FOREIGN KEY (ScheduledPaymentId) REFERENCES dbo.ScheduledPayments (Id),
            CONSTRAINT FK_ConditionalScheduledPayments_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.InvestmentFunds', N'U') IS NULL
        CREATE TABLE dbo.InvestmentFunds (
            Id UNIQUEIDENTIFIER NOT NULL,
            FundCode NVARCHAR(10) NOT NULL,
            Name NVARCHAR(200) NOT NULL,
            RiskLevel INT NOT NULL DEFAULT 0,
            UnitPrice DECIMAL(18,2) NOT NULL DEFAULT 0,
            Currency NVARCHAR(10) NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.FundHoldings', N'U') IS NULL
        CREATE TABLE dbo.FundHoldings (
            Id UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            FundId UNIQUEIDENTIFIER NOT NULL,
            Units DECIMAL(18,4) NOT NULL DEFAULT 0,
            AverageCost DECIMAL(18,2) NOT NULL DEFAULT 0,
            CurrentValue DECIMAL(18,2) NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_FundHoldings_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_FundHoldings_InvestmentFunds FOREIGN KEY (FundId) REFERENCES dbo.InvestmentFunds (Id)
        );
        IF OBJECT_ID(N'dbo.FundTransactions', N'U') IS NULL
        CREATE TABLE dbo.FundTransactions (
            Id UNIQUEIDENTIFIER NOT NULL,
            FundHoldingId UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            FundId UNIQUEIDENTIFIER NOT NULL,
            Type INT NOT NULL DEFAULT 0,
            Units DECIMAL(18,4) NOT NULL DEFAULT 0,
            UnitPrice DECIMAL(18,2) NOT NULL DEFAULT 0,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            TransactionDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_FundTransactions_FundHoldings FOREIGN KEY (FundHoldingId) REFERENCES dbo.FundHoldings (Id),
            CONSTRAINT FK_FundTransactions_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_FundTransactions_InvestmentFunds FOREIGN KEY (FundId) REFERENCES dbo.InvestmentFunds (Id)
        );
        IF OBJECT_ID(N'dbo.InsurancePolicies', N'U') IS NULL
        CREATE TABLE dbo.InsurancePolicies (
            Id UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            LoanId UNIQUEIDENTIFIER NULL,
            PolicyNumber NVARCHAR(50) NOT NULL,
            PolicyType INT NOT NULL DEFAULT 0,
            CoverageAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            PremiumAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            PremiumFrequency INT NOT NULL DEFAULT 0,
            StartDate DATE NOT NULL,
            EndDate DATE NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_InsurancePolicies_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_InsurancePolicies_Loans FOREIGN KEY (LoanId) REFERENCES dbo.Loans (Id)
        );
        IF OBJECT_ID(N'dbo.InsurancePremiums', N'U') IS NULL
        CREATE TABLE dbo.InsurancePremiums (
            Id UNIQUEIDENTIFIER NOT NULL,
            PolicyId UNIQUEIDENTIFIER NOT NULL,
            DueDate DATE NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            PaidDate DATE NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_InsurancePremiums_InsurancePolicies FOREIGN KEY (PolicyId) REFERENCES dbo.InsurancePolicies (Id)
        );
        IF OBJECT_ID(N'dbo.InsuranceClaims', N'U') IS NULL
        CREATE TABLE dbo.InsuranceClaims (
            Id UNIQUEIDENTIFIER NOT NULL,
            PolicyId UNIQUEIDENTIFIER NOT NULL,
            ClaimNumber NVARCHAR(50) NOT NULL,
            ClaimAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            ClaimDate DATE NOT NULL,
            Description NVARCHAR(500) NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            DecidedDate DATE NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_InsuranceClaims_InsurancePolicies FOREIGN KEY (PolicyId) REFERENCES dbo.InsurancePolicies (Id)
        );
        IF OBJECT_ID(N'dbo.InstantPayments', N'U') IS NULL
        CREATE TABLE dbo.InstantPayments (
            Id UNIQUEIDENTIFIER NOT NULL,
            FromAccountId UNIQUEIDENTIFIER NOT NULL,
            ToAccountId UNIQUEIDENTIFIER NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Fee DECIMAL(18,2) NOT NULL DEFAULT 0,
            Reference NVARCHAR(50) NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            PaymentDate DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_InstantPayments_FromAccounts FOREIGN KEY (FromAccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_InstantPayments_ToAccounts FOREIGN KEY (ToAccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.PaymentLinks', N'U') IS NULL
        CREATE TABLE dbo.PaymentLinks (
            Id UNIQUEIDENTIFIER NOT NULL,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Title NVARCHAR(200) NOT NULL,
            LinkCode NVARCHAR(50) NOT NULL,
            ExpiryDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            PaidDate DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_PaymentLinks_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.MerchantDebitMandates', N'U') IS NULL
        CREATE TABLE dbo.MerchantDebitMandates (
            Id UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            MerchantName NVARCHAR(200) NOT NULL,
            MaxAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Frequency INT NOT NULL DEFAULT 0,
            NextDebitDate DATE NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_MerchantDebitMandates_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_MerchantDebitMandates_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.BulkPayrollBatches', N'U') IS NULL
        CREATE TABLE dbo.BulkPayrollBatches (
            Id UNIQUEIDENTIFIER NOT NULL,
            BranchId UNIQUEIDENTIFIER NOT NULL,
            CompanyName NVARCHAR(200) NOT NULL,
            TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            EmployeeCount INT NOT NULL DEFAULT 0,
            PayDate DATE NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_BulkPayrollBatches_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (Id)
        );
        IF OBJECT_ID(N'dbo.BulkPayrollItems', N'U') IS NULL
        CREATE TABLE dbo.BulkPayrollItems (
            Id UNIQUEIDENTIFIER NOT NULL,
            BatchId UNIQUEIDENTIFIER NOT NULL,
            EmployeeId UNIQUEIDENTIFIER NULL,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            FailureReason NVARCHAR(200) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_BulkPayrollItems_BulkPayrollBatches FOREIGN KEY (BatchId) REFERENCES dbo.BulkPayrollBatches (Id),
            CONSTRAINT FK_BulkPayrollItems_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees (Id),
            CONSTRAINT FK_BulkPayrollItems_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.TransferTrackingEvents', N'U') IS NULL
        CREATE TABLE dbo.TransferTrackingEvents (
            Id UNIQUEIDENTIFIER NOT NULL,
            InternationalTransferId UNIQUEIDENTIFIER NOT NULL,
            EventStatus INT NOT NULL DEFAULT 0,
            Location NVARCHAR(200) NOT NULL,
            EventDate DATETIME2 NOT NULL,
            Notes NVARCHAR(500) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_TransferTrackingEvents_InternationalTransfers FOREIGN KEY (InternationalTransferId) REFERENCES dbo.InternationalTransfers (Id)
        );
        IF OBJECT_ID(N'dbo.EWallets', N'U') IS NULL
        CREATE TABLE dbo.EWallets (
            Id UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            WalletNumber NVARCHAR(20) NOT NULL,
            Balance DECIMAL(18,2) NOT NULL DEFAULT 0,
            DailyLimit DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_EWallets_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.EWalletTransactions', N'U') IS NULL
        CREATE TABLE dbo.EWalletTransactions (
            Id UNIQUEIDENTIFIER NOT NULL,
            WalletId UNIQUEIDENTIFIER NOT NULL,
            Type INT NOT NULL DEFAULT 0,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            BalanceAfter DECIMAL(18,2) NOT NULL DEFAULT 0,
            Description NVARCHAR(500) NOT NULL,
            TransactionDate DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_EWalletTransactions_EWallets FOREIGN KEY (WalletId) REFERENCES dbo.EWallets (Id)
        );
        IF OBJECT_ID(N'dbo.CardlessWithdrawals', N'U') IS NULL
        CREATE TABLE dbo.CardlessWithdrawals (
            Id UNIQUEIDENTIFIER NOT NULL,
            AccountId UNIQUEIDENTIFIER NOT NULL,
            AtmId UNIQUEIDENTIFIER NULL,
            Code NVARCHAR(10) NOT NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            ExpiryDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            WithdrawnDate DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_CardlessWithdrawals_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_CardlessWithdrawals_ATMs FOREIGN KEY (AtmId) REFERENCES dbo.ATMs (Id)
        );
        IF OBJECT_ID(N'dbo.OtpCodes', N'U') IS NULL
        CREATE TABLE dbo.OtpCodes (
            Id UNIQUEIDENTIFIER NOT NULL,
            AppUserId UNIQUEIDENTIFIER NOT NULL,
            Code NVARCHAR(10) NOT NULL,
            Purpose NVARCHAR(100) NOT NULL,
            ExpiryDate DATETIME2 NOT NULL,
            IsUsed BIT NOT NULL DEFAULT 0,
            Attempts INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_OtpCodes_AppUsers FOREIGN KEY (AppUserId) REFERENCES dbo.AppUsers (Id)
        );
        IF OBJECT_ID(N'dbo.TrustedDevices', N'U') IS NULL
        CREATE TABLE dbo.TrustedDevices (
            Id UNIQUEIDENTIFIER NOT NULL,
            AppUserId UNIQUEIDENTIFIER NOT NULL,
            DeviceName NVARCHAR(200) NOT NULL,
            DeviceFingerprint NVARCHAR(200) NOT NULL,
            LastUsedAt DATETIME2 NOT NULL,
            IsTrusted BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_TrustedDevices_AppUsers FOREIGN KEY (AppUserId) REFERENCES dbo.AppUsers (Id)
        );
        IF OBJECT_ID(N'dbo.FraudRules', N'U') IS NULL
        CREATE TABLE dbo.FraudRules (
            Id UNIQUEIDENTIFIER NOT NULL,
            RuleCode NVARCHAR(20) NOT NULL,
            Name NVARCHAR(200) NOT NULL,
            RuleType INT NOT NULL DEFAULT 0,
            ThresholdValue DECIMAL(18,2) NOT NULL DEFAULT 0,
            RiskScore INT NOT NULL DEFAULT 0,
            IsActive BIT NOT NULL DEFAULT 0,
            Action INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.FraudRuleEvaluations', N'U') IS NULL
        CREATE TABLE dbo.FraudRuleEvaluations (
            Id UNIQUEIDENTIFIER NOT NULL,
            FraudRuleId UNIQUEIDENTIFIER NOT NULL,
            AccountId UNIQUEIDENTIFIER NULL,
            TransactionId UNIQUEIDENTIFIER NULL,
            Score INT NOT NULL DEFAULT 0,
            Triggered BIT NOT NULL DEFAULT 0,
            EvaluatedAt DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_FraudRuleEvaluations_FraudRules FOREIGN KEY (FraudRuleId) REFERENCES dbo.FraudRules (Id),
            CONSTRAINT FK_FraudRuleEvaluations_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id),
            CONSTRAINT FK_FraudRuleEvaluations_Transactions FOREIGN KEY (TransactionId) REFERENCES dbo.Transactions (Id)
        );
        IF OBJECT_ID(N'dbo.AmlAlerts', N'U') IS NULL
        CREATE TABLE dbo.AmlAlerts (
            Id UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            AccountId UNIQUEIDENTIFIER NULL,
            Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
            Reason NVARCHAR(500) NOT NULL,
            RiskLevel INT NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            DetectedDate DATETIME2 NOT NULL,
            ReviewedDate DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_AmlAlerts_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_AmlAlerts_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.AmlReports', N'U') IS NULL
        CREATE TABLE dbo.AmlReports (
            Id UNIQUEIDENTIFIER NOT NULL,
            ReportPeriod NVARCHAR(20) NOT NULL,
            TotalAlerts INT NOT NULL DEFAULT 0,
            ReportedAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            GeneratedDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.RiskProfiles', N'U') IS NULL
        CREATE TABLE dbo.RiskProfiles (
            Id UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            RiskLevel INT NOT NULL DEFAULT 0,
            DailyWithdrawalLimit DECIMAL(18,2) NOT NULL DEFAULT 0,
            DailyTransferLimit DECIMAL(18,2) NOT NULL DEFAULT 0,
            Score INT NOT NULL DEFAULT 0,
            ReviewDate DATE NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_RiskProfiles_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.LoginAlerts', N'U') IS NULL
        CREATE TABLE dbo.LoginAlerts (
            Id UNIQUEIDENTIFIER NOT NULL,
            AppUserId UNIQUEIDENTIFIER NOT NULL,
            DeviceName NVARCHAR(200) NOT NULL,
            LoginAt DATETIME2 NOT NULL,
            IpAddress NVARCHAR(50) NOT NULL,
            WasSuccessful BIT NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_LoginAlerts_AppUsers FOREIGN KEY (AppUserId) REFERENCES dbo.AppUsers (Id)
        );
        IF OBJECT_ID(N'dbo.NotificationPreferences', N'U') IS NULL
        CREATE TABLE dbo.NotificationPreferences (
            Id UNIQUEIDENTIFIER NOT NULL,
            AppUserId UNIQUEIDENTIFIER NOT NULL,
            EventType NVARCHAR(100) NOT NULL,
            ChannelSms BIT NOT NULL DEFAULT 0,
            ChannelEmail BIT NOT NULL DEFAULT 0,
            ChannelPush BIT NOT NULL DEFAULT 0,
            IsEnabled BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_NotificationPreferences_AppUsers FOREIGN KEY (AppUserId) REFERENCES dbo.AppUsers (Id)
        );
        IF OBJECT_ID(N'dbo.SupportTickets', N'U') IS NULL
        CREATE TABLE dbo.SupportTickets (
            Id UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            Subject NVARCHAR(200) NOT NULL,
            Category INT NOT NULL DEFAULT 0,
            Priority INT NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            AssignedTo NVARCHAR(200) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_SupportTickets_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.SupportTicketMessages', N'U') IS NULL
        CREATE TABLE dbo.SupportTicketMessages (
            Id UNIQUEIDENTIFIER NOT NULL,
            TicketId UNIQUEIDENTIFIER NOT NULL,
            SenderName NVARCHAR(200) NOT NULL,
            MessageText NVARCHAR(1000) NOT NULL,
            SentAt DATETIME2 NOT NULL,
            IsStaff BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_SupportTicketMessages_SupportTickets FOREIGN KEY (TicketId) REFERENCES dbo.SupportTickets (Id)
        );
        IF OBJECT_ID(N'dbo.SmartAlerts', N'U') IS NULL
        CREATE TABLE dbo.SmartAlerts (
            Id UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            AccountId UNIQUEIDENTIFIER NULL,
            AlertType INT NOT NULL DEFAULT 0,
            Message NVARCHAR(500) NOT NULL,
            TriggerValue DECIMAL(18,2) NOT NULL DEFAULT 0,
            IsRead BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_SmartAlerts_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
            CONSTRAINT FK_SmartAlerts_Accounts FOREIGN KEY (AccountId) REFERENCES dbo.Accounts (Id)
        );
        IF OBJECT_ID(N'dbo.FinancialStatements', N'U') IS NULL
        CREATE TABLE dbo.FinancialStatements (
            Id UNIQUEIDENTIFIER NOT NULL,
            StatementType INT NOT NULL DEFAULT 0,
            Period NVARCHAR(20) NOT NULL,
            TotalIncome DECIMAL(18,2) NOT NULL DEFAULT 0,
            TotalExpenses DECIMAL(18,2) NOT NULL DEFAULT 0,
            NetResult DECIMAL(18,2) NOT NULL DEFAULT 0,
            GeneratedDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.CustomerAnalytics', N'U') IS NULL
        CREATE TABLE dbo.CustomerAnalytics (
            Id UNIQUEIDENTIFIER NOT NULL,
            CustomerId UNIQUEIDENTIFIER NOT NULL,
            ActivityScore INT NOT NULL DEFAULT 0,
            ProfitabilityScore INT NOT NULL DEFAULT 0,
            ChurnRisk INT NOT NULL DEFAULT 0,
            TotalTransactions INT NOT NULL DEFAULT 0,
            TotalVolume DECIMAL(18,2) NOT NULL DEFAULT 0,
            CalculatedDate DATE NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_CustomerAnalytics_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id)
        );
        IF OBJECT_ID(N'dbo.LiquidityForecasts', N'U') IS NULL
        CREATE TABLE dbo.LiquidityForecasts (
            Id UNIQUEIDENTIFIER NOT NULL,
            BranchId UNIQUEIDENTIFIER NULL,
            ForecastDate DATE NOT NULL,
            ExpectedInflows DECIMAL(18,2) NOT NULL DEFAULT 0,
            ExpectedOutflows DECIMAL(18,2) NOT NULL DEFAULT 0,
            NetCash DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_LiquidityForecasts_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (Id)
        );
        IF OBJECT_ID(N'dbo.RegulatoryReports', N'U') IS NULL
        CREATE TABLE dbo.RegulatoryReports (
            Id UNIQUEIDENTIFIER NOT NULL,
            ReportCode NVARCHAR(20) NOT NULL,
            ReportName NVARCHAR(200) NOT NULL,
            Period NVARCHAR(20) NOT NULL,
            TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
            RecordCount INT NOT NULL DEFAULT 0,
            GeneratedDate DATETIME2 NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.Permissions', N'U') IS NULL
        CREATE TABLE dbo.Permissions (
            Id UNIQUEIDENTIFIER NOT NULL,
            PermissionCode NVARCHAR(50) NOT NULL,
            Name NVARCHAR(200) NOT NULL,
            SectionKey NVARCHAR(10) NOT NULL,
            Description NVARCHAR(500) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.RolePermissions', N'U') IS NULL
        CREATE TABLE dbo.RolePermissions (
            Id UNIQUEIDENTIFIER NOT NULL,
            PermissionId UNIQUEIDENTIFIER NOT NULL,
            Role INT NOT NULL DEFAULT 0,
            IsGranted BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_RolePermissions_Permissions FOREIGN KEY (PermissionId) REFERENCES dbo.Permissions (Id)
        );
        IF OBJECT_ID(N'dbo.ApprovalWorkflows', N'U') IS NULL
        CREATE TABLE dbo.ApprovalWorkflows (
            Id UNIQUEIDENTIFIER NOT NULL,
            WorkflowCode NVARCHAR(20) NOT NULL,
            Name NVARCHAR(200) NOT NULL,
            OperationType NVARCHAR(100) NOT NULL,
            RequiredApprovals INT NOT NULL DEFAULT 0,
            IsActive BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.ApprovalRequests', N'U') IS NULL
        CREATE TABLE dbo.ApprovalRequests (
            Id UNIQUEIDENTIFIER NOT NULL,
            WorkflowId UNIQUEIDENTIFIER NOT NULL,
            RequestedBy NVARCHAR(200) NOT NULL,
            OperationType NVARCHAR(100) NOT NULL,
            EntityName NVARCHAR(100) NOT NULL,
            EntityId UNIQUEIDENTIFIER NOT NULL,
            Amount DECIMAL(18,2) NULL,
            Status INT NOT NULL DEFAULT 0,
            ApprovalsCount INT NOT NULL DEFAULT 0,
            RequestedDate DATETIME2 NOT NULL,
            DecidedDate DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_ApprovalRequests_ApprovalWorkflows FOREIGN KEY (WorkflowId) REFERENCES dbo.ApprovalWorkflows (Id)
        );
        IF OBJECT_ID(N'dbo.BranchShifts', N'U') IS NULL
        CREATE TABLE dbo.BranchShifts (
            Id UNIQUEIDENTIFIER NOT NULL,
            BranchId UNIQUEIDENTIFIER NOT NULL,
            EmployeeId UNIQUEIDENTIFIER NOT NULL,
            ShiftDate DATE NOT NULL,
            ShiftType INT NOT NULL DEFAULT 0,
            StartTime TIME NOT NULL,
            EndTime TIME NOT NULL,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_BranchShifts_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (Id),
            CONSTRAINT FK_BranchShifts_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees (Id)
        );
        IF OBJECT_ID(N'dbo.BranchCashForecasts', N'U') IS NULL
        CREATE TABLE dbo.BranchCashForecasts (
            Id UNIQUEIDENTIFIER NOT NULL,
            BranchId UNIQUEIDENTIFIER NOT NULL,
            ForecastDate DATE NOT NULL,
            ExpectedCashIn DECIMAL(18,2) NOT NULL DEFAULT 0,
            ExpectedCashOut DECIMAL(18,2) NOT NULL DEFAULT 0,
            RequiredCash DECIMAL(18,2) NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_BranchCashForecasts_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (Id)
        );
        IF OBJECT_ID(N'dbo.ComplaintEscalations', N'U') IS NULL
        CREATE TABLE dbo.ComplaintEscalations (
            Id UNIQUEIDENTIFIER NOT NULL,
            ComplaintId UNIQUEIDENTIFIER NOT NULL,
            FromLevel INT NOT NULL DEFAULT 0,
            ToLevel INT NOT NULL DEFAULT 0,
            Reason NVARCHAR(500) NOT NULL,
            EscalatedDate DATETIME2 NOT NULL,
            EscalatedBy NVARCHAR(200) NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_ComplaintEscalations_CustomerComplaints FOREIGN KEY (ComplaintId) REFERENCES dbo.CustomerComplaints (Id)
        );
        IF OBJECT_ID(N'dbo.DocumentExpiryAlerts', N'U') IS NULL
        CREATE TABLE dbo.DocumentExpiryAlerts (
            Id UNIQUEIDENTIFIER NOT NULL,
            DocumentId UNIQUEIDENTIFIER NOT NULL,
            ExpiryDate DATE NOT NULL,
            AlertDaysBefore INT NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            NotifiedDate DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_DocumentExpiryAlerts_CustomerDocuments FOREIGN KEY (DocumentId) REFERENCES dbo.CustomerDocuments (Id)
        );
        IF OBJECT_ID(N'dbo.EmployeePerformanceReviews', N'U') IS NULL
        CREATE TABLE dbo.EmployeePerformanceReviews (
            Id UNIQUEIDENTIFIER NOT NULL,
            EmployeeId UNIQUEIDENTIFIER NOT NULL,
            ReviewPeriod NVARCHAR(20) NOT NULL,
            OperationsCompleted INT NOT NULL DEFAULT 0,
            ComplaintsResolved INT NOT NULL DEFAULT 0,
            ErrorsCount INT NOT NULL DEFAULT 0,
            Score INT NOT NULL DEFAULT 0,
            ReviewerName NVARCHAR(200) NOT NULL,
            ReviewDate DATE NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_EmployeePerformanceReviews_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees (Id)
        );
        IF OBJECT_ID(N'dbo.BackupJobs', N'U') IS NULL
        CREATE TABLE dbo.BackupJobs (
            Id UNIQUEIDENTIFIER NOT NULL,
            JobName NVARCHAR(200) NOT NULL,
            DatabaseName NVARCHAR(100) NOT NULL,
            Schedule NVARCHAR(100) NOT NULL,
            LastRunDate DATETIME2 NULL,
            IsActive BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.BackupHistory', N'U') IS NULL
        CREATE TABLE dbo.BackupHistory (
            Id UNIQUEIDENTIFIER NOT NULL,
            BackupJobId UNIQUEIDENTIFIER NOT NULL,
            BackupFile NVARCHAR(500) NOT NULL,
            SizeBytes BIGINT NOT NULL DEFAULT 0,
            Status INT NOT NULL DEFAULT 0,
            StartedAt DATETIME2 NOT NULL,
            FinishedAt DATETIME2 NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0,
            CONSTRAINT FK_BackupHistory_BackupJobs FOREIGN KEY (BackupJobId) REFERENCES dbo.BackupJobs (Id)
        );
        IF OBJECT_ID(N'dbo.SystemLogs', N'U') IS NULL
        CREATE TABLE dbo.SystemLogs (
            Id UNIQUEIDENTIFIER NOT NULL,
            LogLevel INT NOT NULL DEFAULT 0,
            Source NVARCHAR(200) NOT NULL,
            Message NVARCHAR(1000) NOT NULL,
            LoggedAt DATETIME2 NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );
        IF OBJECT_ID(N'dbo.PerformanceMetrics', N'U') IS NULL
        CREATE TABLE dbo.PerformanceMetrics (
            Id UNIQUEIDENTIFIER NOT NULL,
            OperationName NVARCHAR(200) NOT NULL,
            DurationMs BIGINT NOT NULL DEFAULT 0,
            ExecutedAt DATETIME2 NOT NULL,
            WasSlow BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL,
            IsDeleted BIT NOT NULL DEFAULT 0
        );

    """;
}
