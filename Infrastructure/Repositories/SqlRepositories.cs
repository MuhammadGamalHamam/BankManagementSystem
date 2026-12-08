using Microsoft.Data.SqlClient;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Domain.ValueObjects;

namespace BankManagementSystem.Infrastructure.Repositories;

public abstract class SqlRepositoryBase<T> : IRepository<T> where T : BaseEntity
{
    protected readonly string ConnectionString;

    protected SqlRepositoryBase(string connectionString)
    {
        ConnectionString = connectionString;
    }

    protected abstract string TableName { get; }
    protected abstract string SelectColumns { get; }
    protected abstract string InsertSql { get; }
    protected abstract string UpdateSql { get; }

    protected abstract T Map(SqlDataReader reader);
    protected abstract void AddParameters(SqlCommand command, T entity);

    private async Task<SqlConnection> OpenConnectionAsync(CancellationToken cancellationToken)
    {
        SqlConnection connection = new(ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    protected async Task<IReadOnlyList<T>> QueryAsync(string sql, Func<SqlDataReader, T> map, CancellationToken cancellationToken, params SqlParameter[] parameters)
    {
        List<T> result = new();
        await using SqlConnection connection = await OpenConnectionAsync(cancellationToken);
        await using SqlCommand command = new(sql, connection);
        command.Parameters.AddRange(parameters);
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(map(reader));
        }

        return result;
    }

    protected async Task<int> ExecuteAsync(string sql, CancellationToken cancellationToken, Action<SqlCommand>? configure = null)
    {
        await using SqlConnection connection = await OpenConnectionAsync(cancellationToken);
        await using SqlCommand command = new(sql, connection);
        configure?.Invoke(command);
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    protected async Task<TScalar> ExecuteScalarAsync<TScalar>(string sql, CancellationToken cancellationToken, params SqlParameter[] parameters)
    {
        await using SqlConnection connection = await OpenConnectionAsync(cancellationToken);
        await using SqlCommand command = new(sql, connection);
        command.Parameters.AddRange(parameters);
        object? value = await command.ExecuteScalarAsync(cancellationToken);
        return (TScalar)Convert.ChangeType(value, typeof(TScalar));
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<T> result = await QueryAsync(
            $"SELECT {SelectColumns} FROM dbo.{TableName} WHERE Id = @Id AND IsDeleted = 0",
            Map, cancellationToken, new SqlParameter("@Id", id));
        return result.FirstOrDefault();
    }

    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await QueryAsync(
            $"SELECT {SelectColumns} FROM dbo.{TableName} WHERE IsDeleted = 0 ORDER BY CreatedAt",
            Map, cancellationToken);
    }

    public virtual async Task<IReadOnlyList<T>> FindAsync(Func<T, bool> predicate, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<T> all = await GetAllAsync(cancellationToken);
        return all.Where(predicate).ToList();
    }

    public virtual async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        entity.CreatedAt = DateTime.UtcNow;
        await ExecuteAsync(InsertSql, cancellationToken, command => AddParameters(command, entity));
    }

    public virtual async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        await ExecuteAsync(UpdateSql, cancellationToken, command => AddParameters(command, entity));
    }

    public virtual async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await ExecuteAsync(
            $"UPDATE dbo.{TableName} SET IsDeleted = 1, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            cancellationToken,
            command =>
            {
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);
            });
    }

    public virtual async Task RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await ExecuteAsync(
            $"UPDATE dbo.{TableName} SET IsDeleted = 0, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            cancellationToken,
            command =>
            {
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);
            });
    }

    public static Guid GetGuid(SqlDataReader reader, string column) => reader.GetGuid(reader.GetOrdinal(column));
    public static string GetString(SqlDataReader reader, string column) => reader.GetString(reader.GetOrdinal(column));
    public static string? GetStringOrNull(SqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    public static decimal GetDecimal(SqlDataReader reader, string column) => reader.GetDecimal(reader.GetOrdinal(column));
    public static int GetInt32(SqlDataReader reader, string column) => reader.GetInt32(reader.GetOrdinal(column));
    public static bool GetBoolean(SqlDataReader reader, string column) => reader.GetBoolean(reader.GetOrdinal(column));
    public static TimeSpan GetTimeSpan(SqlDataReader reader, string column) => reader.GetTimeSpan(reader.GetOrdinal(column));
    public static DateTime GetDateTime(SqlDataReader reader, string column) => reader.GetDateTime(reader.GetOrdinal(column));
    public static DateTime? GetDateTimeOrNull(SqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
    }

    public static Guid? GetGuidOrNull(SqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetGuid(ordinal);
    }

    public static decimal? GetDecimalOrNull(SqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetDecimal(ordinal);
    }

    public static int? GetInt32OrNull(SqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
    }

    public static void MapAuditFields(SqlDataReader reader, BaseEntity entity)
    {
        entity.CreatedAt = GetDateTime(reader, "CreatedAt");
        entity.UpdatedAt = GetDateTimeOrNull(reader, "UpdatedAt");
        entity.IsDeleted = GetBoolean(reader, "IsDeleted");
    }
}


public sealed class SqlCustomerRepository : SqlRepositoryBase<Customer>, ICustomerRepository
{
    public SqlCustomerRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "Customers";
    protected override string SelectColumns => "Id, CustomerType, FullName, NationalId, Mobile, Email, Address, DateOfBirth, KYCStatus, IsActive, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.Customers (Id, CustomerType, FullName, NationalId, Mobile, Email, Address, DateOfBirth, KYCStatus, IsActive, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerType, @FullName, @NationalId, @Mobile, @Email, @Address, @DateOfBirth, @KYCStatus, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.Customers SET CustomerType = @CustomerType, FullName = @FullName, NationalId = @NationalId, Mobile = @Mobile, Email = @Email, Address = @Address, DateOfBirth = @DateOfBirth, KYCStatus = @KYCStatus, IsActive = @IsActive, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override Customer Map(SqlDataReader reader)
    {
        Customer customer = new()
        {
            Id = GetGuid(reader, "Id"),
            CustomerType = (CustomerType)GetInt32(reader, "CustomerType"),
            FullName = GetString(reader, "FullName"),
            NationalId = GetString(reader, "NationalId"),
            Mobile = GetString(reader, "Mobile"),
            Email = GetStringOrNull(reader, "Email"),
            Address = GetString(reader, "Address"),
            DateOfBirth = GetDateTimeOrNull(reader, "DateOfBirth"),
            KYCStatus = (KYCStatus)GetInt32(reader, "KYCStatus"),
            IsActive = GetBoolean(reader, "IsActive"),
        };
        MapAuditFields(reader, customer);
        return customer;
    }

    protected override void AddParameters(SqlCommand command, Customer customer)
    {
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
    }

    public async Task<Customer?> GetByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Customer> result = await QueryAsync(
            $"SELECT {SelectColumns} FROM dbo.Customers WHERE NationalId = @NationalId AND IsDeleted = 0",
            Map, cancellationToken, new SqlParameter("@NationalId", nationalId));
        return result.FirstOrDefault();
    }

    public async Task<IReadOnlyList<Customer>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        string pattern = $"%{term}%";
        return await QueryAsync(
            $"SELECT {SelectColumns} FROM dbo.Customers WHERE IsDeleted = 0 AND (FullName LIKE @Term OR Mobile LIKE @Term OR NationalId LIKE @Term)",
            Map, cancellationToken, new SqlParameter("@Term", pattern));
    }
}

public sealed class SqlAccountRepository : SqlRepositoryBase<Account>, IAccountRepository
{
    public SqlAccountRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "Accounts";
    protected override string SelectColumns => "Id, CustomerId, BranchId, AccountNumber, AccountType, Currency, Balance, Status, OpenedDate, InterestRate, OverdraftLimit, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.Accounts (Id, CustomerId, BranchId, AccountNumber, AccountType, Currency, Balance, Status, OpenedDate, InterestRate, OverdraftLimit, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @BranchId, @AccountNumber, @AccountType, @Currency, @Balance, @Status, @OpenedDate, @InterestRate, @OverdraftLimit, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.Accounts SET CustomerId = @CustomerId, BranchId = @BranchId, AccountNumber = @AccountNumber, AccountType = @AccountType, Currency = @Currency, Balance = @Balance, Status = @Status, OpenedDate = @OpenedDate, InterestRate = @InterestRate, OverdraftLimit = @OverdraftLimit, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override Account Map(SqlDataReader reader)
    {
        AccountType accountType = (AccountType)GetInt32(reader, "AccountType");
        string currency = GetString(reader, "Currency");
        Account account = accountType switch
        {
            AccountType.Savings => new SavingsAccount(
                GetGuid(reader, "Id"),
                GetGuid(reader, "CustomerId"),
                GetGuid(reader, "BranchId"),
                AccountNumber.Parse(GetString(reader, "AccountNumber")),
                currency,
                new Money(GetDecimal(reader, "Balance"), currency),
                (AccountStatus)GetInt32(reader, "Status"),
                GetDateTime(reader, "OpenedDate"),
                GetDecimal(reader, "InterestRate"),
                GetDecimal(reader, "OverdraftLimit")),
            AccountType.Checking => new CheckingAccount(
                GetGuid(reader, "Id"),
                GetGuid(reader, "CustomerId"),
                GetGuid(reader, "BranchId"),
                AccountNumber.Parse(GetString(reader, "AccountNumber")),
                currency,
                new Money(GetDecimal(reader, "Balance"), currency),
                (AccountStatus)GetInt32(reader, "Status"),
                GetDateTime(reader, "OpenedDate"),
                GetDecimal(reader, "InterestRate"),
                GetDecimal(reader, "OverdraftLimit")),
            AccountType.FixedDeposit => new FixedDepositAccount(
                GetGuid(reader, "Id"),
                GetGuid(reader, "CustomerId"),
                GetGuid(reader, "BranchId"),
                AccountNumber.Parse(GetString(reader, "AccountNumber")),
                currency,
                new Money(GetDecimal(reader, "Balance"), currency),
                (AccountStatus)GetInt32(reader, "Status"),
                GetDateTime(reader, "OpenedDate"),
                GetDecimal(reader, "InterestRate"),
                GetDecimal(reader, "OverdraftLimit")),
            _ => throw new InvalidOperationException($"Unknown account type {(int)accountType}.")
        };
        MapAuditFields(reader, account);
        return account;
    }

    protected override void AddParameters(SqlCommand command, Account account)
    {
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
    }

    public async Task<Account?> GetByNumberAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Account> result = await QueryAsync(
            $"SELECT {SelectColumns} FROM dbo.Accounts WHERE AccountNumber = @AccountNumber AND IsDeleted = 0",
            Map, cancellationToken, new SqlParameter("@AccountNumber", accountNumber.Value));
        return result.FirstOrDefault();
    }
}

public sealed class SqlInsuranceClaimRepository : SqlRepositoryBase<InsuranceClaim>, IInsuranceClaimRepository
{
    public SqlInsuranceClaimRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "InsuranceClaims";
    protected override string SelectColumns => "Id, PolicyId, ClaimNumber, ClaimAmount, ClaimDate, Description, Status, DecidedDate, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.InsuranceClaims (Id, PolicyId, ClaimNumber, ClaimAmount, ClaimDate, Description, Status, DecidedDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @PolicyId, @ClaimNumber, @ClaimAmount, @ClaimDate, @Description, @Status, @DecidedDate, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.InsuranceClaims SET PolicyId = @PolicyId, ClaimNumber = @ClaimNumber, ClaimAmount = @ClaimAmount, ClaimDate = @ClaimDate, Description = @Description, Status = @Status, DecidedDate = @DecidedDate, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override InsuranceClaim Map(SqlDataReader reader)
    {
        InsuranceClaim insuranceClaim = new()
        {
            Id = GetGuid(reader, "Id"),
            PolicyId = GetGuid(reader, "PolicyId"),
            ClaimNumber = GetString(reader, "ClaimNumber"),
            ClaimAmount = GetDecimal(reader, "ClaimAmount"),
            ClaimDate = GetDateTime(reader, "ClaimDate"),
            Description = GetString(reader, "Description"),
            Status = (InsuranceClaimStatus)GetInt32(reader, "Status"),
            DecidedDate = GetDateTimeOrNull(reader, "DecidedDate"),
        };
        MapAuditFields(reader, insuranceClaim);
        return insuranceClaim;
    }

    protected override void AddParameters(SqlCommand command, InsuranceClaim insuranceClaim)
    {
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
    }

    public async Task<int> GetNextClaimNumberAsync(CancellationToken cancellationToken = default)
    {
        int nextNumber = await ExecuteScalarAsync<int>("SELECT NEXT VALUE FOR dbo.InsuranceClaimSeq", cancellationToken);
        return nextNumber;
    }
}

public sealed class SqlLoanCollateralRepository : SqlRepositoryBase<LoanCollateral>
{
    public SqlLoanCollateralRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "LoanCollaterals";
    protected override string SelectColumns => "Id, LoanId, CollateralType, Description, EstimatedValue, Status, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.LoanCollaterals (Id, LoanId, CollateralType, Description, EstimatedValue, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @LoanId, @CollateralType, @Description, @EstimatedValue, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.LoanCollaterals SET LoanId = @LoanId, CollateralType = @CollateralType, Description = @Description, EstimatedValue = @EstimatedValue, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override LoanCollateral Map(SqlDataReader reader)
    {
        LoanCollateral collateral = new()
        {
            Id = GetGuid(reader, "Id"),
            LoanId = GetGuid(reader, "LoanId"),
            CollateralType = (CollateralType)GetInt32(reader, "CollateralType"),
            Description = GetString(reader, "Description"),
            EstimatedValue = GetDecimal(reader, "EstimatedValue"),
            Status = (CollateralStatus)GetInt32(reader, "Status"),
        };
        MapAuditFields(reader, collateral);
        return collateral;
    }

    protected override void AddParameters(SqlCommand command, LoanCollateral collateral)
    {
        command.Parameters.AddWithValue("@Id", collateral.Id);
        command.Parameters.AddWithValue("@LoanId", collateral.LoanId);
        command.Parameters.AddWithValue("@CollateralType", (int)collateral.CollateralType);
        command.Parameters.AddWithValue("@Description", collateral.Description);
        command.Parameters.AddWithValue("@EstimatedValue", collateral.EstimatedValue);
        command.Parameters.AddWithValue("@Status", (int)collateral.Status);
        command.Parameters.AddWithValue("@CreatedAt", collateral.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)collateral.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", collateral.IsDeleted);
    }
}

public sealed class SqlCreditScoreRepository : SqlRepositoryBase<CreditScore>
{
    public SqlCreditScoreRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "CreditScores";
    protected override string SelectColumns => "Id, CustomerId, Score, Provider, CheckedAt, Notes, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.CreditScores (Id, CustomerId, Score, Provider, CheckedAt, Notes, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @Score, @Provider, @CheckedAt, @Notes, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.CreditScores SET CustomerId = @CustomerId, Score = @Score, Provider = @Provider, CheckedAt = @CheckedAt, Notes = @Notes, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override CreditScore Map(SqlDataReader reader)
    {
        CreditScore creditScore = new()
        {
            Id = GetGuid(reader, "Id"),
            CustomerId = GetGuid(reader, "CustomerId"),
            Score = GetInt32(reader, "Score"),
            Provider = (CreditScoreProvider)GetInt32(reader, "Provider"),
            CheckedAt = GetDateTime(reader, "CheckedAt"),
            Notes = GetStringOrNull(reader, "Notes"),
        };
        MapAuditFields(reader, creditScore);
        return creditScore;
    }

    protected override void AddParameters(SqlCommand command, CreditScore creditScore)
    {
        command.Parameters.AddWithValue("@Id", creditScore.Id);
        command.Parameters.AddWithValue("@CustomerId", creditScore.CustomerId);
        command.Parameters.AddWithValue("@Score", creditScore.Score);
        command.Parameters.AddWithValue("@Provider", (int)creditScore.Provider);
        command.Parameters.AddWithValue("@CheckedAt", creditScore.CheckedAt);
        command.Parameters.AddWithValue("@Notes", (object?)creditScore.Notes ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", creditScore.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)creditScore.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", creditScore.IsDeleted);
    }
}

public sealed class SqlJointAccountRepository : SqlRepositoryBase<JointAccount>
{
    public SqlJointAccountRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "JointAccounts";
    protected override string SelectColumns => "Id, AccountId, CustomerId, Relationship, CanWithdraw, AddedAt, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.JointAccounts (Id, AccountId, CustomerId, Relationship, CanWithdraw, AddedAt, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @CustomerId, @Relationship, @CanWithdraw, @AddedAt, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.JointAccounts SET AccountId = @AccountId, CustomerId = @CustomerId, Relationship = @Relationship, CanWithdraw = @CanWithdraw, AddedAt = @AddedAt, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override JointAccount Map(SqlDataReader reader)
    {
        JointAccount jointAccount = new()
        {
            Id = GetGuid(reader, "Id"),
            AccountId = GetGuid(reader, "AccountId"),
            CustomerId = GetGuid(reader, "CustomerId"),
            Relationship = (Relationship)GetInt32(reader, "Relationship"),
            CanWithdraw = GetBoolean(reader, "CanWithdraw"),
            AddedAt = GetDateTime(reader, "AddedAt"),
        };
        MapAuditFields(reader, jointAccount);
        return jointAccount;
    }

    protected override void AddParameters(SqlCommand command, JointAccount jointAccount)
    {
        command.Parameters.AddWithValue("@Id", jointAccount.Id);
        command.Parameters.AddWithValue("@AccountId", jointAccount.AccountId);
        command.Parameters.AddWithValue("@CustomerId", jointAccount.CustomerId);
        command.Parameters.AddWithValue("@Relationship", (int)jointAccount.Relationship);
        command.Parameters.AddWithValue("@CanWithdraw", jointAccount.CanWithdraw);
        command.Parameters.AddWithValue("@AddedAt", jointAccount.AddedAt);
        command.Parameters.AddWithValue("@CreatedAt", jointAccount.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)jointAccount.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", jointAccount.IsDeleted);
    }
}

public sealed class SqlScheduledPaymentRepository : SqlRepositoryBase<ScheduledPayment>
{
    public SqlScheduledPaymentRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "ScheduledPayments";
    protected override string SelectColumns => "Id, AccountId, BeneficiaryId, Amount, PaymentDate, Status, Description, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.ScheduledPayments (Id, AccountId, BeneficiaryId, Amount, PaymentDate, Status, Description, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @BeneficiaryId, @Amount, @PaymentDate, @Status, @Description, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.ScheduledPayments SET AccountId = @AccountId, BeneficiaryId = @BeneficiaryId, Amount = @Amount, PaymentDate = @PaymentDate, Status = @Status, Description = @Description, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override ScheduledPayment Map(SqlDataReader reader)
    {
        ScheduledPayment scheduledPayment = new()
        {
            Id = GetGuid(reader, "Id"),
            AccountId = GetGuid(reader, "AccountId"),
            BeneficiaryId = GetGuid(reader, "BeneficiaryId"),
            Amount = GetDecimal(reader, "Amount"),
            PaymentDate = GetDateTime(reader, "PaymentDate"),
            Status = (ScheduledPaymentStatus)GetInt32(reader, "Status"),
            Description = GetStringOrNull(reader, "Description"),
        };
        MapAuditFields(reader, scheduledPayment);
        return scheduledPayment;
    }

    protected override void AddParameters(SqlCommand command, ScheduledPayment scheduledPayment)
    {
        command.Parameters.AddWithValue("@Id", scheduledPayment.Id);
        command.Parameters.AddWithValue("@AccountId", scheduledPayment.AccountId);
        command.Parameters.AddWithValue("@BeneficiaryId", scheduledPayment.BeneficiaryId);
        command.Parameters.AddWithValue("@Amount", scheduledPayment.Amount);
        command.Parameters.AddWithValue("@PaymentDate", scheduledPayment.PaymentDate);
        command.Parameters.AddWithValue("@Status", (int)scheduledPayment.Status);
        command.Parameters.AddWithValue("@Description", (object?)scheduledPayment.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", scheduledPayment.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)scheduledPayment.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", scheduledPayment.IsDeleted);
    }
}

public sealed class SqlInternationalTransferRepository : SqlRepositoryBase<InternationalTransfer>
{
    public SqlInternationalTransferRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "InternationalTransfers";
    protected override string SelectColumns => "Id, FromAccountId, BeneficiaryName, Country, SwiftCode, Currency, Amount, Fee, Status, TransferDate, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.InternationalTransfers (Id, FromAccountId, BeneficiaryName, Country, SwiftCode, Currency, Amount, Fee, Status, TransferDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @FromAccountId, @BeneficiaryName, @Country, @SwiftCode, @Currency, @Amount, @Fee, @Status, @TransferDate, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.InternationalTransfers SET FromAccountId = @FromAccountId, BeneficiaryName = @BeneficiaryName, Country = @Country, SwiftCode = @SwiftCode, Currency = @Currency, Amount = @Amount, Fee = @Fee, Status = @Status, TransferDate = @TransferDate, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override InternationalTransfer Map(SqlDataReader reader)
    {
        InternationalTransfer internationalTransfer = new()
        {
            Id = GetGuid(reader, "Id"),
            FromAccountId = GetGuid(reader, "FromAccountId"),
            BeneficiaryName = GetString(reader, "BeneficiaryName"),
            Country = GetString(reader, "Country"),
            SwiftCode = GetString(reader, "SwiftCode"),
            Currency = GetString(reader, "Currency"),
            Amount = new Money(GetDecimal(reader, "Amount"), GetString(reader, "Currency")),
            Fee = GetDecimal(reader, "Fee"),
            Status = (InternationalTransferStatus)GetInt32(reader, "Status"),
            TransferDate = GetDateTime(reader, "TransferDate"),
        };
        MapAuditFields(reader, internationalTransfer);
        return internationalTransfer;
    }

    protected override void AddParameters(SqlCommand command, InternationalTransfer internationalTransfer)
    {
        command.Parameters.AddWithValue("@Id", internationalTransfer.Id);
        command.Parameters.AddWithValue("@FromAccountId", internationalTransfer.FromAccountId);
        command.Parameters.AddWithValue("@BeneficiaryName", internationalTransfer.BeneficiaryName);
        command.Parameters.AddWithValue("@Country", internationalTransfer.Country);
        command.Parameters.AddWithValue("@SwiftCode", internationalTransfer.SwiftCode);
        command.Parameters.AddWithValue("@Currency", internationalTransfer.Currency);
        command.Parameters.AddWithValue("@Amount", internationalTransfer.Amount.Amount);
        command.Parameters.AddWithValue("@Fee", internationalTransfer.Fee);
        command.Parameters.AddWithValue("@Status", (int)internationalTransfer.Status);
        command.Parameters.AddWithValue("@TransferDate", internationalTransfer.TransferDate);
        command.Parameters.AddWithValue("@CreatedAt", internationalTransfer.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)internationalTransfer.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", internationalTransfer.IsDeleted);
    }
}

public sealed class SqlForeignExchangeTransactionRepository : SqlRepositoryBase<ForeignExchangeTransaction>
{
    public SqlForeignExchangeTransactionRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "ForeignExchangeTransactions";
    protected override string SelectColumns => "Id, AccountId, FromCurrency, ToCurrency, Rate, Amount, ConvertedAmount, TransactionDate, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.ForeignExchangeTransactions (Id, AccountId, FromCurrency, ToCurrency, Rate, Amount, ConvertedAmount, TransactionDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @FromCurrency, @ToCurrency, @Rate, @Amount, @ConvertedAmount, @TransactionDate, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.ForeignExchangeTransactions SET AccountId = @AccountId, FromCurrency = @FromCurrency, ToCurrency = @ToCurrency, Rate = @Rate, Amount = @Amount, ConvertedAmount = @ConvertedAmount, TransactionDate = @TransactionDate, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override ForeignExchangeTransaction Map(SqlDataReader reader)
    {
        ForeignExchangeTransaction foreignExchangeTransaction = new()
        {
            Id = GetGuid(reader, "Id"),
            AccountId = GetGuid(reader, "AccountId"),
            FromCurrency = GetString(reader, "FromCurrency"),
            ToCurrency = GetString(reader, "ToCurrency"),
            Rate = GetDecimal(reader, "Rate"),
            Amount = GetDecimal(reader, "Amount"),
            ConvertedAmount = GetDecimal(reader, "ConvertedAmount"),
            TransactionDate = GetDateTime(reader, "TransactionDate"),
        };
        MapAuditFields(reader, foreignExchangeTransaction);
        return foreignExchangeTransaction;
    }

    protected override void AddParameters(SqlCommand command, ForeignExchangeTransaction foreignExchangeTransaction)
    {
        command.Parameters.AddWithValue("@Id", foreignExchangeTransaction.Id);
        command.Parameters.AddWithValue("@AccountId", foreignExchangeTransaction.AccountId);
        command.Parameters.AddWithValue("@FromCurrency", foreignExchangeTransaction.FromCurrency);
        command.Parameters.AddWithValue("@ToCurrency", foreignExchangeTransaction.ToCurrency);
        command.Parameters.AddWithValue("@Rate", foreignExchangeTransaction.Rate);
        command.Parameters.AddWithValue("@Amount", foreignExchangeTransaction.Amount);
        command.Parameters.AddWithValue("@ConvertedAmount", foreignExchangeTransaction.ConvertedAmount);
        command.Parameters.AddWithValue("@TransactionDate", foreignExchangeTransaction.TransactionDate);
        command.Parameters.AddWithValue("@CreatedAt", foreignExchangeTransaction.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)foreignExchangeTransaction.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", foreignExchangeTransaction.IsDeleted);
    }
}

public sealed class SqlBankGuaranteeRepository : SqlRepositoryBase<BankGuarantee>
{
    public SqlBankGuaranteeRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "BankGuarantees";
    protected override string SelectColumns => "Id, CustomerId, GuaranteeType, Amount, IssueDate, ExpiryDate, Status, Beneficiary, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.BankGuarantees (Id, CustomerId, GuaranteeType, Amount, IssueDate, ExpiryDate, Status, Beneficiary, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @GuaranteeType, @Amount, @IssueDate, @ExpiryDate, @Status, @Beneficiary, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.BankGuarantees SET CustomerId = @CustomerId, GuaranteeType = @GuaranteeType, Amount = @Amount, IssueDate = @IssueDate, ExpiryDate = @ExpiryDate, Status = @Status, Beneficiary = @Beneficiary, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override BankGuarantee Map(SqlDataReader reader)
    {
        BankGuarantee bankGuarantee = new()
        {
            Id = GetGuid(reader, "Id"),
            CustomerId = GetGuid(reader, "CustomerId"),
            GuaranteeType = (GuaranteeType)GetInt32(reader, "GuaranteeType"),
            Amount = GetDecimal(reader, "Amount"),
            IssueDate = GetDateTime(reader, "IssueDate"),
            ExpiryDate = GetDateTime(reader, "ExpiryDate"),
            Status = (GuaranteeStatus)GetInt32(reader, "Status"),
            Beneficiary = GetString(reader, "Beneficiary"),
        };
        MapAuditFields(reader, bankGuarantee);
        return bankGuarantee;
    }

    protected override void AddParameters(SqlCommand command, BankGuarantee bankGuarantee)
    {
        command.Parameters.AddWithValue("@Id", bankGuarantee.Id);
        command.Parameters.AddWithValue("@CustomerId", bankGuarantee.CustomerId);
        command.Parameters.AddWithValue("@GuaranteeType", (int)bankGuarantee.GuaranteeType);
        command.Parameters.AddWithValue("@Amount", bankGuarantee.Amount);
        command.Parameters.AddWithValue("@IssueDate", bankGuarantee.IssueDate);
        command.Parameters.AddWithValue("@ExpiryDate", bankGuarantee.ExpiryDate);
        command.Parameters.AddWithValue("@Status", (int)bankGuarantee.Status);
        command.Parameters.AddWithValue("@Beneficiary", bankGuarantee.Beneficiary);
        command.Parameters.AddWithValue("@CreatedAt", bankGuarantee.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)bankGuarantee.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", bankGuarantee.IsDeleted);
    }
}

public sealed class SqlSafeDepositBoxRepository : SqlRepositoryBase<SafeDepositBox>
{
    public SqlSafeDepositBoxRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "SafeDepositBoxes";
    protected override string SelectColumns => "Id, BranchId, CustomerId, BoxNumber, Size, AnnualFee, Status, RentedFrom, RentedUntil, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.SafeDepositBoxes (Id, BranchId, CustomerId, BoxNumber, Size, AnnualFee, Status, RentedFrom, RentedUntil, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BranchId, @CustomerId, @BoxNumber, @Size, @AnnualFee, @Status, @RentedFrom, @RentedUntil, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.SafeDepositBoxes SET BranchId = @BranchId, CustomerId = @CustomerId, BoxNumber = @BoxNumber, Size = @Size, AnnualFee = @AnnualFee, Status = @Status, RentedFrom = @RentedFrom, RentedUntil = @RentedUntil, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override SafeDepositBox Map(SqlDataReader reader)
    {
        SafeDepositBox safeDepositBox = new()
        {
            Id = GetGuid(reader, "Id"),
            BranchId = GetGuid(reader, "BranchId"),
            CustomerId = GetGuidOrNull(reader, "CustomerId"),
            BoxNumber = GetString(reader, "BoxNumber"),
            Size = (BoxSize)GetInt32(reader, "Size"),
            AnnualFee = GetDecimal(reader, "AnnualFee"),
            Status = (BoxStatus)GetInt32(reader, "Status"),
            RentedFrom = GetDateTimeOrNull(reader, "RentedFrom"),
            RentedUntil = GetDateTimeOrNull(reader, "RentedUntil"),
        };
        MapAuditFields(reader, safeDepositBox);
        return safeDepositBox;
    }

    protected override void AddParameters(SqlCommand command, SafeDepositBox safeDepositBox)
    {
        command.Parameters.AddWithValue("@Id", safeDepositBox.Id);
        command.Parameters.AddWithValue("@BranchId", safeDepositBox.BranchId);
        command.Parameters.AddWithValue("@CustomerId", (object?)safeDepositBox.CustomerId ?? DBNull.Value);
        command.Parameters.AddWithValue("@BoxNumber", safeDepositBox.BoxNumber);
        command.Parameters.AddWithValue("@Size", (int)safeDepositBox.Size);
        command.Parameters.AddWithValue("@AnnualFee", safeDepositBox.AnnualFee);
        command.Parameters.AddWithValue("@Status", (int)safeDepositBox.Status);
        command.Parameters.AddWithValue("@RentedFrom", (object?)safeDepositBox.RentedFrom ?? DBNull.Value);
        command.Parameters.AddWithValue("@RentedUntil", (object?)safeDepositBox.RentedUntil ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", safeDepositBox.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)safeDepositBox.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", safeDepositBox.IsDeleted);
    }
}

public sealed class SqlDebitAuthorizationRepository : SqlRepositoryBase<DebitAuthorization>
{
    public SqlDebitAuthorizationRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "DebitAuthorizations";
    protected override string SelectColumns => "Id, AccountId, MerchantName, MaxAmount, Frequency, IsActive, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.DebitAuthorizations (Id, AccountId, MerchantName, MaxAmount, Frequency, IsActive, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @MerchantName, @MaxAmount, @Frequency, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.DebitAuthorizations SET AccountId = @AccountId, MerchantName = @MerchantName, MaxAmount = @MaxAmount, Frequency = @Frequency, IsActive = @IsActive, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override DebitAuthorization Map(SqlDataReader reader)
    {
        DebitAuthorization debitAuthorization = new()
        {
            Id = GetGuid(reader, "Id"),
            AccountId = GetGuid(reader, "AccountId"),
            MerchantName = GetString(reader, "MerchantName"),
            MaxAmount = GetDecimal(reader, "MaxAmount"),
            Frequency = (DebitFrequency)GetInt32(reader, "Frequency"),
            IsActive = GetBoolean(reader, "IsActive"),
        };
        MapAuditFields(reader, debitAuthorization);
        return debitAuthorization;
    }

    protected override void AddParameters(SqlCommand command, DebitAuthorization debitAuthorization)
    {
        command.Parameters.AddWithValue("@Id", debitAuthorization.Id);
        command.Parameters.AddWithValue("@AccountId", debitAuthorization.AccountId);
        command.Parameters.AddWithValue("@MerchantName", debitAuthorization.MerchantName);
        command.Parameters.AddWithValue("@MaxAmount", debitAuthorization.MaxAmount);
        command.Parameters.AddWithValue("@Frequency", (int)debitAuthorization.Frequency);
        command.Parameters.AddWithValue("@IsActive", debitAuthorization.IsActive);
        command.Parameters.AddWithValue("@CreatedAt", debitAuthorization.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)debitAuthorization.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", debitAuthorization.IsDeleted);
    }
}

public sealed class SqlKYCReviewRepository : SqlRepositoryBase<KYCReview>
{
    public SqlKYCReviewRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "KYCReviews";
    protected override string SelectColumns => "Id, CustomerId, ReviewType, Status, ReviewedBy, ReviewDate, Notes, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.KYCReviews (Id, CustomerId, ReviewType, Status, ReviewedBy, ReviewDate, Notes, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @ReviewType, @Status, @ReviewedBy, @ReviewDate, @Notes, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.KYCReviews SET CustomerId = @CustomerId, ReviewType = @ReviewType, Status = @Status, ReviewedBy = @ReviewedBy, ReviewDate = @ReviewDate, Notes = @Notes, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override KYCReview Map(SqlDataReader reader)
    {
        KYCReview kycReview = new()
        {
            Id = GetGuid(reader, "Id"),
            CustomerId = GetGuid(reader, "CustomerId"),
            ReviewType = (KYCReviewType)GetInt32(reader, "ReviewType"),
            Status = (KYCReviewStatus)GetInt32(reader, "Status"),
            ReviewedBy = GetStringOrNull(reader, "ReviewedBy"),
            ReviewDate = GetDateTimeOrNull(reader, "ReviewDate"),
            Notes = GetStringOrNull(reader, "Notes"),
        };
        MapAuditFields(reader, kycReview);
        return kycReview;
    }

    protected override void AddParameters(SqlCommand command, KYCReview kycReview)
    {
        command.Parameters.AddWithValue("@Id", kycReview.Id);
        command.Parameters.AddWithValue("@CustomerId", kycReview.CustomerId);
        command.Parameters.AddWithValue("@ReviewType", (int)kycReview.ReviewType);
        command.Parameters.AddWithValue("@Status", (int)kycReview.Status);
        command.Parameters.AddWithValue("@ReviewedBy", (object?)kycReview.ReviewedBy ?? DBNull.Value);
        command.Parameters.AddWithValue("@ReviewDate", (object?)kycReview.ReviewDate ?? DBNull.Value);
        command.Parameters.AddWithValue("@Notes", (object?)kycReview.Notes ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", kycReview.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)kycReview.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", kycReview.IsDeleted);
    }
}

public sealed class SqlLoanRestructureRepository : SqlRepositoryBase<LoanRestructure>
{
    public SqlLoanRestructureRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "LoanRestructures";
    protected override string SelectColumns => "Id, LoanId, OldTermMonths, NewTermMonths, OldRate, NewRate, Reason, Status, RequestDate, ApprovedAt, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.LoanRestructures (Id, LoanId, OldTermMonths, NewTermMonths, OldRate, NewRate, Reason, Status, RequestDate, ApprovedAt, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @LoanId, @OldTermMonths, @NewTermMonths, @OldRate, @NewRate, @Reason, @Status, @RequestDate, @ApprovedAt, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.LoanRestructures SET LoanId = @LoanId, OldTermMonths = @OldTermMonths, NewTermMonths = @NewTermMonths, OldRate = @OldRate, NewRate = @NewRate, Reason = @Reason, Status = @Status, RequestDate = @RequestDate, ApprovedAt = @ApprovedAt, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override LoanRestructure Map(SqlDataReader reader)
    {
        LoanRestructure loanRestructure = new()
        {
            Id = GetGuid(reader, "Id"),
            LoanId = GetGuid(reader, "LoanId"),
            OldTermMonths = GetInt32(reader, "OldTermMonths"),
            NewTermMonths = GetInt32(reader, "NewTermMonths"),
            OldRate = GetDecimal(reader, "OldRate"),
            NewRate = GetDecimal(reader, "NewRate"),
            Reason = GetString(reader, "Reason"),
            Status = (RestructureStatus)GetInt32(reader, "Status"),
            RequestDate = GetDateTime(reader, "RequestDate"),
            ApprovedAt = GetDateTimeOrNull(reader, "ApprovedAt"),
        };
        MapAuditFields(reader, loanRestructure);
        return loanRestructure;
    }

    protected override void AddParameters(SqlCommand command, LoanRestructure loanRestructure)
    {
        command.Parameters.AddWithValue("@Id", loanRestructure.Id);
        command.Parameters.AddWithValue("@LoanId", loanRestructure.LoanId);
        command.Parameters.AddWithValue("@OldTermMonths", loanRestructure.OldTermMonths);
        command.Parameters.AddWithValue("@NewTermMonths", loanRestructure.NewTermMonths);
        command.Parameters.AddWithValue("@OldRate", loanRestructure.OldRate);
        command.Parameters.AddWithValue("@NewRate", loanRestructure.NewRate);
        command.Parameters.AddWithValue("@Reason", loanRestructure.Reason);
        command.Parameters.AddWithValue("@Status", (int)loanRestructure.Status);
        command.Parameters.AddWithValue("@RequestDate", loanRestructure.RequestDate);
        command.Parameters.AddWithValue("@ApprovedAt", (object?)loanRestructure.ApprovedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", loanRestructure.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)loanRestructure.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", loanRestructure.IsDeleted);
    }
}

public sealed class SqlCardDisputeRepository : SqlRepositoryBase<CardDispute>
{
    public SqlCardDisputeRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "CardDisputes";
    protected override string SelectColumns => "Id, CardId, TransactionId, Amount, Reason, Status, FiledAt, ResolvedAt, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.CardDisputes (Id, CardId, TransactionId, Amount, Reason, Status, FiledAt, ResolvedAt, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CardId, @TransactionId, @Amount, @Reason, @Status, @FiledAt, @ResolvedAt, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.CardDisputes SET CardId = @CardId, TransactionId = @TransactionId, Amount = @Amount, Reason = @Reason, Status = @Status, FiledAt = @FiledAt, ResolvedAt = @ResolvedAt, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override CardDispute Map(SqlDataReader reader)
    {
        CardDispute cardDispute = new()
        {
            Id = GetGuid(reader, "Id"),
            CardId = GetGuid(reader, "CardId"),
            TransactionId = GetGuidOrNull(reader, "TransactionId"),
            Amount = GetDecimal(reader, "Amount"),
            Reason = (DisputeReason)GetInt32(reader, "Reason"),
            Status = (DisputeStatus)GetInt32(reader, "Status"),
            FiledAt = GetDateTime(reader, "FiledAt"),
            ResolvedAt = GetDateTimeOrNull(reader, "ResolvedAt"),
        };
        MapAuditFields(reader, cardDispute);
        return cardDispute;
    }

    protected override void AddParameters(SqlCommand command, CardDispute cardDispute)
    {
        command.Parameters.AddWithValue("@Id", cardDispute.Id);
        command.Parameters.AddWithValue("@CardId", cardDispute.CardId);
        command.Parameters.AddWithValue("@TransactionId", (object?)cardDispute.TransactionId ?? DBNull.Value);
        command.Parameters.AddWithValue("@Amount", cardDispute.Amount);
        command.Parameters.AddWithValue("@Reason", (int)cardDispute.Reason);
        command.Parameters.AddWithValue("@Status", (int)cardDispute.Status);
        command.Parameters.AddWithValue("@FiledAt", cardDispute.FiledAt);
        command.Parameters.AddWithValue("@ResolvedAt", (object?)cardDispute.ResolvedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", cardDispute.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)cardDispute.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", cardDispute.IsDeleted);
    }
}

public sealed class SqlInterestRateTierRepository : SqlRepositoryBase<InterestRateTier>
{
    public SqlInterestRateTierRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "InterestRateTiers";
    protected override string SelectColumns => "Id, AccountType, MinBalance, MaxBalance, Rate, EffectiveFrom, EffectiveTo, IsActive, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.InterestRateTiers (Id, AccountType, MinBalance, MaxBalance, Rate, EffectiveFrom, EffectiveTo, IsActive, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountType, @MinBalance, @MaxBalance, @Rate, @EffectiveFrom, @EffectiveTo, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.InterestRateTiers SET AccountType = @AccountType, MinBalance = @MinBalance, MaxBalance = @MaxBalance, Rate = @Rate, EffectiveFrom = @EffectiveFrom, EffectiveTo = @EffectiveTo, IsActive = @IsActive, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override InterestRateTier Map(SqlDataReader reader)
    {
        InterestRateTier interestRateTier = new()
        {
            Id = GetGuid(reader, "Id"),
            AccountType = (AccountType)GetInt32(reader, "AccountType"),
            MinBalance = GetDecimal(reader, "MinBalance"),
            MaxBalance = GetDecimalOrNull(reader, "MaxBalance"),
            Rate = GetDecimal(reader, "Rate"),
            EffectiveFrom = GetDateTime(reader, "EffectiveFrom"),
            EffectiveTo = GetDateTimeOrNull(reader, "EffectiveTo"),
            IsActive = GetBoolean(reader, "IsActive"),
        };
        MapAuditFields(reader, interestRateTier);
        return interestRateTier;
    }

    protected override void AddParameters(SqlCommand command, InterestRateTier interestRateTier)
    {
        command.Parameters.AddWithValue("@Id", interestRateTier.Id);
        command.Parameters.AddWithValue("@AccountType", (int)interestRateTier.AccountType);
        command.Parameters.AddWithValue("@MinBalance", interestRateTier.MinBalance);
        command.Parameters.AddWithValue("@MaxBalance", (object?)interestRateTier.MaxBalance ?? DBNull.Value);
        command.Parameters.AddWithValue("@Rate", interestRateTier.Rate);
        command.Parameters.AddWithValue("@EffectiveFrom", interestRateTier.EffectiveFrom);
        command.Parameters.AddWithValue("@EffectiveTo", (object?)interestRateTier.EffectiveTo ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsActive", interestRateTier.IsActive);
        command.Parameters.AddWithValue("@CreatedAt", interestRateTier.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)interestRateTier.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", interestRateTier.IsDeleted);
    }
}

public sealed class SqlBranchCashLimitRepository : SqlRepositoryBase<BranchCashLimit>
{
    public SqlBranchCashLimitRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "BranchCashLimits";
    protected override string SelectColumns => "Id, BranchId, Currency, DailyLimit, CurrentUsage, LimitDate, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.BranchCashLimits (Id, BranchId, Currency, DailyLimit, CurrentUsage, LimitDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BranchId, @Currency, @DailyLimit, @CurrentUsage, @LimitDate, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.BranchCashLimits SET BranchId = @BranchId, Currency = @Currency, DailyLimit = @DailyLimit, CurrentUsage = @CurrentUsage, LimitDate = @LimitDate, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override BranchCashLimit Map(SqlDataReader reader)
    {
        BranchCashLimit branchCashLimit = new()
        {
            Id = GetGuid(reader, "Id"),
            BranchId = GetGuid(reader, "BranchId"),
            Currency = GetString(reader, "Currency"),
            DailyLimit = GetDecimal(reader, "DailyLimit"),
            CurrentUsage = GetDecimal(reader, "CurrentUsage"),
            LimitDate = GetDateTime(reader, "LimitDate"),
        };
        MapAuditFields(reader, branchCashLimit);
        return branchCashLimit;
    }

    protected override void AddParameters(SqlCommand command, BranchCashLimit branchCashLimit)
    {
        command.Parameters.AddWithValue("@Id", branchCashLimit.Id);
        command.Parameters.AddWithValue("@BranchId", branchCashLimit.BranchId);
        command.Parameters.AddWithValue("@Currency", branchCashLimit.Currency);
        command.Parameters.AddWithValue("@DailyLimit", branchCashLimit.DailyLimit);
        command.Parameters.AddWithValue("@CurrentUsage", branchCashLimit.CurrentUsage);
        command.Parameters.AddWithValue("@LimitDate", branchCashLimit.LimitDate);
        command.Parameters.AddWithValue("@CreatedAt", branchCashLimit.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)branchCashLimit.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", branchCashLimit.IsDeleted);
    }
}

public sealed class SqlCustomerSegmentRepository : SqlRepositoryBase<CustomerSegment>
{
    public SqlCustomerSegmentRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "CustomerSegments";
    protected override string SelectColumns => "Id, SegmentCode, Name, MinBalance, Description, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.CustomerSegments (Id, SegmentCode, Name, MinBalance, Description, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @SegmentCode, @Name, @MinBalance, @Description, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.CustomerSegments SET SegmentCode = @SegmentCode, Name = @Name, MinBalance = @MinBalance, Description = @Description, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override CustomerSegment Map(SqlDataReader reader)
    {
        CustomerSegment customerSegment = new()
        {
            Id = GetGuid(reader, "Id"),
            SegmentCode = GetString(reader, "SegmentCode"),
            Name = GetString(reader, "Name"),
            MinBalance = GetDecimal(reader, "MinBalance"),
            Description = GetStringOrNull(reader, "Description"),
        };
        MapAuditFields(reader, customerSegment);
        return customerSegment;
    }

    protected override void AddParameters(SqlCommand command, CustomerSegment customerSegment)
    {
        command.Parameters.AddWithValue("@Id", customerSegment.Id);
        command.Parameters.AddWithValue("@SegmentCode", customerSegment.SegmentCode);
        command.Parameters.AddWithValue("@Name", customerSegment.Name);
        command.Parameters.AddWithValue("@MinBalance", customerSegment.MinBalance);
        command.Parameters.AddWithValue("@Description", (object?)customerSegment.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", customerSegment.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)customerSegment.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", customerSegment.IsDeleted);
    }
}

public sealed class SqlCustomerSegmentAssignmentRepository : SqlRepositoryBase<CustomerSegmentAssignment>
{
    public SqlCustomerSegmentAssignmentRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "CustomerSegmentAssignments";
    protected override string SelectColumns => "Id, CustomerId, SegmentId, AssignedAt, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.CustomerSegmentAssignments (Id, CustomerId, SegmentId, AssignedAt, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @SegmentId, @AssignedAt, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.CustomerSegmentAssignments SET CustomerId = @CustomerId, SegmentId = @SegmentId, AssignedAt = @AssignedAt, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override CustomerSegmentAssignment Map(SqlDataReader reader)
    {
        CustomerSegmentAssignment assignment = new()
        {
            Id = GetGuid(reader, "Id"),
            CustomerId = GetGuid(reader, "CustomerId"),
            SegmentId = GetGuid(reader, "SegmentId"),
            AssignedAt = GetDateTime(reader, "AssignedAt"),
        };
        MapAuditFields(reader, assignment);
        return assignment;
    }

    protected override void AddParameters(SqlCommand command, CustomerSegmentAssignment assignment)
    {
        command.Parameters.AddWithValue("@Id", assignment.Id);
        command.Parameters.AddWithValue("@CustomerId", assignment.CustomerId);
        command.Parameters.AddWithValue("@SegmentId", assignment.SegmentId);
        command.Parameters.AddWithValue("@AssignedAt", assignment.AssignedAt);
        command.Parameters.AddWithValue("@CreatedAt", assignment.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)assignment.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", assignment.IsDeleted);
    }
}
public sealed class SqlSimpleRepository<T> : SqlRepositoryBase<T> where T : BaseEntity
{
    private readonly string _tableName;
    private readonly string _selectColumns;
    private readonly string _insertSql;
    private readonly string _updateSql;
    private readonly Func<SqlDataReader, T> _map;
    private readonly Action<SqlCommand, T> _addParameters;

    public SqlSimpleRepository(
        string connectionString,
        string tableName,
        string selectColumns,
        string insertSql,
        string updateSql,
        Func<SqlDataReader, T> map,
        Action<SqlCommand, T> addParameters)
        : base(connectionString)
    {
        _tableName = tableName;
        _selectColumns = selectColumns;
        _insertSql = insertSql;
        _updateSql = updateSql;
        _map = map;
        _addParameters = addParameters;
    }

    protected override string TableName => _tableName;
    protected override string SelectColumns => _selectColumns;
    protected override string InsertSql => _insertSql;
    protected override string UpdateSql => _updateSql;
    protected override T Map(SqlDataReader reader) => _map(reader);
    protected override void AddParameters(SqlCommand command, T entity) => _addParameters(command, entity);
}


public static class SqlRepositoryFactory
{
    public static IRepository<Branch> Branches(string connectionString)
    {
        return new SqlSimpleRepository<Branch>(
            connectionString,
            "Branches",
            "Id, BranchCode, Name, City, Address, Phone, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Branches (Id, BranchCode, Name, City, Address, Phone, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BranchCode, @Name, @City, @Address, @Phone, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Branches SET BranchCode = @BranchCode, Name = @Name, City = @City, Address = @Address, Phone = @Phone, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Branch branch = new()
                {
                    Id = SqlRepositoryBase<Branch>.GetGuid(reader, "Id"),
                    BranchCode = SqlRepositoryBase<Branch>.GetString(reader, "BranchCode"),
                    Name = SqlRepositoryBase<Branch>.GetString(reader, "Name"),
                    City = SqlRepositoryBase<Branch>.GetString(reader, "City"),
                    Address = SqlRepositoryBase<Branch>.GetString(reader, "Address"),
                    Phone = SqlRepositoryBase<Branch>.GetString(reader, "Phone"),
                };
                SqlRepositoryBase<Branch>.MapAuditFields(reader, branch);
                return branch;
            },
            (command, branch) =>
            {
                command.Parameters.AddWithValue("@Id", branch.Id);
                command.Parameters.AddWithValue("@BranchCode", branch.BranchCode);
                command.Parameters.AddWithValue("@Name", branch.Name);
                command.Parameters.AddWithValue("@City", branch.City);
                command.Parameters.AddWithValue("@Address", branch.Address);
                command.Parameters.AddWithValue("@Phone", branch.Phone);
                command.Parameters.AddWithValue("@CreatedAt", branch.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)branch.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", branch.IsDeleted);
            });
    }

    public static IRepository<Employee> Employees(string connectionString)
    {
        return new SqlSimpleRepository<Employee>(
            connectionString,
            "Employees",
            "Id, BranchId, FullName, JobTitle, Salary, HireDate, Mobile, Email, IsActive, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Employees (Id, BranchId, FullName, JobTitle, Salary, HireDate, Mobile, Email, IsActive, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BranchId, @FullName, @JobTitle, @Salary, @HireDate, @Mobile, @Email, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Employees SET BranchId = @BranchId, FullName = @FullName, JobTitle = @JobTitle, Salary = @Salary, HireDate = @HireDate, Mobile = @Mobile, Email = @Email, IsActive = @IsActive, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Employee employee = new()
                {
                    Id = SqlRepositoryBase<Employee>.GetGuid(reader, "Id"),
                    BranchId = SqlRepositoryBase<Employee>.GetGuid(reader, "BranchId"),
                    FullName = SqlRepositoryBase<Employee>.GetString(reader, "FullName"),
                    JobTitle = (EmployeeJob)SqlRepositoryBase<Employee>.GetInt32(reader, "JobTitle"),
                    Salary = SqlRepositoryBase<Employee>.GetDecimal(reader, "Salary"),
                    HireDate = SqlRepositoryBase<Employee>.GetDateTime(reader, "HireDate"),
                    Mobile = SqlRepositoryBase<Employee>.GetString(reader, "Mobile"),
                    Email = SqlRepositoryBase<Employee>.GetString(reader, "Email"),
                    IsActive = SqlRepositoryBase<Employee>.GetBoolean(reader, "IsActive"),
                };
                SqlRepositoryBase<Employee>.MapAuditFields(reader, employee);
                return employee;
            },
            (command, employee) =>
            {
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
            });
    }

    public static IRepository<Transaction> Transactions(string connectionString)
    {
        return new SqlSimpleRepository<Transaction>(
            connectionString,
            "Transactions",
            "Id, AccountId, TransactionType, Amount, BalanceAfter, Reference, Description, TransactionDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Transactions (Id, AccountId, TransactionType, Amount, BalanceAfter, Reference, Description, TransactionDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @TransactionType, @Amount, @BalanceAfter, @Reference, @Description, @TransactionDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Transactions SET AccountId = @AccountId, TransactionType = @TransactionType, Amount = @Amount, BalanceAfter = @BalanceAfter, Reference = @Reference, Description = @Description, TransactionDate = @TransactionDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Transaction transaction = new()
                {
                    Id = SqlRepositoryBase<Transaction>.GetGuid(reader, "Id"),
                    AccountId = SqlRepositoryBase<Transaction>.GetGuid(reader, "AccountId"),
                    TransactionType = (TransactionType)SqlRepositoryBase<Transaction>.GetInt32(reader, "TransactionType"),
                    Amount = new Money(SqlRepositoryBase<Transaction>.GetDecimal(reader, "Amount"), "EGP"),
                    BalanceAfter = new Money(SqlRepositoryBase<Transaction>.GetDecimal(reader, "BalanceAfter"), "EGP"),
                    Reference = SqlRepositoryBase<Transaction>.GetString(reader, "Reference"),
                    Description = SqlRepositoryBase<Transaction>.GetString(reader, "Description"),
                    TransactionDate = SqlRepositoryBase<Transaction>.GetDateTime(reader, "TransactionDate"),
                };
                SqlRepositoryBase<Transaction>.MapAuditFields(reader, transaction);
                return transaction;
            },
            (command, transaction) =>
            {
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
            });
    }

    public static IRepository<Transfer> Transfers(string connectionString)
    {
        return new SqlSimpleRepository<Transfer>(
            connectionString,
            "Transfers",
            "Id, FromAccountId, ToAccountId, Amount, Status, TransferDate, Reference, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Transfers (Id, FromAccountId, ToAccountId, Amount, Status, TransferDate, Reference, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @FromAccountId, @ToAccountId, @Amount, @Status, @TransferDate, @Reference, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Transfers SET FromAccountId = @FromAccountId, ToAccountId = @ToAccountId, Amount = @Amount, Status = @Status, TransferDate = @TransferDate, Reference = @Reference, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Transfer transfer = new()
                {
                    Id = SqlRepositoryBase<Transfer>.GetGuid(reader, "Id"),
                    FromAccountId = SqlRepositoryBase<Transfer>.GetGuid(reader, "FromAccountId"),
                    ToAccountId = SqlRepositoryBase<Transfer>.GetGuid(reader, "ToAccountId"),
                    Amount = new Money(SqlRepositoryBase<Transfer>.GetDecimal(reader, "Amount"), "EGP"),
                    Status = (TransferStatus)SqlRepositoryBase<Transfer>.GetInt32(reader, "Status"),
                    TransferDate = SqlRepositoryBase<Transfer>.GetDateTime(reader, "TransferDate"),
                    Reference = SqlRepositoryBase<Transfer>.GetString(reader, "Reference"),
                };
                SqlRepositoryBase<Transfer>.MapAuditFields(reader, transfer);
                return transfer;
            },
            (command, transfer) =>
            {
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
            });
    }

    public static IRepository<Card> Cards(string connectionString)
    {
        return new SqlSimpleRepository<Card>(
            connectionString,
            "Cards",
            "Id, AccountId, CustomerId, CardNumber, CardType, ExpiryDate, Status, DailyLimit, CreditLimit, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Cards (Id, AccountId, CustomerId, CardNumber, CardType, ExpiryDate, Status, DailyLimit, CreditLimit, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @CustomerId, @CardNumber, @CardType, @ExpiryDate, @Status, @DailyLimit, @CreditLimit, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Cards SET AccountId = @AccountId, CustomerId = @CustomerId, CardNumber = @CardNumber, CardType = @CardType, ExpiryDate = @ExpiryDate, Status = @Status, DailyLimit = @DailyLimit, CreditLimit = @CreditLimit, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Card card = new()
                {
                    Id = SqlRepositoryBase<Card>.GetGuid(reader, "Id"),
                    AccountId = SqlRepositoryBase<Card>.GetGuid(reader, "AccountId"),
                    CustomerId = SqlRepositoryBase<Card>.GetGuid(reader, "CustomerId"),
                    CardNumber = SqlRepositoryBase<Card>.GetString(reader, "CardNumber"),
                    CardType = (CardType)SqlRepositoryBase<Card>.GetInt32(reader, "CardType"),
                    ExpiryDate = SqlRepositoryBase<Card>.GetDateTime(reader, "ExpiryDate"),
                    Status = (CardStatus)SqlRepositoryBase<Card>.GetInt32(reader, "Status"),
                    DailyLimit = SqlRepositoryBase<Card>.GetDecimal(reader, "DailyLimit"),
                    CreditLimit = SqlRepositoryBase<Card>.GetDecimalOrNull(reader, "CreditLimit"),
                };
                SqlRepositoryBase<Card>.MapAuditFields(reader, card);
                return card;
            },
            (command, card) =>
            {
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
            });
    }

    public static IRepository<Loan> Loans(string connectionString)
    {
        return new SqlSimpleRepository<Loan>(
            connectionString,
            "Loans",
            "Id, CustomerId, AccountId, BranchId, LoanType, Amount, InterestRate, TermMonths, Status, StartDate, EndDate, MonthlyInstallment, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Loans (Id, CustomerId, AccountId, BranchId, LoanType, Amount, InterestRate, TermMonths, Status, StartDate, EndDate, MonthlyInstallment, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @AccountId, @BranchId, @LoanType, @Amount, @InterestRate, @TermMonths, @Status, @StartDate, @EndDate, @MonthlyInstallment, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Loans SET CustomerId = @CustomerId, AccountId = @AccountId, BranchId = @BranchId, LoanType = @LoanType, Amount = @Amount, InterestRate = @InterestRate, TermMonths = @TermMonths, Status = @Status, StartDate = @StartDate, EndDate = @EndDate, MonthlyInstallment = @MonthlyInstallment, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Loan loan = new()
                {
                    Id = SqlRepositoryBase<Loan>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<Loan>.GetGuid(reader, "CustomerId"),
                    AccountId = SqlRepositoryBase<Loan>.GetGuidOrNull(reader, "AccountId"),
                    BranchId = SqlRepositoryBase<Loan>.GetGuid(reader, "BranchId"),
                    LoanType = (LoanType)SqlRepositoryBase<Loan>.GetInt32(reader, "LoanType"),
                    Amount = SqlRepositoryBase<Loan>.GetDecimal(reader, "Amount"),
                    InterestRate = SqlRepositoryBase<Loan>.GetDecimal(reader, "InterestRate"),
                    TermMonths = SqlRepositoryBase<Loan>.GetInt32(reader, "TermMonths"),
                    Status = (LoanStatus)SqlRepositoryBase<Loan>.GetInt32(reader, "Status"),
                    StartDate = SqlRepositoryBase<Loan>.GetDateTimeOrNull(reader, "StartDate"),
                    EndDate = SqlRepositoryBase<Loan>.GetDateTimeOrNull(reader, "EndDate"),
                    MonthlyInstallment = SqlRepositoryBase<Loan>.GetDecimal(reader, "MonthlyInstallment"),
                };
                SqlRepositoryBase<Loan>.MapAuditFields(reader, loan);
                return loan;
            },
            (command, loan) =>
            {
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
            });
    }

    public static IRepository<LoanPayment> LoanPayments(string connectionString)
    {
        return new SqlSimpleRepository<LoanPayment>(
            connectionString,
            "LoanPayments",
            "Id, LoanId, DueDate, Amount, PaidAmount, Status, PaidAt, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.LoanPayments (Id, LoanId, DueDate, Amount, PaidAmount, Status, PaidAt, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @LoanId, @DueDate, @Amount, @PaidAmount, @Status, @PaidAt, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.LoanPayments SET LoanId = @LoanId, DueDate = @DueDate, Amount = @Amount, PaidAmount = @PaidAmount, Status = @Status, PaidAt = @PaidAt, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                LoanPayment loanPayment = new()
                {
                    Id = SqlRepositoryBase<LoanPayment>.GetGuid(reader, "Id"),
                    LoanId = SqlRepositoryBase<LoanPayment>.GetGuid(reader, "LoanId"),
                    DueDate = SqlRepositoryBase<LoanPayment>.GetDateTime(reader, "DueDate"),
                    Amount = SqlRepositoryBase<LoanPayment>.GetDecimal(reader, "Amount"),
                    PaidAmount = SqlRepositoryBase<LoanPayment>.GetDecimal(reader, "PaidAmount"),
                    Status = (LoanPaymentStatus)SqlRepositoryBase<LoanPayment>.GetInt32(reader, "Status"),
                    PaidAt = SqlRepositoryBase<LoanPayment>.GetDateTimeOrNull(reader, "PaidAt"),
                };
                SqlRepositoryBase<LoanPayment>.MapAuditFields(reader, loanPayment);
                return loanPayment;
            },
            (command, loanPayment) =>
            {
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
            });
    }

    public static IRepository<TermDeposit> TermDeposits(string connectionString)
    {
        return new SqlSimpleRepository<TermDeposit>(
            connectionString,
            "TermDeposits",
            "Id, AccountId, Principal, InterestRate, StartDate, MaturityDate, Status, MaturityAmount, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.TermDeposits (Id, AccountId, Principal, InterestRate, StartDate, MaturityDate, Status, MaturityAmount, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @Principal, @InterestRate, @StartDate, @MaturityDate, @Status, @MaturityAmount, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.TermDeposits SET AccountId = @AccountId, Principal = @Principal, InterestRate = @InterestRate, StartDate = @StartDate, MaturityDate = @MaturityDate, Status = @Status, MaturityAmount = @MaturityAmount, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                TermDeposit termDeposit = new()
                {
                    Id = SqlRepositoryBase<TermDeposit>.GetGuid(reader, "Id"),
                    AccountId = SqlRepositoryBase<TermDeposit>.GetGuid(reader, "AccountId"),
                    Principal = SqlRepositoryBase<TermDeposit>.GetDecimal(reader, "Principal"),
                    InterestRate = SqlRepositoryBase<TermDeposit>.GetDecimal(reader, "InterestRate"),
                    StartDate = SqlRepositoryBase<TermDeposit>.GetDateTime(reader, "StartDate"),
                    MaturityDate = SqlRepositoryBase<TermDeposit>.GetDateTime(reader, "MaturityDate"),
                    Status = (TermDepositStatus)SqlRepositoryBase<TermDeposit>.GetInt32(reader, "Status"),
                    MaturityAmount = SqlRepositoryBase<TermDeposit>.GetDecimal(reader, "MaturityAmount"),
                };
                SqlRepositoryBase<TermDeposit>.MapAuditFields(reader, termDeposit);
                return termDeposit;
            },
            (command, termDeposit) =>
            {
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
            });
    }

    public static IRepository<Beneficiary> Beneficiaries(string connectionString)
    {
        return new SqlSimpleRepository<Beneficiary>(
            connectionString,
            "Beneficiaries",
            "Id, CustomerId, Name, AccountNumber, BankName, IsActive, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Beneficiaries (Id, CustomerId, Name, AccountNumber, BankName, IsActive, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @Name, @AccountNumber, @BankName, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Beneficiaries SET CustomerId = @CustomerId, Name = @Name, AccountNumber = @AccountNumber, BankName = @BankName, IsActive = @IsActive, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Beneficiary beneficiary = new()
                {
                    Id = SqlRepositoryBase<Beneficiary>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<Beneficiary>.GetGuid(reader, "CustomerId"),
                    Name = SqlRepositoryBase<Beneficiary>.GetString(reader, "Name"),
                    AccountNumber = SqlRepositoryBase<Beneficiary>.GetString(reader, "AccountNumber"),
                    BankName = SqlRepositoryBase<Beneficiary>.GetString(reader, "BankName"),
                    IsActive = SqlRepositoryBase<Beneficiary>.GetBoolean(reader, "IsActive"),
                };
                SqlRepositoryBase<Beneficiary>.MapAuditFields(reader, beneficiary);
                return beneficiary;
            },
            (command, beneficiary) =>
            {
                command.Parameters.AddWithValue("@Id", beneficiary.Id);
                command.Parameters.AddWithValue("@CustomerId", beneficiary.CustomerId);
                command.Parameters.AddWithValue("@Name", beneficiary.Name);
                command.Parameters.AddWithValue("@AccountNumber", beneficiary.AccountNumber);
                command.Parameters.AddWithValue("@BankName", beneficiary.BankName);
                command.Parameters.AddWithValue("@IsActive", beneficiary.IsActive);
                command.Parameters.AddWithValue("@CreatedAt", beneficiary.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)beneficiary.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", beneficiary.IsDeleted);
            });
    }

    public static IRepository<StandingOrder> StandingOrders(string connectionString)
    {
        return new SqlSimpleRepository<StandingOrder>(
            connectionString,
            "StandingOrders",
            "Id, AccountId, BeneficiaryId, Amount, Frequency, NextRunDate, IsActive, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.StandingOrders (Id, AccountId, BeneficiaryId, Amount, Frequency, NextRunDate, IsActive, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @BeneficiaryId, @Amount, @Frequency, @NextRunDate, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.StandingOrders SET AccountId = @AccountId, BeneficiaryId = @BeneficiaryId, Amount = @Amount, Frequency = @Frequency, NextRunDate = @NextRunDate, IsActive = @IsActive, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                StandingOrder standingOrder = new()
                {
                    Id = SqlRepositoryBase<StandingOrder>.GetGuid(reader, "Id"),
                    AccountId = SqlRepositoryBase<StandingOrder>.GetGuid(reader, "AccountId"),
                    BeneficiaryId = SqlRepositoryBase<StandingOrder>.GetGuid(reader, "BeneficiaryId"),
                    Amount = SqlRepositoryBase<StandingOrder>.GetDecimal(reader, "Amount"),
                    Frequency = (StandingOrderFrequency)SqlRepositoryBase<StandingOrder>.GetInt32(reader, "Frequency"),
                    NextRunDate = SqlRepositoryBase<StandingOrder>.GetDateTime(reader, "NextRunDate"),
                    IsActive = SqlRepositoryBase<StandingOrder>.GetBoolean(reader, "IsActive"),
                };
                SqlRepositoryBase<StandingOrder>.MapAuditFields(reader, standingOrder);
                return standingOrder;
            },
            (command, standingOrder) =>
            {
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
            });
    }

    public static IRepository<Cheque> Cheques(string connectionString)
    {
        return new SqlSimpleRepository<Cheque>(
            connectionString,
            "Cheques",
            "Id, AccountId, ChequeNumber, Amount, Status, IssueDate, ClearDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Cheques (Id, AccountId, ChequeNumber, Amount, Status, IssueDate, ClearDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @ChequeNumber, @Amount, @Status, @IssueDate, @ClearDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Cheques SET AccountId = @AccountId, ChequeNumber = @ChequeNumber, Amount = @Amount, Status = @Status, IssueDate = @IssueDate, ClearDate = @ClearDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Cheque cheque = new()
                {
                    Id = SqlRepositoryBase<Cheque>.GetGuid(reader, "Id"),
                    AccountId = SqlRepositoryBase<Cheque>.GetGuid(reader, "AccountId"),
                    ChequeNumber = SqlRepositoryBase<Cheque>.GetString(reader, "ChequeNumber"),
                    Amount = SqlRepositoryBase<Cheque>.GetDecimal(reader, "Amount"),
                    Status = (ChequeStatus)SqlRepositoryBase<Cheque>.GetInt32(reader, "Status"),
                    IssueDate = SqlRepositoryBase<Cheque>.GetDateTime(reader, "IssueDate"),
                    ClearDate = SqlRepositoryBase<Cheque>.GetDateTimeOrNull(reader, "ClearDate"),
                };
                SqlRepositoryBase<Cheque>.MapAuditFields(reader, cheque);
                return cheque;
            },
            (command, cheque) =>
            {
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
            });
    }

    public static IRepository<Fee> Fees(string connectionString)
    {
        return new SqlSimpleRepository<Fee>(
            connectionString,
            "Fees",
            "Id, AccountId, FeeType, Amount, FeeDate, Description, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Fees (Id, AccountId, FeeType, Amount, FeeDate, Description, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @FeeType, @Amount, @FeeDate, @Description, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Fees SET AccountId = @AccountId, FeeType = @FeeType, Amount = @Amount, FeeDate = @FeeDate, Description = @Description, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Fee fee = new()
                {
                    Id = SqlRepositoryBase<Fee>.GetGuid(reader, "Id"),
                    AccountId = SqlRepositoryBase<Fee>.GetGuid(reader, "AccountId"),
                    FeeType = (FeeType)SqlRepositoryBase<Fee>.GetInt32(reader, "FeeType"),
                    Amount = SqlRepositoryBase<Fee>.GetDecimal(reader, "Amount"),
                    FeeDate = SqlRepositoryBase<Fee>.GetDateTime(reader, "FeeDate"),
                    Description = SqlRepositoryBase<Fee>.GetString(reader, "Description"),
                };
                SqlRepositoryBase<Fee>.MapAuditFields(reader, fee);
                return fee;
            },
            (command, fee) =>
            {
                command.Parameters.AddWithValue("@Id", fee.Id);
                command.Parameters.AddWithValue("@AccountId", fee.AccountId);
                command.Parameters.AddWithValue("@FeeType", (int)fee.FeeType);
                command.Parameters.AddWithValue("@Amount", fee.Amount);
                command.Parameters.AddWithValue("@FeeDate", fee.FeeDate);
                command.Parameters.AddWithValue("@Description", fee.Description);
                command.Parameters.AddWithValue("@CreatedAt", fee.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)fee.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", fee.IsDeleted);
            });
    }

    public static IRepository<AppUser> AppUsers(string connectionString)
    {
        return new SqlSimpleRepository<AppUser>(
            connectionString,
            "AppUsers",
            "Id, Username, PasswordHash, FullName, Email, Mobile, Role, CustomerId, IsLocked, LastLoginAt, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.AppUsers (Id, Username, PasswordHash, FullName, Email, Mobile, Role, CustomerId, IsLocked, LastLoginAt, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @Username, @PasswordHash, @FullName, @Email, @Mobile, @Role, @CustomerId, @IsLocked, @LastLoginAt, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.AppUsers SET Username = @Username, PasswordHash = @PasswordHash, FullName = @FullName, Email = @Email, Mobile = @Mobile, Role = @Role, CustomerId = @CustomerId, IsLocked = @IsLocked, LastLoginAt = @LastLoginAt, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                AppUser user = new()
                {
                    Id = SqlRepositoryBase<AppUser>.GetGuid(reader, "Id"),
                    Username = SqlRepositoryBase<AppUser>.GetString(reader, "Username"),
                    PasswordHash = SqlRepositoryBase<AppUser>.GetString(reader, "PasswordHash"),
                    FullName = SqlRepositoryBase<AppUser>.GetString(reader, "FullName"),
                    Email = SqlRepositoryBase<AppUser>.GetStringOrNull(reader, "Email"),
                    Mobile = SqlRepositoryBase<AppUser>.GetString(reader, "Mobile"),
                    Role = (UserRole)SqlRepositoryBase<AppUser>.GetInt32(reader, "Role"),
                    CustomerId = SqlRepositoryBase<AppUser>.GetGuidOrNull(reader, "CustomerId"),
                    IsLocked = SqlRepositoryBase<AppUser>.GetBoolean(reader, "IsLocked"),
                    LastLoginAt = SqlRepositoryBase<AppUser>.GetDateTimeOrNull(reader, "LastLoginAt"),
                };
                SqlRepositoryBase<AppUser>.MapAuditFields(reader, user);
                return user;
            },
            (command, user) =>
            {
                command.Parameters.AddWithValue("@Id", user.Id);
                command.Parameters.AddWithValue("@Username", user.Username);
                command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                command.Parameters.AddWithValue("@FullName", user.FullName);
                command.Parameters.AddWithValue("@Email", (object?)user.Email ?? DBNull.Value);
                command.Parameters.AddWithValue("@Mobile", user.Mobile);
                command.Parameters.AddWithValue("@Role", (int)user.Role);
                command.Parameters.AddWithValue("@CustomerId", (object?)user.CustomerId ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsLocked", user.IsLocked);
                command.Parameters.AddWithValue("@LastLoginAt", (object?)user.LastLoginAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)user.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", user.IsDeleted);
            });
    }

    public static IRepository<CustomerDocument> CustomerDocuments(string connectionString)
    {
        return new SqlSimpleRepository<CustomerDocument>(
            connectionString,
            "CustomerDocuments",
            "Id, CustomerId, DocumentType, FilePath, Status, VerifiedAt, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.CustomerDocuments (Id, CustomerId, DocumentType, FilePath, Status, VerifiedAt, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @DocumentType, @FilePath, @Status, @VerifiedAt, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.CustomerDocuments SET CustomerId = @CustomerId, DocumentType = @DocumentType, FilePath = @FilePath, Status = @Status, VerifiedAt = @VerifiedAt, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                CustomerDocument document = new()
                {
                    Id = SqlRepositoryBase<CustomerDocument>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<CustomerDocument>.GetGuid(reader, "CustomerId"),
                    DocumentType = (DocumentType)SqlRepositoryBase<CustomerDocument>.GetInt32(reader, "DocumentType"),
                    FilePath = SqlRepositoryBase<CustomerDocument>.GetString(reader, "FilePath"),
                    Status = (DocumentStatus)SqlRepositoryBase<CustomerDocument>.GetInt32(reader, "Status"),
                    VerifiedAt = SqlRepositoryBase<CustomerDocument>.GetDateTimeOrNull(reader, "VerifiedAt"),
                };
                SqlRepositoryBase<CustomerDocument>.MapAuditFields(reader, document);
                return document;
            },
            (command, document) =>
            {
                command.Parameters.AddWithValue("@Id", document.Id);
                command.Parameters.AddWithValue("@CustomerId", document.CustomerId);
                command.Parameters.AddWithValue("@DocumentType", (int)document.DocumentType);
                command.Parameters.AddWithValue("@FilePath", document.FilePath);
                command.Parameters.AddWithValue("@Status", (int)document.Status);
                command.Parameters.AddWithValue("@VerifiedAt", (object?)document.VerifiedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedAt", document.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)document.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", document.IsDeleted);
            });
    }

    public static IRepository<InterestAccrual> InterestAccruals(string connectionString)
    {
        return new SqlSimpleRepository<InterestAccrual>(
            connectionString,
            "InterestAccruals",
            "Id, AccountId, Period, Rate, Amount, PostedAt, AccrualFrequency, CompoundedAmount, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.InterestAccruals (Id, AccountId, Period, Rate, Amount, PostedAt, AccrualFrequency, CompoundedAmount, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @Period, @Rate, @Amount, @PostedAt, @AccrualFrequency, @CompoundedAmount, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.InterestAccruals SET AccountId = @AccountId, Period = @Period, Rate = @Rate, Amount = @Amount, PostedAt = @PostedAt, AccrualFrequency = @AccrualFrequency, CompoundedAmount = @CompoundedAmount, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                InterestAccrual accrual = new()
                {
                    Id = SqlRepositoryBase<InterestAccrual>.GetGuid(reader, "Id"),
                    AccountId = SqlRepositoryBase<InterestAccrual>.GetGuid(reader, "AccountId"),
                    Period = SqlRepositoryBase<InterestAccrual>.GetString(reader, "Period"),
                    Rate = SqlRepositoryBase<InterestAccrual>.GetDecimal(reader, "Rate"),
                    Amount = SqlRepositoryBase<InterestAccrual>.GetDecimal(reader, "Amount"),
                    PostedAt = SqlRepositoryBase<InterestAccrual>.GetDateTime(reader, "PostedAt"),
                    AccrualFrequency = (AccrualFrequency)SqlRepositoryBase<InterestAccrual>.GetInt32(reader, "AccrualFrequency"),
                    CompoundedAmount = SqlRepositoryBase<InterestAccrual>.GetDecimal(reader, "CompoundedAmount"),
                };
                SqlRepositoryBase<InterestAccrual>.MapAuditFields(reader, accrual);
                return accrual;
            },
            (command, accrual) =>
            {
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
            });
    }

    public static IRepository<ExchangeRate> ExchangeRates(string connectionString)
    {
        return new SqlSimpleRepository<ExchangeRate>(
            connectionString,
            "ExchangeRates",
            "Id, CurrencyFrom, CurrencyTo, Rate, EffectiveDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.ExchangeRates (Id, CurrencyFrom, CurrencyTo, Rate, EffectiveDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CurrencyFrom, @CurrencyTo, @Rate, @EffectiveDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.ExchangeRates SET CurrencyFrom = @CurrencyFrom, CurrencyTo = @CurrencyTo, Rate = @Rate, EffectiveDate = @EffectiveDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                ExchangeRate rate = new()
                {
                    Id = SqlRepositoryBase<ExchangeRate>.GetGuid(reader, "Id"),
                    CurrencyFrom = SqlRepositoryBase<ExchangeRate>.GetString(reader, "CurrencyFrom"),
                    CurrencyTo = SqlRepositoryBase<ExchangeRate>.GetString(reader, "CurrencyTo"),
                    Rate = SqlRepositoryBase<ExchangeRate>.GetDecimal(reader, "Rate"),
                    EffectiveDate = SqlRepositoryBase<ExchangeRate>.GetDateTime(reader, "EffectiveDate"),
                };
                SqlRepositoryBase<ExchangeRate>.MapAuditFields(reader, rate);
                return rate;
            },
            (command, rate) =>
            {
                command.Parameters.AddWithValue("@Id", rate.Id);
                command.Parameters.AddWithValue("@CurrencyFrom", rate.CurrencyFrom);
                command.Parameters.AddWithValue("@CurrencyTo", rate.CurrencyTo);
                command.Parameters.AddWithValue("@Rate", rate.Rate);
                command.Parameters.AddWithValue("@EffectiveDate", rate.EffectiveDate);
                command.Parameters.AddWithValue("@CreatedAt", rate.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)rate.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", rate.IsDeleted);
            });
    }

    public static IRepository<ATM> ATMs(string connectionString)
    {
        return new SqlSimpleRepository<ATM>(
            connectionString,
            "ATMs",
            "Id, BranchId, Location, Status, CashAvailable, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.ATMs (Id, BranchId, Location, Status, CashAvailable, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BranchId, @Location, @Status, @CashAvailable, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.ATMs SET BranchId = @BranchId, Location = @Location, Status = @Status, CashAvailable = @CashAvailable, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                ATM atm = new()
                {
                    Id = SqlRepositoryBase<ATM>.GetGuid(reader, "Id"),
                    BranchId = SqlRepositoryBase<ATM>.GetGuid(reader, "BranchId"),
                    Location = SqlRepositoryBase<ATM>.GetString(reader, "Location"),
                    Status = (ATMStatus)SqlRepositoryBase<ATM>.GetInt32(reader, "Status"),
                    CashAvailable = SqlRepositoryBase<ATM>.GetDecimal(reader, "CashAvailable"),
                };
                SqlRepositoryBase<ATM>.MapAuditFields(reader, atm);
                return atm;
            },
            (command, atm) =>
            {
                command.Parameters.AddWithValue("@Id", atm.Id);
                command.Parameters.AddWithValue("@BranchId", atm.BranchId);
                command.Parameters.AddWithValue("@Location", atm.Location);
                command.Parameters.AddWithValue("@Status", (int)atm.Status);
                command.Parameters.AddWithValue("@CashAvailable", atm.CashAvailable);
                command.Parameters.AddWithValue("@CreatedAt", atm.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)atm.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", atm.IsDeleted);
            });
    }

    public static IRepository<ATMTransaction> ATMTransactions(string connectionString)
    {
        return new SqlSimpleRepository<ATMTransaction>(
            connectionString,
            "ATMTransactions",
            "Id, ATMId, AccountId, CardId, TransactionType, Amount, TransactionDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.ATMTransactions (Id, ATMId, AccountId, CardId, TransactionType, Amount, TransactionDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @ATMId, @AccountId, @CardId, @TransactionType, @Amount, @TransactionDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.ATMTransactions SET ATMId = @ATMId, AccountId = @AccountId, CardId = @CardId, TransactionType = @TransactionType, Amount = @Amount, TransactionDate = @TransactionDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                ATMTransaction atmTransaction = new()
                {
                    Id = SqlRepositoryBase<ATMTransaction>.GetGuid(reader, "Id"),
                    ATMId = SqlRepositoryBase<ATMTransaction>.GetGuid(reader, "ATMId"),
                    AccountId = SqlRepositoryBase<ATMTransaction>.GetGuid(reader, "AccountId"),
                    CardId = SqlRepositoryBase<ATMTransaction>.GetGuid(reader, "CardId"),
                    TransactionType = (ATMTransactionType)SqlRepositoryBase<ATMTransaction>.GetInt32(reader, "TransactionType"),
                    Amount = SqlRepositoryBase<ATMTransaction>.GetDecimal(reader, "Amount"),
                    TransactionDate = SqlRepositoryBase<ATMTransaction>.GetDateTime(reader, "TransactionDate"),
                };
                SqlRepositoryBase<ATMTransaction>.MapAuditFields(reader, atmTransaction);
                return atmTransaction;
            },
            (command, atmTransaction) =>
            {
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
            });
    }

    public static IRepository<CustomerComplaint> CustomerComplaints(string connectionString)
    {
        return new SqlSimpleRepository<CustomerComplaint>(
            connectionString,
            "CustomerComplaints",
            "Id, CustomerId, Subject, Description, Status, ResolvedAt, SlaDueDate, EscalationLevel, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.CustomerComplaints (Id, CustomerId, Subject, Description, Status, ResolvedAt, SlaDueDate, EscalationLevel, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @Subject, @Description, @Status, @ResolvedAt, @SlaDueDate, @EscalationLevel, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.CustomerComplaints SET CustomerId = @CustomerId, Subject = @Subject, Description = @Description, Status = @Status, ResolvedAt = @ResolvedAt, SlaDueDate = @SlaDueDate, EscalationLevel = @EscalationLevel, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                CustomerComplaint complaint = new()
                {
                    Id = SqlRepositoryBase<CustomerComplaint>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<CustomerComplaint>.GetGuid(reader, "CustomerId"),
                    Subject = SqlRepositoryBase<CustomerComplaint>.GetString(reader, "Subject"),
                    Description = SqlRepositoryBase<CustomerComplaint>.GetString(reader, "Description"),
                    Status = (ComplaintStatus)SqlRepositoryBase<CustomerComplaint>.GetInt32(reader, "Status"),
                    ResolvedAt = SqlRepositoryBase<CustomerComplaint>.GetDateTimeOrNull(reader, "ResolvedAt"),
                    SlaDueDate = SqlRepositoryBase<CustomerComplaint>.GetDateTimeOrNull(reader, "SlaDueDate"),
                    EscalationLevel = SqlRepositoryBase<CustomerComplaint>.GetInt32(reader, "EscalationLevel"),
                };
                SqlRepositoryBase<CustomerComplaint>.MapAuditFields(reader, complaint);
                return complaint;
            },
            (command, complaint) =>
            {
                command.Parameters.AddWithValue("@Id", complaint.Id);
                command.Parameters.AddWithValue("@CustomerId", complaint.CustomerId);
                command.Parameters.AddWithValue("@Subject", complaint.Subject);
                command.Parameters.AddWithValue("@Description", complaint.Description);
                command.Parameters.AddWithValue("@Status", (int)complaint.Status);
                command.Parameters.AddWithValue("@ResolvedAt", (object?)complaint.ResolvedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@SlaDueDate", (object?)complaint.SlaDueDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@EscalationLevel", complaint.EscalationLevel);
                command.Parameters.AddWithValue("@CreatedAt", complaint.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)complaint.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", complaint.IsDeleted);
            });
    }

    public static IRepository<ServiceRequest> ServiceRequests(string connectionString)
    {
        return new SqlSimpleRepository<ServiceRequest>(
            connectionString,
            "ServiceRequests",
            "Id, CustomerId, RequestType, Status, RequestDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.ServiceRequests (Id, CustomerId, RequestType, Status, RequestDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @RequestType, @Status, @RequestDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.ServiceRequests SET CustomerId = @CustomerId, RequestType = @RequestType, Status = @Status, RequestDate = @RequestDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                ServiceRequest request = new()
                {
                    Id = SqlRepositoryBase<ServiceRequest>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<ServiceRequest>.GetGuid(reader, "CustomerId"),
                    RequestType = (ServiceRequestType)SqlRepositoryBase<ServiceRequest>.GetInt32(reader, "RequestType"),
                    Status = (ServiceRequestStatus)SqlRepositoryBase<ServiceRequest>.GetInt32(reader, "Status"),
                    RequestDate = SqlRepositoryBase<ServiceRequest>.GetDateTime(reader, "RequestDate"),
                };
                SqlRepositoryBase<ServiceRequest>.MapAuditFields(reader, request);
                return request;
            },
            (command, request) =>
            {
                command.Parameters.AddWithValue("@Id", request.Id);
                command.Parameters.AddWithValue("@CustomerId", request.CustomerId);
                command.Parameters.AddWithValue("@RequestType", (int)request.RequestType);
                command.Parameters.AddWithValue("@Status", (int)request.Status);
                command.Parameters.AddWithValue("@RequestDate", request.RequestDate);
                command.Parameters.AddWithValue("@CreatedAt", request.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)request.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", request.IsDeleted);
            });
    }

    public static IRepository<VaultTransaction> VaultTransactions(string connectionString)
    {
        return new SqlSimpleRepository<VaultTransaction>(
            connectionString,
            "VaultTransactions",
            "Id, BranchId, TransactionType, Amount, TransactionDate, Description, Reference, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.VaultTransactions (Id, BranchId, TransactionType, Amount, TransactionDate, Description, Reference, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BranchId, @TransactionType, @Amount, @TransactionDate, @Description, @Reference, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.VaultTransactions SET BranchId = @BranchId, TransactionType = @TransactionType, Amount = @Amount, TransactionDate = @TransactionDate, Description = @Description, Reference = @Reference, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                VaultTransaction vaultTransaction = new()
                {
                    Id = SqlRepositoryBase<VaultTransaction>.GetGuid(reader, "Id"),
                    BranchId = SqlRepositoryBase<VaultTransaction>.GetGuid(reader, "BranchId"),
                    TransactionType = (VaultTransactionType)SqlRepositoryBase<VaultTransaction>.GetInt32(reader, "TransactionType"),
                    Amount = SqlRepositoryBase<VaultTransaction>.GetDecimal(reader, "Amount"),
                    TransactionDate = SqlRepositoryBase<VaultTransaction>.GetDateTime(reader, "TransactionDate"),
                    Description = SqlRepositoryBase<VaultTransaction>.GetString(reader, "Description"),
                    Reference = SqlRepositoryBase<VaultTransaction>.GetStringOrNull(reader, "Reference"),
                };
                SqlRepositoryBase<VaultTransaction>.MapAuditFields(reader, vaultTransaction);
                return vaultTransaction;
            },
            (command, vaultTransaction) =>
            {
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
            });
    }

    public static IRepository<StaffLeave> StaffLeaves(string connectionString)
    {
        return new SqlSimpleRepository<StaffLeave>(
            connectionString,
            "StaffLeaves",
            "Id, EmployeeId, StartDate, EndDate, LeaveType, Status, Reason, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.StaffLeaves (Id, EmployeeId, StartDate, EndDate, LeaveType, Status, Reason, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @EmployeeId, @StartDate, @EndDate, @LeaveType, @Status, @Reason, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.StaffLeaves SET EmployeeId = @EmployeeId, StartDate = @StartDate, EndDate = @EndDate, LeaveType = @LeaveType, Status = @Status, Reason = @Reason, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                StaffLeave leave = new()
                {
                    Id = SqlRepositoryBase<StaffLeave>.GetGuid(reader, "Id"),
                    EmployeeId = SqlRepositoryBase<StaffLeave>.GetGuid(reader, "EmployeeId"),
                    StartDate = SqlRepositoryBase<StaffLeave>.GetDateTime(reader, "StartDate"),
                    EndDate = SqlRepositoryBase<StaffLeave>.GetDateTime(reader, "EndDate"),
                    LeaveType = (LeaveType)SqlRepositoryBase<StaffLeave>.GetInt32(reader, "LeaveType"),
                    Status = (LeaveStatus)SqlRepositoryBase<StaffLeave>.GetInt32(reader, "Status"),
                    Reason = SqlRepositoryBase<StaffLeave>.GetString(reader, "Reason"),
                };
                SqlRepositoryBase<StaffLeave>.MapAuditFields(reader, leave);
                return leave;
            },
            (command, leave) =>
            {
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
            });
    }

    public static IRepository<Payroll> Payrolls(string connectionString)
    {
        return new SqlSimpleRepository<Payroll>(
            connectionString,
            "Payrolls",
            "Id, EmployeeId, Month, BaseSalary, Bonus, Deductions, PaidAt, IsPaid, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Payrolls (Id, EmployeeId, Month, BaseSalary, Bonus, Deductions, PaidAt, IsPaid, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @EmployeeId, @Month, @BaseSalary, @Bonus, @Deductions, @PaidAt, @IsPaid, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Payrolls SET EmployeeId = @EmployeeId, Month = @Month, BaseSalary = @BaseSalary, Bonus = @Bonus, Deductions = @Deductions, PaidAt = @PaidAt, IsPaid = @IsPaid, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Payroll payroll = new()
                {
                    Id = SqlRepositoryBase<Payroll>.GetGuid(reader, "Id"),
                    EmployeeId = SqlRepositoryBase<Payroll>.GetGuid(reader, "EmployeeId"),
                    Month = SqlRepositoryBase<Payroll>.GetString(reader, "Month"),
                    BaseSalary = SqlRepositoryBase<Payroll>.GetDecimal(reader, "BaseSalary"),
                    Bonus = SqlRepositoryBase<Payroll>.GetDecimal(reader, "Bonus"),
                    Deductions = SqlRepositoryBase<Payroll>.GetDecimal(reader, "Deductions"),
                    PaidAt = SqlRepositoryBase<Payroll>.GetDateTimeOrNull(reader, "PaidAt"),
                    IsPaid = SqlRepositoryBase<Payroll>.GetBoolean(reader, "IsPaid"),
                };
                SqlRepositoryBase<Payroll>.MapAuditFields(reader, payroll);
                return payroll;
            },
            (command, payroll) =>
            {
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
            });
    }

    public static IRepository<AuditLog> AuditLogs(string connectionString)
    {
        return new SqlSimpleRepository<AuditLog>(
            connectionString,
            "AuditLogs",
            "Id, UserName, Action, EntityName, EntityId, Details, Timestamp, PreviousHash, Hash, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.AuditLogs (Id, UserName, Action, EntityName, EntityId, Details, Timestamp, PreviousHash, Hash, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @UserName, @Action, @EntityName, @EntityId, @Details, @Timestamp, @PreviousHash, @Hash, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.AuditLogs SET UserName = @UserName, Action = @Action, EntityName = @EntityName, EntityId = @EntityId, Details = @Details, Timestamp = @Timestamp, PreviousHash = @PreviousHash, Hash = @Hash, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                AuditLog auditLog = new()
                {
                    Id = SqlRepositoryBase<AuditLog>.GetGuid(reader, "Id"),
                    UserName = SqlRepositoryBase<AuditLog>.GetString(reader, "UserName"),
                    Action = SqlRepositoryBase<AuditLog>.GetString(reader, "Action"),
                    EntityName = SqlRepositoryBase<AuditLog>.GetString(reader, "EntityName"),
                    EntityId = SqlRepositoryBase<AuditLog>.GetStringOrNull(reader, "EntityId"),
                    Details = SqlRepositoryBase<AuditLog>.GetString(reader, "Details"),
                    Timestamp = SqlRepositoryBase<AuditLog>.GetDateTime(reader, "Timestamp"),
                    PreviousHash = SqlRepositoryBase<AuditLog>.GetStringOrNull(reader, "PreviousHash"),
                    Hash = SqlRepositoryBase<AuditLog>.GetStringOrNull(reader, "Hash"),
                };
                SqlRepositoryBase<AuditLog>.MapAuditFields(reader, auditLog);
                return auditLog;
            },
            (command, auditLog) =>
            {
                command.Parameters.AddWithValue("@Id", auditLog.Id);
                command.Parameters.AddWithValue("@UserName", auditLog.UserName);
                command.Parameters.AddWithValue("@Action", auditLog.Action);
                command.Parameters.AddWithValue("@EntityName", auditLog.EntityName);
                command.Parameters.AddWithValue("@EntityId", (object?)auditLog.EntityId ?? DBNull.Value);
                command.Parameters.AddWithValue("@Details", auditLog.Details);
                command.Parameters.AddWithValue("@Timestamp", auditLog.Timestamp);
                command.Parameters.AddWithValue("@PreviousHash", (object?)auditLog.PreviousHash ?? DBNull.Value);
                command.Parameters.AddWithValue("@Hash", (object?)auditLog.Hash ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedAt", auditLog.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)auditLog.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", auditLog.IsDeleted);
            });
    }

    public static IRepository<Notification> Notifications(string connectionString)
    {
        return new SqlSimpleRepository<Notification>(
            connectionString,
            "Notifications",
            "Id, UserId, Title, Message, IsRead, Channel, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Notifications (Id, UserId, Title, Message, IsRead, Channel, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @UserId, @Title, @Message, @IsRead, @Channel, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Notifications SET UserId = @UserId, Title = @Title, Message = @Message, IsRead = @IsRead, Channel = @Channel, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Notification notification = new()
                {
                    Id = SqlRepositoryBase<Notification>.GetGuid(reader, "Id"),
                    UserId = SqlRepositoryBase<Notification>.GetGuidOrNull(reader, "UserId"),
                    Title = SqlRepositoryBase<Notification>.GetString(reader, "Title"),
                    Message = SqlRepositoryBase<Notification>.GetString(reader, "Message"),
                    IsRead = SqlRepositoryBase<Notification>.GetBoolean(reader, "IsRead"),
                    Channel = (NotificationChannel)SqlRepositoryBase<Notification>.GetInt32(reader, "Channel"),
                };
                SqlRepositoryBase<Notification>.MapAuditFields(reader, notification);
                return notification;
            },
            (command, notification) =>
            {
                command.Parameters.AddWithValue("@Id", notification.Id);
                command.Parameters.AddWithValue("@UserId", (object?)notification.UserId ?? DBNull.Value);
                command.Parameters.AddWithValue("@Title", notification.Title);
                command.Parameters.AddWithValue("@Message", notification.Message);
                command.Parameters.AddWithValue("@IsRead", notification.IsRead);
                command.Parameters.AddWithValue("@Channel", (int)notification.Channel);
                command.Parameters.AddWithValue("@CreatedAt", notification.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)notification.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", notification.IsDeleted);
            });
    }

    public static IRepository<Message> Messages(string connectionString)
    {
        return new SqlSimpleRepository<Message>(
            connectionString,
            "Messages",
            "Id, SenderUserId, ReceiverUserId, Subject, Body, IsRead, SentAt, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Messages (Id, SenderUserId, ReceiverUserId, Subject, Body, IsRead, SentAt, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @SenderUserId, @ReceiverUserId, @Subject, @Body, @IsRead, @SentAt, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Messages SET SenderUserId = @SenderUserId, ReceiverUserId = @ReceiverUserId, Subject = @Subject, Body = @Body, IsRead = @IsRead, SentAt = @SentAt, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Message message = new()
                {
                    Id = SqlRepositoryBase<Message>.GetGuid(reader, "Id"),
                    SenderUserId = SqlRepositoryBase<Message>.GetGuid(reader, "SenderUserId"),
                    ReceiverUserId = SqlRepositoryBase<Message>.GetGuid(reader, "ReceiverUserId"),
                    Subject = SqlRepositoryBase<Message>.GetString(reader, "Subject"),
                    Body = SqlRepositoryBase<Message>.GetString(reader, "Body"),
                    IsRead = SqlRepositoryBase<Message>.GetBoolean(reader, "IsRead"),
                    SentAt = SqlRepositoryBase<Message>.GetDateTime(reader, "SentAt"),
                };
                SqlRepositoryBase<Message>.MapAuditFields(reader, message);
                return message;
            },
            (command, message) =>
            {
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
            });
    }

    public static IRepository<TermDepositRateTier> TermDepositRateTiers(string connectionString)
    {
        return new SqlSimpleRepository<TermDepositRateTier>(
            connectionString,
            "TermDepositRateTiers",
            "Id, MinAmount, MaxAmount, MinTermMonths, MaxTermMonths, InterestRate, IsActive, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.TermDepositRateTiers (Id, MinAmount, MaxAmount, MinTermMonths, MaxTermMonths, InterestRate, IsActive, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @MinAmount, @MaxAmount, @MinTermMonths, @MaxTermMonths, @InterestRate, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.TermDepositRateTiers SET MinAmount = @MinAmount, MaxAmount = @MaxAmount, MinTermMonths = @MinTermMonths, MaxTermMonths = @MaxTermMonths, InterestRate = @InterestRate, IsActive = @IsActive, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                TermDepositRateTier termDepositRateTier = new()
                {
                    Id = SqlRepositoryBase<TermDepositRateTier>.GetGuid(reader, "Id"),
                    MinAmount = SqlRepositoryBase<TermDepositRateTier>.GetDecimal(reader, "MinAmount"),
                    MaxAmount = SqlRepositoryBase<TermDepositRateTier>.GetDecimalOrNull(reader, "MaxAmount"),
                    MinTermMonths = SqlRepositoryBase<TermDepositRateTier>.GetInt32(reader, "MinTermMonths"),
                    MaxTermMonths = SqlRepositoryBase<TermDepositRateTier>.GetInt32OrNull(reader, "MaxTermMonths"),
                    InterestRate = SqlRepositoryBase<TermDepositRateTier>.GetDecimal(reader, "InterestRate"),
                    IsActive = SqlRepositoryBase<TermDepositRateTier>.GetBoolean(reader, "IsActive"),
                };
                SqlRepositoryBase<TermDepositRateTier>.MapAuditFields(reader, termDepositRateTier);
                return termDepositRateTier;
            },
            (command, termDepositRateTier) =>
            {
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
            });
    }

    public static IRepository<SalaryDeductionSchedule> SalaryDeductionSchedules(string connectionString)
    {
        return new SqlSimpleRepository<SalaryDeductionSchedule>(
            connectionString,
            "SalaryDeductionSchedules",
            "Id, LoanId, CustomerId, EmployerName, MonthlySalary, DeductionAmount, DeductionDay, Status, StartDate, EndDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.SalaryDeductionSchedules (Id, LoanId, CustomerId, EmployerName, MonthlySalary, DeductionAmount, DeductionDay, Status, StartDate, EndDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @LoanId, @CustomerId, @EmployerName, @MonthlySalary, @DeductionAmount, @DeductionDay, @Status, @StartDate, @EndDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.SalaryDeductionSchedules SET LoanId = @LoanId, CustomerId = @CustomerId, EmployerName = @EmployerName, MonthlySalary = @MonthlySalary, DeductionAmount = @DeductionAmount, DeductionDay = @DeductionDay, Status = @Status, StartDate = @StartDate, EndDate = @EndDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                SalaryDeductionSchedule salaryDeductionSchedule = new()
                {
                    Id = SqlRepositoryBase<SalaryDeductionSchedule>.GetGuid(reader, "Id"),
                    LoanId = SqlRepositoryBase<SalaryDeductionSchedule>.GetGuid(reader, "LoanId"),
                    CustomerId = SqlRepositoryBase<SalaryDeductionSchedule>.GetGuid(reader, "CustomerId"),
                    EmployerName = SqlRepositoryBase<SalaryDeductionSchedule>.GetString(reader, "EmployerName"),
                    MonthlySalary = SqlRepositoryBase<SalaryDeductionSchedule>.GetDecimal(reader, "MonthlySalary"),
                    DeductionAmount = SqlRepositoryBase<SalaryDeductionSchedule>.GetDecimal(reader, "DeductionAmount"),
                    DeductionDay = SqlRepositoryBase<SalaryDeductionSchedule>.GetInt32(reader, "DeductionDay"),
                    Status = (SalaryDeductionStatus)SqlRepositoryBase<SalaryDeductionSchedule>.GetInt32(reader, "Status"),
                    StartDate = SqlRepositoryBase<SalaryDeductionSchedule>.GetDateTime(reader, "StartDate"),
                    EndDate = SqlRepositoryBase<SalaryDeductionSchedule>.GetDateTimeOrNull(reader, "EndDate"),
                };
                SqlRepositoryBase<SalaryDeductionSchedule>.MapAuditFields(reader, salaryDeductionSchedule);
                return salaryDeductionSchedule;
            },
            (command, salaryDeductionSchedule) =>
            {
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
            });
    }

    public static IRepository<Mortgage> Mortgages(string connectionString)
    {
        return new SqlSimpleRepository<Mortgage>(
            connectionString,
            "Mortgages",
            "Id, CustomerId, AccountId, PropertyAddress, PropertyValue, LoanAmount, InterestRate, TermMonths, MonthlyPayment, Status, StartDate, EndDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.Mortgages (Id, CustomerId, AccountId, PropertyAddress, PropertyValue, LoanAmount, InterestRate, TermMonths, MonthlyPayment, Status, StartDate, EndDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @AccountId, @PropertyAddress, @PropertyValue, @LoanAmount, @InterestRate, @TermMonths, @MonthlyPayment, @Status, @StartDate, @EndDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.Mortgages SET CustomerId = @CustomerId, AccountId = @AccountId, PropertyAddress = @PropertyAddress, PropertyValue = @PropertyValue, LoanAmount = @LoanAmount, InterestRate = @InterestRate, TermMonths = @TermMonths, MonthlyPayment = @MonthlyPayment, Status = @Status, StartDate = @StartDate, EndDate = @EndDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                Mortgage mortgage = new()
                {
                    Id = SqlRepositoryBase<Mortgage>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<Mortgage>.GetGuid(reader, "CustomerId"),
                    AccountId = SqlRepositoryBase<Mortgage>.GetGuidOrNull(reader, "AccountId"),
                    PropertyAddress = SqlRepositoryBase<Mortgage>.GetString(reader, "PropertyAddress"),
                    PropertyValue = SqlRepositoryBase<Mortgage>.GetDecimal(reader, "PropertyValue"),
                    LoanAmount = SqlRepositoryBase<Mortgage>.GetDecimal(reader, "LoanAmount"),
                    InterestRate = SqlRepositoryBase<Mortgage>.GetDecimal(reader, "InterestRate"),
                    TermMonths = SqlRepositoryBase<Mortgage>.GetInt32(reader, "TermMonths"),
                    MonthlyPayment = SqlRepositoryBase<Mortgage>.GetDecimal(reader, "MonthlyPayment"),
                    Status = (MortgageStatus)SqlRepositoryBase<Mortgage>.GetInt32(reader, "Status"),
                    StartDate = SqlRepositoryBase<Mortgage>.GetDateTime(reader, "StartDate"),
                    EndDate = SqlRepositoryBase<Mortgage>.GetDateTimeOrNull(reader, "EndDate"),
                };
                SqlRepositoryBase<Mortgage>.MapAuditFields(reader, mortgage);
                return mortgage;
            },
            (command, mortgage) =>
            {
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
            });
    }

    public static IRepository<MortgagePayment> MortgagePayments(string connectionString)
    {
        return new SqlSimpleRepository<MortgagePayment>(
            connectionString,
            "MortgagePayments",
            "Id, MortgageId, DueDate, Amount, PaidAmount, PaidDate, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.MortgagePayments (Id, MortgageId, DueDate, Amount, PaidAmount, PaidDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @MortgageId, @DueDate, @Amount, @PaidAmount, @PaidDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.MortgagePayments SET MortgageId = @MortgageId, DueDate = @DueDate, Amount = @Amount, PaidAmount = @PaidAmount, PaidDate = @PaidDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                MortgagePayment mortgagePayment = new()
                {
                    Id = SqlRepositoryBase<MortgagePayment>.GetGuid(reader, "Id"),
                    MortgageId = SqlRepositoryBase<MortgagePayment>.GetGuid(reader, "MortgageId"),
                    DueDate = SqlRepositoryBase<MortgagePayment>.GetDateTime(reader, "DueDate"),
                    Amount = SqlRepositoryBase<MortgagePayment>.GetDecimal(reader, "Amount"),
                    PaidAmount = SqlRepositoryBase<MortgagePayment>.GetDecimal(reader, "PaidAmount"),
                    PaidDate = SqlRepositoryBase<MortgagePayment>.GetDateTimeOrNull(reader, "PaidDate"),
                    Status = (MortgagePaymentStatus)SqlRepositoryBase<MortgagePayment>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<MortgagePayment>.MapAuditFields(reader, mortgagePayment);
                return mortgagePayment;
            },
            (command, mortgagePayment) =>
            {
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
            });
    }

    public static IRepository<CreditCard> CreditCards(string connectionString)
    {
        return new SqlSimpleRepository<CreditCard>(
            connectionString,
            "CreditCards",
            "Id, CustomerId, AccountId, CardNumber, CreditLimit, AvailableCredit, UsedCredit, InterestRate, MinimumDue, DueDate, Status, ExpiryDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.CreditCards (Id, CustomerId, AccountId, CardNumber, CreditLimit, AvailableCredit, UsedCredit, InterestRate, MinimumDue, DueDate, Status, ExpiryDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @AccountId, @CardNumber, @CreditLimit, @AvailableCredit, @UsedCredit, @InterestRate, @MinimumDue, @DueDate, @Status, @ExpiryDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.CreditCards SET CustomerId = @CustomerId, AccountId = @AccountId, CardNumber = @CardNumber, CreditLimit = @CreditLimit, AvailableCredit = @AvailableCredit, UsedCredit = @UsedCredit, InterestRate = @InterestRate, MinimumDue = @MinimumDue, DueDate = @DueDate, Status = @Status, ExpiryDate = @ExpiryDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                CreditCard creditCard = new()
                {
                    Id = SqlRepositoryBase<CreditCard>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<CreditCard>.GetGuid(reader, "CustomerId"),
                    AccountId = SqlRepositoryBase<CreditCard>.GetGuid(reader, "AccountId"),
                    CardNumber = SqlRepositoryBase<CreditCard>.GetString(reader, "CardNumber"),
                    CreditLimit = SqlRepositoryBase<CreditCard>.GetDecimal(reader, "CreditLimit"),
                    AvailableCredit = SqlRepositoryBase<CreditCard>.GetDecimal(reader, "AvailableCredit"),
                    UsedCredit = SqlRepositoryBase<CreditCard>.GetDecimal(reader, "UsedCredit"),
                    InterestRate = SqlRepositoryBase<CreditCard>.GetDecimal(reader, "InterestRate"),
                    MinimumDue = SqlRepositoryBase<CreditCard>.GetDecimal(reader, "MinimumDue"),
                    DueDate = SqlRepositoryBase<CreditCard>.GetDateTime(reader, "DueDate"),
                    Status = (CreditCardStatus)SqlRepositoryBase<CreditCard>.GetInt32(reader, "Status"),
                    ExpiryDate = SqlRepositoryBase<CreditCard>.GetDateTime(reader, "ExpiryDate"),
                };
                SqlRepositoryBase<CreditCard>.MapAuditFields(reader, creditCard);
                return creditCard;
            },
            (command, creditCard) =>
            {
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
            });
    }

    public static IRepository<CreditCardTransaction> CreditCardTransactions(string connectionString)
    {
        return new SqlSimpleRepository<CreditCardTransaction>(
            connectionString,
            "CreditCardTransactions",
            "Id, CreditCardId, MerchantName, Amount, TransactionDate, Type, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.CreditCardTransactions (Id, CreditCardId, MerchantName, Amount, TransactionDate, Type, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CreditCardId, @MerchantName, @Amount, @TransactionDate, @Type, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.CreditCardTransactions SET CreditCardId = @CreditCardId, MerchantName = @MerchantName, Amount = @Amount, TransactionDate = @TransactionDate, Type = @Type, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                CreditCardTransaction creditCardTransaction = new()
                {
                    Id = SqlRepositoryBase<CreditCardTransaction>.GetGuid(reader, "Id"),
                    CreditCardId = SqlRepositoryBase<CreditCardTransaction>.GetGuid(reader, "CreditCardId"),
                    MerchantName = SqlRepositoryBase<CreditCardTransaction>.GetString(reader, "MerchantName"),
                    Amount = SqlRepositoryBase<CreditCardTransaction>.GetDecimal(reader, "Amount"),
                    TransactionDate = SqlRepositoryBase<CreditCardTransaction>.GetDateTime(reader, "TransactionDate"),
                    Type = (CreditCardTransactionType)SqlRepositoryBase<CreditCardTransaction>.GetInt32(reader, "Type"),
                    Status = (CreditCardTransactionStatus)SqlRepositoryBase<CreditCardTransaction>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<CreditCardTransaction>.MapAuditFields(reader, creditCardTransaction);
                return creditCardTransaction;
            },
            (command, creditCardTransaction) =>
            {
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
            });
    }

    public static IRepository<RewardPoint> RewardPoints(string connectionString)
    {
        return new SqlSimpleRepository<RewardPoint>(
            connectionString,
            "RewardPoints",
            "Id, CustomerId, CreditCardId, Points, Source, EarnedDate, ExpiryDate, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.RewardPoints (Id, CustomerId, CreditCardId, Points, Source, EarnedDate, ExpiryDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @CreditCardId, @Points, @Source, @EarnedDate, @ExpiryDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.RewardPoints SET CustomerId = @CustomerId, CreditCardId = @CreditCardId, Points = @Points, Source = @Source, EarnedDate = @EarnedDate, ExpiryDate = @ExpiryDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                RewardPoint rewardPoint = new()
                {
                    Id = SqlRepositoryBase<RewardPoint>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<RewardPoint>.GetGuid(reader, "CustomerId"),
                    CreditCardId = SqlRepositoryBase<RewardPoint>.GetGuidOrNull(reader, "CreditCardId"),
                    Points = SqlRepositoryBase<RewardPoint>.GetInt32(reader, "Points"),
                    Source = SqlRepositoryBase<RewardPoint>.GetString(reader, "Source"),
                    EarnedDate = SqlRepositoryBase<RewardPoint>.GetDateTime(reader, "EarnedDate"),
                    ExpiryDate = SqlRepositoryBase<RewardPoint>.GetDateTimeOrNull(reader, "ExpiryDate"),
                    Status = (RewardPointStatus)SqlRepositoryBase<RewardPoint>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<RewardPoint>.MapAuditFields(reader, rewardPoint);
                return rewardPoint;
            },
            (command, rewardPoint) =>
            {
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
            });
    }

    public static IRepository<JointAccountPermission> JointAccountPermissions(string connectionString)
    {
        return new SqlSimpleRepository<JointAccountPermission>(
            connectionString,
            "JointAccountPermissions",
            "Id, JointAccountId, AppUserId, PermissionLevel, MaxWithdrawal, RequiresCoApproval, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.JointAccountPermissions (Id, JointAccountId, AppUserId, PermissionLevel, MaxWithdrawal, RequiresCoApproval, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @JointAccountId, @AppUserId, @PermissionLevel, @MaxWithdrawal, @RequiresCoApproval, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.JointAccountPermissions SET JointAccountId = @JointAccountId, AppUserId = @AppUserId, PermissionLevel = @PermissionLevel, MaxWithdrawal = @MaxWithdrawal, RequiresCoApproval = @RequiresCoApproval, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                JointAccountPermission jointAccountPermission = new()
                {
                    Id = SqlRepositoryBase<JointAccountPermission>.GetGuid(reader, "Id"),
                    JointAccountId = SqlRepositoryBase<JointAccountPermission>.GetGuid(reader, "JointAccountId"),
                    AppUserId = SqlRepositoryBase<JointAccountPermission>.GetGuid(reader, "AppUserId"),
                    PermissionLevel = (JointPermissionLevel)SqlRepositoryBase<JointAccountPermission>.GetInt32(reader, "PermissionLevel"),
                    MaxWithdrawal = SqlRepositoryBase<JointAccountPermission>.GetDecimalOrNull(reader, "MaxWithdrawal"),
                    RequiresCoApproval = SqlRepositoryBase<JointAccountPermission>.GetBoolean(reader, "RequiresCoApproval"),
                };
                SqlRepositoryBase<JointAccountPermission>.MapAuditFields(reader, jointAccountPermission);
                return jointAccountPermission;
            },
            (command, jointAccountPermission) =>
            {
                command.Parameters.AddWithValue("@Id", jointAccountPermission.Id);
                command.Parameters.AddWithValue("@JointAccountId", jointAccountPermission.JointAccountId);
                command.Parameters.AddWithValue("@AppUserId", jointAccountPermission.AppUserId);
                command.Parameters.AddWithValue("@PermissionLevel", (int)jointAccountPermission.PermissionLevel);
                command.Parameters.AddWithValue("@MaxWithdrawal", (object?)jointAccountPermission.MaxWithdrawal ?? DBNull.Value);
                command.Parameters.AddWithValue("@RequiresCoApproval", jointAccountPermission.RequiresCoApproval);
                command.Parameters.AddWithValue("@CreatedAt", jointAccountPermission.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)jointAccountPermission.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", jointAccountPermission.IsDeleted);
            });
    }

    public static IRepository<MinorAccount> MinorAccounts(string connectionString)
    {
        return new SqlSimpleRepository<MinorAccount>(
            connectionString,
            "MinorAccounts",
            "Id, AccountId, GuardianCustomerId, MinorFullName, MinorBirthDate, DailyLimit, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.MinorAccounts (Id, AccountId, GuardianCustomerId, MinorFullName, MinorBirthDate, DailyLimit, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @GuardianCustomerId, @MinorFullName, @MinorBirthDate, @DailyLimit, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.MinorAccounts SET AccountId = @AccountId, GuardianCustomerId = @GuardianCustomerId, MinorFullName = @MinorFullName, MinorBirthDate = @MinorBirthDate, DailyLimit = @DailyLimit, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                MinorAccount minorAccount = new()
                {
                    Id = SqlRepositoryBase<MinorAccount>.GetGuid(reader, "Id"),
                    AccountId = SqlRepositoryBase<MinorAccount>.GetGuid(reader, "AccountId"),
                    GuardianCustomerId = SqlRepositoryBase<MinorAccount>.GetGuid(reader, "GuardianCustomerId"),
                    MinorFullName = SqlRepositoryBase<MinorAccount>.GetString(reader, "MinorFullName"),
                    MinorBirthDate = SqlRepositoryBase<MinorAccount>.GetDateTime(reader, "MinorBirthDate"),
                    DailyLimit = SqlRepositoryBase<MinorAccount>.GetDecimal(reader, "DailyLimit"),
                    Status = (MinorAccountStatus)SqlRepositoryBase<MinorAccount>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<MinorAccount>.MapAuditFields(reader, minorAccount);
                return minorAccount;
            },
            (command, minorAccount) =>
            {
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
            });
    }

    public static IRepository<GuardianConsent> GuardianConsents(string connectionString)
    {
        return new SqlSimpleRepository<GuardianConsent>(
            connectionString,
            "GuardianConsents",
            "Id, MinorAccountId, GuardianCustomerId, Operation, Amount, Status, RequestedDate, DecidedDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.GuardianConsents (Id, MinorAccountId, GuardianCustomerId, Operation, Amount, Status, RequestedDate, DecidedDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @MinorAccountId, @GuardianCustomerId, @Operation, @Amount, @Status, @RequestedDate, @DecidedDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.GuardianConsents SET MinorAccountId = @MinorAccountId, GuardianCustomerId = @GuardianCustomerId, Operation = @Operation, Amount = @Amount, Status = @Status, RequestedDate = @RequestedDate, DecidedDate = @DecidedDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                GuardianConsent guardianConsent = new()
                {
                    Id = SqlRepositoryBase<GuardianConsent>.GetGuid(reader, "Id"),
                    MinorAccountId = SqlRepositoryBase<GuardianConsent>.GetGuid(reader, "MinorAccountId"),
                    GuardianCustomerId = SqlRepositoryBase<GuardianConsent>.GetGuid(reader, "GuardianCustomerId"),
                    Operation = SqlRepositoryBase<GuardianConsent>.GetString(reader, "Operation"),
                    Amount = SqlRepositoryBase<GuardianConsent>.GetDecimal(reader, "Amount"),
                    Status = (GuardianConsentStatus)SqlRepositoryBase<GuardianConsent>.GetInt32(reader, "Status"),
                    RequestedDate = SqlRepositoryBase<GuardianConsent>.GetDateTime(reader, "RequestedDate"),
                    DecidedDate = SqlRepositoryBase<GuardianConsent>.GetDateTimeOrNull(reader, "DecidedDate"),
                };
                SqlRepositoryBase<GuardianConsent>.MapAuditFields(reader, guardianConsent);
                return guardianConsent;
            },
            (command, guardianConsent) =>
            {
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
            });
    }

    public static IRepository<ConditionalScheduledPayment> ConditionalScheduledPayments(string connectionString)
    {
        return new SqlSimpleRepository<ConditionalScheduledPayment>(
            connectionString,
            "ConditionalScheduledPayments",
            "Id, ScheduledPaymentId, AccountId, PayeeName, Amount, ConditionType, ConditionValue, NextRunDate, Status, LastRunDate, LastRunResult, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.ConditionalScheduledPayments (Id, ScheduledPaymentId, AccountId, PayeeName, Amount, ConditionType, ConditionValue, NextRunDate, Status, LastRunDate, LastRunResult, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @ScheduledPaymentId, @AccountId, @PayeeName, @Amount, @ConditionType, @ConditionValue, @NextRunDate, @Status, @LastRunDate, @LastRunResult, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.ConditionalScheduledPayments SET ScheduledPaymentId = @ScheduledPaymentId, AccountId = @AccountId, PayeeName = @PayeeName, Amount = @Amount, ConditionType = @ConditionType, ConditionValue = @ConditionValue, NextRunDate = @NextRunDate, Status = @Status, LastRunDate = @LastRunDate, LastRunResult = @LastRunResult, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                ConditionalScheduledPayment conditionalScheduledPayment = new()
                {
                    Id = SqlRepositoryBase<ConditionalScheduledPayment>.GetGuid(reader, "Id"),
                    ScheduledPaymentId = SqlRepositoryBase<ConditionalScheduledPayment>.GetGuidOrNull(reader, "ScheduledPaymentId"),
                    AccountId = SqlRepositoryBase<ConditionalScheduledPayment>.GetGuid(reader, "AccountId"),
                    PayeeName = SqlRepositoryBase<ConditionalScheduledPayment>.GetString(reader, "PayeeName"),
                    Amount = SqlRepositoryBase<ConditionalScheduledPayment>.GetDecimal(reader, "Amount"),
                    ConditionType = (ConditionalType)SqlRepositoryBase<ConditionalScheduledPayment>.GetInt32(reader, "ConditionType"),
                    ConditionValue = SqlRepositoryBase<ConditionalScheduledPayment>.GetDecimal(reader, "ConditionValue"),
                    NextRunDate = SqlRepositoryBase<ConditionalScheduledPayment>.GetDateTime(reader, "NextRunDate"),
                    Status = (ConditionalPaymentStatus)SqlRepositoryBase<ConditionalScheduledPayment>.GetInt32(reader, "Status"),
                    LastRunDate = SqlRepositoryBase<ConditionalScheduledPayment>.GetDateTimeOrNull(reader, "LastRunDate"),
                    LastRunResult = SqlRepositoryBase<ConditionalScheduledPayment>.GetStringOrNull(reader, "LastRunResult"),
                };
                SqlRepositoryBase<ConditionalScheduledPayment>.MapAuditFields(reader, conditionalScheduledPayment);
                return conditionalScheduledPayment;
            },
            (command, conditionalScheduledPayment) =>
            {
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
            });
    }

    public static IRepository<InvestmentFund> InvestmentFunds(string connectionString)
    {
        return new SqlSimpleRepository<InvestmentFund>(
            connectionString,
            "InvestmentFunds",
            "Id, FundCode, Name, RiskLevel, UnitPrice, Currency, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.InvestmentFunds (Id, FundCode, Name, RiskLevel, UnitPrice, Currency, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @FundCode, @Name, @RiskLevel, @UnitPrice, @Currency, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.InvestmentFunds SET FundCode = @FundCode, Name = @Name, RiskLevel = @RiskLevel, UnitPrice = @UnitPrice, Currency = @Currency, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                InvestmentFund investmentFund = new()
                {
                    Id = SqlRepositoryBase<InvestmentFund>.GetGuid(reader, "Id"),
                    FundCode = SqlRepositoryBase<InvestmentFund>.GetString(reader, "FundCode"),
                    Name = SqlRepositoryBase<InvestmentFund>.GetString(reader, "Name"),
                    RiskLevel = (FundRiskLevel)SqlRepositoryBase<InvestmentFund>.GetInt32(reader, "RiskLevel"),
                    UnitPrice = SqlRepositoryBase<InvestmentFund>.GetDecimal(reader, "UnitPrice"),
                    Currency = SqlRepositoryBase<InvestmentFund>.GetString(reader, "Currency"),
                    Status = (FundStatus)SqlRepositoryBase<InvestmentFund>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<InvestmentFund>.MapAuditFields(reader, investmentFund);
                return investmentFund;
            },
            (command, investmentFund) =>
            {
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
            });
    }

    public static IRepository<FundHolding> FundHoldings(string connectionString)
    {
        return new SqlSimpleRepository<FundHolding>(
            connectionString,
            "FundHoldings",
            "Id, CustomerId, FundId, Units, AverageCost, CurrentValue, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.FundHoldings (Id, CustomerId, FundId, Units, AverageCost, CurrentValue, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @FundId, @Units, @AverageCost, @CurrentValue, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.FundHoldings SET CustomerId = @CustomerId, FundId = @FundId, Units = @Units, AverageCost = @AverageCost, CurrentValue = @CurrentValue, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                FundHolding fundHolding = new()
                {
                    Id = SqlRepositoryBase<FundHolding>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<FundHolding>.GetGuid(reader, "CustomerId"),
                    FundId = SqlRepositoryBase<FundHolding>.GetGuid(reader, "FundId"),
                    Units = SqlRepositoryBase<FundHolding>.GetDecimal(reader, "Units"),
                    AverageCost = SqlRepositoryBase<FundHolding>.GetDecimal(reader, "AverageCost"),
                    CurrentValue = SqlRepositoryBase<FundHolding>.GetDecimal(reader, "CurrentValue"),
                };
                SqlRepositoryBase<FundHolding>.MapAuditFields(reader, fundHolding);
                return fundHolding;
            },
            (command, fundHolding) =>
            {
                command.Parameters.AddWithValue("@Id", fundHolding.Id);
                command.Parameters.AddWithValue("@CustomerId", fundHolding.CustomerId);
                command.Parameters.AddWithValue("@FundId", fundHolding.FundId);
                command.Parameters.AddWithValue("@Units", fundHolding.Units);
                command.Parameters.AddWithValue("@AverageCost", fundHolding.AverageCost);
                command.Parameters.AddWithValue("@CurrentValue", fundHolding.CurrentValue);
                command.Parameters.AddWithValue("@CreatedAt", fundHolding.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)fundHolding.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", fundHolding.IsDeleted);
            });
    }

    public static IRepository<FundTransaction> FundTransactions(string connectionString)
    {
        return new SqlSimpleRepository<FundTransaction>(
            connectionString,
            "FundTransactions",
            "Id, FundHoldingId, CustomerId, FundId, Type, Units, UnitPrice, Amount, TransactionDate, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.FundTransactions (Id, FundHoldingId, CustomerId, FundId, Type, Units, UnitPrice, Amount, TransactionDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @FundHoldingId, @CustomerId, @FundId, @Type, @Units, @UnitPrice, @Amount, @TransactionDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.FundTransactions SET FundHoldingId = @FundHoldingId, CustomerId = @CustomerId, FundId = @FundId, Type = @Type, Units = @Units, UnitPrice = @UnitPrice, Amount = @Amount, TransactionDate = @TransactionDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                FundTransaction fundTransaction = new()
                {
                    Id = SqlRepositoryBase<FundTransaction>.GetGuid(reader, "Id"),
                    FundHoldingId = SqlRepositoryBase<FundTransaction>.GetGuid(reader, "FundHoldingId"),
                    CustomerId = SqlRepositoryBase<FundTransaction>.GetGuid(reader, "CustomerId"),
                    FundId = SqlRepositoryBase<FundTransaction>.GetGuid(reader, "FundId"),
                    Type = (FundTransactionType)SqlRepositoryBase<FundTransaction>.GetInt32(reader, "Type"),
                    Units = SqlRepositoryBase<FundTransaction>.GetDecimal(reader, "Units"),
                    UnitPrice = SqlRepositoryBase<FundTransaction>.GetDecimal(reader, "UnitPrice"),
                    Amount = SqlRepositoryBase<FundTransaction>.GetDecimal(reader, "Amount"),
                    TransactionDate = SqlRepositoryBase<FundTransaction>.GetDateTime(reader, "TransactionDate"),
                    Status = (FundTransactionStatus)SqlRepositoryBase<FundTransaction>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<FundTransaction>.MapAuditFields(reader, fundTransaction);
                return fundTransaction;
            },
            (command, fundTransaction) =>
            {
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
            });
    }

    public static IRepository<InsurancePolicy> InsurancePolicies(string connectionString)
    {
        return new SqlSimpleRepository<InsurancePolicy>(
            connectionString,
            "InsurancePolicies",
            "Id, CustomerId, LoanId, PolicyNumber, PolicyType, CoverageAmount, PremiumAmount, PremiumFrequency, StartDate, EndDate, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.InsurancePolicies (Id, CustomerId, LoanId, PolicyNumber, PolicyType, CoverageAmount, PremiumAmount, PremiumFrequency, StartDate, EndDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @LoanId, @PolicyNumber, @PolicyType, @CoverageAmount, @PremiumAmount, @PremiumFrequency, @StartDate, @EndDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.InsurancePolicies SET CustomerId = @CustomerId, LoanId = @LoanId, PolicyNumber = @PolicyNumber, PolicyType = @PolicyType, CoverageAmount = @CoverageAmount, PremiumAmount = @PremiumAmount, PremiumFrequency = @PremiumFrequency, StartDate = @StartDate, EndDate = @EndDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                InsurancePolicy insurancePolicy = new()
                {
                    Id = SqlRepositoryBase<InsurancePolicy>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<InsurancePolicy>.GetGuid(reader, "CustomerId"),
                    LoanId = SqlRepositoryBase<InsurancePolicy>.GetGuidOrNull(reader, "LoanId"),
                    PolicyNumber = SqlRepositoryBase<InsurancePolicy>.GetString(reader, "PolicyNumber"),
                    PolicyType = (InsurancePolicyType)SqlRepositoryBase<InsurancePolicy>.GetInt32(reader, "PolicyType"),
                    CoverageAmount = SqlRepositoryBase<InsurancePolicy>.GetDecimal(reader, "CoverageAmount"),
                    PremiumAmount = SqlRepositoryBase<InsurancePolicy>.GetDecimal(reader, "PremiumAmount"),
                    PremiumFrequency = (InsurancePremiumFrequency)SqlRepositoryBase<InsurancePolicy>.GetInt32(reader, "PremiumFrequency"),
                    StartDate = SqlRepositoryBase<InsurancePolicy>.GetDateTime(reader, "StartDate"),
                    EndDate = SqlRepositoryBase<InsurancePolicy>.GetDateTime(reader, "EndDate"),
                    Status = (InsurancePolicyStatus)SqlRepositoryBase<InsurancePolicy>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<InsurancePolicy>.MapAuditFields(reader, insurancePolicy);
                return insurancePolicy;
            },
            (command, insurancePolicy) =>
            {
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
            });
    }

    public static IRepository<InsurancePremium> InsurancePremiums(string connectionString)
    {
        return new SqlSimpleRepository<InsurancePremium>(
            connectionString,
            "InsurancePremiums",
            "Id, PolicyId, DueDate, Amount, PaidDate, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.InsurancePremiums (Id, PolicyId, DueDate, Amount, PaidDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @PolicyId, @DueDate, @Amount, @PaidDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.InsurancePremiums SET PolicyId = @PolicyId, DueDate = @DueDate, Amount = @Amount, PaidDate = @PaidDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                InsurancePremium insurancePremium = new()
                {
                    Id = SqlRepositoryBase<InsurancePremium>.GetGuid(reader, "Id"),
                    PolicyId = SqlRepositoryBase<InsurancePremium>.GetGuid(reader, "PolicyId"),
                    DueDate = SqlRepositoryBase<InsurancePremium>.GetDateTime(reader, "DueDate"),
                    Amount = SqlRepositoryBase<InsurancePremium>.GetDecimal(reader, "Amount"),
                    PaidDate = SqlRepositoryBase<InsurancePremium>.GetDateTimeOrNull(reader, "PaidDate"),
                    Status = (InsurancePremiumStatus)SqlRepositoryBase<InsurancePremium>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<InsurancePremium>.MapAuditFields(reader, insurancePremium);
                return insurancePremium;
            },
            (command, insurancePremium) =>
            {
                command.Parameters.AddWithValue("@Id", insurancePremium.Id);
                command.Parameters.AddWithValue("@PolicyId", insurancePremium.PolicyId);
                command.Parameters.AddWithValue("@DueDate", insurancePremium.DueDate);
                command.Parameters.AddWithValue("@Amount", insurancePremium.Amount);
                command.Parameters.AddWithValue("@PaidDate", (object?)insurancePremium.PaidDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@Status", (int)insurancePremium.Status);
                command.Parameters.AddWithValue("@CreatedAt", insurancePremium.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)insurancePremium.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", insurancePremium.IsDeleted);
            });
    }

    public static IInsuranceClaimRepository InsuranceClaims(string connectionString)
    {
        return new SqlInsuranceClaimRepository(connectionString);
    }

    public static IRepository<InstantPayment> InstantPayments(string connectionString)
    {
        return new SqlSimpleRepository<InstantPayment>(
            connectionString,
            "InstantPayments",
            "Id, FromAccountId, ToAccountId, Amount, Fee, Reference, Status, PaymentDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.InstantPayments (Id, FromAccountId, ToAccountId, Amount, Fee, Reference, Status, PaymentDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @FromAccountId, @ToAccountId, @Amount, @Fee, @Reference, @Status, @PaymentDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.InstantPayments SET FromAccountId = @FromAccountId, ToAccountId = @ToAccountId, Amount = @Amount, Fee = @Fee, Reference = @Reference, Status = @Status, PaymentDate = @PaymentDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                InstantPayment payment = new()
                {
                    Id = SqlRepositoryBase<InstantPayment>.GetGuid(reader, "Id"),
                    FromAccountId = SqlRepositoryBase<InstantPayment>.GetGuid(reader, "FromAccountId"),
                    ToAccountId = SqlRepositoryBase<InstantPayment>.GetGuid(reader, "ToAccountId"),
                    Amount = SqlRepositoryBase<InstantPayment>.GetDecimal(reader, "Amount"),
                    Fee = SqlRepositoryBase<InstantPayment>.GetDecimal(reader, "Fee"),
                    Reference = SqlRepositoryBase<InstantPayment>.GetString(reader, "Reference"),
                    Status = (InstantPaymentStatus)SqlRepositoryBase<InstantPayment>.GetInt32(reader, "Status"),
                    PaymentDate = SqlRepositoryBase<InstantPayment>.GetDateTime(reader, "PaymentDate"),
                };
                SqlRepositoryBase<InstantPayment>.MapAuditFields(reader, payment);
                return payment;
            },
            (command, payment) =>
            {
                command.Parameters.AddWithValue("@Id", payment.Id);
                command.Parameters.AddWithValue("@FromAccountId", payment.FromAccountId);
                command.Parameters.AddWithValue("@ToAccountId", payment.ToAccountId);
                command.Parameters.AddWithValue("@Amount", payment.Amount);
                command.Parameters.AddWithValue("@Fee", payment.Fee);
                command.Parameters.AddWithValue("@Reference", payment.Reference);
                command.Parameters.AddWithValue("@Status", (int)payment.Status);
                command.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
                command.Parameters.AddWithValue("@CreatedAt", payment.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)payment.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", payment.IsDeleted);
            });
    }

    public static IRepository<PaymentLink> PaymentLinks(string connectionString)
    {
        return new SqlSimpleRepository<PaymentLink>(
            connectionString,
            "PaymentLinks",
            "Id, AccountId, Amount, Title, LinkCode, ExpiryDate, Status, PaidDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.PaymentLinks (Id, AccountId, Amount, Title, LinkCode, ExpiryDate, Status, PaidDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @Amount, @Title, @LinkCode, @ExpiryDate, @Status, @PaidDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.PaymentLinks SET AccountId = @AccountId, Amount = @Amount, Title = @Title, LinkCode = @LinkCode, ExpiryDate = @ExpiryDate, Status = @Status, PaidDate = @PaidDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                PaymentLink link = new()
                {
                    Id = SqlRepositoryBase<PaymentLink>.GetGuid(reader, "Id"),
                    AccountId = SqlRepositoryBase<PaymentLink>.GetGuid(reader, "AccountId"),
                    Amount = SqlRepositoryBase<PaymentLink>.GetDecimal(reader, "Amount"),
                    Title = SqlRepositoryBase<PaymentLink>.GetString(reader, "Title"),
                    LinkCode = SqlRepositoryBase<PaymentLink>.GetString(reader, "LinkCode"),
                    ExpiryDate = SqlRepositoryBase<PaymentLink>.GetDateTime(reader, "ExpiryDate"),
                    Status = (PaymentLinkStatus)SqlRepositoryBase<PaymentLink>.GetInt32(reader, "Status"),
                    PaidDate = SqlRepositoryBase<PaymentLink>.GetDateTimeOrNull(reader, "PaidDate"),
                };
                SqlRepositoryBase<PaymentLink>.MapAuditFields(reader, link);
                return link;
            },
            (command, link) =>
            {
                command.Parameters.AddWithValue("@Id", link.Id);
                command.Parameters.AddWithValue("@AccountId", link.AccountId);
                command.Parameters.AddWithValue("@Amount", link.Amount);
                command.Parameters.AddWithValue("@Title", link.Title);
                command.Parameters.AddWithValue("@LinkCode", link.LinkCode);
                command.Parameters.AddWithValue("@ExpiryDate", link.ExpiryDate);
                command.Parameters.AddWithValue("@Status", (int)link.Status);
                command.Parameters.AddWithValue("@PaidDate", (object?)link.PaidDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedAt", link.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)link.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", link.IsDeleted);
            });
    }

    public static IRepository<MerchantDebitMandate> MerchantDebitMandates(string connectionString)
    {
        return new SqlSimpleRepository<MerchantDebitMandate>(
            connectionString,
            "MerchantDebitMandates",
            "Id, CustomerId, AccountId, MerchantName, MaxAmount, Frequency, NextDebitDate, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.MerchantDebitMandates (Id, CustomerId, AccountId, MerchantName, MaxAmount, Frequency, NextDebitDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @AccountId, @MerchantName, @MaxAmount, @Frequency, @NextDebitDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.MerchantDebitMandates SET CustomerId = @CustomerId, AccountId = @AccountId, MerchantName = @MerchantName, MaxAmount = @MaxAmount, Frequency = @Frequency, NextDebitDate = @NextDebitDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                MerchantDebitMandate mandate = new()
                {
                    Id = SqlRepositoryBase<MerchantDebitMandate>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<MerchantDebitMandate>.GetGuid(reader, "CustomerId"),
                    AccountId = SqlRepositoryBase<MerchantDebitMandate>.GetGuid(reader, "AccountId"),
                    MerchantName = SqlRepositoryBase<MerchantDebitMandate>.GetString(reader, "MerchantName"),
                    MaxAmount = SqlRepositoryBase<MerchantDebitMandate>.GetDecimal(reader, "MaxAmount"),
                    Frequency = SqlRepositoryBase<MerchantDebitMandate>.GetInt32(reader, "Frequency"),
                    NextDebitDate = SqlRepositoryBase<MerchantDebitMandate>.GetDateTime(reader, "NextDebitDate"),
                    Status = (MerchantMandateStatus)SqlRepositoryBase<MerchantDebitMandate>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<MerchantDebitMandate>.MapAuditFields(reader, mandate);
                return mandate;
            },
            (command, mandate) =>
            {
                command.Parameters.AddWithValue("@Id", mandate.Id);
                command.Parameters.AddWithValue("@CustomerId", mandate.CustomerId);
                command.Parameters.AddWithValue("@AccountId", mandate.AccountId);
                command.Parameters.AddWithValue("@MerchantName", mandate.MerchantName);
                command.Parameters.AddWithValue("@MaxAmount", mandate.MaxAmount);
                command.Parameters.AddWithValue("@Frequency", mandate.Frequency);
                command.Parameters.AddWithValue("@NextDebitDate", mandate.NextDebitDate);
                command.Parameters.AddWithValue("@Status", (int)mandate.Status);
                command.Parameters.AddWithValue("@CreatedAt", mandate.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)mandate.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", mandate.IsDeleted);
            });
    }

    public static IRepository<BulkPayrollBatch> BulkPayrollBatches(string connectionString)
    {
        return new SqlSimpleRepository<BulkPayrollBatch>(
            connectionString,
            "BulkPayrollBatches",
            "Id, BranchId, CompanyName, TotalAmount, EmployeeCount, PayDate, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.BulkPayrollBatches (Id, BranchId, CompanyName, TotalAmount, EmployeeCount, PayDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BranchId, @CompanyName, @TotalAmount, @EmployeeCount, @PayDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.BulkPayrollBatches SET BranchId = @BranchId, CompanyName = @CompanyName, TotalAmount = @TotalAmount, EmployeeCount = @EmployeeCount, PayDate = @PayDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                BulkPayrollBatch batch = new()
                {
                    Id = SqlRepositoryBase<BulkPayrollBatch>.GetGuid(reader, "Id"),
                    BranchId = SqlRepositoryBase<BulkPayrollBatch>.GetGuid(reader, "BranchId"),
                    CompanyName = SqlRepositoryBase<BulkPayrollBatch>.GetString(reader, "CompanyName"),
                    TotalAmount = SqlRepositoryBase<BulkPayrollBatch>.GetDecimal(reader, "TotalAmount"),
                    EmployeeCount = SqlRepositoryBase<BulkPayrollBatch>.GetInt32(reader, "EmployeeCount"),
                    PayDate = SqlRepositoryBase<BulkPayrollBatch>.GetDateTime(reader, "PayDate"),
                    Status = (BulkPayrollStatus)SqlRepositoryBase<BulkPayrollBatch>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<BulkPayrollBatch>.MapAuditFields(reader, batch);
                return batch;
            },
            (command, batch) =>
            {
                command.Parameters.AddWithValue("@Id", batch.Id);
                command.Parameters.AddWithValue("@BranchId", batch.BranchId);
                command.Parameters.AddWithValue("@CompanyName", batch.CompanyName);
                command.Parameters.AddWithValue("@TotalAmount", batch.TotalAmount);
                command.Parameters.AddWithValue("@EmployeeCount", batch.EmployeeCount);
                command.Parameters.AddWithValue("@PayDate", batch.PayDate);
                command.Parameters.AddWithValue("@Status", (int)batch.Status);
                command.Parameters.AddWithValue("@CreatedAt", batch.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)batch.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", batch.IsDeleted);
            });
    }

    public static IRepository<BulkPayrollItem> BulkPayrollItems(string connectionString)
    {
        return new SqlSimpleRepository<BulkPayrollItem>(
            connectionString,
            "BulkPayrollItems",
            "Id, BatchId, EmployeeId, AccountId, Amount, Status, FailureReason, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.BulkPayrollItems (Id, BatchId, EmployeeId, AccountId, Amount, Status, FailureReason, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BatchId, @EmployeeId, @AccountId, @Amount, @Status, @FailureReason, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.BulkPayrollItems SET BatchId = @BatchId, EmployeeId = @EmployeeId, AccountId = @AccountId, Amount = @Amount, Status = @Status, FailureReason = @FailureReason, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                BulkPayrollItem item = new()
                {
                    Id = SqlRepositoryBase<BulkPayrollItem>.GetGuid(reader, "Id"),
                    BatchId = SqlRepositoryBase<BulkPayrollItem>.GetGuid(reader, "BatchId"),
                    EmployeeId = SqlRepositoryBase<BulkPayrollItem>.GetGuidOrNull(reader, "EmployeeId"),
                    AccountId = SqlRepositoryBase<BulkPayrollItem>.GetGuid(reader, "AccountId"),
                    Amount = SqlRepositoryBase<BulkPayrollItem>.GetDecimal(reader, "Amount"),
                    Status = (BulkPayrollItemStatus)SqlRepositoryBase<BulkPayrollItem>.GetInt32(reader, "Status"),
                    FailureReason = SqlRepositoryBase<BulkPayrollItem>.GetStringOrNull(reader, "FailureReason"),
                };
                SqlRepositoryBase<BulkPayrollItem>.MapAuditFields(reader, item);
                return item;
            },
            (command, item) =>
            {
                command.Parameters.AddWithValue("@Id", item.Id);
                command.Parameters.AddWithValue("@BatchId", item.BatchId);
                command.Parameters.AddWithValue("@EmployeeId", (object?)item.EmployeeId ?? DBNull.Value);
                command.Parameters.AddWithValue("@AccountId", item.AccountId);
                command.Parameters.AddWithValue("@Amount", item.Amount);
                command.Parameters.AddWithValue("@Status", (int)item.Status);
                command.Parameters.AddWithValue("@FailureReason", (object?)item.FailureReason ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedAt", item.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)item.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", item.IsDeleted);
            });
    }

    public static IRepository<TransferTrackingEvent> TransferTrackingEvents(string connectionString)
    {
        return new SqlSimpleRepository<TransferTrackingEvent>(
            connectionString,
            "TransferTrackingEvents",
            "Id, InternationalTransferId, EventStatus, Location, EventDate, Notes, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.TransferTrackingEvents (Id, InternationalTransferId, EventStatus, Location, EventDate, Notes, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @InternationalTransferId, @EventStatus, @Location, @EventDate, @Notes, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.TransferTrackingEvents SET InternationalTransferId = @InternationalTransferId, EventStatus = @EventStatus, Location = @Location, EventDate = @EventDate, Notes = @Notes, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                TransferTrackingEvent trackingEvent = new()
                {
                    Id = SqlRepositoryBase<TransferTrackingEvent>.GetGuid(reader, "Id"),
                    InternationalTransferId = SqlRepositoryBase<TransferTrackingEvent>.GetGuid(reader, "InternationalTransferId"),
                    EventStatus = (TransferTrackingStatus)SqlRepositoryBase<TransferTrackingEvent>.GetInt32(reader, "EventStatus"),
                    Location = SqlRepositoryBase<TransferTrackingEvent>.GetString(reader, "Location"),
                    EventDate = SqlRepositoryBase<TransferTrackingEvent>.GetDateTime(reader, "EventDate"),
                    Notes = SqlRepositoryBase<TransferTrackingEvent>.GetStringOrNull(reader, "Notes"),
                };
                SqlRepositoryBase<TransferTrackingEvent>.MapAuditFields(reader, trackingEvent);
                return trackingEvent;
            },
            (command, trackingEvent) =>
            {
                command.Parameters.AddWithValue("@Id", trackingEvent.Id);
                command.Parameters.AddWithValue("@InternationalTransferId", trackingEvent.InternationalTransferId);
                command.Parameters.AddWithValue("@EventStatus", (int)trackingEvent.EventStatus);
                command.Parameters.AddWithValue("@Location", trackingEvent.Location);
                command.Parameters.AddWithValue("@EventDate", trackingEvent.EventDate);
                command.Parameters.AddWithValue("@Notes", (object?)trackingEvent.Notes ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedAt", trackingEvent.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)trackingEvent.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", trackingEvent.IsDeleted);
            });
    }

    public static IRepository<EWallet> EWallets(string connectionString)
    {
        return new SqlSimpleRepository<EWallet>(
            connectionString,
            "EWallets",
            "Id, CustomerId, WalletNumber, Balance, DailyLimit, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.EWallets (Id, CustomerId, WalletNumber, Balance, DailyLimit, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @WalletNumber, @Balance, @DailyLimit, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.EWallets SET CustomerId = @CustomerId, WalletNumber = @WalletNumber, Balance = @Balance, DailyLimit = @DailyLimit, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                EWallet wallet = new(
                    SqlRepositoryBase<EWallet>.GetGuid(reader, "Id"),
                    SqlRepositoryBase<EWallet>.GetGuid(reader, "CustomerId"),
                    SqlRepositoryBase<EWallet>.GetString(reader, "WalletNumber"),
                    new Money(SqlRepositoryBase<EWallet>.GetDecimal(reader, "Balance"), "EGP"),
                    SqlRepositoryBase<EWallet>.GetDecimal(reader, "DailyLimit"),
                    (EWalletStatus)SqlRepositoryBase<EWallet>.GetInt32(reader, "Status"));
                SqlRepositoryBase<EWallet>.MapAuditFields(reader, wallet);
                return wallet;
            },
            (command, wallet) =>
            {
                command.Parameters.AddWithValue("@Id", wallet.Id);
                command.Parameters.AddWithValue("@CustomerId", wallet.CustomerId);
                command.Parameters.AddWithValue("@WalletNumber", wallet.WalletNumber);
                command.Parameters.AddWithValue("@Balance", wallet.Balance.Amount);
                command.Parameters.AddWithValue("@DailyLimit", wallet.DailyLimit);
                command.Parameters.AddWithValue("@Status", (int)wallet.Status);
                command.Parameters.AddWithValue("@CreatedAt", wallet.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)wallet.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", wallet.IsDeleted);
            });
    }

    public static IRepository<EWalletTransaction> EWalletTransactions(string connectionString)
    {
        return new SqlSimpleRepository<EWalletTransaction>(
            connectionString,
            "EWalletTransactions",
            "Id, WalletId, Type, Amount, BalanceAfter, Description, TransactionDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.EWalletTransactions (Id, WalletId, Type, Amount, BalanceAfter, Description, TransactionDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @WalletId, @Type, @Amount, @BalanceAfter, @Description, @TransactionDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.EWalletTransactions SET WalletId = @WalletId, Type = @Type, Amount = @Amount, BalanceAfter = @BalanceAfter, Description = @Description, TransactionDate = @TransactionDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                EWalletTransaction transaction = new()
                {
                    Id = SqlRepositoryBase<EWalletTransaction>.GetGuid(reader, "Id"),
                    WalletId = SqlRepositoryBase<EWalletTransaction>.GetGuid(reader, "WalletId"),
                    Type = (EWalletTransactionType)SqlRepositoryBase<EWalletTransaction>.GetInt32(reader, "Type"),
                    Amount = SqlRepositoryBase<EWalletTransaction>.GetDecimal(reader, "Amount"),
                    BalanceAfter = SqlRepositoryBase<EWalletTransaction>.GetDecimal(reader, "BalanceAfter"),
                    Description = SqlRepositoryBase<EWalletTransaction>.GetString(reader, "Description"),
                    TransactionDate = SqlRepositoryBase<EWalletTransaction>.GetDateTime(reader, "TransactionDate"),
                };
                SqlRepositoryBase<EWalletTransaction>.MapAuditFields(reader, transaction);
                return transaction;
            },
            (command, transaction) =>
            {
                command.Parameters.AddWithValue("@Id", transaction.Id);
                command.Parameters.AddWithValue("@WalletId", transaction.WalletId);
                command.Parameters.AddWithValue("@Type", (int)transaction.Type);
                command.Parameters.AddWithValue("@Amount", transaction.Amount);
                command.Parameters.AddWithValue("@BalanceAfter", transaction.BalanceAfter);
                command.Parameters.AddWithValue("@Description", transaction.Description);
                command.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate);
                command.Parameters.AddWithValue("@CreatedAt", transaction.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)transaction.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", transaction.IsDeleted);
            });
    }

    public static IRepository<CardlessWithdrawal> CardlessWithdrawals(string connectionString)
    {
        return new SqlSimpleRepository<CardlessWithdrawal>(
            connectionString,
            "CardlessWithdrawals",
            "Id, AccountId, AtmId, Code, Amount, ExpiryDate, Status, WithdrawnDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.CardlessWithdrawals (Id, AccountId, AtmId, Code, Amount, ExpiryDate, Status, WithdrawnDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @AtmId, @Code, @Amount, @ExpiryDate, @Status, @WithdrawnDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.CardlessWithdrawals SET AccountId = @AccountId, AtmId = @AtmId, Code = @Code, Amount = @Amount, ExpiryDate = @ExpiryDate, Status = @Status, WithdrawnDate = @WithdrawnDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                CardlessWithdrawal withdrawal = new()
                {
                    Id = SqlRepositoryBase<CardlessWithdrawal>.GetGuid(reader, "Id"),
                    AccountId = SqlRepositoryBase<CardlessWithdrawal>.GetGuid(reader, "AccountId"),
                    AtmId = SqlRepositoryBase<CardlessWithdrawal>.GetGuidOrNull(reader, "AtmId"),
                    Code = SqlRepositoryBase<CardlessWithdrawal>.GetString(reader, "Code"),
                    Amount = SqlRepositoryBase<CardlessWithdrawal>.GetDecimal(reader, "Amount"),
                    ExpiryDate = SqlRepositoryBase<CardlessWithdrawal>.GetDateTime(reader, "ExpiryDate"),
                    Status = (CardlessWithdrawalStatus)SqlRepositoryBase<CardlessWithdrawal>.GetInt32(reader, "Status"),
                    WithdrawnDate = SqlRepositoryBase<CardlessWithdrawal>.GetDateTimeOrNull(reader, "WithdrawnDate"),
                };
                SqlRepositoryBase<CardlessWithdrawal>.MapAuditFields(reader, withdrawal);
                return withdrawal;
            },
            (command, withdrawal) =>
            {
                command.Parameters.AddWithValue("@Id", withdrawal.Id);
                command.Parameters.AddWithValue("@AccountId", withdrawal.AccountId);
                command.Parameters.AddWithValue("@AtmId", (object?)withdrawal.AtmId ?? DBNull.Value);
                command.Parameters.AddWithValue("@Code", withdrawal.Code);
                command.Parameters.AddWithValue("@Amount", withdrawal.Amount);
                command.Parameters.AddWithValue("@ExpiryDate", withdrawal.ExpiryDate);
                command.Parameters.AddWithValue("@Status", (int)withdrawal.Status);
                command.Parameters.AddWithValue("@WithdrawnDate", (object?)withdrawal.WithdrawnDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedAt", withdrawal.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)withdrawal.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", withdrawal.IsDeleted);
            });
    }

    public static IRepository<OtpCode> OtpCodes(string connectionString)
    {
        return new SqlSimpleRepository<OtpCode>(
            connectionString,
            "OtpCodes",
            "Id, AppUserId, Code, Purpose, ExpiryDate, IsUsed, Attempts, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.OtpCodes (Id, AppUserId, Code, Purpose, ExpiryDate, IsUsed, Attempts, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AppUserId, @Code, @Purpose, @ExpiryDate, @IsUsed, @Attempts, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.OtpCodes SET AppUserId = @AppUserId, Code = @Code, Purpose = @Purpose, ExpiryDate = @ExpiryDate, IsUsed = @IsUsed, Attempts = @Attempts, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                OtpCode otpCode = new()
                {
                    Id = SqlRepositoryBase<OtpCode>.GetGuid(reader, "Id"),
                    AppUserId = SqlRepositoryBase<OtpCode>.GetGuid(reader, "AppUserId"),
                    Code = SqlRepositoryBase<OtpCode>.GetString(reader, "Code"),
                    Purpose = SqlRepositoryBase<OtpCode>.GetString(reader, "Purpose"),
                    ExpiryDate = SqlRepositoryBase<OtpCode>.GetDateTime(reader, "ExpiryDate"),
                    IsUsed = SqlRepositoryBase<OtpCode>.GetBoolean(reader, "IsUsed"),
                    Attempts = SqlRepositoryBase<OtpCode>.GetInt32(reader, "Attempts"),
                };
                SqlRepositoryBase<OtpCode>.MapAuditFields(reader, otpCode);
                return otpCode;
            },
            (command, otpCode) =>
            {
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
            });
    }

    public static IRepository<TrustedDevice> TrustedDevices(string connectionString)
    {
        return new SqlSimpleRepository<TrustedDevice>(
            connectionString,
            "TrustedDevices",
            "Id, AppUserId, DeviceName, DeviceFingerprint, LastUsedAt, IsTrusted, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.TrustedDevices (Id, AppUserId, DeviceName, DeviceFingerprint, LastUsedAt, IsTrusted, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AppUserId, @DeviceName, @DeviceFingerprint, @LastUsedAt, @IsTrusted, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.TrustedDevices SET AppUserId = @AppUserId, DeviceName = @DeviceName, DeviceFingerprint = @DeviceFingerprint, LastUsedAt = @LastUsedAt, IsTrusted = @IsTrusted, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                TrustedDevice device = new()
                {
                    Id = SqlRepositoryBase<TrustedDevice>.GetGuid(reader, "Id"),
                    AppUserId = SqlRepositoryBase<TrustedDevice>.GetGuid(reader, "AppUserId"),
                    DeviceName = SqlRepositoryBase<TrustedDevice>.GetString(reader, "DeviceName"),
                    DeviceFingerprint = SqlRepositoryBase<TrustedDevice>.GetString(reader, "DeviceFingerprint"),
                    LastUsedAt = SqlRepositoryBase<TrustedDevice>.GetDateTime(reader, "LastUsedAt"),
                    IsTrusted = SqlRepositoryBase<TrustedDevice>.GetBoolean(reader, "IsTrusted"),
                };
                SqlRepositoryBase<TrustedDevice>.MapAuditFields(reader, device);
                return device;
            },
            (command, device) =>
            {
                command.Parameters.AddWithValue("@Id", device.Id);
                command.Parameters.AddWithValue("@AppUserId", device.AppUserId);
                command.Parameters.AddWithValue("@DeviceName", device.DeviceName);
                command.Parameters.AddWithValue("@DeviceFingerprint", device.DeviceFingerprint);
                command.Parameters.AddWithValue("@LastUsedAt", device.LastUsedAt);
                command.Parameters.AddWithValue("@IsTrusted", device.IsTrusted);
                command.Parameters.AddWithValue("@CreatedAt", device.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)device.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", device.IsDeleted);
            });
    }

    public static IRepository<FraudRule> FraudRules(string connectionString)
    {
        return new SqlSimpleRepository<FraudRule>(
            connectionString,
            "FraudRules",
            "Id, RuleCode, Name, RuleType, ThresholdValue, RiskScore, IsActive, Action, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.FraudRules (Id, RuleCode, Name, RuleType, ThresholdValue, RiskScore, IsActive, Action, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @RuleCode, @Name, @RuleType, @ThresholdValue, @RiskScore, @IsActive, @Action, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.FraudRules SET RuleCode = @RuleCode, Name = @Name, RuleType = @RuleType, ThresholdValue = @ThresholdValue, RiskScore = @RiskScore, IsActive = @IsActive, Action = @Action, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                FraudRule rule = new()
                {
                    Id = SqlRepositoryBase<FraudRule>.GetGuid(reader, "Id"),
                    RuleCode = SqlRepositoryBase<FraudRule>.GetString(reader, "RuleCode"),
                    Name = SqlRepositoryBase<FraudRule>.GetString(reader, "Name"),
                    RuleType = (FraudRuleType)SqlRepositoryBase<FraudRule>.GetInt32(reader, "RuleType"),
                    ThresholdValue = SqlRepositoryBase<FraudRule>.GetDecimal(reader, "ThresholdValue"),
                    RiskScore = SqlRepositoryBase<FraudRule>.GetInt32(reader, "RiskScore"),
                    IsActive = SqlRepositoryBase<FraudRule>.GetBoolean(reader, "IsActive"),
                    Action = (FraudRuleAction)SqlRepositoryBase<FraudRule>.GetInt32(reader, "Action"),
                };
                SqlRepositoryBase<FraudRule>.MapAuditFields(reader, rule);
                return rule;
            },
            (command, rule) =>
            {
                command.Parameters.AddWithValue("@Id", rule.Id);
                command.Parameters.AddWithValue("@RuleCode", rule.RuleCode);
                command.Parameters.AddWithValue("@Name", rule.Name);
                command.Parameters.AddWithValue("@RuleType", (int)rule.RuleType);
                command.Parameters.AddWithValue("@ThresholdValue", rule.ThresholdValue);
                command.Parameters.AddWithValue("@RiskScore", rule.RiskScore);
                command.Parameters.AddWithValue("@IsActive", rule.IsActive);
                command.Parameters.AddWithValue("@Action", (int)rule.Action);
                command.Parameters.AddWithValue("@CreatedAt", rule.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)rule.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", rule.IsDeleted);
            });
    }

    public static IRepository<FraudRuleEvaluation> FraudRuleEvaluations(string connectionString)
    {
        return new SqlSimpleRepository<FraudRuleEvaluation>(
            connectionString,
            "FraudRuleEvaluations",
            "Id, FraudRuleId, AccountId, TransactionId, Score, Triggered, EvaluatedAt, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.FraudRuleEvaluations (Id, FraudRuleId, AccountId, TransactionId, Score, Triggered, EvaluatedAt, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @FraudRuleId, @AccountId, @TransactionId, @Score, @Triggered, @EvaluatedAt, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.FraudRuleEvaluations SET FraudRuleId = @FraudRuleId, AccountId = @AccountId, TransactionId = @TransactionId, Score = @Score, Triggered = @Triggered, EvaluatedAt = @EvaluatedAt, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                FraudRuleEvaluation evaluation = new()
                {
                    Id = SqlRepositoryBase<FraudRuleEvaluation>.GetGuid(reader, "Id"),
                    FraudRuleId = SqlRepositoryBase<FraudRuleEvaluation>.GetGuid(reader, "FraudRuleId"),
                    AccountId = SqlRepositoryBase<FraudRuleEvaluation>.GetGuidOrNull(reader, "AccountId"),
                    TransactionId = SqlRepositoryBase<FraudRuleEvaluation>.GetGuidOrNull(reader, "TransactionId"),
                    Score = SqlRepositoryBase<FraudRuleEvaluation>.GetInt32(reader, "Score"),
                    Triggered = SqlRepositoryBase<FraudRuleEvaluation>.GetBoolean(reader, "Triggered"),
                    EvaluatedAt = SqlRepositoryBase<FraudRuleEvaluation>.GetDateTime(reader, "EvaluatedAt"),
                };
                SqlRepositoryBase<FraudRuleEvaluation>.MapAuditFields(reader, evaluation);
                return evaluation;
            },
            (command, evaluation) =>
            {
                command.Parameters.AddWithValue("@Id", evaluation.Id);
                command.Parameters.AddWithValue("@FraudRuleId", evaluation.FraudRuleId);
                command.Parameters.AddWithValue("@AccountId", (object?)evaluation.AccountId ?? DBNull.Value);
                command.Parameters.AddWithValue("@TransactionId", (object?)evaluation.TransactionId ?? DBNull.Value);
                command.Parameters.AddWithValue("@Score", evaluation.Score);
                command.Parameters.AddWithValue("@Triggered", evaluation.Triggered);
                command.Parameters.AddWithValue("@EvaluatedAt", evaluation.EvaluatedAt);
                command.Parameters.AddWithValue("@CreatedAt", evaluation.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)evaluation.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", evaluation.IsDeleted);
            });
    }

    public static IRepository<AmlAlert> AmlAlerts(string connectionString)
    {
        return new SqlSimpleRepository<AmlAlert>(
            connectionString,
            "AmlAlerts",
            "Id, CustomerId, AccountId, Amount, Reason, RiskLevel, Status, DetectedDate, ReviewedDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.AmlAlerts (Id, CustomerId, AccountId, Amount, Reason, RiskLevel, Status, DetectedDate, ReviewedDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @AccountId, @Amount, @Reason, @RiskLevel, @Status, @DetectedDate, @ReviewedDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.AmlAlerts SET CustomerId = @CustomerId, AccountId = @AccountId, Amount = @Amount, Reason = @Reason, RiskLevel = @RiskLevel, Status = @Status, DetectedDate = @DetectedDate, ReviewedDate = @ReviewedDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                AmlAlert alert = new()
                {
                    Id = SqlRepositoryBase<AmlAlert>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<AmlAlert>.GetGuid(reader, "CustomerId"),
                    AccountId = SqlRepositoryBase<AmlAlert>.GetGuidOrNull(reader, "AccountId"),
                    Amount = SqlRepositoryBase<AmlAlert>.GetDecimal(reader, "Amount"),
                    Reason = SqlRepositoryBase<AmlAlert>.GetString(reader, "Reason"),
                    RiskLevel = (RiskLevel)SqlRepositoryBase<AmlAlert>.GetInt32(reader, "RiskLevel"),
                    Status = (AmlAlertStatus)SqlRepositoryBase<AmlAlert>.GetInt32(reader, "Status"),
                    DetectedDate = SqlRepositoryBase<AmlAlert>.GetDateTime(reader, "DetectedDate"),
                    ReviewedDate = SqlRepositoryBase<AmlAlert>.GetDateTimeOrNull(reader, "ReviewedDate"),
                };
                SqlRepositoryBase<AmlAlert>.MapAuditFields(reader, alert);
                return alert;
            },
            (command, alert) =>
            {
                command.Parameters.AddWithValue("@Id", alert.Id);
                command.Parameters.AddWithValue("@CustomerId", alert.CustomerId);
                command.Parameters.AddWithValue("@AccountId", (object?)alert.AccountId ?? DBNull.Value);
                command.Parameters.AddWithValue("@Amount", alert.Amount);
                command.Parameters.AddWithValue("@Reason", alert.Reason);
                command.Parameters.AddWithValue("@RiskLevel", (int)alert.RiskLevel);
                command.Parameters.AddWithValue("@Status", (int)alert.Status);
                command.Parameters.AddWithValue("@DetectedDate", alert.DetectedDate);
                command.Parameters.AddWithValue("@ReviewedDate", (object?)alert.ReviewedDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedAt", alert.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)alert.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", alert.IsDeleted);
            });
    }

    public static IRepository<AmlReport> AmlReports(string connectionString)
    {
        return new SqlSimpleRepository<AmlReport>(
            connectionString,
            "AmlReports",
            "Id, ReportPeriod, TotalAlerts, ReportedAmount, GeneratedDate, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.AmlReports (Id, ReportPeriod, TotalAlerts, ReportedAmount, GeneratedDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @ReportPeriod, @TotalAlerts, @ReportedAmount, @GeneratedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.AmlReports SET ReportPeriod = @ReportPeriod, TotalAlerts = @TotalAlerts, ReportedAmount = @ReportedAmount, GeneratedDate = @GeneratedDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                AmlReport report = new()
                {
                    Id = SqlRepositoryBase<AmlReport>.GetGuid(reader, "Id"),
                    ReportPeriod = SqlRepositoryBase<AmlReport>.GetString(reader, "ReportPeriod"),
                    TotalAlerts = SqlRepositoryBase<AmlReport>.GetInt32(reader, "TotalAlerts"),
                    ReportedAmount = SqlRepositoryBase<AmlReport>.GetDecimal(reader, "ReportedAmount"),
                    GeneratedDate = SqlRepositoryBase<AmlReport>.GetDateTime(reader, "GeneratedDate"),
                    Status = SqlRepositoryBase<AmlReport>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<AmlReport>.MapAuditFields(reader, report);
                return report;
            },
            (command, report) =>
            {
                command.Parameters.AddWithValue("@Id", report.Id);
                command.Parameters.AddWithValue("@ReportPeriod", report.ReportPeriod);
                command.Parameters.AddWithValue("@TotalAlerts", report.TotalAlerts);
                command.Parameters.AddWithValue("@ReportedAmount", report.ReportedAmount);
                command.Parameters.AddWithValue("@GeneratedDate", report.GeneratedDate);
                command.Parameters.AddWithValue("@Status", report.Status);
                command.Parameters.AddWithValue("@CreatedAt", report.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)report.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", report.IsDeleted);
            });
    }

    public static IRepository<RiskProfile> RiskProfiles(string connectionString)
    {
        return new SqlSimpleRepository<RiskProfile>(
            connectionString,
            "RiskProfiles",
            "Id, CustomerId, RiskLevel, DailyWithdrawalLimit, DailyTransferLimit, Score, ReviewDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.RiskProfiles (Id, CustomerId, RiskLevel, DailyWithdrawalLimit, DailyTransferLimit, Score, ReviewDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @RiskLevel, @DailyWithdrawalLimit, @DailyTransferLimit, @Score, @ReviewDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.RiskProfiles SET CustomerId = @CustomerId, RiskLevel = @RiskLevel, DailyWithdrawalLimit = @DailyWithdrawalLimit, DailyTransferLimit = @DailyTransferLimit, Score = @Score, ReviewDate = @ReviewDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                RiskProfile profile = new()
                {
                    Id = SqlRepositoryBase<RiskProfile>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<RiskProfile>.GetGuid(reader, "CustomerId"),
                    RiskLevel = (RiskLevel)SqlRepositoryBase<RiskProfile>.GetInt32(reader, "RiskLevel"),
                    DailyWithdrawalLimit = SqlRepositoryBase<RiskProfile>.GetDecimal(reader, "DailyWithdrawalLimit"),
                    DailyTransferLimit = SqlRepositoryBase<RiskProfile>.GetDecimal(reader, "DailyTransferLimit"),
                    Score = SqlRepositoryBase<RiskProfile>.GetInt32(reader, "Score"),
                    ReviewDate = SqlRepositoryBase<RiskProfile>.GetDateTime(reader, "ReviewDate"),
                };
                SqlRepositoryBase<RiskProfile>.MapAuditFields(reader, profile);
                return profile;
            },
            (command, profile) =>
            {
                command.Parameters.AddWithValue("@Id", profile.Id);
                command.Parameters.AddWithValue("@CustomerId", profile.CustomerId);
                command.Parameters.AddWithValue("@RiskLevel", (int)profile.RiskLevel);
                command.Parameters.AddWithValue("@DailyWithdrawalLimit", profile.DailyWithdrawalLimit);
                command.Parameters.AddWithValue("@DailyTransferLimit", profile.DailyTransferLimit);
                command.Parameters.AddWithValue("@Score", profile.Score);
                command.Parameters.AddWithValue("@ReviewDate", profile.ReviewDate);
                command.Parameters.AddWithValue("@CreatedAt", profile.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)profile.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", profile.IsDeleted);
            });
    }

    public static IRepository<LoginAlert> LoginAlerts(string connectionString)
    {
        return new SqlSimpleRepository<LoginAlert>(
            connectionString,
            "LoginAlerts",
            "Id, AppUserId, DeviceName, LoginAt, IpAddress, WasSuccessful, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.LoginAlerts (Id, AppUserId, DeviceName, LoginAt, IpAddress, WasSuccessful, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AppUserId, @DeviceName, @LoginAt, @IpAddress, @WasSuccessful, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.LoginAlerts SET AppUserId = @AppUserId, DeviceName = @DeviceName, LoginAt = @LoginAt, IpAddress = @IpAddress, WasSuccessful = @WasSuccessful, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                LoginAlert alert = new()
                {
                    Id = SqlRepositoryBase<LoginAlert>.GetGuid(reader, "Id"),
                    AppUserId = SqlRepositoryBase<LoginAlert>.GetGuid(reader, "AppUserId"),
                    DeviceName = SqlRepositoryBase<LoginAlert>.GetString(reader, "DeviceName"),
                    LoginAt = SqlRepositoryBase<LoginAlert>.GetDateTime(reader, "LoginAt"),
                    IpAddress = SqlRepositoryBase<LoginAlert>.GetString(reader, "IpAddress"),
                    WasSuccessful = SqlRepositoryBase<LoginAlert>.GetBoolean(reader, "WasSuccessful"),
                    Status = (LoginAlertStatus)SqlRepositoryBase<LoginAlert>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<LoginAlert>.MapAuditFields(reader, alert);
                return alert;
            },
            (command, alert) =>
            {
                command.Parameters.AddWithValue("@Id", alert.Id);
                command.Parameters.AddWithValue("@AppUserId", alert.AppUserId);
                command.Parameters.AddWithValue("@DeviceName", alert.DeviceName);
                command.Parameters.AddWithValue("@LoginAt", alert.LoginAt);
                command.Parameters.AddWithValue("@IpAddress", alert.IpAddress);
                command.Parameters.AddWithValue("@WasSuccessful", alert.WasSuccessful);
                command.Parameters.AddWithValue("@Status", (int)alert.Status);
                command.Parameters.AddWithValue("@CreatedAt", alert.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)alert.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", alert.IsDeleted);
            });
    }

    public static IRepository<NotificationPreference> NotificationPreferences(string connectionString)
    {
        return new SqlSimpleRepository<NotificationPreference>(
            connectionString,
            "NotificationPreferences",
            "Id, AppUserId, EventType, ChannelSms, ChannelEmail, ChannelPush, IsEnabled, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.NotificationPreferences (Id, AppUserId, EventType, ChannelSms, ChannelEmail, ChannelPush, IsEnabled, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AppUserId, @EventType, @ChannelSms, @ChannelEmail, @ChannelPush, @IsEnabled, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.NotificationPreferences SET AppUserId = @AppUserId, EventType = @EventType, ChannelSms = @ChannelSms, ChannelEmail = @ChannelEmail, ChannelPush = @ChannelPush, IsEnabled = @IsEnabled, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                NotificationPreference preference = new()
                {
                    Id = SqlRepositoryBase<NotificationPreference>.GetGuid(reader, "Id"),
                    AppUserId = SqlRepositoryBase<NotificationPreference>.GetGuid(reader, "AppUserId"),
                    EventType = SqlRepositoryBase<NotificationPreference>.GetString(reader, "EventType"),
                    ChannelSms = SqlRepositoryBase<NotificationPreference>.GetBoolean(reader, "ChannelSms"),
                    ChannelEmail = SqlRepositoryBase<NotificationPreference>.GetBoolean(reader, "ChannelEmail"),
                    ChannelPush = SqlRepositoryBase<NotificationPreference>.GetBoolean(reader, "ChannelPush"),
                    IsEnabled = SqlRepositoryBase<NotificationPreference>.GetBoolean(reader, "IsEnabled"),
                };
                SqlRepositoryBase<NotificationPreference>.MapAuditFields(reader, preference);
                return preference;
            },
            (command, preference) =>
            {
                command.Parameters.AddWithValue("@Id", preference.Id);
                command.Parameters.AddWithValue("@AppUserId", preference.AppUserId);
                command.Parameters.AddWithValue("@EventType", preference.EventType);
                command.Parameters.AddWithValue("@ChannelSms", preference.ChannelSms);
                command.Parameters.AddWithValue("@ChannelEmail", preference.ChannelEmail);
                command.Parameters.AddWithValue("@ChannelPush", preference.ChannelPush);
                command.Parameters.AddWithValue("@IsEnabled", preference.IsEnabled);
                command.Parameters.AddWithValue("@CreatedAt", preference.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)preference.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", preference.IsDeleted);
            });
    }

    public static IRepository<SupportTicket> SupportTickets(string connectionString)
    {
        return new SqlSimpleRepository<SupportTicket>(
            connectionString,
            "SupportTickets",
            "Id, CustomerId, Subject, Category, Priority, Status, AssignedTo, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.SupportTickets (Id, CustomerId, Subject, Category, Priority, Status, AssignedTo, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @Subject, @Category, @Priority, @Status, @AssignedTo, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.SupportTickets SET CustomerId = @CustomerId, Subject = @Subject, Category = @Category, Priority = @Priority, Status = @Status, AssignedTo = @AssignedTo, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                SupportTicket ticket = new()
                {
                    Id = SqlRepositoryBase<SupportTicket>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<SupportTicket>.GetGuid(reader, "CustomerId"),
                    Subject = SqlRepositoryBase<SupportTicket>.GetString(reader, "Subject"),
                    Category = (SupportTicketCategory)SqlRepositoryBase<SupportTicket>.GetInt32(reader, "Category"),
                    Priority = (SupportTicketPriority)SqlRepositoryBase<SupportTicket>.GetInt32(reader, "Priority"),
                    Status = (SupportTicketStatus)SqlRepositoryBase<SupportTicket>.GetInt32(reader, "Status"),
                    AssignedTo = SqlRepositoryBase<SupportTicket>.GetStringOrNull(reader, "AssignedTo"),
                };
                SqlRepositoryBase<SupportTicket>.MapAuditFields(reader, ticket);
                return ticket;
            },
            (command, ticket) =>
            {
                command.Parameters.AddWithValue("@Id", ticket.Id);
                command.Parameters.AddWithValue("@CustomerId", ticket.CustomerId);
                command.Parameters.AddWithValue("@Subject", ticket.Subject);
                command.Parameters.AddWithValue("@Category", (int)ticket.Category);
                command.Parameters.AddWithValue("@Priority", (int)ticket.Priority);
                command.Parameters.AddWithValue("@Status", (int)ticket.Status);
                command.Parameters.AddWithValue("@AssignedTo", (object?)ticket.AssignedTo ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedAt", ticket.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)ticket.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", ticket.IsDeleted);
            });
    }

    public static IRepository<SupportTicketMessage> SupportTicketMessages(string connectionString)
    {
        return new SqlSimpleRepository<SupportTicketMessage>(
            connectionString,
            "SupportTicketMessages",
            "Id, TicketId, SenderName, MessageText, SentAt, IsStaff, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.SupportTicketMessages (Id, TicketId, SenderName, MessageText, SentAt, IsStaff, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @TicketId, @SenderName, @MessageText, @SentAt, @IsStaff, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.SupportTicketMessages SET TicketId = @TicketId, SenderName = @SenderName, MessageText = @MessageText, SentAt = @SentAt, IsStaff = @IsStaff, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                SupportTicketMessage message = new()
                {
                    Id = SqlRepositoryBase<SupportTicketMessage>.GetGuid(reader, "Id"),
                    TicketId = SqlRepositoryBase<SupportTicketMessage>.GetGuid(reader, "TicketId"),
                    SenderName = SqlRepositoryBase<SupportTicketMessage>.GetString(reader, "SenderName"),
                    MessageText = SqlRepositoryBase<SupportTicketMessage>.GetString(reader, "MessageText"),
                    SentAt = SqlRepositoryBase<SupportTicketMessage>.GetDateTime(reader, "SentAt"),
                    IsStaff = SqlRepositoryBase<SupportTicketMessage>.GetBoolean(reader, "IsStaff"),
                };
                SqlRepositoryBase<SupportTicketMessage>.MapAuditFields(reader, message);
                return message;
            },
            (command, message) =>
            {
                command.Parameters.AddWithValue("@Id", message.Id);
                command.Parameters.AddWithValue("@TicketId", message.TicketId);
                command.Parameters.AddWithValue("@SenderName", message.SenderName);
                command.Parameters.AddWithValue("@MessageText", message.MessageText);
                command.Parameters.AddWithValue("@SentAt", message.SentAt);
                command.Parameters.AddWithValue("@IsStaff", message.IsStaff);
                command.Parameters.AddWithValue("@CreatedAt", message.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)message.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", message.IsDeleted);
            });
    }

    public static IRepository<SmartAlert> SmartAlerts(string connectionString)
    {
        return new SqlSimpleRepository<SmartAlert>(
            connectionString,
            "SmartAlerts",
            "Id, CustomerId, AccountId, AlertType, Message, TriggerValue, IsRead, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.SmartAlerts (Id, CustomerId, AccountId, AlertType, Message, TriggerValue, IsRead, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @AccountId, @AlertType, @Message, @TriggerValue, @IsRead, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.SmartAlerts SET CustomerId = @CustomerId, AccountId = @AccountId, AlertType = @AlertType, Message = @Message, TriggerValue = @TriggerValue, IsRead = @IsRead, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                SmartAlert alert = new()
                {
                    Id = SqlRepositoryBase<SmartAlert>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<SmartAlert>.GetGuid(reader, "CustomerId"),
                    AccountId = SqlRepositoryBase<SmartAlert>.GetGuidOrNull(reader, "AccountId"),
                    AlertType = (SmartAlertType)SqlRepositoryBase<SmartAlert>.GetInt32(reader, "AlertType"),
                    Message = SqlRepositoryBase<SmartAlert>.GetString(reader, "Message"),
                    TriggerValue = SqlRepositoryBase<SmartAlert>.GetDecimal(reader, "TriggerValue"),
                    IsRead = SqlRepositoryBase<SmartAlert>.GetBoolean(reader, "IsRead"),
                };
                SqlRepositoryBase<SmartAlert>.MapAuditFields(reader, alert);
                return alert;
            },
            (command, alert) =>
            {
                command.Parameters.AddWithValue("@Id", alert.Id);
                command.Parameters.AddWithValue("@CustomerId", alert.CustomerId);
                command.Parameters.AddWithValue("@AccountId", (object?)alert.AccountId ?? DBNull.Value);
                command.Parameters.AddWithValue("@AlertType", (int)alert.AlertType);
                command.Parameters.AddWithValue("@Message", alert.Message);
                command.Parameters.AddWithValue("@TriggerValue", alert.TriggerValue);
                command.Parameters.AddWithValue("@IsRead", alert.IsRead);
                command.Parameters.AddWithValue("@CreatedAt", alert.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)alert.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", alert.IsDeleted);
            });
    }

    public static IRepository<FinancialStatement> FinancialStatements(string connectionString)
    {
        return new SqlSimpleRepository<FinancialStatement>(
            connectionString,
            "FinancialStatements",
            "Id, StatementType, Period, TotalIncome, TotalExpenses, NetResult, GeneratedDate, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.FinancialStatements (Id, StatementType, Period, TotalIncome, TotalExpenses, NetResult, GeneratedDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @StatementType, @Period, @TotalIncome, @TotalExpenses, @NetResult, @GeneratedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.FinancialStatements SET StatementType = @StatementType, Period = @Period, TotalIncome = @TotalIncome, TotalExpenses = @TotalExpenses, NetResult = @NetResult, GeneratedDate = @GeneratedDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                FinancialStatement statement = new()
                {
                    Id = SqlRepositoryBase<FinancialStatement>.GetGuid(reader, "Id"),
                    StatementType = (FinancialStatementType)SqlRepositoryBase<FinancialStatement>.GetInt32(reader, "StatementType"),
                    Period = SqlRepositoryBase<FinancialStatement>.GetString(reader, "Period"),
                    TotalIncome = SqlRepositoryBase<FinancialStatement>.GetDecimal(reader, "TotalIncome"),
                    TotalExpenses = SqlRepositoryBase<FinancialStatement>.GetDecimal(reader, "TotalExpenses"),
                    NetResult = SqlRepositoryBase<FinancialStatement>.GetDecimal(reader, "NetResult"),
                    GeneratedDate = SqlRepositoryBase<FinancialStatement>.GetDateTime(reader, "GeneratedDate"),
                    Status = (FinancialStatementStatus)SqlRepositoryBase<FinancialStatement>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<FinancialStatement>.MapAuditFields(reader, statement);
                return statement;
            },
            (command, statement) =>
            {
                command.Parameters.AddWithValue("@Id", statement.Id);
                command.Parameters.AddWithValue("@StatementType", (int)statement.StatementType);
                command.Parameters.AddWithValue("@Period", statement.Period);
                command.Parameters.AddWithValue("@TotalIncome", statement.TotalIncome);
                command.Parameters.AddWithValue("@TotalExpenses", statement.TotalExpenses);
                command.Parameters.AddWithValue("@NetResult", statement.NetResult);
                command.Parameters.AddWithValue("@GeneratedDate", statement.GeneratedDate);
                command.Parameters.AddWithValue("@Status", (int)statement.Status);
                command.Parameters.AddWithValue("@CreatedAt", statement.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)statement.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", statement.IsDeleted);
            });
    }

    public static IRepository<CustomerAnalytics> CustomerAnalytics(string connectionString)
    {
        return new SqlSimpleRepository<CustomerAnalytics>(
            connectionString,
            "CustomerAnalytics",
            "Id, CustomerId, ActivityScore, ProfitabilityScore, ChurnRisk, TotalTransactions, TotalVolume, CalculatedDate, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.CustomerAnalytics (Id, CustomerId, ActivityScore, ProfitabilityScore, ChurnRisk, TotalTransactions, TotalVolume, CalculatedDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @ActivityScore, @ProfitabilityScore, @ChurnRisk, @TotalTransactions, @TotalVolume, @CalculatedDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.CustomerAnalytics SET CustomerId = @CustomerId, ActivityScore = @ActivityScore, ProfitabilityScore = @ProfitabilityScore, ChurnRisk = @ChurnRisk, TotalTransactions = @TotalTransactions, TotalVolume = @TotalVolume, CalculatedDate = @CalculatedDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                CustomerAnalytics analytics = new()
                {
                    Id = SqlRepositoryBase<CustomerAnalytics>.GetGuid(reader, "Id"),
                    CustomerId = SqlRepositoryBase<CustomerAnalytics>.GetGuid(reader, "CustomerId"),
                    ActivityScore = SqlRepositoryBase<CustomerAnalytics>.GetInt32(reader, "ActivityScore"),
                    ProfitabilityScore = SqlRepositoryBase<CustomerAnalytics>.GetInt32(reader, "ProfitabilityScore"),
                    ChurnRisk = SqlRepositoryBase<CustomerAnalytics>.GetInt32(reader, "ChurnRisk"),
                    TotalTransactions = SqlRepositoryBase<CustomerAnalytics>.GetInt32(reader, "TotalTransactions"),
                    TotalVolume = SqlRepositoryBase<CustomerAnalytics>.GetDecimal(reader, "TotalVolume"),
                    CalculatedDate = SqlRepositoryBase<CustomerAnalytics>.GetDateTime(reader, "CalculatedDate"),
                };
                SqlRepositoryBase<CustomerAnalytics>.MapAuditFields(reader, analytics);
                return analytics;
            },
            (command, analytics) =>
            {
                command.Parameters.AddWithValue("@Id", analytics.Id);
                command.Parameters.AddWithValue("@CustomerId", analytics.CustomerId);
                command.Parameters.AddWithValue("@ActivityScore", analytics.ActivityScore);
                command.Parameters.AddWithValue("@ProfitabilityScore", analytics.ProfitabilityScore);
                command.Parameters.AddWithValue("@ChurnRisk", analytics.ChurnRisk);
                command.Parameters.AddWithValue("@TotalTransactions", analytics.TotalTransactions);
                command.Parameters.AddWithValue("@TotalVolume", analytics.TotalVolume);
                command.Parameters.AddWithValue("@CalculatedDate", analytics.CalculatedDate);
                command.Parameters.AddWithValue("@CreatedAt", analytics.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)analytics.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", analytics.IsDeleted);
            });
    }

    public static IRepository<LiquidityForecast> LiquidityForecasts(string connectionString)
    {
        return new SqlSimpleRepository<LiquidityForecast>(
            connectionString,
            "LiquidityForecasts",
            "Id, BranchId, ForecastDate, ExpectedInflows, ExpectedOutflows, NetCash, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.LiquidityForecasts (Id, BranchId, ForecastDate, ExpectedInflows, ExpectedOutflows, NetCash, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BranchId, @ForecastDate, @ExpectedInflows, @ExpectedOutflows, @NetCash, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.LiquidityForecasts SET BranchId = @BranchId, ForecastDate = @ForecastDate, ExpectedInflows = @ExpectedInflows, ExpectedOutflows = @ExpectedOutflows, NetCash = @NetCash, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                LiquidityForecast forecast = new()
                {
                    Id = SqlRepositoryBase<LiquidityForecast>.GetGuid(reader, "Id"),
                    BranchId = SqlRepositoryBase<LiquidityForecast>.GetGuidOrNull(reader, "BranchId"),
                    ForecastDate = SqlRepositoryBase<LiquidityForecast>.GetDateTime(reader, "ForecastDate"),
                    ExpectedInflows = SqlRepositoryBase<LiquidityForecast>.GetDecimal(reader, "ExpectedInflows"),
                    ExpectedOutflows = SqlRepositoryBase<LiquidityForecast>.GetDecimal(reader, "ExpectedOutflows"),
                    NetCash = SqlRepositoryBase<LiquidityForecast>.GetDecimal(reader, "NetCash"),
                    Status = (LiquidityForecastStatus)SqlRepositoryBase<LiquidityForecast>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<LiquidityForecast>.MapAuditFields(reader, forecast);
                return forecast;
            },
            (command, forecast) =>
            {
                command.Parameters.AddWithValue("@Id", forecast.Id);
                command.Parameters.AddWithValue("@BranchId", (object?)forecast.BranchId ?? DBNull.Value);
                command.Parameters.AddWithValue("@ForecastDate", forecast.ForecastDate);
                command.Parameters.AddWithValue("@ExpectedInflows", forecast.ExpectedInflows);
                command.Parameters.AddWithValue("@ExpectedOutflows", forecast.ExpectedOutflows);
                command.Parameters.AddWithValue("@NetCash", forecast.NetCash);
                command.Parameters.AddWithValue("@Status", (int)forecast.Status);
                command.Parameters.AddWithValue("@CreatedAt", forecast.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)forecast.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", forecast.IsDeleted);
            });
    }

    public static IRepository<RegulatoryReport> RegulatoryReports(string connectionString)
    {
        return new SqlSimpleRepository<RegulatoryReport>(
            connectionString,
            "RegulatoryReports",
            "Id, ReportCode, ReportName, Period, TotalAmount, RecordCount, GeneratedDate, Status, CreatedAt, UpdatedAt, IsDeleted",
            "INSERT INTO dbo.RegulatoryReports (Id, ReportCode, ReportName, Period, TotalAmount, RecordCount, GeneratedDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @ReportCode, @ReportName, @Period, @TotalAmount, @RecordCount, @GeneratedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
            "UPDATE dbo.RegulatoryReports SET ReportCode = @ReportCode, ReportName = @ReportName, Period = @Period, TotalAmount = @TotalAmount, RecordCount = @RecordCount, GeneratedDate = @GeneratedDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            reader =>
            {
                RegulatoryReport report = new()
                {
                    Id = SqlRepositoryBase<RegulatoryReport>.GetGuid(reader, "Id"),
                    ReportCode = SqlRepositoryBase<RegulatoryReport>.GetString(reader, "ReportCode"),
                    ReportName = SqlRepositoryBase<RegulatoryReport>.GetString(reader, "ReportName"),
                    Period = SqlRepositoryBase<RegulatoryReport>.GetString(reader, "Period"),
                    TotalAmount = SqlRepositoryBase<RegulatoryReport>.GetDecimal(reader, "TotalAmount"),
                    RecordCount = SqlRepositoryBase<RegulatoryReport>.GetInt32(reader, "RecordCount"),
                    GeneratedDate = SqlRepositoryBase<RegulatoryReport>.GetDateTime(reader, "GeneratedDate"),
                    Status = (RegulatoryReportStatus)SqlRepositoryBase<RegulatoryReport>.GetInt32(reader, "Status"),
                };
                SqlRepositoryBase<RegulatoryReport>.MapAuditFields(reader, report);
                return report;
            },
            (command, report) =>
            {
                command.Parameters.AddWithValue("@Id", report.Id);
                command.Parameters.AddWithValue("@ReportCode", report.ReportCode);
                command.Parameters.AddWithValue("@ReportName", report.ReportName);
                command.Parameters.AddWithValue("@Period", report.Period);
                command.Parameters.AddWithValue("@TotalAmount", report.TotalAmount);
                command.Parameters.AddWithValue("@RecordCount", report.RecordCount);
                command.Parameters.AddWithValue("@GeneratedDate", report.GeneratedDate);
                command.Parameters.AddWithValue("@Status", (int)report.Status);
                command.Parameters.AddWithValue("@CreatedAt", report.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", (object?)report.UpdatedAt ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsDeleted", report.IsDeleted);
            });
    }

public static IRepository<Permission> Permissions(string connectionString)
{
    return new SqlSimpleRepository<Permission>(
        connectionString,
        "Permissions",
        "Id, PermissionCode, Name, SectionKey, Description, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.Permissions (Id, PermissionCode, Name, SectionKey, Description, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @PermissionCode, @Name, @SectionKey, @Description, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.Permissions SET PermissionCode = @PermissionCode, Name = @Name, SectionKey = @SectionKey, Description = @Description, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            Permission permission = new()
            {
                Id = SqlRepositoryBase<Permission>.GetGuid(reader, "Id"),
                PermissionCode = SqlRepositoryBase<Permission>.GetString(reader, "PermissionCode"),
                Name = SqlRepositoryBase<Permission>.GetString(reader, "Name"),
                SectionKey = SqlRepositoryBase<Permission>.GetString(reader, "SectionKey"),
                Description = SqlRepositoryBase<Permission>.GetStringOrNull(reader, "Description"),
            };
            SqlRepositoryBase<Permission>.MapAuditFields(reader, permission);
            return permission;
        },
        (command, permission) =>
        {
            command.Parameters.AddWithValue("@Id", permission.Id);
            command.Parameters.AddWithValue("@PermissionCode", permission.PermissionCode);
            command.Parameters.AddWithValue("@Name", permission.Name);
            command.Parameters.AddWithValue("@SectionKey", permission.SectionKey);
            command.Parameters.AddWithValue("@Description", (object?)permission.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", permission.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)permission.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", permission.IsDeleted);
        });
}

public static IRepository<RolePermission> RolePermissions(string connectionString)
{
    return new SqlSimpleRepository<RolePermission>(
        connectionString,
        "RolePermissions",
        "Id, PermissionId, Role, IsGranted, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.RolePermissions (Id, PermissionId, Role, IsGranted, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @PermissionId, @Role, @IsGranted, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.RolePermissions SET PermissionId = @PermissionId, Role = @Role, IsGranted = @IsGranted, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            RolePermission rolePermission = new()
            {
                Id = SqlRepositoryBase<RolePermission>.GetGuid(reader, "Id"),
                PermissionId = SqlRepositoryBase<RolePermission>.GetGuid(reader, "PermissionId"),
                Role = (UserRole)SqlRepositoryBase<RolePermission>.GetInt32(reader, "Role"),
                IsGranted = SqlRepositoryBase<RolePermission>.GetBoolean(reader, "IsGranted"),
            };
            SqlRepositoryBase<RolePermission>.MapAuditFields(reader, rolePermission);
            return rolePermission;
        },
        (command, rolePermission) =>
        {
            command.Parameters.AddWithValue("@Id", rolePermission.Id);
            command.Parameters.AddWithValue("@PermissionId", rolePermission.PermissionId);
            command.Parameters.AddWithValue("@Role", (int)rolePermission.Role);
            command.Parameters.AddWithValue("@IsGranted", rolePermission.IsGranted);
            command.Parameters.AddWithValue("@CreatedAt", rolePermission.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)rolePermission.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", rolePermission.IsDeleted);
        });
}

public static IRepository<ApprovalWorkflow> ApprovalWorkflows(string connectionString)
{
    return new SqlSimpleRepository<ApprovalWorkflow>(
        connectionString,
        "ApprovalWorkflows",
        "Id, WorkflowCode, Name, OperationType, RequiredApprovals, IsActive, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.ApprovalWorkflows (Id, WorkflowCode, Name, OperationType, RequiredApprovals, IsActive, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @WorkflowCode, @Name, @OperationType, @RequiredApprovals, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.ApprovalWorkflows SET WorkflowCode = @WorkflowCode, Name = @Name, OperationType = @OperationType, RequiredApprovals = @RequiredApprovals, IsActive = @IsActive, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            ApprovalWorkflow approvalWorkflow = new()
            {
                Id = SqlRepositoryBase<ApprovalWorkflow>.GetGuid(reader, "Id"),
                WorkflowCode = SqlRepositoryBase<ApprovalWorkflow>.GetString(reader, "WorkflowCode"),
                Name = SqlRepositoryBase<ApprovalWorkflow>.GetString(reader, "Name"),
                OperationType = SqlRepositoryBase<ApprovalWorkflow>.GetString(reader, "OperationType"),
                RequiredApprovals = SqlRepositoryBase<ApprovalWorkflow>.GetInt32(reader, "RequiredApprovals"),
                IsActive = SqlRepositoryBase<ApprovalWorkflow>.GetBoolean(reader, "IsActive"),
            };
            SqlRepositoryBase<ApprovalWorkflow>.MapAuditFields(reader, approvalWorkflow);
            return approvalWorkflow;
        },
        (command, approvalWorkflow) =>
        {
            command.Parameters.AddWithValue("@Id", approvalWorkflow.Id);
            command.Parameters.AddWithValue("@WorkflowCode", approvalWorkflow.WorkflowCode);
            command.Parameters.AddWithValue("@Name", approvalWorkflow.Name);
            command.Parameters.AddWithValue("@OperationType", approvalWorkflow.OperationType);
            command.Parameters.AddWithValue("@RequiredApprovals", approvalWorkflow.RequiredApprovals);
            command.Parameters.AddWithValue("@IsActive", approvalWorkflow.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", approvalWorkflow.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)approvalWorkflow.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", approvalWorkflow.IsDeleted);
        });
}

public static IRepository<ApprovalRequest> ApprovalRequests(string connectionString)
{
    return new SqlSimpleRepository<ApprovalRequest>(
        connectionString,
        "ApprovalRequests",
        "Id, WorkflowId, RequestedBy, OperationType, EntityName, EntityId, Amount, Status, ApprovalsCount, RequestedDate, DecidedDate, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.ApprovalRequests (Id, WorkflowId, RequestedBy, OperationType, EntityName, EntityId, Amount, Status, ApprovalsCount, RequestedDate, DecidedDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @WorkflowId, @RequestedBy, @OperationType, @EntityName, @EntityId, @Amount, @Status, @ApprovalsCount, @RequestedDate, @DecidedDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.ApprovalRequests SET WorkflowId = @WorkflowId, RequestedBy = @RequestedBy, OperationType = @OperationType, EntityName = @EntityName, EntityId = @EntityId, Amount = @Amount, Status = @Status, ApprovalsCount = @ApprovalsCount, RequestedDate = @RequestedDate, DecidedDate = @DecidedDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            ApprovalRequest approvalRequest = new()
            {
                Id = SqlRepositoryBase<ApprovalRequest>.GetGuid(reader, "Id"),
                WorkflowId = SqlRepositoryBase<ApprovalRequest>.GetGuid(reader, "WorkflowId"),
                RequestedBy = SqlRepositoryBase<ApprovalRequest>.GetString(reader, "RequestedBy"),
                OperationType = SqlRepositoryBase<ApprovalRequest>.GetString(reader, "OperationType"),
                EntityName = SqlRepositoryBase<ApprovalRequest>.GetString(reader, "EntityName"),
                EntityId = SqlRepositoryBase<ApprovalRequest>.GetGuid(reader, "EntityId"),
                Amount = SqlRepositoryBase<ApprovalRequest>.GetDecimalOrNull(reader, "Amount"),
                Status = (ApprovalRequestStatus)SqlRepositoryBase<ApprovalRequest>.GetInt32(reader, "Status"),
                ApprovalsCount = SqlRepositoryBase<ApprovalRequest>.GetInt32(reader, "ApprovalsCount"),
                RequestedDate = SqlRepositoryBase<ApprovalRequest>.GetDateTime(reader, "RequestedDate"),
                DecidedDate = SqlRepositoryBase<ApprovalRequest>.GetDateTimeOrNull(reader, "DecidedDate"),
            };
            SqlRepositoryBase<ApprovalRequest>.MapAuditFields(reader, approvalRequest);
            return approvalRequest;
        },
        (command, approvalRequest) =>
        {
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
        });
}

public static IRepository<BranchShift> BranchShifts(string connectionString)
{
    return new SqlSimpleRepository<BranchShift>(
        connectionString,
        "BranchShifts",
        "Id, BranchId, EmployeeId, ShiftDate, ShiftType, StartTime, EndTime, Status, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.BranchShifts (Id, BranchId, EmployeeId, ShiftDate, ShiftType, StartTime, EndTime, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BranchId, @EmployeeId, @ShiftDate, @ShiftType, @StartTime, @EndTime, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.BranchShifts SET BranchId = @BranchId, EmployeeId = @EmployeeId, ShiftDate = @ShiftDate, ShiftType = @ShiftType, StartTime = @StartTime, EndTime = @EndTime, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            BranchShift branchShift = new()
            {
                Id = SqlRepositoryBase<BranchShift>.GetGuid(reader, "Id"),
                BranchId = SqlRepositoryBase<BranchShift>.GetGuid(reader, "BranchId"),
                EmployeeId = SqlRepositoryBase<BranchShift>.GetGuid(reader, "EmployeeId"),
                ShiftDate = SqlRepositoryBase<BranchShift>.GetDateTime(reader, "ShiftDate"),
                ShiftType = (BranchShiftType)SqlRepositoryBase<BranchShift>.GetInt32(reader, "ShiftType"),
                StartTime = SqlRepositoryBase<BranchShift>.GetTimeSpan(reader, "StartTime"),
                EndTime = SqlRepositoryBase<BranchShift>.GetTimeSpan(reader, "EndTime"),
                Status = (BranchShiftStatus)SqlRepositoryBase<BranchShift>.GetInt32(reader, "Status"),
            };
            SqlRepositoryBase<BranchShift>.MapAuditFields(reader, branchShift);
            return branchShift;
        },
        (command, branchShift) =>
        {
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
        });
}

public static IRepository<BranchCashForecast> BranchCashForecasts(string connectionString)
{
    return new SqlSimpleRepository<BranchCashForecast>(
        connectionString,
        "BranchCashForecasts",
        "Id, BranchId, ForecastDate, ExpectedCashIn, ExpectedCashOut, RequiredCash, Status, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.BranchCashForecasts (Id, BranchId, ForecastDate, ExpectedCashIn, ExpectedCashOut, RequiredCash, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BranchId, @ForecastDate, @ExpectedCashIn, @ExpectedCashOut, @RequiredCash, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.BranchCashForecasts SET BranchId = @BranchId, ForecastDate = @ForecastDate, ExpectedCashIn = @ExpectedCashIn, ExpectedCashOut = @ExpectedCashOut, RequiredCash = @RequiredCash, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            BranchCashForecast branchCashForecast = new()
            {
                Id = SqlRepositoryBase<BranchCashForecast>.GetGuid(reader, "Id"),
                BranchId = SqlRepositoryBase<BranchCashForecast>.GetGuid(reader, "BranchId"),
                ForecastDate = SqlRepositoryBase<BranchCashForecast>.GetDateTime(reader, "ForecastDate"),
                ExpectedCashIn = SqlRepositoryBase<BranchCashForecast>.GetDecimal(reader, "ExpectedCashIn"),
                ExpectedCashOut = SqlRepositoryBase<BranchCashForecast>.GetDecimal(reader, "ExpectedCashOut"),
                RequiredCash = SqlRepositoryBase<BranchCashForecast>.GetDecimal(reader, "RequiredCash"),
                Status = SqlRepositoryBase<BranchCashForecast>.GetInt32(reader, "Status"),
            };
            SqlRepositoryBase<BranchCashForecast>.MapAuditFields(reader, branchCashForecast);
            return branchCashForecast;
        },
        (command, branchCashForecast) =>
        {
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
        });
}

public static IRepository<ComplaintEscalation> ComplaintEscalations(string connectionString)
{
    return new SqlSimpleRepository<ComplaintEscalation>(
        connectionString,
        "ComplaintEscalations",
        "Id, ComplaintId, FromLevel, ToLevel, Reason, EscalatedDate, EscalatedBy, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.ComplaintEscalations (Id, ComplaintId, FromLevel, ToLevel, Reason, EscalatedDate, EscalatedBy, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @ComplaintId, @FromLevel, @ToLevel, @Reason, @EscalatedDate, @EscalatedBy, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.ComplaintEscalations SET ComplaintId = @ComplaintId, FromLevel = @FromLevel, ToLevel = @ToLevel, Reason = @Reason, EscalatedDate = @EscalatedDate, EscalatedBy = @EscalatedBy, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            ComplaintEscalation complaintEscalation = new()
            {
                Id = SqlRepositoryBase<ComplaintEscalation>.GetGuid(reader, "Id"),
                ComplaintId = SqlRepositoryBase<ComplaintEscalation>.GetGuid(reader, "ComplaintId"),
                FromLevel = SqlRepositoryBase<ComplaintEscalation>.GetInt32(reader, "FromLevel"),
                ToLevel = SqlRepositoryBase<ComplaintEscalation>.GetInt32(reader, "ToLevel"),
                Reason = SqlRepositoryBase<ComplaintEscalation>.GetString(reader, "Reason"),
                EscalatedDate = SqlRepositoryBase<ComplaintEscalation>.GetDateTime(reader, "EscalatedDate"),
                EscalatedBy = SqlRepositoryBase<ComplaintEscalation>.GetString(reader, "EscalatedBy"),
            };
            SqlRepositoryBase<ComplaintEscalation>.MapAuditFields(reader, complaintEscalation);
            return complaintEscalation;
        },
        (command, complaintEscalation) =>
        {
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
        });
}

public static IRepository<DocumentExpiryAlert> DocumentExpiryAlerts(string connectionString)
{
    return new SqlSimpleRepository<DocumentExpiryAlert>(
        connectionString,
        "DocumentExpiryAlerts",
        "Id, DocumentId, ExpiryDate, AlertDaysBefore, Status, NotifiedDate, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.DocumentExpiryAlerts (Id, DocumentId, ExpiryDate, AlertDaysBefore, Status, NotifiedDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @DocumentId, @ExpiryDate, @AlertDaysBefore, @Status, @NotifiedDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.DocumentExpiryAlerts SET DocumentId = @DocumentId, ExpiryDate = @ExpiryDate, AlertDaysBefore = @AlertDaysBefore, Status = @Status, NotifiedDate = @NotifiedDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            DocumentExpiryAlert documentExpiryAlert = new()
            {
                Id = SqlRepositoryBase<DocumentExpiryAlert>.GetGuid(reader, "Id"),
                DocumentId = SqlRepositoryBase<DocumentExpiryAlert>.GetGuid(reader, "DocumentId"),
                ExpiryDate = SqlRepositoryBase<DocumentExpiryAlert>.GetDateTime(reader, "ExpiryDate"),
                AlertDaysBefore = SqlRepositoryBase<DocumentExpiryAlert>.GetInt32(reader, "AlertDaysBefore"),
                Status = (DocumentExpiryAlertStatus)SqlRepositoryBase<DocumentExpiryAlert>.GetInt32(reader, "Status"),
                NotifiedDate = SqlRepositoryBase<DocumentExpiryAlert>.GetDateTimeOrNull(reader, "NotifiedDate"),
            };
            SqlRepositoryBase<DocumentExpiryAlert>.MapAuditFields(reader, documentExpiryAlert);
            return documentExpiryAlert;
        },
        (command, documentExpiryAlert) =>
        {
            command.Parameters.AddWithValue("@Id", documentExpiryAlert.Id);
            command.Parameters.AddWithValue("@DocumentId", documentExpiryAlert.DocumentId);
            command.Parameters.AddWithValue("@ExpiryDate", documentExpiryAlert.ExpiryDate);
            command.Parameters.AddWithValue("@AlertDaysBefore", documentExpiryAlert.AlertDaysBefore);
            command.Parameters.AddWithValue("@Status", (int)documentExpiryAlert.Status);
            command.Parameters.AddWithValue("@NotifiedDate", (object?)documentExpiryAlert.NotifiedDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", documentExpiryAlert.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)documentExpiryAlert.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", documentExpiryAlert.IsDeleted);
        });
}

public static IRepository<EmployeePerformanceReview> EmployeePerformanceReviews(string connectionString)
{
    return new SqlSimpleRepository<EmployeePerformanceReview>(
        connectionString,
        "EmployeePerformanceReviews",
        "Id, EmployeeId, ReviewPeriod, OperationsCompleted, ComplaintsResolved, ErrorsCount, Score, ReviewerName, ReviewDate, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.EmployeePerformanceReviews (Id, EmployeeId, ReviewPeriod, OperationsCompleted, ComplaintsResolved, ErrorsCount, Score, ReviewerName, ReviewDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @EmployeeId, @ReviewPeriod, @OperationsCompleted, @ComplaintsResolved, @ErrorsCount, @Score, @ReviewerName, @ReviewDate, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.EmployeePerformanceReviews SET EmployeeId = @EmployeeId, ReviewPeriod = @ReviewPeriod, OperationsCompleted = @OperationsCompleted, ComplaintsResolved = @ComplaintsResolved, ErrorsCount = @ErrorsCount, Score = @Score, ReviewerName = @ReviewerName, ReviewDate = @ReviewDate, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            EmployeePerformanceReview employeePerformanceReview = new()
            {
                Id = SqlRepositoryBase<EmployeePerformanceReview>.GetGuid(reader, "Id"),
                EmployeeId = SqlRepositoryBase<EmployeePerformanceReview>.GetGuid(reader, "EmployeeId"),
                ReviewPeriod = SqlRepositoryBase<EmployeePerformanceReview>.GetString(reader, "ReviewPeriod"),
                OperationsCompleted = SqlRepositoryBase<EmployeePerformanceReview>.GetInt32(reader, "OperationsCompleted"),
                ComplaintsResolved = SqlRepositoryBase<EmployeePerformanceReview>.GetInt32(reader, "ComplaintsResolved"),
                ErrorsCount = SqlRepositoryBase<EmployeePerformanceReview>.GetInt32(reader, "ErrorsCount"),
                Score = SqlRepositoryBase<EmployeePerformanceReview>.GetInt32(reader, "Score"),
                ReviewerName = SqlRepositoryBase<EmployeePerformanceReview>.GetString(reader, "ReviewerName"),
                ReviewDate = SqlRepositoryBase<EmployeePerformanceReview>.GetDateTime(reader, "ReviewDate"),
            };
            SqlRepositoryBase<EmployeePerformanceReview>.MapAuditFields(reader, employeePerformanceReview);
            return employeePerformanceReview;
        },
        (command, employeePerformanceReview) =>
        {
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
        });
}

public static IRepository<BackupJob> BackupJobs(string connectionString)
{
    return new SqlSimpleRepository<BackupJob>(
        connectionString,
        "BackupJobs",
        "Id, JobName, DatabaseName, Schedule, LastRunDate, IsActive, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.BackupJobs (Id, JobName, DatabaseName, Schedule, LastRunDate, IsActive, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @JobName, @DatabaseName, @Schedule, @LastRunDate, @IsActive, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.BackupJobs SET JobName = @JobName, DatabaseName = @DatabaseName, Schedule = @Schedule, LastRunDate = @LastRunDate, IsActive = @IsActive, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            BackupJob backupJob = new()
            {
                Id = SqlRepositoryBase<BackupJob>.GetGuid(reader, "Id"),
                JobName = SqlRepositoryBase<BackupJob>.GetString(reader, "JobName"),
                DatabaseName = SqlRepositoryBase<BackupJob>.GetString(reader, "DatabaseName"),
                Schedule = SqlRepositoryBase<BackupJob>.GetString(reader, "Schedule"),
                LastRunDate = SqlRepositoryBase<BackupJob>.GetDateTimeOrNull(reader, "LastRunDate"),
                IsActive = SqlRepositoryBase<BackupJob>.GetBoolean(reader, "IsActive"),
            };
            SqlRepositoryBase<BackupJob>.MapAuditFields(reader, backupJob);
            return backupJob;
        },
        (command, backupJob) =>
        {
            command.Parameters.AddWithValue("@Id", backupJob.Id);
            command.Parameters.AddWithValue("@JobName", backupJob.JobName);
            command.Parameters.AddWithValue("@DatabaseName", backupJob.DatabaseName);
            command.Parameters.AddWithValue("@Schedule", backupJob.Schedule);
            command.Parameters.AddWithValue("@LastRunDate", (object?)backupJob.LastRunDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsActive", backupJob.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", backupJob.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)backupJob.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", backupJob.IsDeleted);
        });
}

public static IRepository<BackupHistory> BackupHistory(string connectionString)
{
    return new SqlSimpleRepository<BackupHistory>(
        connectionString,
        "BackupHistory",
        "Id, BackupJobId, BackupFile, SizeBytes, Status, StartedAt, FinishedAt, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.BackupHistory (Id, BackupJobId, BackupFile, SizeBytes, Status, StartedAt, FinishedAt, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BackupJobId, @BackupFile, @SizeBytes, @Status, @StartedAt, @FinishedAt, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.BackupHistory SET BackupJobId = @BackupJobId, BackupFile = @BackupFile, SizeBytes = @SizeBytes, Status = @Status, StartedAt = @StartedAt, FinishedAt = @FinishedAt, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            BackupHistory backupHistory = new()
            {
                Id = SqlRepositoryBase<BackupHistory>.GetGuid(reader, "Id"),
                BackupJobId = SqlRepositoryBase<BackupHistory>.GetGuid(reader, "BackupJobId"),
                BackupFile = SqlRepositoryBase<BackupHistory>.GetString(reader, "BackupFile"),
                SizeBytes = reader.GetInt64(reader.GetOrdinal("SizeBytes")),
                Status = (BackupStatus)SqlRepositoryBase<BackupHistory>.GetInt32(reader, "Status"),
                StartedAt = SqlRepositoryBase<BackupHistory>.GetDateTime(reader, "StartedAt"),
                FinishedAt = SqlRepositoryBase<BackupHistory>.GetDateTimeOrNull(reader, "FinishedAt"),
            };
            SqlRepositoryBase<BackupHistory>.MapAuditFields(reader, backupHistory);
            return backupHistory;
        },
        (command, backupHistory) =>
        {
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
        });
}

public static IRepository<SystemLog> SystemLogs(string connectionString)
{
    return new SqlSimpleRepository<SystemLog>(
        connectionString,
        "SystemLogs",
        "Id, LogLevel, Source, Message, LoggedAt, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.SystemLogs (Id, LogLevel, Source, Message, LoggedAt, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @LogLevel, @Source, @Message, @LoggedAt, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.SystemLogs SET LogLevel = @LogLevel, Source = @Source, Message = @Message, LoggedAt = @LoggedAt, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            SystemLog systemLog = new()
            {
                Id = SqlRepositoryBase<SystemLog>.GetGuid(reader, "Id"),
                LogLevel = (SystemLogLevel)SqlRepositoryBase<SystemLog>.GetInt32(reader, "LogLevel"),
                Source = SqlRepositoryBase<SystemLog>.GetString(reader, "Source"),
                Message = SqlRepositoryBase<SystemLog>.GetString(reader, "Message"),
                LoggedAt = SqlRepositoryBase<SystemLog>.GetDateTime(reader, "LoggedAt"),
            };
            SqlRepositoryBase<SystemLog>.MapAuditFields(reader, systemLog);
            return systemLog;
        },
        (command, systemLog) =>
        {
            command.Parameters.AddWithValue("@Id", systemLog.Id);
            command.Parameters.AddWithValue("@LogLevel", (int)systemLog.LogLevel);
            command.Parameters.AddWithValue("@Source", systemLog.Source);
            command.Parameters.AddWithValue("@Message", systemLog.Message);
            command.Parameters.AddWithValue("@LoggedAt", systemLog.LoggedAt);
            command.Parameters.AddWithValue("@CreatedAt", systemLog.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)systemLog.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", systemLog.IsDeleted);
        });
}

public static IRepository<PerformanceMetric> PerformanceMetrics(string connectionString)
{
    return new SqlSimpleRepository<PerformanceMetric>(
        connectionString,
        "PerformanceMetrics",
        "Id, OperationName, DurationMs, ExecutedAt, WasSlow, CreatedAt, UpdatedAt, IsDeleted",
        "INSERT INTO dbo.PerformanceMetrics (Id, OperationName, DurationMs, ExecutedAt, WasSlow, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @OperationName, @DurationMs, @ExecutedAt, @WasSlow, @CreatedAt, @UpdatedAt, @IsDeleted)",
        "UPDATE dbo.PerformanceMetrics SET OperationName = @OperationName, DurationMs = @DurationMs, ExecutedAt = @ExecutedAt, WasSlow = @WasSlow, UpdatedAt = @UpdatedAt WHERE Id = @Id",
        reader =>
        {
            PerformanceMetric performanceMetric = new()
            {
                Id = SqlRepositoryBase<PerformanceMetric>.GetGuid(reader, "Id"),
                OperationName = SqlRepositoryBase<PerformanceMetric>.GetString(reader, "OperationName"),
                DurationMs = reader.GetInt64(reader.GetOrdinal("DurationMs")),
                ExecutedAt = SqlRepositoryBase<PerformanceMetric>.GetDateTime(reader, "ExecutedAt"),
                WasSlow = SqlRepositoryBase<PerformanceMetric>.GetBoolean(reader, "WasSlow"),
            };
            SqlRepositoryBase<PerformanceMetric>.MapAuditFields(reader, performanceMetric);
            return performanceMetric;
        },
        (command, performanceMetric) =>
        {
            command.Parameters.AddWithValue("@Id", performanceMetric.Id);
            command.Parameters.AddWithValue("@OperationName", performanceMetric.OperationName);
            command.Parameters.AddWithValue("@DurationMs", performanceMetric.DurationMs);
            command.Parameters.AddWithValue("@ExecutedAt", performanceMetric.ExecutedAt);
            command.Parameters.AddWithValue("@WasSlow", performanceMetric.WasSlow);
            command.Parameters.AddWithValue("@CreatedAt", performanceMetric.CreatedAt);
            command.Parameters.AddWithValue("@UpdatedAt", (object?)performanceMetric.UpdatedAt ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsDeleted", performanceMetric.IsDeleted);
        });
}


}

public sealed class SqlUnitOfWork : IUnitOfWork
{
    private bool _disposed;

    public IRepository<Branch> Branches { get; }
    public IRepository<Employee> Employees { get; }
    public ICustomerRepository Customers { get; }
    public IAccountRepository Accounts { get; }
    public IRepository<Transaction> Transactions { get; }
    public IRepository<Transfer> Transfers { get; }
    public IRepository<Card> Cards { get; }
    public IRepository<Loan> Loans { get; }
    public IRepository<LoanPayment> LoanPayments { get; }
    public IRepository<TermDeposit> TermDeposits { get; }
    public IRepository<Beneficiary> Beneficiaries { get; }
    public IRepository<StandingOrder> StandingOrders { get; }
    public IRepository<Cheque> Cheques { get; }
    public IRepository<Fee> Fees { get; }
    public IRepository<AppUser> AppUsers { get; }
    public IRepository<CustomerDocument> CustomerDocuments { get; }
    public IRepository<InterestAccrual> InterestAccruals { get; }
    public IRepository<ExchangeRate> ExchangeRates { get; }
    public IRepository<ATM> ATMs { get; }
    public IRepository<ATMTransaction> ATMTransactions { get; }
    public IRepository<CustomerComplaint> CustomerComplaints { get; }
    public IRepository<ServiceRequest> ServiceRequests { get; }
    public IRepository<VaultTransaction> VaultTransactions { get; }
    public IRepository<StaffLeave> StaffLeaves { get; }
    public IRepository<Payroll> Payrolls { get; }
    public IRepository<AuditLog> AuditLogs { get; }
    public IRepository<Notification> Notifications { get; }
    public IRepository<Message> Messages { get; }
    public IRepository<LoanCollateral> LoanCollaterals { get; }
    public IRepository<CreditScore> CreditScores { get; }
    public IRepository<JointAccount> JointAccounts { get; }
    public IRepository<ScheduledPayment> ScheduledPayments { get; }
    public IRepository<InternationalTransfer> InternationalTransfers { get; }
    public IRepository<ForeignExchangeTransaction> ForeignExchangeTransactions { get; }
    public IRepository<BankGuarantee> BankGuarantees { get; }
    public IRepository<SafeDepositBox> SafeDepositBoxes { get; }
    public IRepository<DebitAuthorization> DebitAuthorizations { get; }
    public IRepository<KYCReview> KYCReviews { get; }
    public IRepository<LoanRestructure> LoanRestructures { get; }
    public IRepository<CardDispute> CardDisputes { get; }
    public IRepository<InterestRateTier> InterestRateTiers { get; }
    public IRepository<BranchCashLimit> BranchCashLimits { get; }
    public IRepository<CustomerSegment> CustomerSegments { get; }
    public IRepository<CustomerSegmentAssignment> CustomerSegmentAssignments { get; }
    public IRepository<AccountStatement> AccountStatements { get; }
    public IRepository<DirectDebit> DirectDebits { get; }
    public IRepository<OverdraftFacility> OverdraftFacilities { get; }
    public IRepository<LoanApplication> LoanApplications { get; }
    public IRepository<CardTransaction> CardTransactions { get; }
    public IRepository<WireTransfer> WireTransfers { get; }
    public IRepository<MobileBankingSession> MobileBankingSessions { get; }
    public IRepository<AccountFreeze> AccountFreezes { get; }
    public IRepository<FraudAlert> FraudAlerts { get; }
    public IRepository<InterestRateChange> InterestRateChanges { get; }
    public IRepository<BranchTarget> BranchTargets { get; }
    public IRepository<CustomerNote> CustomerNotes { get; }
    public IRepository<DocumentVerification> DocumentVerifications { get; }
    public IRepository<SmsLog> SmsLogs { get; }
    public IRepository<ChequeBook> ChequeBooks { get; }
    public IRepository<TermDepositRateTier> TermDepositRateTiers { get; }
    public IRepository<SalaryDeductionSchedule> SalaryDeductionSchedules { get; }
    public IRepository<Mortgage> Mortgages { get; }
    public IRepository<MortgagePayment> MortgagePayments { get; }
    public IRepository<CreditCard> CreditCards { get; }
    public IRepository<CreditCardTransaction> CreditCardTransactions { get; }
    public IRepository<RewardPoint> RewardPoints { get; }
    public IRepository<JointAccountPermission> JointAccountPermissions { get; }
    public IRepository<MinorAccount> MinorAccounts { get; }
    public IRepository<GuardianConsent> GuardianConsents { get; }
    public IRepository<ConditionalScheduledPayment> ConditionalScheduledPayments { get; }
    public IRepository<InvestmentFund> InvestmentFunds { get; }
    public IRepository<FundHolding> FundHoldings { get; }
    public IRepository<FundTransaction> FundTransactions { get; }
    public IRepository<InsurancePolicy> InsurancePolicies { get; }
    public IRepository<InsurancePremium> InsurancePremiums { get; }
    public IInsuranceClaimRepository InsuranceClaims { get; }
    public IRepository<InstantPayment> InstantPayments { get; }
    public IRepository<PaymentLink> PaymentLinks { get; }
    public IRepository<MerchantDebitMandate> MerchantDebitMandates { get; }
    public IRepository<BulkPayrollBatch> BulkPayrollBatches { get; }
    public IRepository<BulkPayrollItem> BulkPayrollItems { get; }
    public IRepository<TransferTrackingEvent> TransferTrackingEvents { get; }
    public IRepository<EWallet> EWallets { get; }
    public IRepository<EWalletTransaction> EWalletTransactions { get; }
    public IRepository<CardlessWithdrawal> CardlessWithdrawals { get; }
    public IRepository<OtpCode> OtpCodes { get; }
    public IRepository<TrustedDevice> TrustedDevices { get; }
    public IRepository<FraudRule> FraudRules { get; }
    public IRepository<FraudRuleEvaluation> FraudRuleEvaluations { get; }
    public IRepository<AmlAlert> AmlAlerts { get; }
    public IRepository<AmlReport> AmlReports { get; }
    public IRepository<RiskProfile> RiskProfiles { get; }
    public IRepository<LoginAlert> LoginAlerts { get; }
    public IRepository<NotificationPreference> NotificationPreferences { get; }
    public IRepository<SupportTicket> SupportTickets { get; }
    public IRepository<SupportTicketMessage> SupportTicketMessages { get; }
    public IRepository<SmartAlert> SmartAlerts { get; }
    public IRepository<FinancialStatement> FinancialStatements { get; }
    public IRepository<CustomerAnalytics> CustomerAnalytics { get; }
    public IRepository<LiquidityForecast> LiquidityForecasts { get; }
    public IRepository<RegulatoryReport> RegulatoryReports { get; }
    public IRepository<Permission> Permissions { get; }
    public IRepository<RolePermission> RolePermissions { get; }
    public IRepository<ApprovalWorkflow> ApprovalWorkflows { get; }
    public IRepository<ApprovalRequest> ApprovalRequests { get; }
    public IRepository<BranchShift> BranchShifts { get; }
    public IRepository<BranchCashForecast> BranchCashForecasts { get; }
    public IRepository<ComplaintEscalation> ComplaintEscalations { get; }
    public IRepository<DocumentExpiryAlert> DocumentExpiryAlerts { get; }
    public IRepository<EmployeePerformanceReview> EmployeePerformanceReviews { get; }
    public IRepository<BackupJob> BackupJobs { get; }
    public IRepository<BackupHistory> BackupHistory { get; }
    public IRepository<SystemLog> SystemLogs { get; }
    public IRepository<PerformanceMetric> PerformanceMetrics { get; }
    public IRepository<TaxDeduction> TaxDeductions { get; }

















    public SqlUnitOfWork(string connectionString)
    {
        Branches = SqlRepositoryFactory.Branches(connectionString);
        Employees = SqlRepositoryFactory.Employees(connectionString);
        Customers = new SqlCustomerRepository(connectionString);
        Accounts = new SqlAccountRepository(connectionString);
        Transactions = SqlRepositoryFactory.Transactions(connectionString);
        Transfers = SqlRepositoryFactory.Transfers(connectionString);
        Cards = SqlRepositoryFactory.Cards(connectionString);
        Loans = SqlRepositoryFactory.Loans(connectionString);
        LoanPayments = SqlRepositoryFactory.LoanPayments(connectionString);
        TermDeposits = SqlRepositoryFactory.TermDeposits(connectionString);
        Beneficiaries = SqlRepositoryFactory.Beneficiaries(connectionString);
        StandingOrders = SqlRepositoryFactory.StandingOrders(connectionString);
        Cheques = SqlRepositoryFactory.Cheques(connectionString);
        Fees = SqlRepositoryFactory.Fees(connectionString);
        AppUsers = SqlRepositoryFactory.AppUsers(connectionString);
        CustomerDocuments = SqlRepositoryFactory.CustomerDocuments(connectionString);
        InterestAccruals = SqlRepositoryFactory.InterestAccruals(connectionString);
        ExchangeRates = SqlRepositoryFactory.ExchangeRates(connectionString);
        ATMs = SqlRepositoryFactory.ATMs(connectionString);
        ATMTransactions = SqlRepositoryFactory.ATMTransactions(connectionString);
        CustomerComplaints = SqlRepositoryFactory.CustomerComplaints(connectionString);
        ServiceRequests = SqlRepositoryFactory.ServiceRequests(connectionString);
        VaultTransactions = SqlRepositoryFactory.VaultTransactions(connectionString);
        StaffLeaves = SqlRepositoryFactory.StaffLeaves(connectionString);
        Payrolls = SqlRepositoryFactory.Payrolls(connectionString);
        AuditLogs = SqlRepositoryFactory.AuditLogs(connectionString);
        Notifications = SqlRepositoryFactory.Notifications(connectionString);
        Messages = SqlRepositoryFactory.Messages(connectionString);
        LoanCollaterals = new SqlLoanCollateralRepository(connectionString);
        CreditScores = new SqlCreditScoreRepository(connectionString);
        JointAccounts = new SqlJointAccountRepository(connectionString);
        ScheduledPayments = new SqlScheduledPaymentRepository(connectionString);
        InternationalTransfers = new SqlInternationalTransferRepository(connectionString);
        ForeignExchangeTransactions = new SqlForeignExchangeTransactionRepository(connectionString);
        BankGuarantees = new SqlBankGuaranteeRepository(connectionString);
        SafeDepositBoxes = new SqlSafeDepositBoxRepository(connectionString);
        DebitAuthorizations = new SqlDebitAuthorizationRepository(connectionString);
        KYCReviews = new SqlKYCReviewRepository(connectionString);
        LoanRestructures = new SqlLoanRestructureRepository(connectionString);
        CardDisputes = new SqlCardDisputeRepository(connectionString);
        InterestRateTiers = new SqlInterestRateTierRepository(connectionString);
        BranchCashLimits = new SqlBranchCashLimitRepository(connectionString);
        CustomerSegments = new SqlCustomerSegmentRepository(connectionString);
        CustomerSegmentAssignments = new SqlCustomerSegmentAssignmentRepository(connectionString);
        AccountStatements = new SqlAccountStatementRepository(connectionString);
        DirectDebits = new SqlDirectDebitRepository(connectionString);
        OverdraftFacilities = new SqlOverdraftFacilityRepository(connectionString);
        LoanApplications = new SqlLoanApplicationRepository(connectionString);
        CardTransactions = new SqlCardTransactionRepository(connectionString);
        WireTransfers = new SqlWireTransferRepository(connectionString);
        MobileBankingSessions = new SqlMobileBankingSessionRepository(connectionString);
        AccountFreezes = new SqlAccountFreezeRepository(connectionString);
        FraudAlerts = new SqlFraudAlertRepository(connectionString);
        InterestRateChanges = new SqlInterestRateChangeRepository(connectionString);
        BranchTargets = new SqlBranchTargetRepository(connectionString);
        CustomerNotes = new SqlCustomerNoteRepository(connectionString);
        DocumentVerifications = new SqlDocumentVerificationRepository(connectionString);
        SmsLogs = new SqlSmsLogRepository(connectionString);
        ChequeBooks = new SqlChequeBookRepository(connectionString);
        TermDepositRateTiers = SqlRepositoryFactory.TermDepositRateTiers(connectionString);
        SalaryDeductionSchedules = SqlRepositoryFactory.SalaryDeductionSchedules(connectionString);
        Mortgages = SqlRepositoryFactory.Mortgages(connectionString);
        MortgagePayments = SqlRepositoryFactory.MortgagePayments(connectionString);
        CreditCards = SqlRepositoryFactory.CreditCards(connectionString);
        CreditCardTransactions = SqlRepositoryFactory.CreditCardTransactions(connectionString);
        RewardPoints = SqlRepositoryFactory.RewardPoints(connectionString);
        JointAccountPermissions = SqlRepositoryFactory.JointAccountPermissions(connectionString);
        MinorAccounts = SqlRepositoryFactory.MinorAccounts(connectionString);
        GuardianConsents = SqlRepositoryFactory.GuardianConsents(connectionString);
        ConditionalScheduledPayments = SqlRepositoryFactory.ConditionalScheduledPayments(connectionString);
        InvestmentFunds = SqlRepositoryFactory.InvestmentFunds(connectionString);
        FundHoldings = SqlRepositoryFactory.FundHoldings(connectionString);
        FundTransactions = SqlRepositoryFactory.FundTransactions(connectionString);
        InsurancePolicies = SqlRepositoryFactory.InsurancePolicies(connectionString);
        InsurancePremiums = SqlRepositoryFactory.InsurancePremiums(connectionString);
        InsuranceClaims = SqlRepositoryFactory.InsuranceClaims(connectionString);
        InstantPayments = SqlRepositoryFactory.InstantPayments(connectionString);
        PaymentLinks = SqlRepositoryFactory.PaymentLinks(connectionString);
        MerchantDebitMandates = SqlRepositoryFactory.MerchantDebitMandates(connectionString);
        BulkPayrollBatches = SqlRepositoryFactory.BulkPayrollBatches(connectionString);
        BulkPayrollItems = SqlRepositoryFactory.BulkPayrollItems(connectionString);
        TransferTrackingEvents = SqlRepositoryFactory.TransferTrackingEvents(connectionString);
        EWallets = SqlRepositoryFactory.EWallets(connectionString);
        EWalletTransactions = SqlRepositoryFactory.EWalletTransactions(connectionString);
        CardlessWithdrawals = SqlRepositoryFactory.CardlessWithdrawals(connectionString);
        OtpCodes = SqlRepositoryFactory.OtpCodes(connectionString);
        TrustedDevices = SqlRepositoryFactory.TrustedDevices(connectionString);
        FraudRules = SqlRepositoryFactory.FraudRules(connectionString);
        FraudRuleEvaluations = SqlRepositoryFactory.FraudRuleEvaluations(connectionString);
        AmlAlerts = SqlRepositoryFactory.AmlAlerts(connectionString);
        AmlReports = SqlRepositoryFactory.AmlReports(connectionString);
        RiskProfiles = SqlRepositoryFactory.RiskProfiles(connectionString);
        LoginAlerts = SqlRepositoryFactory.LoginAlerts(connectionString);
        NotificationPreferences = SqlRepositoryFactory.NotificationPreferences(connectionString);
        SupportTickets = SqlRepositoryFactory.SupportTickets(connectionString);
        SupportTicketMessages = SqlRepositoryFactory.SupportTicketMessages(connectionString);
        SmartAlerts = SqlRepositoryFactory.SmartAlerts(connectionString);
        FinancialStatements = SqlRepositoryFactory.FinancialStatements(connectionString);
        CustomerAnalytics = SqlRepositoryFactory.CustomerAnalytics(connectionString);
        LiquidityForecasts = SqlRepositoryFactory.LiquidityForecasts(connectionString);
        RegulatoryReports = SqlRepositoryFactory.RegulatoryReports(connectionString);
        Permissions = SqlRepositoryFactory.Permissions(connectionString);
        RolePermissions = SqlRepositoryFactory.RolePermissions(connectionString);
        ApprovalWorkflows = SqlRepositoryFactory.ApprovalWorkflows(connectionString);
        ApprovalRequests = SqlRepositoryFactory.ApprovalRequests(connectionString);
        BranchShifts = SqlRepositoryFactory.BranchShifts(connectionString);
        BranchCashForecasts = SqlRepositoryFactory.BranchCashForecasts(connectionString);
        ComplaintEscalations = SqlRepositoryFactory.ComplaintEscalations(connectionString);
        DocumentExpiryAlerts = SqlRepositoryFactory.DocumentExpiryAlerts(connectionString);
        EmployeePerformanceReviews = SqlRepositoryFactory.EmployeePerformanceReviews(connectionString);
        BackupJobs = SqlRepositoryFactory.BackupJobs(connectionString);
        BackupHistory = SqlRepositoryFactory.BackupHistory(connectionString);
        SystemLogs = SqlRepositoryFactory.SystemLogs(connectionString);
        PerformanceMetrics = SqlRepositoryFactory.PerformanceMetrics(connectionString);
        TaxDeductions = new SqlTaxDeductionRepository(connectionString);
















    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(0);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}


public sealed class SqlAccountStatementRepository : SqlRepositoryBase<AccountStatement>
{
    public SqlAccountStatementRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "AccountStatements";
    protected override string SelectColumns => "Id, AccountId, StatementMonth, OpeningBalance, ClosingBalance, TotalCredits, TotalDebits, TransactionCount, GeneratedDate, Status, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.AccountStatements (Id, AccountId, StatementMonth, OpeningBalance, ClosingBalance, TotalCredits, TotalDebits, TransactionCount, GeneratedDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @StatementMonth, @OpeningBalance, @ClosingBalance, @TotalCredits, @TotalDebits, @TransactionCount, @GeneratedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.AccountStatements SET AccountId = @AccountId, StatementMonth = @StatementMonth, OpeningBalance = @OpeningBalance, ClosingBalance = @ClosingBalance, TotalCredits = @TotalCredits, TotalDebits = @TotalDebits, TransactionCount = @TransactionCount, GeneratedDate = @GeneratedDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override AccountStatement Map(SqlDataReader reader)
    {
        AccountStatement accountStatement = new()
        {
            Id = GetGuid(reader, "Id"),
            AccountId = GetGuid(reader, "AccountId"),
            StatementMonth = GetDateTime(reader, "StatementMonth"),
            OpeningBalance = GetDecimal(reader, "OpeningBalance"),
            ClosingBalance = GetDecimal(reader, "ClosingBalance"),
            TotalCredits = GetDecimal(reader, "TotalCredits"),
            TotalDebits = GetDecimal(reader, "TotalDebits"),
            TransactionCount = GetInt32(reader, "TransactionCount"),
            GeneratedDate = GetDateTime(reader, "GeneratedDate"),
            Status = (AccountStatementStatus)GetInt32(reader, "Status"),
        };
        MapAuditFields(reader, accountStatement);
        return accountStatement;
    }

    protected override void AddParameters(SqlCommand command, AccountStatement accountStatement)
    {
        command.Parameters.AddWithValue("@Id", accountStatement.Id);
        command.Parameters.AddWithValue("@AccountId", accountStatement.AccountId);
        command.Parameters.AddWithValue("@StatementMonth", accountStatement.StatementMonth);
        command.Parameters.AddWithValue("@OpeningBalance", accountStatement.OpeningBalance);
        command.Parameters.AddWithValue("@ClosingBalance", accountStatement.ClosingBalance);
        command.Parameters.AddWithValue("@TotalCredits", accountStatement.TotalCredits);
        command.Parameters.AddWithValue("@TotalDebits", accountStatement.TotalDebits);
        command.Parameters.AddWithValue("@TransactionCount", accountStatement.TransactionCount);
        command.Parameters.AddWithValue("@GeneratedDate", accountStatement.GeneratedDate);
        command.Parameters.AddWithValue("@Status", (int)accountStatement.Status);
        command.Parameters.AddWithValue("@CreatedAt", accountStatement.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)accountStatement.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", accountStatement.IsDeleted);
    }
}

public sealed class SqlDirectDebitRepository : SqlRepositoryBase<DirectDebit>
{
    public SqlDirectDebitRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "DirectDebits";
    protected override string SelectColumns => "Id, AccountId, CustomerId, PayeeName, Amount, Frequency, NextDebitDate, Status, CreatedDate, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.DirectDebits (Id, AccountId, CustomerId, PayeeName, Amount, Frequency, NextDebitDate, Status, CreatedDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @CustomerId, @PayeeName, @Amount, @Frequency, @NextDebitDate, @Status, @CreatedDate, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.DirectDebits SET AccountId = @AccountId, CustomerId = @CustomerId, PayeeName = @PayeeName, Amount = @Amount, Frequency = @Frequency, NextDebitDate = @NextDebitDate, Status = @Status, CreatedDate = @CreatedDate, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override DirectDebit Map(SqlDataReader reader)
    {
        DirectDebit directDebit = new()
        {
            Id = GetGuid(reader, "Id"),
            AccountId = GetGuid(reader, "AccountId"),
            CustomerId = GetGuid(reader, "CustomerId"),
            PayeeName = GetString(reader, "PayeeName"),
            Amount = new Money(GetDecimal(reader, "Amount"), "EGP"),
            Frequency = (DirectDebitFrequency)GetInt32(reader, "Frequency"),
            NextDebitDate = GetDateTime(reader, "NextDebitDate"),
            Status = (DirectDebitStatus)GetInt32(reader, "Status"),
            CreatedDate = GetDateTime(reader, "CreatedDate"),
        };
        MapAuditFields(reader, directDebit);
        return directDebit;
    }

    protected override void AddParameters(SqlCommand command, DirectDebit directDebit)
    {
        command.Parameters.AddWithValue("@Id", directDebit.Id);
        command.Parameters.AddWithValue("@AccountId", directDebit.AccountId);
        command.Parameters.AddWithValue("@CustomerId", directDebit.CustomerId);
        command.Parameters.AddWithValue("@PayeeName", directDebit.PayeeName);
        command.Parameters.AddWithValue("@Amount", directDebit.Amount.Amount);
        command.Parameters.AddWithValue("@Frequency", (int)directDebit.Frequency);
        command.Parameters.AddWithValue("@NextDebitDate", directDebit.NextDebitDate);
        command.Parameters.AddWithValue("@Status", (int)directDebit.Status);
        command.Parameters.AddWithValue("@CreatedDate", directDebit.CreatedDate);
        command.Parameters.AddWithValue("@CreatedAt", directDebit.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)directDebit.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", directDebit.IsDeleted);
    }
}

public sealed class SqlOverdraftFacilityRepository : SqlRepositoryBase<OverdraftFacility>
{
    public SqlOverdraftFacilityRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "OverdraftFacilities";
    protected override string SelectColumns => "Id, AccountId, LimitAmount, InterestRate, StartDate, ExpiryDate, Status, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.OverdraftFacilities (Id, AccountId, LimitAmount, InterestRate, StartDate, ExpiryDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @LimitAmount, @InterestRate, @StartDate, @ExpiryDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.OverdraftFacilities SET AccountId = @AccountId, LimitAmount = @LimitAmount, InterestRate = @InterestRate, StartDate = @StartDate, ExpiryDate = @ExpiryDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override OverdraftFacility Map(SqlDataReader reader)
    {
        OverdraftFacility overdraftFacility = new()
        {
            Id = GetGuid(reader, "Id"),
            AccountId = GetGuid(reader, "AccountId"),
            LimitAmount = GetDecimal(reader, "LimitAmount"),
            InterestRate = GetDecimal(reader, "InterestRate"),
            StartDate = GetDateTime(reader, "StartDate"),
            ExpiryDate = GetDateTime(reader, "ExpiryDate"),
            Status = (OverdraftFacilityStatus)GetInt32(reader, "Status"),
        };
        MapAuditFields(reader, overdraftFacility);
        return overdraftFacility;
    }

    protected override void AddParameters(SqlCommand command, OverdraftFacility overdraftFacility)
    {
        command.Parameters.AddWithValue("@Id", overdraftFacility.Id);
        command.Parameters.AddWithValue("@AccountId", overdraftFacility.AccountId);
        command.Parameters.AddWithValue("@LimitAmount", overdraftFacility.LimitAmount);
        command.Parameters.AddWithValue("@InterestRate", overdraftFacility.InterestRate);
        command.Parameters.AddWithValue("@StartDate", overdraftFacility.StartDate);
        command.Parameters.AddWithValue("@ExpiryDate", overdraftFacility.ExpiryDate);
        command.Parameters.AddWithValue("@Status", (int)overdraftFacility.Status);
        command.Parameters.AddWithValue("@CreatedAt", overdraftFacility.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)overdraftFacility.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", overdraftFacility.IsDeleted);
    }
}

public sealed class SqlLoanApplicationRepository : SqlRepositoryBase<LoanApplication>
{
    public SqlLoanApplicationRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "LoanApplications";
    protected override string SelectColumns => "Id, CustomerId, LoanType, RequestedAmount, TermMonths, InterestRate, MonthlyIncome, Status, AppliedDate, DecisionDate, ReviewedBy, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.LoanApplications (Id, CustomerId, LoanType, RequestedAmount, TermMonths, InterestRate, MonthlyIncome, Status, AppliedDate, DecisionDate, ReviewedBy, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @LoanType, @RequestedAmount, @TermMonths, @InterestRate, @MonthlyIncome, @Status, @AppliedDate, @DecisionDate, @ReviewedBy, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.LoanApplications SET CustomerId = @CustomerId, LoanType = @LoanType, RequestedAmount = @RequestedAmount, TermMonths = @TermMonths, InterestRate = @InterestRate, MonthlyIncome = @MonthlyIncome, Status = @Status, AppliedDate = @AppliedDate, DecisionDate = @DecisionDate, ReviewedBy = @ReviewedBy, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override LoanApplication Map(SqlDataReader reader)
    {
        LoanApplication loanApplication = new()
        {
            Id = GetGuid(reader, "Id"),
            CustomerId = GetGuid(reader, "CustomerId"),
            LoanType = (LoanType)GetInt32(reader, "LoanType"),
            RequestedAmount = GetDecimal(reader, "RequestedAmount"),
            TermMonths = GetInt32(reader, "TermMonths"),
            InterestRate = GetDecimal(reader, "InterestRate"),
            MonthlyIncome = GetDecimal(reader, "MonthlyIncome"),
            Status = (LoanApplicationStatus)GetInt32(reader, "Status"),
            AppliedDate = GetDateTime(reader, "AppliedDate"),
            DecisionDate = GetDateTimeOrNull(reader, "DecisionDate"),
            ReviewedBy = GetGuidOrNull(reader, "ReviewedBy"),
        };
        MapAuditFields(reader, loanApplication);
        return loanApplication;
    }

    protected override void AddParameters(SqlCommand command, LoanApplication loanApplication)
    {
        command.Parameters.AddWithValue("@Id", loanApplication.Id);
        command.Parameters.AddWithValue("@CustomerId", loanApplication.CustomerId);
        command.Parameters.AddWithValue("@LoanType", (int)loanApplication.LoanType);
        command.Parameters.AddWithValue("@RequestedAmount", loanApplication.RequestedAmount);
        command.Parameters.AddWithValue("@TermMonths", loanApplication.TermMonths);
        command.Parameters.AddWithValue("@InterestRate", loanApplication.InterestRate);
        command.Parameters.AddWithValue("@MonthlyIncome", loanApplication.MonthlyIncome);
        command.Parameters.AddWithValue("@Status", (int)loanApplication.Status);
        command.Parameters.AddWithValue("@AppliedDate", loanApplication.AppliedDate);
        command.Parameters.AddWithValue("@DecisionDate", (object?)loanApplication.DecisionDate ?? DBNull.Value);
        command.Parameters.AddWithValue("@ReviewedBy", (object?)loanApplication.ReviewedBy ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", loanApplication.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)loanApplication.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", loanApplication.IsDeleted);
    }
}

public sealed class SqlCardTransactionRepository : SqlRepositoryBase<CardTransaction>
{
    public SqlCardTransactionRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "CardTransactions";
    protected override string SelectColumns => "Id, CardId, MerchantName, Amount, Currency, TransactionDate, Status, Category, RefundedDate, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.CardTransactions (Id, CardId, MerchantName, Amount, Currency, TransactionDate, Status, Category, RefundedDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CardId, @MerchantName, @Amount, @Currency, @TransactionDate, @Status, @Category, @RefundedDate, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.CardTransactions SET CardId = @CardId, MerchantName = @MerchantName, Amount = @Amount, Currency = @Currency, TransactionDate = @TransactionDate, Status = @Status, Category = @Category, RefundedDate = @RefundedDate, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override CardTransaction Map(SqlDataReader reader)
    {
        CardTransaction cardTransaction = new()
        {
            Id = GetGuid(reader, "Id"),
            CardId = GetGuid(reader, "CardId"),
            MerchantName = GetString(reader, "MerchantName"),
            Amount = GetDecimal(reader, "Amount"),
            Currency = GetString(reader, "Currency"),
            TransactionDate = GetDateTime(reader, "TransactionDate"),
            Status = (CardTransactionStatus)GetInt32(reader, "Status"),
            Category = GetString(reader, "Category"),
            RefundedDate = GetDateTimeOrNull(reader, "RefundedDate"),
        };
        MapAuditFields(reader, cardTransaction);
        return cardTransaction;
    }

    protected override void AddParameters(SqlCommand command, CardTransaction cardTransaction)
    {
        command.Parameters.AddWithValue("@Id", cardTransaction.Id);
        command.Parameters.AddWithValue("@CardId", cardTransaction.CardId);
        command.Parameters.AddWithValue("@MerchantName", cardTransaction.MerchantName);
        command.Parameters.AddWithValue("@Amount", cardTransaction.Amount);
        command.Parameters.AddWithValue("@Currency", cardTransaction.Currency);
        command.Parameters.AddWithValue("@TransactionDate", cardTransaction.TransactionDate);
        command.Parameters.AddWithValue("@Status", (int)cardTransaction.Status);
        command.Parameters.AddWithValue("@Category", cardTransaction.Category);
        command.Parameters.AddWithValue("@RefundedDate", (object?)cardTransaction.RefundedDate ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", cardTransaction.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)cardTransaction.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", cardTransaction.IsDeleted);
    }
}

public sealed class SqlWireTransferRepository : SqlRepositoryBase<WireTransfer>
{
    public SqlWireTransferRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "WireTransfers";
    protected override string SelectColumns => "Id, FromAccountId, ToAccountId, Amount, Fee, Reference, Status, TransferDate, ValueDate, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.WireTransfers (Id, FromAccountId, ToAccountId, Amount, Fee, Reference, Status, TransferDate, ValueDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @FromAccountId, @ToAccountId, @Amount, @Fee, @Reference, @Status, @TransferDate, @ValueDate, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.WireTransfers SET FromAccountId = @FromAccountId, ToAccountId = @ToAccountId, Amount = @Amount, Fee = @Fee, Reference = @Reference, Status = @Status, TransferDate = @TransferDate, ValueDate = @ValueDate, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override WireTransfer Map(SqlDataReader reader)
    {
        WireTransfer wireTransfer = new()
        {
            Id = GetGuid(reader, "Id"),
            FromAccountId = GetGuid(reader, "FromAccountId"),
            ToAccountId = GetGuid(reader, "ToAccountId"),
            Amount = new Money(GetDecimal(reader, "Amount"), "EGP"),
            Fee = GetDecimal(reader, "Fee"),
            Reference = GetString(reader, "Reference"),
            Status = (WireTransferStatus)GetInt32(reader, "Status"),
            TransferDate = GetDateTime(reader, "TransferDate"),
            ValueDate = GetDateTime(reader, "ValueDate"),
        };
        MapAuditFields(reader, wireTransfer);
        return wireTransfer;
    }

    protected override void AddParameters(SqlCommand command, WireTransfer wireTransfer)
    {
        command.Parameters.AddWithValue("@Id", wireTransfer.Id);
        command.Parameters.AddWithValue("@FromAccountId", wireTransfer.FromAccountId);
        command.Parameters.AddWithValue("@ToAccountId", wireTransfer.ToAccountId);
        command.Parameters.AddWithValue("@Amount", wireTransfer.Amount.Amount);
        command.Parameters.AddWithValue("@Fee", wireTransfer.Fee);
        command.Parameters.AddWithValue("@Reference", wireTransfer.Reference);
        command.Parameters.AddWithValue("@Status", (int)wireTransfer.Status);
        command.Parameters.AddWithValue("@TransferDate", wireTransfer.TransferDate);
        command.Parameters.AddWithValue("@ValueDate", wireTransfer.ValueDate);
        command.Parameters.AddWithValue("@CreatedAt", wireTransfer.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)wireTransfer.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", wireTransfer.IsDeleted);
    }
}

public sealed class SqlMobileBankingSessionRepository : SqlRepositoryBase<MobileBankingSession>
{
    public SqlMobileBankingSessionRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "MobileBankingSessions";
    protected override string SelectColumns => "Id, CustomerId, DeviceId, DeviceModel, IpAddress, LoginDate, LogoutDate, Status, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.MobileBankingSessions (Id, CustomerId, DeviceId, DeviceModel, IpAddress, LoginDate, LogoutDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @DeviceId, @DeviceModel, @IpAddress, @LoginDate, @LogoutDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.MobileBankingSessions SET CustomerId = @CustomerId, DeviceId = @DeviceId, DeviceModel = @DeviceModel, IpAddress = @IpAddress, LoginDate = @LoginDate, LogoutDate = @LogoutDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override MobileBankingSession Map(SqlDataReader reader)
    {
        MobileBankingSession mobileBankingSession = new()
        {
            Id = GetGuid(reader, "Id"),
            CustomerId = GetGuid(reader, "CustomerId"),
            DeviceId = GetString(reader, "DeviceId"),
            DeviceModel = GetString(reader, "DeviceModel"),
            IpAddress = GetString(reader, "IpAddress"),
            LoginDate = GetDateTime(reader, "LoginDate"),
            LogoutDate = GetDateTimeOrNull(reader, "LogoutDate"),
            Status = (MobileSessionStatus)GetInt32(reader, "Status"),
        };
        MapAuditFields(reader, mobileBankingSession);
        return mobileBankingSession;
    }

    protected override void AddParameters(SqlCommand command, MobileBankingSession mobileBankingSession)
    {
        command.Parameters.AddWithValue("@Id", mobileBankingSession.Id);
        command.Parameters.AddWithValue("@CustomerId", mobileBankingSession.CustomerId);
        command.Parameters.AddWithValue("@DeviceId", mobileBankingSession.DeviceId);
        command.Parameters.AddWithValue("@DeviceModel", mobileBankingSession.DeviceModel);
        command.Parameters.AddWithValue("@IpAddress", mobileBankingSession.IpAddress);
        command.Parameters.AddWithValue("@LoginDate", mobileBankingSession.LoginDate);
        command.Parameters.AddWithValue("@LogoutDate", (object?)mobileBankingSession.LogoutDate ?? DBNull.Value);
        command.Parameters.AddWithValue("@Status", (int)mobileBankingSession.Status);
        command.Parameters.AddWithValue("@CreatedAt", mobileBankingSession.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)mobileBankingSession.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", mobileBankingSession.IsDeleted);
    }
}

public sealed class SqlAccountFreezeRepository : SqlRepositoryBase<AccountFreeze>
{
    public SqlAccountFreezeRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "AccountFreezes";
    protected override string SelectColumns => "Id, AccountId, Reason, FrozenBy, FrozenDate, ReleasedDate, Status, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.AccountFreezes (Id, AccountId, Reason, FrozenBy, FrozenDate, ReleasedDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @Reason, @FrozenBy, @FrozenDate, @ReleasedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.AccountFreezes SET AccountId = @AccountId, Reason = @Reason, FrozenBy = @FrozenBy, FrozenDate = @FrozenDate, ReleasedDate = @ReleasedDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override AccountFreeze Map(SqlDataReader reader)
    {
        AccountFreeze accountFreeze = new()
        {
            Id = GetGuid(reader, "Id"),
            AccountId = GetGuid(reader, "AccountId"),
            Reason = GetString(reader, "Reason"),
            FrozenBy = GetGuid(reader, "FrozenBy"),
            FrozenDate = GetDateTime(reader, "FrozenDate"),
            ReleasedDate = GetDateTimeOrNull(reader, "ReleasedDate"),
            Status = (AccountFreezeStatus)GetInt32(reader, "Status"),
        };
        MapAuditFields(reader, accountFreeze);
        return accountFreeze;
    }

    protected override void AddParameters(SqlCommand command, AccountFreeze accountFreeze)
    {
        command.Parameters.AddWithValue("@Id", accountFreeze.Id);
        command.Parameters.AddWithValue("@AccountId", accountFreeze.AccountId);
        command.Parameters.AddWithValue("@Reason", accountFreeze.Reason);
        command.Parameters.AddWithValue("@FrozenBy", accountFreeze.FrozenBy);
        command.Parameters.AddWithValue("@FrozenDate", accountFreeze.FrozenDate);
        command.Parameters.AddWithValue("@ReleasedDate", (object?)accountFreeze.ReleasedDate ?? DBNull.Value);
        command.Parameters.AddWithValue("@Status", (int)accountFreeze.Status);
        command.Parameters.AddWithValue("@CreatedAt", accountFreeze.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)accountFreeze.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", accountFreeze.IsDeleted);
    }
}

public sealed class SqlFraudAlertRepository : SqlRepositoryBase<FraudAlert>
{
    public SqlFraudAlertRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "FraudAlerts";
    protected override string SelectColumns => "Id, AccountId, AlertType, RiskScore, Description, Status, CreatedDate, ResolvedDate, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.FraudAlerts (Id, AccountId, AlertType, RiskScore, Description, Status, CreatedDate, ResolvedDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @AlertType, @RiskScore, @Description, @Status, @CreatedDate, @ResolvedDate, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.FraudAlerts SET AccountId = @AccountId, AlertType = @AlertType, RiskScore = @RiskScore, Description = @Description, Status = @Status, CreatedDate = @CreatedDate, ResolvedDate = @ResolvedDate, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override FraudAlert Map(SqlDataReader reader)
    {
        FraudAlert fraudAlert = new()
        {
            Id = GetGuid(reader, "Id"),
            AccountId = GetGuid(reader, "AccountId"),
            AlertType = (FraudAlertType)GetInt32(reader, "AlertType"),
            RiskScore = GetInt32(reader, "RiskScore"),
            Description = GetString(reader, "Description"),
            Status = (FraudAlertStatus)GetInt32(reader, "Status"),
            CreatedDate = GetDateTime(reader, "CreatedDate"),
            ResolvedDate = GetDateTimeOrNull(reader, "ResolvedDate"),
        };
        MapAuditFields(reader, fraudAlert);
        return fraudAlert;
    }

    protected override void AddParameters(SqlCommand command, FraudAlert fraudAlert)
    {
        command.Parameters.AddWithValue("@Id", fraudAlert.Id);
        command.Parameters.AddWithValue("@AccountId", fraudAlert.AccountId);
        command.Parameters.AddWithValue("@AlertType", (int)fraudAlert.AlertType);
        command.Parameters.AddWithValue("@RiskScore", fraudAlert.RiskScore);
        command.Parameters.AddWithValue("@Description", fraudAlert.Description);
        command.Parameters.AddWithValue("@Status", (int)fraudAlert.Status);
        command.Parameters.AddWithValue("@CreatedDate", fraudAlert.CreatedDate);
        command.Parameters.AddWithValue("@ResolvedDate", (object?)fraudAlert.ResolvedDate ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", fraudAlert.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)fraudAlert.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", fraudAlert.IsDeleted);
    }
}

public sealed class SqlInterestRateChangeRepository : SqlRepositoryBase<InterestRateChange>
{
    public SqlInterestRateChangeRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "InterestRateChanges";
    protected override string SelectColumns => "Id, RateType, OldRate, NewRate, EffectiveDate, ChangedBy, Reason, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.InterestRateChanges (Id, RateType, OldRate, NewRate, EffectiveDate, ChangedBy, Reason, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @RateType, @OldRate, @NewRate, @EffectiveDate, @ChangedBy, @Reason, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.InterestRateChanges SET RateType = @RateType, OldRate = @OldRate, NewRate = @NewRate, EffectiveDate = @EffectiveDate, ChangedBy = @ChangedBy, Reason = @Reason, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override InterestRateChange Map(SqlDataReader reader)
    {
        InterestRateChange interestRateChange = new()
        {
            Id = GetGuid(reader, "Id"),
            RateType = (InterestRateChangeType)GetInt32(reader, "RateType"),
            OldRate = GetDecimal(reader, "OldRate"),
            NewRate = GetDecimal(reader, "NewRate"),
            EffectiveDate = GetDateTime(reader, "EffectiveDate"),
            ChangedBy = GetGuid(reader, "ChangedBy"),
            Reason = GetString(reader, "Reason"),
        };
        MapAuditFields(reader, interestRateChange);
        return interestRateChange;
    }

    protected override void AddParameters(SqlCommand command, InterestRateChange interestRateChange)
    {
        command.Parameters.AddWithValue("@Id", interestRateChange.Id);
        command.Parameters.AddWithValue("@RateType", (int)interestRateChange.RateType);
        command.Parameters.AddWithValue("@OldRate", interestRateChange.OldRate);
        command.Parameters.AddWithValue("@NewRate", interestRateChange.NewRate);
        command.Parameters.AddWithValue("@EffectiveDate", interestRateChange.EffectiveDate);
        command.Parameters.AddWithValue("@ChangedBy", interestRateChange.ChangedBy);
        command.Parameters.AddWithValue("@Reason", interestRateChange.Reason);
        command.Parameters.AddWithValue("@CreatedAt", interestRateChange.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)interestRateChange.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", interestRateChange.IsDeleted);
    }
}

public sealed class SqlBranchTargetRepository : SqlRepositoryBase<BranchTarget>
{
    public SqlBranchTargetRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "BranchTargets";
    protected override string SelectColumns => "Id, BranchId, TargetMonth, TargetDeposits, TargetLoans, ActualDeposits, ActualLoans, CreatedDate, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.BranchTargets (Id, BranchId, TargetMonth, TargetDeposits, TargetLoans, ActualDeposits, ActualLoans, CreatedDate, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @BranchId, @TargetMonth, @TargetDeposits, @TargetLoans, @ActualDeposits, @ActualLoans, @CreatedDate, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.BranchTargets SET BranchId = @BranchId, TargetMonth = @TargetMonth, TargetDeposits = @TargetDeposits, TargetLoans = @TargetLoans, ActualDeposits = @ActualDeposits, ActualLoans = @ActualLoans, CreatedDate = @CreatedDate, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override BranchTarget Map(SqlDataReader reader)
    {
        BranchTarget branchTarget = new()
        {
            Id = GetGuid(reader, "Id"),
            BranchId = GetGuid(reader, "BranchId"),
            TargetMonth = GetDateTime(reader, "TargetMonth"),
            TargetDeposits = GetDecimal(reader, "TargetDeposits"),
            TargetLoans = GetDecimal(reader, "TargetLoans"),
            ActualDeposits = GetDecimal(reader, "ActualDeposits"),
            ActualLoans = GetDecimal(reader, "ActualLoans"),
            CreatedDate = GetDateTime(reader, "CreatedDate"),
        };
        MapAuditFields(reader, branchTarget);
        return branchTarget;
    }

    protected override void AddParameters(SqlCommand command, BranchTarget branchTarget)
    {
        command.Parameters.AddWithValue("@Id", branchTarget.Id);
        command.Parameters.AddWithValue("@BranchId", branchTarget.BranchId);
        command.Parameters.AddWithValue("@TargetMonth", branchTarget.TargetMonth);
        command.Parameters.AddWithValue("@TargetDeposits", branchTarget.TargetDeposits);
        command.Parameters.AddWithValue("@TargetLoans", branchTarget.TargetLoans);
        command.Parameters.AddWithValue("@ActualDeposits", branchTarget.ActualDeposits);
        command.Parameters.AddWithValue("@ActualLoans", branchTarget.ActualLoans);
        command.Parameters.AddWithValue("@CreatedDate", branchTarget.CreatedDate);
        command.Parameters.AddWithValue("@CreatedAt", branchTarget.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)branchTarget.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", branchTarget.IsDeleted);
    }
}

public sealed class SqlCustomerNoteRepository : SqlRepositoryBase<CustomerNote>
{
    public SqlCustomerNoteRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "CustomerNotes";
    protected override string SelectColumns => "Id, CustomerId, EmployeeId, Note, Category, CreatedDate, IsPinned, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.CustomerNotes (Id, CustomerId, EmployeeId, Note, Category, CreatedDate, IsPinned, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @EmployeeId, @Note, @Category, @CreatedDate, @IsPinned, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.CustomerNotes SET CustomerId = @CustomerId, EmployeeId = @EmployeeId, Note = @Note, Category = @Category, CreatedDate = @CreatedDate, IsPinned = @IsPinned, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override CustomerNote Map(SqlDataReader reader)
    {
        CustomerNote customerNote = new()
        {
            Id = GetGuid(reader, "Id"),
            CustomerId = GetGuid(reader, "CustomerId"),
            EmployeeId = GetGuid(reader, "EmployeeId"),
            Note = GetString(reader, "Note"),
            Category = (CustomerNoteCategory)GetInt32(reader, "Category"),
            CreatedDate = GetDateTime(reader, "CreatedDate"),
            IsPinned = GetBoolean(reader, "IsPinned"),
        };
        MapAuditFields(reader, customerNote);
        return customerNote;
    }

    protected override void AddParameters(SqlCommand command, CustomerNote customerNote)
    {
        command.Parameters.AddWithValue("@Id", customerNote.Id);
        command.Parameters.AddWithValue("@CustomerId", customerNote.CustomerId);
        command.Parameters.AddWithValue("@EmployeeId", customerNote.EmployeeId);
        command.Parameters.AddWithValue("@Note", customerNote.Note);
        command.Parameters.AddWithValue("@Category", (int)customerNote.Category);
        command.Parameters.AddWithValue("@CreatedDate", customerNote.CreatedDate);
        command.Parameters.AddWithValue("@IsPinned", customerNote.IsPinned);
        command.Parameters.AddWithValue("@CreatedAt", customerNote.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)customerNote.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", customerNote.IsDeleted);
    }
}

public sealed class SqlDocumentVerificationRepository : SqlRepositoryBase<DocumentVerification>
{
    public SqlDocumentVerificationRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "DocumentVerifications";
    protected override string SelectColumns => "Id, CustomerDocumentId, VerifiedBy, VerificationDate, Status, Notes, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.DocumentVerifications (Id, CustomerDocumentId, VerifiedBy, VerificationDate, Status, Notes, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerDocumentId, @VerifiedBy, @VerificationDate, @Status, @Notes, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.DocumentVerifications SET CustomerDocumentId = @CustomerDocumentId, VerifiedBy = @VerifiedBy, VerificationDate = @VerificationDate, Status = @Status, Notes = @Notes, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override DocumentVerification Map(SqlDataReader reader)
    {
        DocumentVerification documentVerification = new()
        {
            Id = GetGuid(reader, "Id"),
            CustomerDocumentId = GetGuid(reader, "CustomerDocumentId"),
            VerifiedBy = GetGuid(reader, "VerifiedBy"),
            VerificationDate = GetDateTime(reader, "VerificationDate"),
            Status = (DocumentVerificationStatus)GetInt32(reader, "Status"),
            Notes = GetString(reader, "Notes"),
        };
        MapAuditFields(reader, documentVerification);
        return documentVerification;
    }

    protected override void AddParameters(SqlCommand command, DocumentVerification documentVerification)
    {
        command.Parameters.AddWithValue("@Id", documentVerification.Id);
        command.Parameters.AddWithValue("@CustomerDocumentId", documentVerification.CustomerDocumentId);
        command.Parameters.AddWithValue("@VerifiedBy", documentVerification.VerifiedBy);
        command.Parameters.AddWithValue("@VerificationDate", documentVerification.VerificationDate);
        command.Parameters.AddWithValue("@Status", (int)documentVerification.Status);
        command.Parameters.AddWithValue("@Notes", documentVerification.Notes);
        command.Parameters.AddWithValue("@CreatedAt", documentVerification.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)documentVerification.UpdatedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsDeleted", documentVerification.IsDeleted);
    }
}

public sealed class SqlSmsLogRepository : SqlRepositoryBase<SmsLog>
{
    public SqlSmsLogRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "SmsLogs";
    protected override string SelectColumns => "Id, CustomerId, PhoneNumber, Message, SentDate, Status, Purpose, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.SmsLogs (Id, CustomerId, PhoneNumber, Message, SentDate, Status, Purpose, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @CustomerId, @PhoneNumber, @Message, @SentDate, @Status, @Purpose, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.SmsLogs SET CustomerId = @CustomerId, PhoneNumber = @PhoneNumber, Message = @Message, SentDate = @SentDate, Status = @Status, Purpose = @Purpose, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override SmsLog Map(SqlDataReader reader)
    {
        SmsLog smsLog = new()
        {
            Id = GetGuid(reader, "Id"),
            CustomerId = GetGuid(reader, "CustomerId"),
            PhoneNumber = GetString(reader, "PhoneNumber"),
            Message = GetString(reader, "Message"),
            SentDate = GetDateTime(reader, "SentDate"),
            Status = (SmsStatus)GetInt32(reader, "Status"),
            Purpose = (SmsPurpose)GetInt32(reader, "Purpose"),
        };
        MapAuditFields(reader, smsLog);
        return smsLog;
    }

    protected override void AddParameters(SqlCommand command, SmsLog smsLog)
    {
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
    }
}

public sealed class SqlChequeBookRepository : SqlRepositoryBase<ChequeBook>
{
    public SqlChequeBookRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "ChequeBooks";
    protected override string SelectColumns => "Id, AccountId, ChequeBookNumber, StartChequeNumber, EndChequeNumber, IssuedDate, Status, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.ChequeBooks (Id, AccountId, ChequeBookNumber, StartChequeNumber, EndChequeNumber, IssuedDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @ChequeBookNumber, @StartChequeNumber, @EndChequeNumber, @IssuedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.ChequeBooks SET AccountId = @AccountId, ChequeBookNumber = @ChequeBookNumber, StartChequeNumber = @StartChequeNumber, EndChequeNumber = @EndChequeNumber, IssuedDate = @IssuedDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override ChequeBook Map(SqlDataReader reader)
    {
        ChequeBook chequeBook = new()
        {
            Id = GetGuid(reader, "Id"),
            AccountId = GetGuid(reader, "AccountId"),
            ChequeBookNumber = GetString(reader, "ChequeBookNumber"),
            StartChequeNumber = GetInt32(reader, "StartChequeNumber"),
            EndChequeNumber = GetInt32(reader, "EndChequeNumber"),
            IssuedDate = GetDateTime(reader, "IssuedDate"),
            Status = (ChequeBookStatus)GetInt32(reader, "Status"),
        };
        MapAuditFields(reader, chequeBook);
        return chequeBook;
    }

    protected override void AddParameters(SqlCommand command, ChequeBook chequeBook)
    {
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
    }
}

public sealed class SqlTaxDeductionRepository : SqlRepositoryBase<TaxDeduction>
{
    public SqlTaxDeductionRepository(string connectionString)
    : base(connectionString)
    {
    }

    protected override string TableName => "TaxDeductions";
    protected override string SelectColumns => "Id, AccountId, TaxYear, InterestAmount, TaxRate, TaxAmount, DeductedDate, Status, CreatedAt, UpdatedAt, IsDeleted";
    protected override string InsertSql => "INSERT INTO dbo.TaxDeductions (Id, AccountId, TaxYear, InterestAmount, TaxRate, TaxAmount, DeductedDate, Status, CreatedAt, UpdatedAt, IsDeleted) VALUES (@Id, @AccountId, @TaxYear, @InterestAmount, @TaxRate, @TaxAmount, @DeductedDate, @Status, @CreatedAt, @UpdatedAt, @IsDeleted)";
    protected override string UpdateSql => "UPDATE dbo.TaxDeductions SET AccountId = @AccountId, TaxYear = @TaxYear, InterestAmount = @InterestAmount, TaxRate = @TaxRate, TaxAmount = @TaxAmount, DeductedDate = @DeductedDate, Status = @Status, UpdatedAt = @UpdatedAt WHERE Id = @Id";

    protected override TaxDeduction Map(SqlDataReader reader)
    {
        TaxDeduction taxDeduction = new()
        {
            Id = GetGuid(reader, "Id"),
            AccountId = GetGuid(reader, "AccountId"),
            TaxYear = GetInt32(reader, "TaxYear"),
            InterestAmount = GetDecimal(reader, "InterestAmount"),
            TaxRate = GetDecimal(reader, "TaxRate"),
            TaxAmount = GetDecimal(reader, "TaxAmount"),
            DeductedDate = GetDateTime(reader, "DeductedDate"),
            Status = (TaxDeductionStatus)GetInt32(reader, "Status"),
        };
        MapAuditFields(reader, taxDeduction);
        return taxDeduction;
    }

    protected override void AddParameters(SqlCommand command, TaxDeduction taxDeduction)
    {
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
    }
}
