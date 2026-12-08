using BankManagementSystem.Application.Services;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.ValueObjects;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Infrastructure.Repositories;

public static class SeedData
{
    public static readonly Guid BranchNasrCityId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid BranchZamalekId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid EmployeeAhmedId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid EmployeeMonaId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    public static readonly Guid EmployeeKarimId = Guid.Parse("55555555-5555-5555-5555-555555555555");
    public static readonly Guid CustomerAhmedId = Guid.Parse("66666666-6666-6666-6666-666666666666");
    public static readonly Guid CustomerSaraId = Guid.Parse("77777777-7777-7777-7777-777777777777");
    public static readonly Guid CustomerOmarId = Guid.Parse("88888888-8888-8888-8888-888888888888");
    public static readonly Guid CustomerLaylaId = Guid.Parse("99999999-9999-9999-9999-999999999999");
    public static readonly Guid CustomerMohamedId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid Account1Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    public static readonly Guid Account2Id = Guid.Parse("bbbbbbbb-1111-1111-1111-111111111111");
    public static readonly Guid Account3Id = Guid.Parse("bbbbbbbb-2222-2222-2222-222222222222");
    public static readonly Guid Account4Id = Guid.Parse("bbbbbbbb-3333-3333-3333-333333333333");
    public static readonly Guid Account5Id = Guid.Parse("bbbbbbbb-4444-4444-4444-444444444444");
    public static readonly Guid Card1Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
    public static readonly Guid Card2Id = Guid.Parse("cccccccc-1111-1111-1111-111111111111");
    public static readonly Guid Card3Id = Guid.Parse("cccccccc-2222-2222-2222-222222222222");
    public static readonly Guid Loan1Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    public static readonly Guid Loan2Id = Guid.Parse("dddddddd-1111-1111-1111-111111111111");
    public static readonly Guid TermDeposit1Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
    public static readonly Guid AdminUserId = SeedGuid(15, 1);

    public const int BranchTableCode = 1;
    public const int EmployeeTableCode = 2;
    public const int CustomerTableCode = 3;
    public const int AccountTableCode = 4;
    public const int TransactionTableCode = 5;
    public const int TransferTableCode = 6;
    public const int CardTableCode = 7;
    public const int LoanTableCode = 8;
    public const int LoanPaymentTableCode = 9;
    public const int TermDepositTableCode = 10;
    public const int BeneficiaryTableCode = 11;
    public const int StandingOrderTableCode = 12;
    public const int ChequeTableCode = 13;
    public const int FeeTableCode = 14;
    public const int AppUserTableCode = 15;
    public const int CustomerDocumentTableCode = 16;
    public const int InterestAccrualTableCode = 17;
    public const int ExchangeRateTableCode = 18;
    public const int ATMTableCode = 19;
    public const int ATMTransactionTableCode = 20;
    public const int CustomerComplaintTableCode = 21;
    public const int ServiceRequestTableCode = 22;
    public const int VaultTransactionTableCode = 23;
    public const int StaffLeaveTableCode = 24;
    public const int PayrollTableCode = 25;
    public const int AuditLogTableCode = 26;
    public const int NotificationTableCode = 27;
    public const int MessageTableCode = 28;
    public const int LoanCollateralTableCode = 29;
    public const int CreditScoreTableCode = 30;
    public const int JointAccountTableCode = 31;
    public const int ScheduledPaymentTableCode = 32;
    public const int InternationalTransferTableCode = 33;
    public const int ForeignExchangeTransactionTableCode = 34;
    public const int BankGuaranteeTableCode = 35;
    public const int SafeDepositBoxTableCode = 36;
    public const int DebitAuthorizationTableCode = 37;
    public const int KYCReviewTableCode = 38;
    public const int LoanRestructureTableCode = 39;
    public const int CardDisputeTableCode = 40;
    public const int InterestRateTierTableCode = 41;
    public const int BranchCashLimitTableCode = 42;
    public const int CustomerSegmentTableCode = 43;
    public const int CustomerSegmentAssignmentTableCode = 44;
    public const int AccountStatementTableCode = 45;
    public const int DirectDebitTableCode = 46;
    public const int OverdraftFacilityTableCode = 47;
    public const int LoanApplicationTableCode = 48;
    public const int CardTransactionTableCode = 49;
    public const int WireTransferTableCode = 50;
    public const int MobileBankingSessionTableCode = 51;
    public const int AccountFreezeTableCode = 52;
    public const int FraudAlertTableCode = 53;
    public const int InterestRateChangeTableCode = 54;
    public const int BranchTargetTableCode = 55;
    public const int CustomerNoteTableCode = 56;
    public const int DocumentVerificationTableCode = 57;
    public const int SmsLogTableCode = 58;
    public const int ChequeBookTableCode = 59;
    public const int TaxDeductionTableCode = 60;
    public const int TermDepositRateTierTableCode = 61;
    public const int SalaryDeductionScheduleTableCode = 62;
    public const int MortgageTableCode = 63;
    public const int MortgagePaymentTableCode = 64;
    public const int CreditCardTableCode = 65;
    public const int CreditCardTransactionTableCode = 66;
    public const int RewardPointTableCode = 67;
    public const int JointAccountPermissionTableCode = 68;
    public const int MinorAccountTableCode = 69;
    public const int GuardianConsentTableCode = 70;
    public const int ConditionalScheduledPaymentTableCode = 71;
    public const int InvestmentFundTableCode = 72;
    public const int FundHoldingTableCode = 73;
    public const int FundTransactionTableCode = 74;
    public const int InsurancePolicyTableCode = 75;
    public const int InsurancePremiumTableCode = 76;
    public const int InsuranceClaimTableCode = 77;
    public const int InstantPaymentTableCode = 78;
    public const int PaymentLinkTableCode = 79;
    public const int MerchantDebitMandateTableCode = 80;
    public const int BulkPayrollBatchTableCode = 81;
    public const int BulkPayrollItemTableCode = 82;
    public const int TransferTrackingEventTableCode = 83;
    public const int EWalletTableCode = 84;
    public const int EWalletTransactionTableCode = 85;
    public const int CardlessWithdrawalTableCode = 86;
    public const int OtpCodeTableCode = 87;
    public const int TrustedDeviceTableCode = 88;
    public const int FraudRuleTableCode = 89;
    public const int FraudRuleEvaluationTableCode = 90;
    public const int AmlAlertTableCode = 91;
    public const int AmlReportTableCode = 92;
    public const int RiskProfileTableCode = 93;
    public const int LoginAlertTableCode = 94;
    public const int NotificationPreferenceTableCode = 95;
    public const int SupportTicketTableCode = 96;
    public const int SupportTicketMessageTableCode = 97;
    public const int SmartAlertTableCode = 98;
    public const int FinancialStatementTableCode = 99;
    public const int CustomerAnalyticsTableCode = 100;
    public const int LiquidityForecastTableCode = 101;
    public const int RegulatoryReportTableCode = 102;
    public const int PermissionTableCode = 103;
    public const int RolePermissionTableCode = 104;
    public const int ApprovalWorkflowTableCode = 105;
    public const int ApprovalRequestTableCode = 106;
    public const int BranchShiftTableCode = 107;
    public const int BranchCashForecastTableCode = 108;
    public const int ComplaintEscalationTableCode = 109;
    public const int DocumentExpiryAlertTableCode = 110;
    public const int EmployeePerformanceReviewTableCode = 111;
    public const int BackupJobTableCode = 112;
    public const int BackupHistoryTableCode = 113;
    public const int SystemLogTableCode = 114;
    public const int PerformanceMetricTableCode = 115;

















    public static Guid SeedGuid(int tableCode, int index)
    {
        string text = $"{tableCode:D8}-0000-0000-0000-{index:D12}";
        return Guid.Parse(text);
    }

    private static readonly string[] FirstNames = new[]
    {
        "Ahmed",
        "Sara",
        "Omar",
        "Layla",
        "Mohamed",
        "Mona",
        "Karim",
        "Hana",
        "Youssef",
        "Nour",
        "Mostafa",
        "Fatima",
        "Khaled",
        "Salma",
        "Tarek",
        "Dina",
        "Amr",
        "Rania",
        "Sherif",
        "Nada"
    };

    private static readonly string[] LastNames = new[]
    {
        "Hassan",
        "Ali",
        "Khaled",
        "Mohamed",
        "Adel",
        "Ibrahim",
        "Salah",
        "Mahmoud",
        "Ahmed",
        "Hussein",
        "Fathy",
        "Mansour",
        "Salem",
        "Nabil",
        "Farouk",
        "Gamal",
        "Ezz",
        "Samy",
        "Tawfik",
        "Ramadan"
    };

    private static readonly string[] Areas = new[]
    {
        "Nasr City",
        "Zamalek",
        "Maadi",
        "Heliopolis",
        "Giza",
        "Dokki",
        "6th of October",
        "New Cairo",
        "Alexandria",
        "Shubra"
    };

    public static IReadOnlyList<Branch> CreateBranches()
    {
        List<Branch> branches = new();
        branches.Add(new Branch
        {
            Id = BranchNasrCityId,
            BranchCode = "BR-001",
            Name = "BankSystem National Bank - Nasr City",
            City = "Nasr City",
            Address = "1 Main Street, Nasr City",
            Phone = "021000001"
        });
        branches.Add(new Branch
        {
            Id = BranchZamalekId,
            BranchCode = "BR-002",
            Name = "BankSystem National Bank - Zamalek",
            City = "Zamalek",
            Address = "2 Main Street, Zamalek",
            Phone = "021000002"
        });
        for (int i = 3; i <= 100; i++)
        {
            string area = Areas[(i - 1) % Areas.Length];
            branches.Add(new Branch
            {
                Id = SeedGuid(BranchTableCode, i),
                BranchCode = "BR-" + i.ToString("D3"),
                Name = "BankSystem National Bank - " + area,
                City = area,
                Address = i + " Main Street, " + area,
                Phone = "02" + (1000000 + i).ToString()
            });
        }

        return branches;
    }

    public static IReadOnlyList<Employee> CreateEmployees()
    {
        IReadOnlyList<Branch> branches = CreateBranches();
        List<Employee> employees = new();
        employees.Add(new Employee
        {
            Id = EmployeeAhmedId,
            BranchId = BranchNasrCityId,
            FullName = "Ahmed Mahmoud",
            JobTitle = EmployeeJob.Manager,
            Salary = 25000m,
            HireDate = new DateTime(2020, 1, 15),
            Mobile = "01020000001",
            Email = "ahmed.mahmoud@banksystem.local",
            IsActive = true
        });
        employees.Add(new Employee
        {
            Id = EmployeeMonaId,
            BranchId = BranchNasrCityId,
            FullName = "Mona Ali",
            JobTitle = EmployeeJob.Teller,
            Salary = 9000m,
            HireDate = new DateTime(2022, 3, 1),
            Mobile = "01020000002",
            Email = "mona.ali@banksystem.local",
            IsActive = true
        });
        employees.Add(new Employee
        {
            Id = EmployeeKarimId,
            BranchId = BranchZamalekId,
            FullName = "Karim Hassan",
            JobTitle = EmployeeJob.LoanOfficer,
            Salary = 14000m,
            HireDate = new DateTime(2021, 6, 10),
            Mobile = "01020000003",
            Email = "karim.hassan@banksystem.local",
            IsActive = true
        });
        for (int i = 4; i <= 100; i++)
        {
            string first = FirstNames[(i - 1) % FirstNames.Length];
            string last = LastNames[(i * 7) % LastNames.Length];
            employees.Add(new Employee
            {
                Id = SeedGuid(EmployeeTableCode, i),
                BranchId = branches[(i - 1) % 2].Id,
                FullName = first + " " + last,
                JobTitle = (EmployeeJob)((i - 1) % 5),
                Salary = 6000 + ((i * 173) % 19000),
                HireDate = new DateTime(2018, 1, 1).AddDays(i % 2800),
                Mobile = "010" + (20000000 + i).ToString(),
                Email = "employee" + i + "@banksystem.local",
                IsActive = i % 19 != 0
            });
        }

        return employees;
    }

    public static IReadOnlyList<Customer> CreateCustomers()
    {
        List<Customer> customers = new();
        customers.Add(new Customer
        {
            Id = CustomerAhmedId,
            CustomerType = CustomerType.Individual,
            FullName = "Ahmed Mansour",
            NationalId = "29000000000001",
            Mobile = "01110000001",
            Email = "ahmed.mansour@mail.com",
            Address = "Nasr City, Cairo",
            DateOfBirth = new DateTime(1990, 5, 10),
            KYCStatus = KYCStatus.Verified,
            IsActive = true
        });
        customers.Add(new Customer
        {
            Id = CustomerSaraId,
            CustomerType = CustomerType.Individual,
            FullName = "Sara Farouk",
            NationalId = "29000000000002",
            Mobile = "01110000002",
            Email = "sara.farouk@mail.com",
            Address = "Zamalek, Cairo",
            DateOfBirth = new DateTime(1992, 8, 15),
            KYCStatus = KYCStatus.Verified,
            IsActive = true
        });
        customers.Add(new Customer
        {
            Id = CustomerOmarId,
            CustomerType = CustomerType.Corporate,
            FullName = "Omar Ali",
            NationalId = "29000000000003",
            Mobile = "01110000003",
            Email = "omar.ali@mail.com",
            Address = "Maadi, Cairo",
            DateOfBirth = new DateTime(1985, 3, 20),
            KYCStatus = KYCStatus.Pending,
            IsActive = true
        });
        customers.Add(new Customer
        {
            Id = CustomerLaylaId,
            CustomerType = CustomerType.Individual,
            FullName = "Layla Ahmed",
            NationalId = "29000000000004",
            Mobile = "01110000004",
            Email = "layla.ahmed@mail.com",
            Address = "Heliopolis, Cairo",
            DateOfBirth = new DateTime(1995, 11, 25),
            KYCStatus = KYCStatus.Verified,
            IsActive = true
        });
        customers.Add(new Customer
        {
            Id = CustomerMohamedId,
            CustomerType = CustomerType.Individual,
            FullName = "Mohamed Hassan",
            NationalId = "29000000000005",
            Mobile = "01110000005",
            Email = "mohamed.hassan@mail.com",
            Address = "Giza, Cairo",
            DateOfBirth = new DateTime(1988, 1, 30),
            KYCStatus = KYCStatus.Rejected,
            IsActive = true
        });
        for (int i = 6; i <= 100; i++)
        {
            string first = FirstNames[(i - 1) % FirstNames.Length];
            string last = LastNames[(i * 3) % LastNames.Length];
            customers.Add(new Customer
            {
                Id = SeedGuid(CustomerTableCode, i),
                CustomerType = (CustomerType)((i - 1) % 2),
                FullName = first + " " + last,
                NationalId = "29" + i.ToString("D12"),
                Mobile = "011" + (10000000 + i).ToString(),
                Email = "customer" + i + "@mail.com",
                Address = Areas[(i - 1) % Areas.Length] + ", Cairo",
                DateOfBirth = new DateTime(1960, 1, 1).AddDays((i * 173) % 15000),
                KYCStatus = i % 3 == 0 ? KYCStatus.Verified : i % 3 == 1 ? KYCStatus.Pending : KYCStatus.Rejected,
                IsActive = i % 17 != 0
            });
        }

        return customers;
    }

    public static IReadOnlyList<Account> CreateAccounts()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<Branch> branches = CreateBranches();
        List<Account> accounts = new();
        accounts.Add(new SavingsAccount(
            Account1Id,
            CustomerAhmedId,
            BranchNasrCityId,
            AccountNumber.Parse("1000000001"),
            "EGP",
            new Money(15000m, "EGP"),
            AccountStatus.Active,
            new DateTime(2026, 1, 1),
            7m,
            0m));
        accounts.Add(new CheckingAccount(
            Account2Id,
            CustomerSaraId,
            BranchZamalekId,
            AccountNumber.Parse("1000000002"),
            "EGP",
            new Money(8500m, "EGP"),
            AccountStatus.Active,
            new DateTime(2026, 1, 10),
            0m,
            5000m));
        accounts.Add(new SavingsAccount(
            Account3Id,
            CustomerOmarId,
            BranchNasrCityId,
            AccountNumber.Parse("1000000003"),
            "USD",
            new Money(42000m, "USD"),
            AccountStatus.Active,
            new DateTime(2026, 2, 1),
            5m,
            0m));
        accounts.Add(new FixedDepositAccount(
            Account4Id,
            CustomerLaylaId,
            BranchZamalekId,
            AccountNumber.Parse("1000000004"),
            "EGP",
            new Money(100000m, "EGP"),
            AccountStatus.Active,
            new DateTime(2026, 1, 1),
            10m,
            0m));
        accounts.Add(new CheckingAccount(
            Account5Id,
            CustomerMohamedId,
            BranchNasrCityId,
            AccountNumber.Parse("1000000005"),
            "EGP",
            new Money(3200m, "EGP"),
            AccountStatus.Active,
            new DateTime(2026, 3, 1),
            0m,
            2000m));
        string[] currencies = new[] { "EGP", "USD", "EUR" };
        for (int i = 6; i <= 100; i++)
        {
            AccountType accountType = (AccountType)((i - 1) % 3);
            string currency = currencies[(i - 1) % 3];
            decimal balance = 1000 + ((i * 137) % 90000);
            AccountStatus status = i % 11 == 0 ? AccountStatus.Frozen : i % 23 == 0 ? AccountStatus.Closed : AccountStatus.Active;
            decimal overdraftLimit = accountType == AccountType.Checking ? 1000 + (i % 4000) : 0m;
            Account account = accountType switch
            {
                AccountType.Savings => new SavingsAccount(
                    SeedGuid(AccountTableCode, i),
                    customers[(i - 1) % customers.Count].Id,
                    branches[(i - 1) % 2].Id,
                    AccountNumber.Parse((1000000000 + i).ToString()),
                    currency,
                    new Money(balance, currency),
                    status,
                    new DateTime(2026, 1, 1).AddDays(i % 300),
                    3 + (i % 8),
                    overdraftLimit),
                AccountType.Checking => new CheckingAccount(
                    SeedGuid(AccountTableCode, i),
                    customers[(i - 1) % customers.Count].Id,
                    branches[(i - 1) % 2].Id,
                    AccountNumber.Parse((1000000000 + i).ToString()),
                    currency,
                    new Money(balance, currency),
                    status,
                    new DateTime(2026, 1, 1).AddDays(i % 300),
                    3 + (i % 8),
                    overdraftLimit),
                _ => new FixedDepositAccount(
                    SeedGuid(AccountTableCode, i),
                    customers[(i - 1) % customers.Count].Id,
                    branches[(i - 1) % 2].Id,
                    AccountNumber.Parse((1000000000 + i).ToString()),
                    currency,
                    new Money(balance, currency),
                    status,
                    new DateTime(2026, 1, 1).AddDays(i % 300),
                    3 + (i % 8),
                    overdraftLimit)
            };
            accounts.Add(account);
        }

        return accounts;
    }

    public static IReadOnlyList<Transaction> CreateTransactions()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        Dictionary<Guid, decimal> runningBalances = accounts.ToDictionary(a => a.Id, a => a.Balance.Amount);
        List<Transaction> transactions = new();
        for (int i = 1; i <= 100; i++)
        {
            Account account = accounts[(i - 1) % accounts.Count];
            TransactionType type = (TransactionType)((i - 1) % 6);
            decimal amount = type switch
            {
                TransactionType.Deposit => 500 + ((i * 53) % 49500),
                TransactionType.Withdrawal => 200 + ((i * 41) % 9800),
                TransactionType.TransferIn => 1000 + ((i * 67) % 19000),
                TransactionType.TransferOut => 1000 + ((i * 67) % 19000),
                TransactionType.Interest => 50 + ((i * 13) % 950),
                _ => 25 + ((i * 7) % 175)
            };
            bool addsToBalance = type is TransactionType.Deposit or TransactionType.TransferIn or TransactionType.Interest;
            runningBalances[account.Id] = addsToBalance ? runningBalances[account.Id] + amount : runningBalances[account.Id] - amount;
            string prefix = type switch
            {
                TransactionType.Deposit => "DEP",
                TransactionType.Withdrawal => "WDR",
                TransactionType.TransferIn => "TIN",
                TransactionType.TransferOut => "TOUT",
                TransactionType.Interest => "INT",
                _ => "FEE"
            };
            transactions.Add(new Transaction
            {
                Id = SeedGuid(TransactionTableCode, i),
                AccountId = account.Id,
                TransactionType = type,
                Amount = new Money(amount, account.Currency),
                BalanceAfter = new Money(runningBalances[account.Id], account.Currency),
                Reference = prefix + "-" + i.ToString("D4"),
                Description = "Transaction " + i,
                TransactionDate = i % 10 == 0 ? DateTime.Today : new DateTime(2026, 1, 1).AddDays(i % 320).AddHours(i % 12)
            });
        }

        return transactions;
    }

    public static IReadOnlyList<Transfer> CreateTransfers()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        List<Transfer> transfers = new();
        for (int i = 1; i <= 100; i++)
        {
            transfers.Add(new Transfer
            {
                Id = SeedGuid(TransferTableCode, i),
                FromAccountId = accounts[(i - 1) % accounts.Count].Id,
                ToAccountId = accounts[i % accounts.Count].Id,
                Amount = new Money(500 + ((i * 59) % 19500), accounts[(i - 1) % accounts.Count].Currency),
                Status = i % 10 == 0 ? TransferStatus.Failed : TransferStatus.Completed,
                TransferDate = new DateTime(2026, 1, 1).AddDays(i % 320),
                Reference = "TRF-" + i.ToString("D4")
            });
        }

        return transfers;
    }

    public static IReadOnlyList<Card> CreateCards()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        IReadOnlyList<Customer> customers = CreateCustomers();
        List<Card> cards = new();
        cards.Add(new Card
        {
            Id = Card1Id,
            AccountId = Account1Id,
            CustomerId = CustomerAhmedId,
            CardNumber = "4000000000000001",
            CardType = CardType.Debit,
            ExpiryDate = new DateTime(2028, 6, 30),
            Status = CardStatus.Active,
            DailyLimit = 10000m,
            CreditLimit = null
        });
        cards.Add(new Card
        {
            Id = Card2Id,
            AccountId = Account2Id,
            CustomerId = CustomerSaraId,
            CardNumber = "4000000000000002",
            CardType = CardType.Credit,
            ExpiryDate = new DateTime(2028, 6, 30),
            Status = CardStatus.Active,
            DailyLimit = 20000m,
            CreditLimit = 50000m
        });
        cards.Add(new Card
        {
            Id = Card3Id,
            AccountId = Account3Id,
            CustomerId = CustomerOmarId,
            CardNumber = "4000000000000003",
            CardType = CardType.Debit,
            ExpiryDate = new DateTime(2028, 12, 31),
            Status = CardStatus.Active,
            DailyLimit = 10000m,
            CreditLimit = null
        });
        for (int i = 4; i <= 100; i++)
        {
            CardType cardType = (CardType)((i - 1) % 2);
            cards.Add(new Card
            {
                Id = SeedGuid(CardTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                CustomerId = customers[(i - 1) % customers.Count].Id,
                CardNumber = "400000000000" + i.ToString("D4"),
                CardType = cardType,
                ExpiryDate = new DateTime(2027, 1, 1).AddDays(i % 700),
                Status = i % 13 == 0 ? CardStatus.Blocked : CardStatus.Active,
                DailyLimit = 5000 + (i % 15000),
                CreditLimit = cardType == CardType.Credit ? 10000m + (i % 40000) : null
            });
        }

        return cards;
    }

    public static IReadOnlyList<Loan> CreateLoans()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<Branch> branches = CreateBranches();
        List<Loan> loans = new();
        loans.Add(new Loan
        {
            Id = Loan1Id,
            CustomerId = CustomerAhmedId,
            BranchId = BranchNasrCityId,
            LoanType = LoanType.Personal,
            Amount = 120000m,
            InterestRate = 12m,
            TermMonths = 12,
            Status = LoanStatus.Active,
            StartDate = new DateTime(2026, 2, 1),
            EndDate = new DateTime(2027, 2, 1),
            MonthlyInstallment = 120000m * (1 + 12m * 12 / 1200m) / 12
        });
        loans.Add(new Loan
        {
            Id = Loan2Id,
            CustomerId = CustomerSaraId,
            BranchId = BranchZamalekId,
            LoanType = LoanType.Mortgage,
            Amount = 500000m,
            InterestRate = 9m,
            TermMonths = 24,
            Status = LoanStatus.Active,
            StartDate = new DateTime(2026, 3, 1),
            EndDate = new DateTime(2028, 3, 1),
            MonthlyInstallment = 500000m * (1 + 9m * 24 / 1200m) / 24
        });
        int[] terms = new[] { 12, 24, 36, 48, 60 };
        for (int i = 3; i <= 100; i++)
        {
            LoanStatus status = i % 6 == 0 ? LoanStatus.Pending
                : i % 6 == 1 ? LoanStatus.Approved
                : i % 6 == 2 ? LoanStatus.Rejected
                : i % 6 == 3 ? LoanStatus.Active
                : i % 6 == 4 ? LoanStatus.Closed
                : LoanStatus.Defaulted;
            int termMonths = terms[(i - 1) % terms.Length];
            decimal amount = 10000 + ((i * 1234) % 490000);
            decimal interestRate = 8 + (i % 11);
            DateTime? startDate = status is LoanStatus.Active or LoanStatus.Closed or LoanStatus.Defaulted
                ? new DateTime(2026, 1, 15).AddDays(i % 100)
                : null;
            loans.Add(new Loan
            {
                Id = SeedGuid(LoanTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                BranchId = branches[(i - 1) % 2].Id,
                LoanType = (LoanType)((i - 1) % 4),
                Amount = amount,
                InterestRate = interestRate,
                TermMonths = termMonths,
                Status = status,
                StartDate = startDate,
                EndDate = startDate?.AddMonths(termMonths),
                MonthlyInstallment = amount * (1 + interestRate * termMonths / 1200m) / termMonths
            });
        }

        return loans;
    }

    public static IReadOnlyList<LoanPayment> CreateLoanPayments()
    {
        IReadOnlyList<Loan> loans = CreateLoans();
        Loan loan1 = loans[0];
        Loan loan2 = loans[1];
        Dictionary<Guid, int> counters = new()
        {
            [loan1.Id] = 12,
            [loan2.Id] = 24
        };
        List<LoanPayment> payments = new();
        for (int i = 1; i <= 100; i++)
        {
            Loan loan;
            int k;
            if (i <= 12)
            {
                loan = loan1;
                k = i;
            }
            else if (i <= 36)
            {
                loan = loan2;
                k = i - 12;
            }
            else
            {
                loan = loans[(i - 1) % 2];
                k = ++counters[loan.Id];
            }

            DateTime dueDate = loan.StartDate!.Value.AddMonths(k);
            LoanPaymentStatus status;
            decimal paidAmount;
            if (dueDate < DateTime.Today && k % 3 != 0)
            {
                status = LoanPaymentStatus.Paid;
                paidAmount = loan.MonthlyInstallment;
            }
            else if (dueDate < DateTime.Today)
            {
                status = LoanPaymentStatus.Overdue;
                paidAmount = 0m;
            }
            else
            {
                status = LoanPaymentStatus.Pending;
                paidAmount = 0m;
            }

            payments.Add(new LoanPayment
            {
                Id = SeedGuid(LoanPaymentTableCode, i),
                LoanId = loan.Id,
                DueDate = dueDate,
                Amount = loan.MonthlyInstallment,
                PaidAmount = paidAmount,
                Status = status,
                PaidAt = status == LoanPaymentStatus.Paid ? dueDate.AddDays(1) : null
            });
        }

        return payments;
    }

    public static IReadOnlyList<TermDeposit> CreateTermDeposits()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        List<TermDeposit> deposits = new();
        deposits.Add(new TermDeposit
        {
            Id = TermDeposit1Id,
            AccountId = Account4Id,
            Principal = 100000m,
            InterestRate = 10m,
            StartDate = new DateTime(2026, 1, 1),
            MaturityDate = new DateTime(2027, 1, 1),
            Status = TermDepositStatus.Active,
            MaturityAmount = 100000m + 100000m * 10m / 100m * 365m / 365m
        });
        for (int i = 2; i <= 100; i++)
        {
            decimal principal = 5000 + ((i * 211) % 95000);
            decimal interestRate = 5 + (i % 8);
            DateTime startDate = new DateTime(2026, 1, 1).AddDays(i % 200);
            DateTime maturityDate = startDate.AddMonths(6 + (i % 18));
            deposits.Add(new TermDeposit
            {
                Id = SeedGuid(TermDepositTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                Principal = principal,
                InterestRate = interestRate,
                StartDate = startDate,
                MaturityDate = maturityDate,
                Status = i % 4 == 0 ? TermDepositStatus.Matured : i % 4 == 1 ? TermDepositStatus.EarlyWithdrawn : TermDepositStatus.Active,
                MaturityAmount = principal + principal * interestRate / 100m * (decimal)(maturityDate - startDate).TotalDays / 365m
            });
        }

        return deposits;
    }

    public static IReadOnlyList<Beneficiary> CreateBeneficiaries()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        string[] bankNames = new[]
        {
            "BankSystem National Bank",
            "National Bank of Egypt",
            "CIB",
            "QNB",
            "Banque Misr"
        };
        List<Beneficiary> beneficiaries = new();
        for (int i = 1; i <= 100; i++)
        {
            beneficiaries.Add(new Beneficiary
            {
                Id = SeedGuid(BeneficiaryTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                Name = FirstNames[(i * 3) % FirstNames.Length] + " " + LastNames[(i * 5) % LastNames.Length],
                AccountNumber = (2000000000 + i).ToString(),
                BankName = bankNames[(i - 1) % bankNames.Length],
                IsActive = i % 9 != 0
            });
        }

        return beneficiaries;
    }

    public static IReadOnlyList<StandingOrder> CreateStandingOrders()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        IReadOnlyList<Beneficiary> beneficiaries = CreateBeneficiaries();
        List<StandingOrder> orders = new();
        for (int i = 1; i <= 100; i++)
        {
            orders.Add(new StandingOrder
            {
                Id = SeedGuid(StandingOrderTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                BeneficiaryId = beneficiaries[(i - 1) % beneficiaries.Count].Id,
                Amount = 500 + ((i * 31) % 4500),
                Frequency = (StandingOrderFrequency)((i - 1) % 2),
                NextRunDate = DateTime.Today.AddDays(i % 30),
                IsActive = i % 8 != 0
            });
        }

        return orders;
    }

    public static IReadOnlyList<Cheque> CreateCheques()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        List<Cheque> cheques = new();
        for (int i = 1; i <= 100; i++)
        {
            ChequeStatus status = i % 4 == 0 ? ChequeStatus.Issued
                : i % 4 == 1 ? ChequeStatus.Cleared
                : i % 4 == 2 ? ChequeStatus.Bounced
                : ChequeStatus.Cancelled;
            DateTime issueDate = new DateTime(2026, 1, 1).AddDays(i % 300);
            cheques.Add(new Cheque
            {
                Id = SeedGuid(ChequeTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                ChequeNumber = "CHQ-" + i.ToString("D4"),
                Amount = 1000 + ((i * 97) % 49000),
                Status = status,
                IssueDate = issueDate,
                ClearDate = status == ChequeStatus.Cleared ? issueDate.AddDays(3) : null
            });
        }

        return cheques;
    }

    public static IReadOnlyList<Fee> CreateFees()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        List<Fee> fees = new();
        for (int i = 1; i <= 100; i++)
        {
            fees.Add(new Fee
            {
                Id = SeedGuid(FeeTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                FeeType = (FeeType)((i - 1) % 5),
                Amount = 25 + ((i * 11) % 475),
                FeeDate = i % 5 == 0 ? DateTime.Today : new DateTime(2026, 1, 1).AddDays(i % 320),
                Description = "Fee " + i
            });
        }

        return fees;
    }

    public static IReadOnlyList<AppUser> CreateAppUsers()
    {
        UserRole[] roles = new[] { UserRole.Manager, UserRole.Teller, UserRole.Auditor };
        IReadOnlyList<Customer> customers = CreateCustomers();
        List<AppUser> users = new();
        users.Add(new AppUser
        {
            Id = AdminUserId,
            Username = "admin",
            PasswordHash = PasswordHasher.HashPasswordWithSeedSalt("DemoAdmin123!", "admin"),
            FullName = "System Administrator",
            Email = "admin@banksystem.local",
            Mobile = "01000000000",
            Role = UserRole.Admin,
            CustomerId = null,
            IsLocked = false,
            LastLoginAt = null
        });
        for (int i = 2; i <= 100; i++)
        {
            string username = "user" + i.ToString("D3");
            string first = FirstNames[(i - 1) % FirstNames.Length];
            string last = LastNames[(i * 7) % LastNames.Length];
            users.Add(new AppUser
            {
                Id = SeedGuid(AppUserTableCode, i),
                Username = username,
                PasswordHash = PasswordHasher.HashPasswordWithSeedSalt("DemoUser123!", username),
                FullName = first + " " + last,
                Email = username + "@banksystem.local",
                Mobile = "010" + i.ToString("D8"),
                Role = i % 10 == 5 ? UserRole.Customer : roles[(i - 1) % roles.Length],
                CustomerId = i % 10 == 5 ? customers[i - 1].Id : null,
                IsLocked = i % 17 == 0,
                LastLoginAt = null
            });
        }

        return users;
    }


    public static IReadOnlyList<CustomerDocument> CreateCustomerDocuments()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        List<CustomerDocument> documents = new();
        for (int i = 1; i <= 100; i++)
        {
            DocumentStatus status = i % 3 == 0 ? DocumentStatus.Verified
                : i % 3 == 1 ? DocumentStatus.Pending
                : DocumentStatus.Rejected;
            documents.Add(new CustomerDocument
            {
                Id = SeedGuid(CustomerDocumentTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                DocumentType = (DocumentType)((i - 1) % 4),
                FilePath = "/documents/" + i + ".pdf",
                Status = status,
                VerifiedAt = status == DocumentStatus.Verified ? new DateTime(2026, 2, 1).AddDays(i % 200) : null
            });
        }

        return documents;
    }

    public static IReadOnlyList<InterestAccrual> CreateInterestAccruals()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        List<InterestAccrual> accruals = new();
        for (int i = 1; i <= 100; i++)
        {
            Account account = accounts[(i - 1) % accounts.Count];
            accruals.Add(new InterestAccrual
            {
                Id = SeedGuid(InterestAccrualTableCode, i),
                AccountId = account.Id,
                Period = "2026-" + (((i - 1) % 11) + 1).ToString("D2"),
                Rate = account.InterestRate,
                Amount = account.Balance.Amount * account.InterestRate / 12m / 100m,
                PostedAt = new DateTime(2026, 11, 1).AddDays(i % 20)
            });
        }

        return accruals;
    }

    public static IReadOnlyList<ExchangeRate> CreateExchangeRates()
    {
        (string From, string To, decimal Rate)[] pairs = new[]
        {
            ("EGP", "USD", 48.50m),
            ("EGP", "EUR", 52.30m),
            ("USD", "EUR", 1.08m),
            ("EUR", "USD", 0.93m),
            ("USD", "EGP", 0.0206m),
            ("EUR", "EGP", 0.0191m)
        };
        List<ExchangeRate> rates = new();
        for (int i = 1; i <= 100; i++)
        {
            (string from, string to, decimal rate) pair = pairs[(i - 1) % pairs.Length];
            rates.Add(new ExchangeRate
            {
                Id = SeedGuid(ExchangeRateTableCode, i),
                CurrencyFrom = pair.from,
                CurrencyTo = pair.to,
                Rate = pair.rate,
                EffectiveDate = new DateTime(2026, 1, 1).AddDays((i - 1) / 6)
            });
        }

        return rates;
    }

    public static IReadOnlyList<ATM> CreateATMs()
    {
        IReadOnlyList<Branch> branches = CreateBranches();
        List<ATM> atms = new();
        for (int i = 1; i <= 100; i++)
        {
            atms.Add(new ATM
            {
                Id = SeedGuid(ATMTableCode, i),
                BranchId = branches[(i - 1) % 2].Id,
                Location = Areas[(i - 1) % Areas.Length] + " ATM " + i,
                Status = i % 9 == 0 ? ATMStatus.OutOfService : i % 7 == 0 ? ATMStatus.OutOfCash : ATMStatus.Active,
                CashAvailable = 10000 + ((i * 911) % 490000)
            });
        }

        return atms;
    }

    public static IReadOnlyList<ATMTransaction> CreateATMTransactions()
    {
        IReadOnlyList<ATM> atms = CreateATMs();
        IReadOnlyList<Account> accounts = CreateAccounts();
        IReadOnlyList<Card> cards = CreateCards();
        List<ATMTransaction> transactions = new();
        for (int i = 1; i <= 100; i++)
        {
            ATMTransactionType type = (ATMTransactionType)((i - 1) % 3);
            transactions.Add(new ATMTransaction
            {
                Id = SeedGuid(ATMTransactionTableCode, i),
                ATMId = atms[(i - 1) % atms.Count].Id,
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                CardId = cards[(i - 1) % cards.Count].Id,
                TransactionType = type,
                Amount = type == ATMTransactionType.BalanceInquiry ? 0m : 200 + ((i * 43) % 9800),
                TransactionDate = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return transactions;
    }

    public static IReadOnlyList<CustomerComplaint> CreateCustomerComplaints()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        List<CustomerComplaint> complaints = new();
        for (int i = 1; i <= 100; i++)
        {
            ComplaintStatus status = i % 2 == 0 ? ComplaintStatus.Open
                : i % 4 == 1 ? ComplaintStatus.Investigating
                : ComplaintStatus.Resolved;
            complaints.Add(new CustomerComplaint
            {
                Id = SeedGuid(CustomerComplaintTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                Subject = "Complaint " + i,
                Description = "Customer complaint number " + i + ".",
                Status = status,
                ResolvedAt = status == ComplaintStatus.Resolved ? new DateTime(2026, 10, 1).AddDays(i % 40) : null
            });
        }

        return complaints;
    }

    public static IReadOnlyList<ServiceRequest> CreateServiceRequests()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        List<ServiceRequest> requests = new();
        for (int i = 1; i <= 100; i++)
        {
            requests.Add(new ServiceRequest
            {
                Id = SeedGuid(ServiceRequestTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                RequestType = (ServiceRequestType)((i - 1) % 5),
                Status = i % 4 == 0 ? ServiceRequestStatus.Pending
                    : i % 4 == 1 ? ServiceRequestStatus.Approved
                    : i % 4 == 2 ? ServiceRequestStatus.Rejected
                    : ServiceRequestStatus.Completed,
                RequestDate = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return requests;
    }

    public static IReadOnlyList<VaultTransaction> CreateVaultTransactions()
    {
        IReadOnlyList<Branch> branches = CreateBranches();
        List<VaultTransaction> transactions = new();
        for (int i = 1; i <= 100; i++)
        {
            transactions.Add(new VaultTransaction
            {
                Id = SeedGuid(VaultTransactionTableCode, i),
                BranchId = branches[(i - 1) % 2].Id,
                TransactionType = i % 3 == 0 ? VaultTransactionType.CashOut : VaultTransactionType.CashIn,
                Amount = 5000 + ((i * 173) % 95000),
                TransactionDate = new DateTime(2026, 1, 1).AddDays(i % 320),
                Description = "Vault transaction " + i,
                Reference = "VLT-" + i.ToString("D4")
            });
        }

        return transactions;
    }

    public static IReadOnlyList<StaffLeave> CreateStaffLeaves()
    {
        IReadOnlyList<Employee> employees = CreateEmployees();
        List<StaffLeave> leaves = new();
        for (int i = 1; i <= 100; i++)
        {
            DateTime startDate = new DateTime(2026, 1, 1).AddDays(i % 300);
            leaves.Add(new StaffLeave
            {
                Id = SeedGuid(StaffLeaveTableCode, i),
                EmployeeId = employees[(i - 1) % employees.Count].Id,
                StartDate = startDate,
                EndDate = startDate.AddDays(i % 10),
                LeaveType = (LeaveType)((i - 1) % 4),
                Status = i % 4 == 0 ? LeaveStatus.Pending
                    : i % 4 == 1 ? LeaveStatus.Approved
                    : i % 4 == 2 ? LeaveStatus.Rejected
                    : LeaveStatus.Cancelled,
                Reason = "Leave reason " + i
            });
        }

        return leaves;
    }

    public static IReadOnlyList<Payroll> CreatePayrolls()
    {
        IReadOnlyList<Employee> employees = CreateEmployees();
        List<Payroll> payrolls = new();
        for (int i = 1; i <= 100; i++)
        {
            Employee employee = employees[(i - 1) % employees.Count];
            bool isPaid = i % 5 == 0;
            payrolls.Add(new Payroll
            {
                Id = SeedGuid(PayrollTableCode, i),
                EmployeeId = employee.Id,
                Month = "2026-" + (((i - 1) % 12) + 1).ToString("D2"),
                BaseSalary = employee.Salary,
                Bonus = (i * 37) % 1500,
                Deductions = (i * 23) % 800,
                PaidAt = isPaid ? new DateTime(2026, 11, 5) : null,
                IsPaid = isPaid
            });
        }

        return payrolls;
    }

    public static IReadOnlyList<AuditLog> CreateAuditLogs()
    {
        string[] userNames = new[]
        {
            "admin",
            "user002",
            "user003",
            "user004"
        };
        string[] actions = new[]
        {
            "Created",
            "Updated",
            "Deleted",
            "Login"
        };
        string[] entityNames = new[]
        {
            "Customer",
            "Account",
            "Loan",
            "Card"
        };
        List<AuditLog> logs = new();
        for (int i = 1; i <= 100; i++)
        {
            logs.Add(new AuditLog
            {
                Id = SeedGuid(AuditLogTableCode, i),
                UserName = userNames[(i - 1) % userNames.Length],
                Action = actions[(i - 1) % actions.Length],
                EntityName = entityNames[(i - 1) % entityNames.Length],
                EntityId = SeedGuid(BranchTableCode, (i % 100) + 1).ToString(),
                Details = "Audit event " + i,
                Timestamp = i % 7 == 0 ? DateTime.Today.AddHours(i % 12) : new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return logs;
    }

    public static IReadOnlyList<Notification> CreateNotifications()
    {
        IReadOnlyList<AppUser> users = CreateAppUsers();
        List<Notification> notifications = new();
        for (int i = 1; i <= 100; i++)
        {
            notifications.Add(new Notification
            {
                Id = SeedGuid(NotificationTableCode, i),
                UserId = i % 10 == 0 ? null : users[(i - 1) % users.Count].Id,
                Title = "Notification " + i,
                Message = "This is notification number " + i + ".",
                IsRead = i % 2 == 0,
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return notifications;
    }

    public static IReadOnlyList<Message> CreateMessages()
    {
        IReadOnlyList<AppUser> users = CreateAppUsers();
        List<Message> messages = new();
        for (int i = 1; i <= 100; i++)
        {
            messages.Add(new Message
            {
                Id = SeedGuid(MessageTableCode, i),
                SenderUserId = users[(i - 1) % users.Count].Id,
                ReceiverUserId = users[i % users.Count].Id,
                Subject = "Message " + i,
                Body = "Hello, this is message number " + i + ".",
                IsRead = i % 3 == 0,
                SentAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return messages;
    }

    public static IReadOnlyList<LoanCollateral> CreateLoanCollaterals()
    {
        IReadOnlyList<Loan> loans = CreateLoans();
        List<LoanCollateral> collaterals = new();
        for (int i = 1; i <= 100; i++)
        {
            CollateralStatus status = i % 4 == 0 ? CollateralStatus.Released
                : i % 4 == 1 ? CollateralStatus.Seized
                : CollateralStatus.Active;
            collaterals.Add(new LoanCollateral
            {
                Id = SeedGuid(LoanCollateralTableCode, i),
                LoanId = loans[(i - 1) % loans.Count].Id,
                CollateralType = (CollateralType)((i - 1) % 4),
                Description = "Collateral " + i,
                EstimatedValue = 5000 + ((i * 173) % 95000),
                Status = status,
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return collaterals;
    }

    public static IReadOnlyList<CreditScore> CreateCreditScores()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        DateTime anchor = new(2026, 11, 26);
        List<CreditScore> scores = new();
        for (int i = 1; i <= 100; i++)
        {
            scores.Add(new CreditScore
            {
                Id = SeedGuid(CreditScoreTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                Score = 300 + ((i * 7) % 551),
                Provider = (CreditScoreProvider)((i - 1) % 2),
                CheckedAt = anchor.AddDays(-(i % 90)),
                Notes = i % 3 == 0 ? null : "Credit score note " + i,
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return scores;
    }

    public static IReadOnlyList<JointAccount> CreateJointAccounts()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        IReadOnlyList<Customer> customers = CreateCustomers();
        List<JointAccount> jointAccounts = new();
        for (int i = 1; i <= 100; i++)
        {
            jointAccounts.Add(new JointAccount
            {
                Id = SeedGuid(JointAccountTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                CustomerId = customers[i % customers.Count].Id,
                Relationship = (Relationship)((i - 1) % 4),
                CanWithdraw = i % 3 != 0,
                AddedAt = new DateTime(2026, 1, 1).AddDays(i % 300),
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return jointAccounts;
    }

    public static IReadOnlyList<ScheduledPayment> CreateScheduledPayments()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        IReadOnlyList<Beneficiary> beneficiaries = CreateBeneficiaries();
        DateTime anchor = new(2026, 11, 26);
        List<ScheduledPayment> payments = new();
        for (int i = 1; i <= 100; i++)
        {
            DateTime paymentDate = anchor.AddDays((i % 61) - 30).Date;
            ScheduledPaymentStatus status = i % 10 == 0 ? ScheduledPaymentStatus.Cancelled
                : i % 7 == 0 ? ScheduledPaymentStatus.Failed
                : paymentDate < anchor ? ScheduledPaymentStatus.Completed
                : ScheduledPaymentStatus.Pending;
            payments.Add(new ScheduledPayment
            {
                Id = SeedGuid(ScheduledPaymentTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                BeneficiaryId = beneficiaries[(i - 1) % beneficiaries.Count].Id,
                Amount = 100 + ((i * 37) % 4900),
                PaymentDate = paymentDate,
                Status = status,
                Description = i % 4 == 0 ? null : "Scheduled payment " + i,
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return payments;
    }

    public static IReadOnlyList<InternationalTransfer> CreateInternationalTransfers()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        string[] countries = new[] { "United States", "United Kingdom", "Germany", "France", "UAE", "Saudi Arabia" };
        string[] currencies = new[] { "USD", "EUR", "GBP", "SAR", "AED" };
        List<InternationalTransfer> transfers = new();
        for (int i = 1; i <= 100; i++)
        {
            decimal amount = 1000 + ((i * 37) % 5000);
            decimal fee = Math.Max(amount * 0.01m, 50m);
            string currency = currencies[(i - 1) % currencies.Length];
            transfers.Add(new InternationalTransfer
            {
                Id = SeedGuid(InternationalTransferTableCode, i),
                FromAccountId = accounts[(i - 1) % accounts.Count].Id,
                BeneficiaryName = FirstNames[(i - 1) % FirstNames.Length] + " " + LastNames[(i * 5) % LastNames.Length],
                Country = countries[(i - 1) % countries.Length],
                SwiftCode = "BNK" + i.ToString("D4") + "EGXX",
                Currency = currency,
                Amount = new Money(amount, currency),
                Fee = fee,
                Status = (InternationalTransferStatus)((i - 1) % 4),
                TransferDate = new DateTime(2026, 1, 1).AddDays(i % 320),
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return transfers;
    }

    public static IReadOnlyList<ForeignExchangeTransaction> CreateForeignExchangeTransactions()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        (string From, string To, decimal Rate)[] pairs = new[]
        {
            ("EGP", "USD", 48.50m),
            ("EGP", "EUR", 52.30m),
            ("USD", "EUR", 1.08m),
            ("EUR", "USD", 0.93m),
            ("USD", "EGP", 0.0206m),
            ("EUR", "EGP", 0.0191m)
        };
        List<ForeignExchangeTransaction> transactions = new();
        for (int i = 1; i <= 100; i++)
        {
            (string from, string to, decimal rate) pair = pairs[(i - 1) % pairs.Length];
            decimal amount = 100 + ((i * 53) % 9900);
            transactions.Add(new ForeignExchangeTransaction
            {
                Id = SeedGuid(ForeignExchangeTransactionTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                FromCurrency = pair.from,
                ToCurrency = pair.to,
                Rate = pair.rate,
                Amount = amount,
                ConvertedAmount = amount * pair.rate,
                TransactionDate = new DateTime(2026, 1, 1).AddDays(i % 320),
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return transactions;
    }

    public static IReadOnlyList<BankGuarantee> CreateBankGuarantees()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        DateTime anchor = new(2026, 11, 26);
        List<BankGuarantee> guarantees = new();
        for (int i = 1; i <= 100; i++)
        {
            DateTime issueDate = new DateTime(2026, 1, 1).AddDays(i % 200);
            DateTime expiryDate = issueDate.AddDays(180 + (i % 180));
            GuaranteeStatus status = i % 8 == 0 ? GuaranteeStatus.Called
                : i % 12 == 0 ? GuaranteeStatus.Released
                : expiryDate < anchor ? GuaranteeStatus.Expired
                : GuaranteeStatus.Active;
            guarantees.Add(new BankGuarantee
            {
                Id = SeedGuid(BankGuaranteeTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                GuaranteeType = (GuaranteeType)((i - 1) % 3),
                Amount = 10000 + ((i * 271) % 90000),
                IssueDate = issueDate,
                ExpiryDate = expiryDate,
                Status = status,
                Beneficiary = "Beneficiary " + i + " Ltd",
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return guarantees;
    }

    public static IReadOnlyList<SafeDepositBox> CreateSafeDepositBoxes()
    {
        IReadOnlyList<Branch> branches = CreateBranches();
        IReadOnlyList<Customer> customers = CreateCustomers();
        List<SafeDepositBox> boxes = new();
        for (int i = 1; i <= 100; i++)
        {
            bool isRented = i % 4 == 0;
            DateTime? rentedFrom = isRented ? new DateTime(2026, 1, 1).AddDays(i % 200) : null;
            boxes.Add(new SafeDepositBox
            {
                Id = SeedGuid(SafeDepositBoxTableCode, i),
                BranchId = branches[(i - 1) % branches.Count].Id,
                CustomerId = isRented ? customers[(i - 1) % customers.Count].Id : null,
                BoxNumber = "BOX-" + i.ToString("D3"),
                Size = (BoxSize)((i - 1) % 3),
                AnnualFee = 500 + ((i * 7) % 1500),
                Status = isRented ? BoxStatus.Rented : BoxStatus.Available,
                RentedFrom = rentedFrom,
                RentedUntil = rentedFrom.HasValue ? rentedFrom.Value.AddYears(1) : null,
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return boxes;
    }

    public static IReadOnlyList<DebitAuthorization> CreateDebitAuthorizations()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        string[] merchants = new[] { "Amazon", "Netflix", "Spotify", "Uber", "Careem", "Jumia", "Noon", "Apple" };
        List<DebitAuthorization> authorizations = new();
        for (int i = 1; i <= 100; i++)
        {
            authorizations.Add(new DebitAuthorization
            {
                Id = SeedGuid(DebitAuthorizationTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                MerchantName = merchants[(i - 1) % merchants.Length],
                MaxAmount = 100 + ((i * 23) % 4900),
                Frequency = (DebitFrequency)((i - 1) % 3),
                IsActive = i % 5 != 0,
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return authorizations;
    }

    public static IReadOnlyList<KYCReview> CreateKYCReviews()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        List<KYCReview> reviews = new();
        for (int i = 1; i <= 100; i++)
        {
            KYCReviewStatus status = i % 3 == 0 ? KYCReviewStatus.Pending
                : i % 3 == 1 ? KYCReviewStatus.Approved
                : KYCReviewStatus.Rejected;
            reviews.Add(new KYCReview
            {
                Id = SeedGuid(KYCReviewTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                ReviewType = (KYCReviewType)((i - 1) % 3),
                Status = status,
                ReviewedBy = status == KYCReviewStatus.Pending ? null : "Reviewer " + i,
                ReviewDate = status == KYCReviewStatus.Pending ? null : new DateTime(2026, 1, 1).AddDays(i % 300),
                Notes = i % 4 == 0 ? null : "KYC review note " + i,
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return reviews;
    }

    public static IReadOnlyList<LoanRestructure> CreateLoanRestructures()
    {
        IReadOnlyList<Loan> loans = CreateLoans();
        List<LoanRestructure> restructures = new();
        for (int i = 1; i <= 100; i++)
        {
            int oldTermMonths = 12 + ((i * 3) % 48);
            decimal oldRate = 5 + ((i * 7) % 10);
            RestructureStatus status = i % 3 == 0 ? RestructureStatus.Pending
                : i % 3 == 1 ? RestructureStatus.Approved
                : RestructureStatus.Rejected;
            DateTime requestDate = new DateTime(2026, 1, 1).AddDays(i % 300);
            restructures.Add(new LoanRestructure
            {
                Id = SeedGuid(LoanRestructureTableCode, i),
                LoanId = loans[(i - 1) % loans.Count].Id,
                OldTermMonths = oldTermMonths,
                NewTermMonths = oldTermMonths + 12,
                OldRate = oldRate,
                NewRate = oldRate - 1m,
                Reason = "Restructure reason " + i,
                Status = status,
                RequestDate = requestDate,
                ApprovedAt = status == RestructureStatus.Approved ? requestDate.AddDays(7) : null,
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return restructures;
    }

    public static IReadOnlyList<CardDispute> CreateCardDisputes()
    {
        IReadOnlyList<Card> cards = CreateCards();
        IReadOnlyList<Transaction> transactions = CreateTransactions();
        List<CardDispute> disputes = new();
        for (int i = 1; i <= 100; i++)
        {
            DisputeStatus status = (DisputeStatus)((i - 1) % 4);
            DateTime filedAt = new DateTime(2026, 1, 1).AddDays(i % 300);
            decimal disputeAmount = 50 + ((i * 13) % 400);
            Transaction linkedTransaction = transactions[(i - 1) % transactions.Count];
            Guid? linkedTransactionId = i % 3 == 0 && linkedTransaction.Amount.Amount >= disputeAmount
                ? linkedTransaction.Id
                : null;
            disputes.Add(new CardDispute
            {
                Id = SeedGuid(CardDisputeTableCode, i),
                CardId = cards[(i - 1) % cards.Count].Id,
                TransactionId = linkedTransactionId,
                Amount = disputeAmount,
                Reason = (DisputeReason)((i - 1) % 4),
                Status = status,
                FiledAt = filedAt,
                ResolvedAt = status == DisputeStatus.Resolved || status == DisputeStatus.Closed ? filedAt.AddDays(10) : null,
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return disputes;
    }

    public static IReadOnlyList<InterestRateTier> CreateInterestRateTiers()
    {
        List<InterestRateTier> tiers = new();
        for (int i = 1; i <= 100; i++)
        {
            decimal minBalance = ((i - 1) / 3) * 10000m;
            DateTime effectiveFrom = new DateTime(2026, 1, 1).AddDays((i - 1) % 30);
            tiers.Add(new InterestRateTier
            {
                Id = SeedGuid(InterestRateTierTableCode, i),
                AccountType = (AccountType)((i - 1) % 3),
                MinBalance = minBalance,
                MaxBalance = minBalance + 10000m,
                Rate = 1m + ((i * 3) % 9),
                EffectiveFrom = effectiveFrom,
                EffectiveTo = i % 4 == 0 ? null : effectiveFrom.AddYears(1),
                IsActive = i % 6 != 0,
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return tiers;
    }

    public static IReadOnlyList<BranchCashLimit> CreateBranchCashLimits()
    {
        IReadOnlyList<Branch> branches = CreateBranches();
        string[] currencies = new[] { "EGP", "USD", "EUR" };
        List<BranchCashLimit> limits = new();
        for (int i = 1; i <= 100; i++)
        {
            decimal dailyLimit = 100000 + ((i * 1000) % 400000);
            limits.Add(new BranchCashLimit
            {
                Id = SeedGuid(BranchCashLimitTableCode, i),
                BranchId = branches[(i - 1) % branches.Count].Id,
                Currency = currencies[(i - 1) % currencies.Length],
                DailyLimit = dailyLimit,
                CurrentUsage = dailyLimit * (i % 80) / 100m,
                LimitDate = new DateTime(2026, 11, 1).AddDays((i - 1) % 30).Date,
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return limits;
    }

    public static IReadOnlyList<CustomerSegment> CreateCustomerSegments()
    {
        string[] names = new[] { "Retail", "Premium", "Corporate", "VIP", "Youth", "SME" };
        List<CustomerSegment> segments = new();
        for (int i = 1; i <= 100; i++)
        {
            segments.Add(new CustomerSegment
            {
                Id = SeedGuid(CustomerSegmentTableCode, i),
                SegmentCode = "SEG-" + i.ToString("D3"),
                Name = names[(i - 1) % names.Length] + " " + i,
                MinBalance = ((i - 1) % 10) * 100m,
                Description = i % 3 == 0 ? null : "Segment description " + i,
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return segments;
    }

    public static IReadOnlyList<CustomerSegmentAssignment> CreateCustomerSegmentAssignments()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<CustomerSegment> segments = CreateCustomerSegments();
        List<CustomerSegmentAssignment> assignments = new();
        for (int i = 1; i <= 100; i++)
        {
            assignments.Add(new CustomerSegmentAssignment
            {
                Id = SeedGuid(CustomerSegmentAssignmentTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                SegmentId = segments[(i - 1) % segments.Count].Id,
                AssignedAt = new DateTime(2026, 1, 1).AddDays(i % 300),
                CreatedAt = new DateTime(2026, 1, 1).AddDays(i % 320)
            });
        }

        return assignments;
    }

    public static IReadOnlyList<AccountStatement> CreateAccountStatements()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<AccountStatement> statements = new();
        decimal[] openingBalances = new[] { 15000m, 8500m, 42000m, 100000m, 3200m };
        decimal[] totalCredits = new[] { 2000m, 1500m, 5000m, 8000m, 900m };
        decimal[] totalDebits = new[] { 1200m, 800m, 3000m, 4500m, 600m };
        int[] transactionCounts = new[] { 10, 8, 15, 20, 6 };
        for (int i = 1; i <= 5; i++)
        {
            statements.Add(new AccountStatement
            {
                Id = SeedGuid(AccountStatementTableCode, i),
                AccountId = accounts[i - 1].Id,
                StatementMonth = new DateTime(2026, 11, 1),
                OpeningBalance = openingBalances[i - 1],
                ClosingBalance = openingBalances[i - 1] + totalCredits[i - 1] - totalDebits[i - 1],
                TotalCredits = totalCredits[i - 1],
                TotalDebits = totalDebits[i - 1],
                TransactionCount = transactionCounts[i - 1],
                GeneratedDate = new DateTime(2026, 12, 1),
                Status = AccountStatementStatus.Generated,
                CreatedAt = anchor.AddDays(-5)
            });
        }

        for (int i = 6; i <= 100; i++)
        {
            DateTime statementMonth = new DateTime(2026, (i - 1) % 12 + 1, 1);
            decimal openingBalance = 1000 + ((i * 97) % 9000);
            decimal credits = 500 + ((i * 53) % 4500);
            decimal debits = 300 + ((i * 41) % 3500);
            statements.Add(new AccountStatement
            {
                Id = SeedGuid(AccountStatementTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                StatementMonth = statementMonth,
                OpeningBalance = openingBalance,
                ClosingBalance = openingBalance + credits - debits,
                TotalCredits = credits,
                TotalDebits = debits,
                TransactionCount = 5 + (i % 20),
                GeneratedDate = statementMonth.AddMonths(1).AddDays(1),
                Status = (AccountStatementStatus)((i - 1) % 2),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return statements;
    }

    public static IReadOnlyList<DirectDebit> CreateDirectDebits()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        IReadOnlyList<Customer> customers = CreateCustomers();
        DateTime anchor = new DateTime(2026, 11, 26);
        string[] payees = new[] { "Electricity Company", "Water Company", "Telecom Egypt", "Internet Provider", "Insurance Company", "Gym Club" };
        List<DirectDebit> debits = new();
        decimal[] amounts = new[] { 500m, 750m, 1000m, 250m, 1200m };
        for (int i = 1; i <= 5; i++)
        {
            debits.Add(new DirectDebit
            {
                Id = SeedGuid(DirectDebitTableCode, i),
                AccountId = accounts[i - 1].Id,
                CustomerId = customers[i - 1].Id,
                PayeeName = payees[i - 1],
                Amount = new Money(amounts[i - 1], accounts[i - 1].Currency),
                Frequency = DirectDebitFrequency.Monthly,
                NextDebitDate = anchor,
                Status = DirectDebitStatus.Active,
                CreatedDate = anchor.AddDays(-30),
                CreatedAt = anchor.AddDays(-30)
            });
        }

        for (int i = 6; i <= 100; i++)
        {
            debits.Add(new DirectDebit
            {
                Id = SeedGuid(DirectDebitTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                CustomerId = customers[(i - 1) % customers.Count].Id,
                PayeeName = payees[(i - 1) % payees.Length],
                Amount = new Money(100 + ((i * 29) % 1900), accounts[(i - 1) % accounts.Count].Currency),
                Frequency = (DirectDebitFrequency)((i - 1) % 2),
                NextDebitDate = anchor.AddDays((i % 61) - 30),
                Status = (DirectDebitStatus)((i - 1) % 3),
                CreatedDate = anchor.AddDays(-((i * 3) % 180)),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return debits;
    }

    public static IReadOnlyList<OverdraftFacility> CreateOverdraftFacilities()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<OverdraftFacility> facilities = new();
        decimal[] limitAmounts = new[] { 5000m, 10000m, 15000m, 20000m, 7500m };
        decimal[] interestRates = new[] { 12m, 15m, 10m, 18m, 14m };
        for (int i = 1; i <= 5; i++)
        {
            facilities.Add(new OverdraftFacility
            {
                Id = SeedGuid(OverdraftFacilityTableCode, i),
                AccountId = accounts[i - 1].Id,
                LimitAmount = limitAmounts[i - 1],
                InterestRate = interestRates[i - 1],
                StartDate = anchor.AddDays(-90),
                ExpiryDate = anchor.AddDays(-90).AddYears(1),
                Status = OverdraftFacilityStatus.Active,
                CreatedAt = anchor.AddDays(-90)
            });
        }

        for (int i = 6; i <= 100; i++)
        {
            DateTime startDate = anchor.AddDays(-((i * 7) % 300));
            facilities.Add(new OverdraftFacility
            {
                Id = SeedGuid(OverdraftFacilityTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                LimitAmount = 1000 + ((i * 113) % 9000),
                InterestRate = 5 + (i % 20),
                StartDate = startDate,
                ExpiryDate = startDate.AddYears(1),
                Status = (OverdraftFacilityStatus)((i - 1) % 3),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return facilities;
    }

    public static IReadOnlyList<LoanApplication> CreateLoanApplications()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<Employee> employees = CreateEmployees();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<LoanApplication> applications = new();
        LoanType[] loanTypes = new[] { LoanType.Personal, LoanType.Mortgage, LoanType.Auto, LoanType.Business, LoanType.Personal };
        decimal[] requestedAmounts = new[] { 50000m, 250000m, 120000m, 800000m, 75000m };
        int[] termMonths = new[] { 12, 24, 36, 60, 18 };
        decimal[] interestRates = new[] { 12m, 10m, 14m, 9m, 11m };
        decimal[] monthlyIncomes = new[] { 15000m, 30000m, 20000m, 60000m, 18000m };
        for (int i = 1; i <= 5; i++)
        {
            applications.Add(new LoanApplication
            {
                Id = SeedGuid(LoanApplicationTableCode, i),
                CustomerId = customers[i - 1].Id,
                LoanType = loanTypes[i - 1],
                RequestedAmount = requestedAmounts[i - 1],
                TermMonths = termMonths[i - 1],
                InterestRate = interestRates[i - 1],
                MonthlyIncome = monthlyIncomes[i - 1],
                Status = LoanApplicationStatus.Submitted,
                AppliedDate = anchor.AddDays(-10),
                DecisionDate = null,
                ReviewedBy = null,
                CreatedAt = anchor.AddDays(-10)
            });
        }

        for (int i = 6; i <= 100; i++)
        {
            LoanApplicationStatus status = (LoanApplicationStatus)((i - 1) % 4);
            DateTime appliedDate = anchor.AddDays(-((i * 5) % 200));
            applications.Add(new LoanApplication
            {
                Id = SeedGuid(LoanApplicationTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                LoanType = (LoanType)((i - 1) % 4),
                RequestedAmount = 10000 + ((i * 733) % 490000),
                TermMonths = 12 + ((i * 7) % 48),
                InterestRate = 8 + (i % 10),
                MonthlyIncome = 5000 + ((i * 211) % 45000),
                Status = status,
                AppliedDate = appliedDate,
                DecisionDate = status == LoanApplicationStatus.Approved || status == LoanApplicationStatus.Rejected ? appliedDate.AddDays(5) : null,
                ReviewedBy = status == LoanApplicationStatus.Approved || status == LoanApplicationStatus.Rejected ? employees[(i - 1) % employees.Count].Id : null,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return applications;
    }

    public static IReadOnlyList<CardTransaction> CreateCardTransactions()
    {
        IReadOnlyList<Card> cards = CreateCards();
        string[] merchants = new[] { "Carrefour", "Amazon", "Uber", "Netflix", "Jumia", "Starbucks", "Shell", "McDonald's" };
        string[] categories = new[] { "Shopping", "Food", "Transport", "Entertainment", "Fuel" };
        string[] currencies = new[] { "USD", "EUR", "EGP" };
        DateTime anchor = new(2026, 11, 26);
        List<CardTransaction> transactions = new();
        transactions.Add(new CardTransaction
        {
            Id = SeedGuid(CardTransactionTableCode, 1),
            CardId = cards[0].Id,
            MerchantName = "Carrefour",
            Amount = 250m,
            Currency = "EGP",
            TransactionDate = anchor.AddDays(-5),
            Status = CardTransactionStatus.Completed,
            Category = "Shopping",
            RefundedDate = null,
            CreatedAt = anchor.AddDays(-5)
        });
        transactions.Add(new CardTransaction
        {
            Id = SeedGuid(CardTransactionTableCode, 2),
            CardId = cards[1].Id,
            MerchantName = "Amazon",
            Amount = 1200m,
            Currency = "USD",
            TransactionDate = anchor.AddDays(-5),
            Status = CardTransactionStatus.Completed,
            Category = "Shopping",
            RefundedDate = null,
            CreatedAt = anchor.AddDays(-5)
        });
        transactions.Add(new CardTransaction
        {
            Id = SeedGuid(CardTransactionTableCode, 3),
            CardId = cards[2].Id,
            MerchantName = "Uber",
            Amount = 85m,
            Currency = "EGP",
            TransactionDate = anchor.AddDays(-5),
            Status = CardTransactionStatus.Completed,
            Category = "Transport",
            RefundedDate = null,
            CreatedAt = anchor.AddDays(-5)
        });
        transactions.Add(new CardTransaction
        {
            Id = SeedGuid(CardTransactionTableCode, 4),
            CardId = cards[3].Id,
            MerchantName = "Netflix",
            Amount = 199m,
            Currency = "USD",
            TransactionDate = anchor.AddDays(-5),
            Status = CardTransactionStatus.Completed,
            Category = "Entertainment",
            RefundedDate = null,
            CreatedAt = anchor.AddDays(-5)
        });
        transactions.Add(new CardTransaction
        {
            Id = SeedGuid(CardTransactionTableCode, 5),
            CardId = cards[4].Id,
            MerchantName = "Jumia",
            Amount = 3400m,
            Currency = "EGP",
            TransactionDate = anchor.AddDays(-5),
            Status = CardTransactionStatus.Completed,
            Category = "Shopping",
            RefundedDate = null,
            CreatedAt = anchor.AddDays(-5)
        });
        for (int i = 6; i <= 100; i++)
        {
            CardTransactionStatus status = (CardTransactionStatus)((i - 1) % 3);
            DateTime transactionDate = anchor.AddDays(-((i * 3) % 180));
            transactions.Add(new CardTransaction
            {
                Id = SeedGuid(CardTransactionTableCode, i),
                CardId = cards[(i - 1) % cards.Count].Id,
                MerchantName = merchants[(i - 1) % merchants.Length],
                Amount = 50 + ((i * 31) % 4950),
                Currency = currencies[(i - 1) % currencies.Length],
                TransactionDate = transactionDate,
                Status = status,
                Category = categories[(i - 1) % categories.Length],
                RefundedDate = status == CardTransactionStatus.Refunded ? transactionDate.AddDays(2) : null,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return transactions;
    }

    public static IReadOnlyList<WireTransfer> CreateWireTransfers()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new(2026, 11, 26);
        List<WireTransfer> transfers = new();
        transfers.Add(new WireTransfer
        {
            Id = SeedGuid(WireTransferTableCode, 1),
            FromAccountId = accounts[0].Id,
            ToAccountId = accounts[1].Id,
            Amount = new Money(5000m, accounts[0].Currency),
            Fee = Math.Max(5000m * 0.005m, 10m),
            Reference = "WIRE-100001",
            Status = WireTransferStatus.Pending,
            TransferDate = anchor.AddDays(-3),
            ValueDate = anchor.AddDays(-2),
            CreatedAt = anchor.AddDays(-3)
        });
        transfers.Add(new WireTransfer
        {
            Id = SeedGuid(WireTransferTableCode, 2),
            FromAccountId = accounts[1].Id,
            ToAccountId = accounts[2].Id,
            Amount = new Money(10000m, accounts[1].Currency),
            Fee = Math.Max(10000m * 0.005m, 10m),
            Reference = "WIRE-100002",
            Status = WireTransferStatus.Approved,
            TransferDate = anchor.AddDays(-3),
            ValueDate = anchor.AddDays(-2),
            CreatedAt = anchor.AddDays(-3)
        });
        transfers.Add(new WireTransfer
        {
            Id = SeedGuid(WireTransferTableCode, 3),
            FromAccountId = accounts[2].Id,
            ToAccountId = accounts[3].Id,
            Amount = new Money(2500m, accounts[2].Currency),
            Fee = Math.Max(2500m * 0.005m, 10m),
            Reference = "WIRE-100003",
            Status = WireTransferStatus.Completed,
            TransferDate = anchor.AddDays(-3),
            ValueDate = anchor.AddDays(-2),
            CreatedAt = anchor.AddDays(-3)
        });
        transfers.Add(new WireTransfer
        {
            Id = SeedGuid(WireTransferTableCode, 4),
            FromAccountId = accounts[3].Id,
            ToAccountId = accounts[4].Id,
            Amount = new Money(7500m, accounts[3].Currency),
            Fee = Math.Max(7500m * 0.005m, 10m),
            Reference = "WIRE-100004",
            Status = WireTransferStatus.Rejected,
            TransferDate = anchor.AddDays(-3),
            ValueDate = anchor.AddDays(-2),
            CreatedAt = anchor.AddDays(-3)
        });
        transfers.Add(new WireTransfer
        {
            Id = SeedGuid(WireTransferTableCode, 5),
            FromAccountId = accounts[4].Id,
            ToAccountId = accounts[5].Id,
            Amount = new Money(15000m, accounts[4].Currency),
            Fee = Math.Max(15000m * 0.005m, 10m),
            Reference = "WIRE-100005",
            Status = WireTransferStatus.Pending,
            TransferDate = anchor.AddDays(-3),
            ValueDate = anchor.AddDays(-2),
            CreatedAt = anchor.AddDays(-3)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal amount = 500 + ((i * 67) % 9500);
            decimal fee = Math.Round(Math.Max(amount * 0.005m, 10m), 2, MidpointRounding.AwayFromZero);
            DateTime transferDate = anchor.AddDays(-((i * 2) % 120));
            transfers.Add(new WireTransfer
            {
                Id = SeedGuid(WireTransferTableCode, i),
                FromAccountId = accounts[(i - 1) % accounts.Count].Id,
                ToAccountId = accounts[i % accounts.Count].Id,
                Amount = new Money(amount, accounts[(i - 1) % accounts.Count].Currency),
                Fee = fee,
                Reference = "WIRE-" + (100000 + i),
                Status = (WireTransferStatus)((i - 1) % 4),
                TransferDate = transferDate,
                ValueDate = transferDate.AddDays(1),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return transfers;
    }

    public static IReadOnlyList<MobileBankingSession> CreateMobileBankingSessions()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        string[] models = new[] { "iPhone 15", "Samsung S24", "Pixel 8", "Xiaomi 13" };
        DateTime anchor = new(2026, 11, 26);
        List<MobileBankingSession> sessions = new();
        sessions.Add(new MobileBankingSession
        {
            Id = SeedGuid(MobileBankingSessionTableCode, 1),
            CustomerId = customers[0].Id,
            DeviceId = "DEV-000001",
            DeviceModel = "iPhone 15",
            IpAddress = "192.168.1.10",
            LoginDate = anchor.AddHours(-5),
            LogoutDate = null,
            Status = MobileSessionStatus.Active,
            CreatedAt = anchor.AddHours(-5)
        });
        sessions.Add(new MobileBankingSession
        {
            Id = SeedGuid(MobileBankingSessionTableCode, 2),
            CustomerId = customers[1].Id,
            DeviceId = "DEV-000002",
            DeviceModel = "Samsung S24",
            IpAddress = "192.168.1.11",
            LoginDate = anchor.AddHours(-5),
            LogoutDate = null,
            Status = MobileSessionStatus.Active,
            CreatedAt = anchor.AddHours(-5)
        });
        sessions.Add(new MobileBankingSession
        {
            Id = SeedGuid(MobileBankingSessionTableCode, 3),
            CustomerId = customers[2].Id,
            DeviceId = "DEV-000003",
            DeviceModel = "Pixel 8",
            IpAddress = "192.168.1.12",
            LoginDate = anchor.AddHours(-5),
            LogoutDate = null,
            Status = MobileSessionStatus.Active,
            CreatedAt = anchor.AddHours(-5)
        });
        sessions.Add(new MobileBankingSession
        {
            Id = SeedGuid(MobileBankingSessionTableCode, 4),
            CustomerId = customers[3].Id,
            DeviceId = "DEV-000004",
            DeviceModel = "Xiaomi 13",
            IpAddress = "192.168.1.13",
            LoginDate = anchor.AddHours(-5),
            LogoutDate = null,
            Status = MobileSessionStatus.Active,
            CreatedAt = anchor.AddHours(-5)
        });
        sessions.Add(new MobileBankingSession
        {
            Id = SeedGuid(MobileBankingSessionTableCode, 5),
            CustomerId = customers[4].Id,
            DeviceId = "DEV-000005",
            DeviceModel = "iPhone 15",
            IpAddress = "192.168.1.14",
            LoginDate = anchor.AddHours(-5),
            LogoutDate = null,
            Status = MobileSessionStatus.Active,
            CreatedAt = anchor.AddHours(-5)
        });
        for (int i = 6; i <= 100; i++)
        {
            MobileSessionStatus status = (MobileSessionStatus)((i - 1) % 3);
            DateTime loginDate = anchor.AddDays(-((i * 2) % 60)).AddHours(i % 24);
            sessions.Add(new MobileBankingSession
            {
                Id = SeedGuid(MobileBankingSessionTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                DeviceId = "DEV-" + i.ToString("D6"),
                DeviceModel = models[(i - 1) % models.Length],
                IpAddress = "192.168.1." + (((i % 250) + 1).ToString()),
                LoginDate = loginDate,
                LogoutDate = status != MobileSessionStatus.Active ? loginDate.AddHours(2) : null,
                Status = status,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return sessions;
    }

    public static IReadOnlyList<AccountFreeze> CreateAccountFreezes()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        IReadOnlyList<Employee> employees = CreateEmployees();
        string[] reasons = new[] { "Court order", "Suspicious activity", "Customer request", "Fraud investigation" };
        DateTime anchor = new(2026, 11, 26);
        List<AccountFreeze> freezes = new();
        freezes.Add(new AccountFreeze
        {
            Id = SeedGuid(AccountFreezeTableCode, 1),
            AccountId = accounts[0].Id,
            Reason = "Court order",
            FrozenBy = employees[0].Id,
            FrozenDate = anchor.AddDays(-15),
            ReleasedDate = null,
            Status = AccountFreezeStatus.Active,
            CreatedAt = anchor.AddDays(-15)
        });
        freezes.Add(new AccountFreeze
        {
            Id = SeedGuid(AccountFreezeTableCode, 2),
            AccountId = accounts[1].Id,
            Reason = "Suspicious activity",
            FrozenBy = employees[1].Id,
            FrozenDate = anchor.AddDays(-15),
            ReleasedDate = null,
            Status = AccountFreezeStatus.Active,
            CreatedAt = anchor.AddDays(-15)
        });
        freezes.Add(new AccountFreeze
        {
            Id = SeedGuid(AccountFreezeTableCode, 3),
            AccountId = accounts[2].Id,
            Reason = "Customer request",
            FrozenBy = employees[2].Id,
            FrozenDate = anchor.AddDays(-15),
            ReleasedDate = null,
            Status = AccountFreezeStatus.Active,
            CreatedAt = anchor.AddDays(-15)
        });
        freezes.Add(new AccountFreeze
        {
            Id = SeedGuid(AccountFreezeTableCode, 4),
            AccountId = accounts[3].Id,
            Reason = "Fraud investigation",
            FrozenBy = employees[3].Id,
            FrozenDate = anchor.AddDays(-15),
            ReleasedDate = null,
            Status = AccountFreezeStatus.Active,
            CreatedAt = anchor.AddDays(-15)
        });
        freezes.Add(new AccountFreeze
        {
            Id = SeedGuid(AccountFreezeTableCode, 5),
            AccountId = accounts[4].Id,
            Reason = "Court order",
            FrozenBy = employees[4].Id,
            FrozenDate = anchor.AddDays(-15),
            ReleasedDate = null,
            Status = AccountFreezeStatus.Active,
            CreatedAt = anchor.AddDays(-15)
        });
        for (int i = 6; i <= 100; i++)
        {
            AccountFreezeStatus status = (AccountFreezeStatus)((i - 1) % 2);
            DateTime frozenDate = anchor.AddDays(-((i * 4) % 150));
            freezes.Add(new AccountFreeze
            {
                Id = SeedGuid(AccountFreezeTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                Reason = reasons[(i - 1) % reasons.Length],
                FrozenBy = employees[(i - 1) % employees.Count].Id,
                FrozenDate = frozenDate,
                ReleasedDate = status == AccountFreezeStatus.Released ? frozenDate.AddDays(10) : null,
                Status = status,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return freezes;
    }

    public static IReadOnlyList<FraudAlert> CreateFraudAlerts()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new(2026, 11, 26);
        List<FraudAlert> alerts = new();
        alerts.Add(new FraudAlert
        {
            Id = SeedGuid(FraudAlertTableCode, 1),
            AccountId = accounts[0].Id,
            AlertType = FraudAlertType.UnusualAmount,
            RiskScore = 85,
            Description = "Unusual amount on account 1000000001",
            Status = FraudAlertStatus.Open,
            CreatedDate = anchor.AddDays(-2),
            ResolvedDate = null,
            CreatedAt = anchor.AddDays(-2)
        });
        alerts.Add(new FraudAlert
        {
            Id = SeedGuid(FraudAlertTableCode, 2),
            AccountId = accounts[1].Id,
            AlertType = FraudAlertType.MultipleFailedLogins,
            RiskScore = 45,
            Description = "Multiple failed logins on account 1000000002",
            Status = FraudAlertStatus.Open,
            CreatedDate = anchor.AddDays(-2),
            ResolvedDate = null,
            CreatedAt = anchor.AddDays(-2)
        });
        alerts.Add(new FraudAlert
        {
            Id = SeedGuid(FraudAlertTableCode, 3),
            AccountId = accounts[2].Id,
            AlertType = FraudAlertType.NewDevice,
            RiskScore = 92,
            Description = "New device login on account 1000000003",
            Status = FraudAlertStatus.Open,
            CreatedDate = anchor.AddDays(-2),
            ResolvedDate = null,
            CreatedAt = anchor.AddDays(-2)
        });
        alerts.Add(new FraudAlert
        {
            Id = SeedGuid(FraudAlertTableCode, 4),
            AccountId = accounts[3].Id,
            AlertType = FraudAlertType.ForeignCountry,
            RiskScore = 60,
            Description = "Foreign country transaction on account 1000000004",
            Status = FraudAlertStatus.Open,
            CreatedDate = anchor.AddDays(-2),
            ResolvedDate = null,
            CreatedAt = anchor.AddDays(-2)
        });
        alerts.Add(new FraudAlert
        {
            Id = SeedGuid(FraudAlertTableCode, 5),
            AccountId = accounts[4].Id,
            AlertType = FraudAlertType.UnusualAmount,
            RiskScore = 30,
            Description = "Unusual amount on account 1000000005",
            Status = FraudAlertStatus.Open,
            CreatedDate = anchor.AddDays(-2),
            ResolvedDate = null,
            CreatedAt = anchor.AddDays(-2)
        });
        for (int i = 6; i <= 100; i++)
        {
            FraudAlertType alertType = (FraudAlertType)((i - 1) % 4);
            FraudAlertStatus status = (FraudAlertStatus)((i - 1) % 4);
            DateTime createdDate = anchor.AddDays(-((i * 3) % 90));
            alerts.Add(new FraudAlert
            {
                Id = SeedGuid(FraudAlertTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                AlertType = alertType,
                RiskScore = (i * 7) % 101,
                Description = alertType.ToString() + " detected on account " + accounts[(i - 1) % accounts.Count].AccountNumber,
                Status = status,
                CreatedDate = createdDate,
                ResolvedDate = status == FraudAlertStatus.Resolved ? createdDate.AddDays(3) : null,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return alerts;
    }

    public static IReadOnlyList<InterestRateChange> CreateInterestRateChanges()
    {
        IReadOnlyList<Employee> employees = CreateEmployees();
        DateTime anchor = new(2026, 11, 26);
        string[] reasons = new[] { "Market adjustment", "Central bank decision", "Promotional rate" };
        List<InterestRateChange> changes = new();
        changes.Add(new InterestRateChange
        {
            Id = SeedGuid(InterestRateChangeTableCode, 1),
            RateType = InterestRateChangeType.Savings,
            OldRate = 10m,
            NewRate = 12m,
            EffectiveDate = anchor.AddDays(-30),
            ChangedBy = employees[0].Id,
            Reason = "Market adjustment",
            CreatedAt = anchor.AddDays(-30)
        });
        changes.Add(new InterestRateChange
        {
            Id = SeedGuid(InterestRateChangeTableCode, 2),
            RateType = InterestRateChangeType.Loan,
            OldRate = 15m,
            NewRate = 14m,
            EffectiveDate = anchor.AddDays(-30),
            ChangedBy = employees[1].Id,
            Reason = "Central bank decision",
            CreatedAt = anchor.AddDays(-30)
        });
        changes.Add(new InterestRateChange
        {
            Id = SeedGuid(InterestRateChangeTableCode, 3),
            RateType = InterestRateChangeType.TermDeposit,
            OldRate = 12m,
            NewRate = 13m,
            EffectiveDate = anchor.AddDays(-30),
            ChangedBy = employees[2].Id,
            Reason = "Promotional rate",
            CreatedAt = anchor.AddDays(-30)
        });
        changes.Add(new InterestRateChange
        {
            Id = SeedGuid(InterestRateChangeTableCode, 4),
            RateType = InterestRateChangeType.Savings,
            OldRate = 9m,
            NewRate = 11m,
            EffectiveDate = anchor.AddDays(-30),
            ChangedBy = employees[3].Id,
            Reason = "Market adjustment",
            CreatedAt = anchor.AddDays(-30)
        });
        changes.Add(new InterestRateChange
        {
            Id = SeedGuid(InterestRateChangeTableCode, 5),
            RateType = InterestRateChangeType.Loan,
            OldRate = 16m,
            NewRate = 15m,
            EffectiveDate = anchor.AddDays(-30),
            ChangedBy = employees[4].Id,
            Reason = "Central bank decision",
            CreatedAt = anchor.AddDays(-30)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal oldRate = 5 + (i % 10);
            decimal newRate = oldRate + ((i % 2 == 0) ? (i % 4) + 1 : -((i % 3) + 1));
            changes.Add(new InterestRateChange
            {
                Id = SeedGuid(InterestRateChangeTableCode, i),
                RateType = (InterestRateChangeType)((i - 1) % 3),
                OldRate = oldRate,
                NewRate = newRate,
                EffectiveDate = anchor.AddDays(-((i * 6) % 240)),
                ChangedBy = employees[(i - 1) % employees.Count].Id,
                Reason = reasons[(i - 1) % reasons.Length],
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return changes;
    }

    public static IReadOnlyList<BranchTarget> CreateBranchTargets()
    {
        IReadOnlyList<Branch> branches = CreateBranches();
        List<BranchTarget> targets = new();
        targets.Add(new BranchTarget
        {
            Id = SeedGuid(BranchTargetTableCode, 1),
            BranchId = branches[0].Id,
            TargetMonth = new DateTime(2026, 11, 1),
            TargetDeposits = 500000m,
            TargetLoans = 200000m,
            ActualDeposits = 450000m,
            ActualLoans = 180000m,
            CreatedDate = new DateTime(2026, 10, 27),
            CreatedAt = new DateTime(2026, 10, 27)
        });
        targets.Add(new BranchTarget
        {
            Id = SeedGuid(BranchTargetTableCode, 2),
            BranchId = branches[1].Id,
            TargetMonth = new DateTime(2026, 11, 1),
            TargetDeposits = 750000m,
            TargetLoans = 300000m,
            ActualDeposits = 600000m,
            ActualLoans = 240000m,
            CreatedDate = new DateTime(2026, 10, 27),
            CreatedAt = new DateTime(2026, 10, 27)
        });
        targets.Add(new BranchTarget
        {
            Id = SeedGuid(BranchTargetTableCode, 3),
            BranchId = branches[2].Id,
            TargetMonth = new DateTime(2026, 11, 1),
            TargetDeposits = 600000m,
            TargetLoans = 250000m,
            ActualDeposits = 570000m,
            ActualLoans = 225000m,
            CreatedDate = new DateTime(2026, 10, 27),
            CreatedAt = new DateTime(2026, 10, 27)
        });
        targets.Add(new BranchTarget
        {
            Id = SeedGuid(BranchTargetTableCode, 4),
            BranchId = branches[3].Id,
            TargetMonth = new DateTime(2026, 11, 1),
            TargetDeposits = 900000m,
            TargetLoans = 400000m,
            ActualDeposits = 630000m,
            ActualLoans = 280000m,
            CreatedDate = new DateTime(2026, 10, 27),
            CreatedAt = new DateTime(2026, 10, 27)
        });
        targets.Add(new BranchTarget
        {
            Id = SeedGuid(BranchTargetTableCode, 5),
            BranchId = branches[4].Id,
            TargetMonth = new DateTime(2026, 11, 1),
            TargetDeposits = 450000m,
            TargetLoans = 180000m,
            ActualDeposits = 382500m,
            ActualLoans = 153000m,
            CreatedDate = new DateTime(2026, 10, 27),
            CreatedAt = new DateTime(2026, 10, 27)
        });
        for (int i = 6; i <= 100; i++)
        {
            DateTime targetMonth = new(2026, (i - 1) % 12 + 1, 1);
            decimal targetDeposits = 100000 + ((i * 1371) % 900000);
            decimal targetLoans = 50000 + ((i * 911) % 450000);
            targets.Add(new BranchTarget
            {
                Id = SeedGuid(BranchTargetTableCode, i),
                BranchId = branches[(i - 1) % branches.Count].Id,
                TargetMonth = targetMonth,
                TargetDeposits = targetDeposits,
                TargetLoans = targetLoans,
                ActualDeposits = targetDeposits * (60 + (i % 40)) / 100,
                ActualLoans = targetLoans * (50 + (i % 50)) / 100,
                CreatedDate = targetMonth.AddDays(-5),
                CreatedAt = targetMonth.AddDays(-5)
            });
        }

        return targets;
    }

    public static IReadOnlyList<CustomerNote> CreateCustomerNotes()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<Employee> employees = CreateEmployees();
        DateTime anchor = new(2026, 11, 26);
        string[] notes = new[] { "Called customer to confirm appointment.", "Customer requested callback.", "Follow up on loan application.", "Customer updated contact details.", "Complaint follow-up call." };
        List<CustomerNote> customerNotes = new();
        customerNotes.Add(new CustomerNote
        {
            Id = SeedGuid(CustomerNoteTableCode, 1),
            CustomerId = customers[0].Id,
            EmployeeId = employees[0].Id,
            Note = notes[0],
            Category = CustomerNoteCategory.General,
            CreatedDate = anchor.AddDays(-7),
            IsPinned = false,
            CreatedAt = anchor.AddDays(-7)
        });
        customerNotes.Add(new CustomerNote
        {
            Id = SeedGuid(CustomerNoteTableCode, 2),
            CustomerId = customers[1].Id,
            EmployeeId = employees[1].Id,
            Note = notes[1],
            Category = CustomerNoteCategory.Complaint,
            CreatedDate = anchor.AddDays(-7),
            IsPinned = true,
            CreatedAt = anchor.AddDays(-7)
        });
        customerNotes.Add(new CustomerNote
        {
            Id = SeedGuid(CustomerNoteTableCode, 3),
            CustomerId = customers[2].Id,
            EmployeeId = employees[2].Id,
            Note = notes[2],
            Category = CustomerNoteCategory.FollowUp,
            CreatedDate = anchor.AddDays(-7),
            IsPinned = false,
            CreatedAt = anchor.AddDays(-7)
        });
        customerNotes.Add(new CustomerNote
        {
            Id = SeedGuid(CustomerNoteTableCode, 4),
            CustomerId = customers[3].Id,
            EmployeeId = employees[3].Id,
            Note = notes[3],
            Category = CustomerNoteCategory.General,
            CreatedDate = anchor.AddDays(-7),
            IsPinned = false,
            CreatedAt = anchor.AddDays(-7)
        });
        customerNotes.Add(new CustomerNote
        {
            Id = SeedGuid(CustomerNoteTableCode, 5),
            CustomerId = customers[4].Id,
            EmployeeId = employees[4].Id,
            Note = notes[4],
            Category = CustomerNoteCategory.Complaint,
            CreatedDate = anchor.AddDays(-7),
            IsPinned = false,
            CreatedAt = anchor.AddDays(-7)
        });
        for (int i = 6; i <= 100; i++)
        {
            customerNotes.Add(new CustomerNote
            {
                Id = SeedGuid(CustomerNoteTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                EmployeeId = employees[(i - 1) % employees.Count].Id,
                Note = notes[(i - 1) % notes.Length],
                Category = (CustomerNoteCategory)((i - 1) % 3),
                CreatedDate = anchor.AddDays(-((i * 3) % 120)),
                IsPinned = i % 10 == 0,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return customerNotes;
    }

    public static IReadOnlyList<DocumentVerification> CreateDocumentVerifications()
    {
        IReadOnlyList<CustomerDocument> documents = CreateCustomerDocuments();
        IReadOnlyList<Employee> employees = CreateEmployees();
        DateTime anchor = new DateTime(2026, 11, 26);
        string[] notes = new[] { "Document is clear.", "Needs clearer copy.", "Verified against original." };
        List<DocumentVerification> verifications = new();
        verifications.Add(new DocumentVerification
        {
            Id = SeedGuid(DocumentVerificationTableCode, 1),
            CustomerDocumentId = documents[0].Id,
            VerifiedBy = employees[0].Id,
            VerificationDate = anchor.AddDays(-5),
            Status = DocumentVerificationStatus.Pending,
            Notes = notes[0],
            CreatedAt = anchor.AddDays(-5)
        });
        verifications.Add(new DocumentVerification
        {
            Id = SeedGuid(DocumentVerificationTableCode, 2),
            CustomerDocumentId = documents[1].Id,
            VerifiedBy = employees[1].Id,
            VerificationDate = anchor.AddDays(-5),
            Status = DocumentVerificationStatus.Verified,
            Notes = notes[1],
            CreatedAt = anchor.AddDays(-5)
        });
        verifications.Add(new DocumentVerification
        {
            Id = SeedGuid(DocumentVerificationTableCode, 3),
            CustomerDocumentId = documents[2].Id,
            VerifiedBy = employees[2].Id,
            VerificationDate = anchor.AddDays(-5),
            Status = DocumentVerificationStatus.Rejected,
            Notes = notes[2],
            CreatedAt = anchor.AddDays(-5)
        });
        verifications.Add(new DocumentVerification
        {
            Id = SeedGuid(DocumentVerificationTableCode, 4),
            CustomerDocumentId = documents[3].Id,
            VerifiedBy = employees[3].Id,
            VerificationDate = anchor.AddDays(-5),
            Status = DocumentVerificationStatus.Pending,
            Notes = notes[0],
            CreatedAt = anchor.AddDays(-5)
        });
        verifications.Add(new DocumentVerification
        {
            Id = SeedGuid(DocumentVerificationTableCode, 5),
            CustomerDocumentId = documents[4].Id,
            VerifiedBy = employees[4].Id,
            VerificationDate = anchor.AddDays(-5),
            Status = DocumentVerificationStatus.Verified,
            Notes = notes[1],
            CreatedAt = anchor.AddDays(-5)
        });
        for (int i = 6; i <= 100; i++)
        {
            verifications.Add(new DocumentVerification
            {
                Id = SeedGuid(DocumentVerificationTableCode, i),
                CustomerDocumentId = documents[(i - 1) % documents.Count].Id,
                VerifiedBy = employees[(i - 1) % employees.Count].Id,
                VerificationDate = anchor.AddDays(-((i * 2) % 100)),
                Status = (DocumentVerificationStatus)((i - 1) % 3),
                Notes = notes[(i - 1) % notes.Length],
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return verifications;
    }

    public static IReadOnlyList<SmsLog> CreateSmsLogs()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        DateTime anchor = new DateTime(2026, 11, 26);
        string[] messages = new[] { "Your OTP is 123456.", "Your transaction was successful.", "Reminder: your installment is due.", "New offer just for you." };
        List<SmsLog> smsLogs = new();
        smsLogs.Add(new SmsLog
        {
            Id = SeedGuid(SmsLogTableCode, 1),
            CustomerId = customers[0].Id,
            PhoneNumber = "01110000001",
            Message = messages[0],
            SentDate = anchor.AddHours(-3),
            Status = SmsStatus.Sent,
            Purpose = SmsPurpose.OTP,
            CreatedAt = anchor.AddHours(-3)
        });
        smsLogs.Add(new SmsLog
        {
            Id = SeedGuid(SmsLogTableCode, 2),
            CustomerId = customers[1].Id,
            PhoneNumber = "01110000002",
            Message = messages[1],
            SentDate = anchor.AddHours(-3),
            Status = SmsStatus.Delivered,
            Purpose = SmsPurpose.Alert,
            CreatedAt = anchor.AddHours(-3)
        });
        smsLogs.Add(new SmsLog
        {
            Id = SeedGuid(SmsLogTableCode, 3),
            CustomerId = customers[2].Id,
            PhoneNumber = "01110000003",
            Message = messages[2],
            SentDate = anchor.AddHours(-3),
            Status = SmsStatus.Sent,
            Purpose = SmsPurpose.OTP,
            CreatedAt = anchor.AddHours(-3)
        });
        smsLogs.Add(new SmsLog
        {
            Id = SeedGuid(SmsLogTableCode, 4),
            CustomerId = customers[3].Id,
            PhoneNumber = "01110000004",
            Message = messages[3],
            SentDate = anchor.AddHours(-3),
            Status = SmsStatus.Failed,
            Purpose = SmsPurpose.Marketing,
            CreatedAt = anchor.AddHours(-3)
        });
        smsLogs.Add(new SmsLog
        {
            Id = SeedGuid(SmsLogTableCode, 5),
            CustomerId = customers[4].Id,
            PhoneNumber = "01110000005",
            Message = messages[0],
            SentDate = anchor.AddHours(-3),
            Status = SmsStatus.Delivered,
            Purpose = SmsPurpose.Alert,
            CreatedAt = anchor.AddHours(-3)
        });
        for (int i = 6; i <= 100; i++)
        {
            smsLogs.Add(new SmsLog
            {
                Id = SeedGuid(SmsLogTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                PhoneNumber = customers[(i - 1) % customers.Count].Mobile,
                Message = messages[(i - 1) % messages.Length],
                SentDate = anchor.AddDays(-((i * 2) % 90)).AddHours(i % 24),
                Status = (SmsStatus)((i - 1) % 3),
                Purpose = (SmsPurpose)((i - 1) % 3),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return smsLogs;
    }

    public static IReadOnlyList<ChequeBook> CreateChequeBooks()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<ChequeBook> chequeBooks = new();
        chequeBooks.Add(new ChequeBook
        {
            Id = SeedGuid(ChequeBookTableCode, 1),
            AccountId = accounts[0].Id,
            ChequeBookNumber = "CB-200001",
            StartChequeNumber = 1000,
            EndChequeNumber = 1024,
            IssuedDate = anchor.AddDays(-60),
            Status = ChequeBookStatus.Issued,
            CreatedAt = anchor.AddDays(-60)
        });
        chequeBooks.Add(new ChequeBook
        {
            Id = SeedGuid(ChequeBookTableCode, 2),
            AccountId = accounts[1].Id,
            ChequeBookNumber = "CB-200002",
            StartChequeNumber = 1025,
            EndChequeNumber = 1049,
            IssuedDate = anchor.AddDays(-60),
            Status = ChequeBookStatus.Active,
            CreatedAt = anchor.AddDays(-60)
        });
        chequeBooks.Add(new ChequeBook
        {
            Id = SeedGuid(ChequeBookTableCode, 3),
            AccountId = accounts[2].Id,
            ChequeBookNumber = "CB-200003",
            StartChequeNumber = 1050,
            EndChequeNumber = 1074,
            IssuedDate = anchor.AddDays(-60),
            Status = ChequeBookStatus.Exhausted,
            CreatedAt = anchor.AddDays(-60)
        });
        chequeBooks.Add(new ChequeBook
        {
            Id = SeedGuid(ChequeBookTableCode, 4),
            AccountId = accounts[3].Id,
            ChequeBookNumber = "CB-200004",
            StartChequeNumber = 1075,
            EndChequeNumber = 1099,
            IssuedDate = anchor.AddDays(-60),
            Status = ChequeBookStatus.Cancelled,
            CreatedAt = anchor.AddDays(-60)
        });
        chequeBooks.Add(new ChequeBook
        {
            Id = SeedGuid(ChequeBookTableCode, 5),
            AccountId = accounts[4].Id,
            ChequeBookNumber = "CB-200005",
            StartChequeNumber = 1100,
            EndChequeNumber = 1124,
            IssuedDate = anchor.AddDays(-60),
            Status = ChequeBookStatus.Active,
            CreatedAt = anchor.AddDays(-60)
        });
        for (int i = 6; i <= 100; i++)
        {
            int startChequeNumber = 1000 + (i * 25);
            chequeBooks.Add(new ChequeBook
            {
                Id = SeedGuid(ChequeBookTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                ChequeBookNumber = "CB-" + (200000 + i),
                StartChequeNumber = startChequeNumber,
                EndChequeNumber = startChequeNumber + 24,
                IssuedDate = anchor.AddDays(-((i * 5) % 300)),
                Status = (ChequeBookStatus)((i - 1) % 4),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return chequeBooks;
    }

    public static IReadOnlyList<TaxDeduction> CreateTaxDeductions()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<TaxDeduction> taxDeductions = new();
        taxDeductions.Add(new TaxDeduction
        {
            Id = SeedGuid(TaxDeductionTableCode, 1),
            AccountId = accounts[0].Id,
            TaxYear = 2026,
            InterestAmount = 5000m,
            TaxRate = 15m,
            TaxAmount = 750m,
            DeductedDate = new DateTime(2026, 12, 15),
            Status = TaxDeductionStatus.Deducted,
            CreatedAt = anchor.AddDays(-10)
        });
        taxDeductions.Add(new TaxDeduction
        {
            Id = SeedGuid(TaxDeductionTableCode, 2),
            AccountId = accounts[1].Id,
            TaxYear = 2026,
            InterestAmount = 8000m,
            TaxRate = 20m,
            TaxAmount = 1600m,
            DeductedDate = new DateTime(2026, 12, 15),
            Status = TaxDeductionStatus.Deducted,
            CreatedAt = anchor.AddDays(-10)
        });
        taxDeductions.Add(new TaxDeduction
        {
            Id = SeedGuid(TaxDeductionTableCode, 3),
            AccountId = accounts[2].Id,
            TaxYear = 2026,
            InterestAmount = 12000m,
            TaxRate = 15m,
            TaxAmount = 1800m,
            DeductedDate = new DateTime(2026, 12, 15),
            Status = TaxDeductionStatus.Deducted,
            CreatedAt = anchor.AddDays(-10)
        });
        taxDeductions.Add(new TaxDeduction
        {
            Id = SeedGuid(TaxDeductionTableCode, 4),
            AccountId = accounts[3].Id,
            TaxYear = 2026,
            InterestAmount = 3000m,
            TaxRate = 10m,
            TaxAmount = 300m,
            DeductedDate = new DateTime(2026, 12, 15),
            Status = TaxDeductionStatus.Deducted,
            CreatedAt = anchor.AddDays(-10)
        });
        taxDeductions.Add(new TaxDeduction
        {
            Id = SeedGuid(TaxDeductionTableCode, 5),
            AccountId = accounts[4].Id,
            TaxYear = 2026,
            InterestAmount = 15000m,
            TaxRate = 20m,
            TaxAmount = 3000m,
            DeductedDate = new DateTime(2026, 12, 15),
            Status = TaxDeductionStatus.Deducted,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            int taxYear = 2024 + (i % 3);
            decimal interestAmount = 1000 + ((i * 89) % 9000);
            decimal taxRate = 10 + (i % 15);
            taxDeductions.Add(new TaxDeduction
            {
                Id = SeedGuid(TaxDeductionTableCode, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                TaxYear = taxYear,
                InterestAmount = interestAmount,
                TaxRate = taxRate,
                TaxAmount = interestAmount * taxRate / 100,
                DeductedDate = new DateTime(taxYear, 12, 15).AddDays(i % 10),
                Status = (TaxDeductionStatus)((i - 1) % 2),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return taxDeductions;
    }
    public static IReadOnlyList<TermDepositRateTier> CreateTermDepositRateTiers()
    {
        DateTime anchor = new DateTime(2026, 11, 26);
        List<TermDepositRateTier> termDepositRateTiers = new();
        termDepositRateTiers.Add(new TermDepositRateTier
        {
            Id = SeedGuid(61, 1),
            MinAmount = 1000m,
            MaxAmount = 9999m,
            MinTermMonths = 3,
            MaxTermMonths = 6,
            InterestRate = 8m,
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        termDepositRateTiers.Add(new TermDepositRateTier
        {
            Id = SeedGuid(61, 2),
            MinAmount = 10000m,
            MaxAmount = 49999m,
            MinTermMonths = 6,
            MaxTermMonths = 12,
            InterestRate = 10m,
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        termDepositRateTiers.Add(new TermDepositRateTier
        {
            Id = SeedGuid(61, 3),
            MinAmount = 50000m,
            MaxAmount = 99999m,
            MinTermMonths = 12,
            MaxTermMonths = 24,
            InterestRate = 12m,
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        termDepositRateTiers.Add(new TermDepositRateTier
        {
            Id = SeedGuid(61, 4),
            MinAmount = 100000m,
            MaxAmount = null,
            MinTermMonths = 24,
            MaxTermMonths = null,
            InterestRate = 14m,
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        termDepositRateTiers.Add(new TermDepositRateTier
        {
            Id = SeedGuid(61, 5),
            MinAmount = 5000m,
            MaxAmount = 19999m,
            MinTermMonths = 3,
            MaxTermMonths = 12,
            InterestRate = 9m,
            IsActive = false,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal minAmount = 1000 + ((i * 137) % 99000);
            int minTermMonths = 3 + ((i * 3) % 21);
            termDepositRateTiers.Add(new TermDepositRateTier
            {
                Id = SeedGuid(61, i),
                MinAmount = minAmount,
                MaxAmount = minAmount + 10000 + ((i * 53) % 40000),
                MinTermMonths = minTermMonths,
                MaxTermMonths = minTermMonths + 6 + ((i * 2) % 12),
                InterestRate = 5 + (i % 10),
                IsActive = i % 5 != 0,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return termDepositRateTiers;
    }

    public static IReadOnlyList<SalaryDeductionSchedule> CreateSalaryDeductionSchedules()
    {
        IReadOnlyList<Loan> loans = CreateLoans();
        IReadOnlyList<Customer> customers = CreateCustomers();
        string[] employers = new[] { "National Bank of Egypt", "CIB", "Banque Misr", "QNB", "Orange Egypt" };
        DateTime anchor = new DateTime(2026, 11, 26);
        List<SalaryDeductionSchedule> salaryDeductionSchedules = new();
        salaryDeductionSchedules.Add(new SalaryDeductionSchedule
        {
            Id = SeedGuid(62, 1),
            LoanId = Loan1Id,
            CustomerId = CustomerAhmedId,
            EmployerName = "National Bank of Egypt",
            MonthlySalary = 20000m,
            DeductionAmount = 2000m,
            DeductionDay = 5,
            Status = SalaryDeductionStatus.Active,
            StartDate = new DateTime(2026, 1, 5),
            EndDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        salaryDeductionSchedules.Add(new SalaryDeductionSchedule
        {
            Id = SeedGuid(62, 2),
            LoanId = Loan2Id,
            CustomerId = CustomerSaraId,
            EmployerName = "CIB",
            MonthlySalary = 35000m,
            DeductionAmount = 3500m,
            DeductionDay = 10,
            Status = SalaryDeductionStatus.Active,
            StartDate = new DateTime(2026, 2, 10),
            EndDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        salaryDeductionSchedules.Add(new SalaryDeductionSchedule
        {
            Id = SeedGuid(62, 3),
            LoanId = loans[2].Id,
            CustomerId = CustomerOmarId,
            EmployerName = "Banque Misr",
            MonthlySalary = 15000m,
            DeductionAmount = 1500m,
            DeductionDay = 15,
            Status = SalaryDeductionStatus.Completed,
            StartDate = new DateTime(2026, 3, 15),
            EndDate = new DateTime(2026, 12, 31),
            CreatedAt = anchor.AddDays(-10)
        });
        salaryDeductionSchedules.Add(new SalaryDeductionSchedule
        {
            Id = SeedGuid(62, 4),
            LoanId = loans[3].Id,
            CustomerId = CustomerLaylaId,
            EmployerName = "QNB",
            MonthlySalary = 50000m,
            DeductionAmount = 5000m,
            DeductionDay = 20,
            Status = SalaryDeductionStatus.Active,
            StartDate = new DateTime(2026, 4, 20),
            EndDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        salaryDeductionSchedules.Add(new SalaryDeductionSchedule
        {
            Id = SeedGuid(62, 5),
            LoanId = loans[4].Id,
            CustomerId = CustomerMohamedId,
            EmployerName = "Orange Egypt",
            MonthlySalary = 25000m,
            DeductionAmount = 2500m,
            DeductionDay = 25,
            Status = SalaryDeductionStatus.Suspended,
            StartDate = new DateTime(2026, 5, 25),
            EndDate = new DateTime(2027, 6, 30),
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal monthlySalary = 10000 + ((i * 613) % 40000);
            DateTime startDate = anchor.AddDays(-((i * 7) % 300));
            SalaryDeductionStatus status = (SalaryDeductionStatus)((i - 1) % 3);
            salaryDeductionSchedules.Add(new SalaryDeductionSchedule
            {
                Id = SeedGuid(62, i),
                LoanId = loans[(i - 1) % loans.Count].Id,
                CustomerId = customers[(i - 1) % customers.Count].Id,
                EmployerName = employers[(i - 1) % employers.Length],
                MonthlySalary = monthlySalary,
                DeductionAmount = monthlySalary / 10,
                DeductionDay = 1 + (i % 28),
                Status = status,
                StartDate = startDate,
                EndDate = status == SalaryDeductionStatus.Completed ? startDate.AddMonths(12) : null,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return salaryDeductionSchedules;
    }

    public static IReadOnlyList<Mortgage> CreateMortgages()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<Mortgage> mortgages = new();
        mortgages.Add(new Mortgage
        {
            Id = SeedGuid(63, 1),
            CustomerId = CustomerAhmedId,
            AccountId = Account1Id,
            PropertyAddress = "12 Nile Corniche, Cairo",
            PropertyValue = 1500000m,
            LoanAmount = 600000m,
            InterestRate = 10m,
            TermMonths = 240,
            MonthlyPayment = 7500m,
            Status = MortgageStatus.Active,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 1, 1).AddMonths(240),
            CreatedAt = anchor.AddDays(-10)
        });
        mortgages.Add(new Mortgage
        {
            Id = SeedGuid(63, 2),
            CustomerId = CustomerSaraId,
            AccountId = Account2Id,
            PropertyAddress = "45 Zamalek Street, Cairo",
            PropertyValue = 1800000m,
            LoanAmount = 720000m,
            InterestRate = 12m,
            TermMonths = 180,
            MonthlyPayment = 11200m,
            Status = MortgageStatus.Active,
            StartDate = new DateTime(2026, 3, 1),
            EndDate = new DateTime(2026, 3, 1).AddMonths(180),
            CreatedAt = anchor.AddDays(-10)
        });
        mortgages.Add(new Mortgage
        {
            Id = SeedGuid(63, 3),
            CustomerId = CustomerOmarId,
            AccountId = null,
            PropertyAddress = "8 Heliopolis Square, Cairo",
            PropertyValue = 1200000m,
            LoanAmount = 480000m,
            InterestRate = 9m,
            TermMonths = 120,
            MonthlyPayment = 7600m,
            Status = MortgageStatus.PaidOff,
            StartDate = new DateTime(2025, 6, 1),
            EndDate = new DateTime(2025, 6, 1).AddMonths(120),
            CreatedAt = anchor.AddDays(-10)
        });
        mortgages.Add(new Mortgage
        {
            Id = SeedGuid(63, 4),
            CustomerId = CustomerLaylaId,
            AccountId = Account4Id,
            PropertyAddress = "21 Maadi Road, Cairo",
            PropertyValue = 2000000m,
            LoanAmount = 900000m,
            InterestRate = 11m,
            TermMonths = 240,
            MonthlyPayment = 12000m,
            Status = MortgageStatus.Active,
            StartDate = new DateTime(2026, 2, 15),
            EndDate = new DateTime(2026, 2, 15).AddMonths(240),
            CreatedAt = anchor.AddDays(-10)
        });
        mortgages.Add(new Mortgage
        {
            Id = SeedGuid(63, 5),
            CustomerId = CustomerMohamedId,
            AccountId = Account5Id,
            PropertyAddress = "3 Nasr City Avenue, Cairo",
            PropertyValue = 900000m,
            LoanAmount = 360000m,
            InterestRate = 8m,
            TermMonths = 60,
            MonthlyPayment = 8400m,
            Status = MortgageStatus.Defaulted,
            StartDate = new DateTime(2026, 5, 1),
            EndDate = new DateTime(2026, 5, 1).AddMonths(60),
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal loanAmount = 100000 + ((i * 7919) % 900000);
            decimal interestRate = 8 + (i % 8);
            int termMonths = 60 + ((i % 5) * 60);
            DateTime startDate = anchor.AddDays(-((i * 11) % 700));
            mortgages.Add(new Mortgage
            {
                Id = SeedGuid(63, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                PropertyAddress = "Property " + i + ", Cairo",
                PropertyValue = 500000 + ((i * 7919) % 1500000),
                LoanAmount = loanAmount,
                InterestRate = interestRate,
                TermMonths = termMonths,
                MonthlyPayment = Math.Round(loanAmount * (1 + interestRate * termMonths / 12 / 100) / termMonths, 2, MidpointRounding.AwayFromZero),
                Status = (MortgageStatus)((i - 1) % 3),
                StartDate = startDate,
                EndDate = startDate.AddMonths(termMonths),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return mortgages;
    }

    public static IReadOnlyList<MortgagePayment> CreateMortgagePayments()
    {
        IReadOnlyList<Mortgage> mortgages = CreateMortgages();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<MortgagePayment> mortgagePayments = new();
        mortgagePayments.Add(new MortgagePayment
        {
            Id = SeedGuid(64, 1),
            MortgageId = mortgages[0].Id,
            DueDate = new DateTime(2026, 12, 1),
            Amount = 7500m,
            PaidAmount = 7500m,
            PaidDate = new DateTime(2026, 12, 1),
            Status = MortgagePaymentStatus.Paid,
            CreatedAt = anchor.AddDays(-10)
        });
        mortgagePayments.Add(new MortgagePayment
        {
            Id = SeedGuid(64, 2),
            MortgageId = mortgages[1].Id,
            DueDate = new DateTime(2026, 12, 5),
            Amount = 11200m,
            PaidAmount = 0m,
            PaidDate = null,
            Status = MortgagePaymentStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        mortgagePayments.Add(new MortgagePayment
        {
            Id = SeedGuid(64, 3),
            MortgageId = mortgages[2].Id,
            DueDate = new DateTime(2026, 11, 1),
            Amount = 7600m,
            PaidAmount = 7600m,
            PaidDate = new DateTime(2026, 11, 1),
            Status = MortgagePaymentStatus.Paid,
            CreatedAt = anchor.AddDays(-10)
        });
        mortgagePayments.Add(new MortgagePayment
        {
            Id = SeedGuid(64, 4),
            MortgageId = mortgages[3].Id,
            DueDate = new DateTime(2026, 12, 10),
            Amount = 12000m,
            PaidAmount = 0m,
            PaidDate = null,
            Status = MortgagePaymentStatus.Overdue,
            CreatedAt = anchor.AddDays(-10)
        });
        mortgagePayments.Add(new MortgagePayment
        {
            Id = SeedGuid(64, 5),
            MortgageId = mortgages[4].Id,
            DueDate = new DateTime(2026, 12, 15),
            Amount = 8400m,
            PaidAmount = 0m,
            PaidDate = null,
            Status = MortgagePaymentStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal amount = 5000 + ((i * 131) % 10000);
            DateTime dueDate = anchor.AddDays((i % 60) - 30);
            MortgagePaymentStatus status = (MortgagePaymentStatus)((i - 1) % 3);
            mortgagePayments.Add(new MortgagePayment
            {
                Id = SeedGuid(64, i),
                MortgageId = mortgages[(i - 1) % mortgages.Count].Id,
                DueDate = dueDate,
                Amount = amount,
                PaidAmount = status == MortgagePaymentStatus.Paid ? amount : 0,
                PaidDate = status == MortgagePaymentStatus.Paid ? dueDate : null,
                Status = status,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return mortgagePayments;
    }

    public static IReadOnlyList<CreditCard> CreateCreditCards()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<CreditCard> creditCards = new();
        creditCards.Add(new CreditCard
        {
            Id = SeedGuid(65, 1),
            CustomerId = CustomerAhmedId,
            AccountId = Account1Id,
            CardNumber = "4000000000000001",
            CreditLimit = 50000m,
            AvailableCredit = 40000m,
            UsedCredit = 10000m,
            InterestRate = 18m,
            MinimumDue = 500m,
            DueDate = new DateTime(2026, 12, 25),
            Status = CreditCardStatus.Active,
            ExpiryDate = new DateTime(2029, 12, 31),
            CreatedAt = anchor.AddDays(-10)
        });
        creditCards.Add(new CreditCard
        {
            Id = SeedGuid(65, 2),
            CustomerId = CustomerSaraId,
            AccountId = Account2Id,
            CardNumber = "4000000000000002",
            CreditLimit = 100000m,
            AvailableCredit = 75000m,
            UsedCredit = 25000m,
            InterestRate = 20m,
            MinimumDue = 1250m,
            DueDate = new DateTime(2026, 12, 25),
            Status = CreditCardStatus.Active,
            ExpiryDate = new DateTime(2029, 11, 30),
            CreatedAt = anchor.AddDays(-10)
        });
        creditCards.Add(new CreditCard
        {
            Id = SeedGuid(65, 3),
            CustomerId = CustomerOmarId,
            AccountId = Account3Id,
            CardNumber = "4000000000000003",
            CreditLimit = 30000m,
            AvailableCredit = 30000m,
            UsedCredit = 0m,
            InterestRate = 16m,
            MinimumDue = 0m,
            DueDate = new DateTime(2026, 12, 25),
            Status = CreditCardStatus.Blocked,
            ExpiryDate = new DateTime(2028, 6, 30),
            CreatedAt = anchor.AddDays(-10)
        });
        creditCards.Add(new CreditCard
        {
            Id = SeedGuid(65, 4),
            CustomerId = CustomerLaylaId,
            AccountId = Account4Id,
            CardNumber = "4000000000000004",
            CreditLimit = 200000m,
            AvailableCredit = 120000m,
            UsedCredit = 80000m,
            InterestRate = 22m,
            MinimumDue = 4000m,
            DueDate = new DateTime(2026, 12, 25),
            Status = CreditCardStatus.Active,
            ExpiryDate = new DateTime(2030, 1, 31),
            CreatedAt = anchor.AddDays(-10)
        });
        creditCards.Add(new CreditCard
        {
            Id = SeedGuid(65, 5),
            CustomerId = CustomerMohamedId,
            AccountId = Account5Id,
            CardNumber = "4000000000000005",
            CreditLimit = 20000m,
            AvailableCredit = 5000m,
            UsedCredit = 15000m,
            InterestRate = 24m,
            MinimumDue = 750m,
            DueDate = new DateTime(2026, 12, 25),
            Status = CreditCardStatus.Closed,
            ExpiryDate = new DateTime(2027, 3, 31),
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal creditLimit = 10000 + ((i * 733) % 190000);
            decimal usedCredit = creditLimit * (i % 50) / 100;
            creditCards.Add(new CreditCard
            {
                Id = SeedGuid(65, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                CardNumber = "400000000000" + i.ToString("D4"),
                CreditLimit = creditLimit,
                AvailableCredit = creditLimit - usedCredit,
                UsedCredit = usedCredit,
                InterestRate = 15 + (i % 10),
                MinimumDue = Math.Round(usedCredit * 5 / 100, 2, MidpointRounding.AwayFromZero),
                DueDate = new DateTime(2026, 12, 25),
                Status = (CreditCardStatus)((i - 1) % 3),
                ExpiryDate = anchor.AddYears(3).AddDays(i % 365),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return creditCards;
    }

    public static IReadOnlyList<CreditCardTransaction> CreateCreditCardTransactions()
    {
        IReadOnlyList<CreditCard> cards = CreateCreditCards();
        string[] merchants = new[] { "Carrefour", "Amazon", "Jumia", "Uber", "Noon", "Talabat" };
        DateTime anchor = new DateTime(2026, 11, 26);
        List<CreditCardTransaction> creditCardTransactions = new();
        creditCardTransactions.Add(new CreditCardTransaction
        {
            Id = SeedGuid(66, 1),
            CreditCardId = cards[0].Id,
            MerchantName = "Carrefour",
            Amount = 2500m,
            TransactionDate = new DateTime(2026, 11, 20, 10, 30, 0),
            Type = CreditCardTransactionType.Purchase,
            Status = CreditCardTransactionStatus.Completed,
            CreatedAt = anchor.AddDays(-10)
        });
        creditCardTransactions.Add(new CreditCardTransaction
        {
            Id = SeedGuid(66, 2),
            CreditCardId = cards[1].Id,
            MerchantName = "Amazon",
            Amount = 5000m,
            TransactionDate = new DateTime(2026, 11, 21, 14, 15, 0),
            Type = CreditCardTransactionType.Purchase,
            Status = CreditCardTransactionStatus.Completed,
            CreatedAt = anchor.AddDays(-10)
        });
        creditCardTransactions.Add(new CreditCardTransaction
        {
            Id = SeedGuid(66, 3),
            CreditCardId = cards[0].Id,
            MerchantName = "Carrefour",
            Amount = 2500m,
            TransactionDate = new DateTime(2026, 11, 20, 10, 35, 0),
            Type = CreditCardTransactionType.Refund,
            Status = CreditCardTransactionStatus.Completed,
            CreatedAt = anchor.AddDays(-10)
        });
        creditCardTransactions.Add(new CreditCardTransaction
        {
            Id = SeedGuid(66, 4),
            CreditCardId = cards[2].Id,
            MerchantName = "Jumia",
            Amount = 1200m,
            TransactionDate = new DateTime(2026, 11, 22, 9, 0, 0),
            Type = CreditCardTransactionType.Purchase,
            Status = CreditCardTransactionStatus.Failed,
            CreatedAt = anchor.AddDays(-10)
        });
        creditCardTransactions.Add(new CreditCardTransaction
        {
            Id = SeedGuid(66, 5),
            CreditCardId = cards[3].Id,
            MerchantName = "Uber",
            Amount = 300m,
            TransactionDate = new DateTime(2026, 11, 23, 18, 45, 0),
            Type = CreditCardTransactionType.Fee,
            Status = CreditCardTransactionStatus.Completed,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            creditCardTransactions.Add(new CreditCardTransaction
            {
                Id = SeedGuid(66, i),
                CreditCardId = cards[(i - 1) % cards.Count].Id,
                MerchantName = merchants[(i - 1) % merchants.Length],
                Amount = 100 + ((i * 47) % 9900),
                TransactionDate = anchor.AddDays(-(i % 90)).AddHours(i % 24),
                Type = (CreditCardTransactionType)((i - 1) % 4),
                Status = i % 7 == 0 ? CreditCardTransactionStatus.Failed : CreditCardTransactionStatus.Completed,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return creditCardTransactions;
    }

    public static IReadOnlyList<RewardPoint> CreateRewardPoints()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<CreditCard> cards = CreateCreditCards();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<RewardPoint> rewardPoints = new();
        rewardPoints.Add(new RewardPoint
        {
            Id = SeedGuid(67, 1),
            CustomerId = CustomerAhmedId,
            CreditCardId = cards[0].Id,
            Points = 250,
            Source = "Purchase",
            EarnedDate = new DateTime(2026, 11, 20),
            ExpiryDate = new DateTime(2027, 11, 20),
            Status = RewardPointStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        rewardPoints.Add(new RewardPoint
        {
            Id = SeedGuid(67, 2),
            CustomerId = CustomerSaraId,
            CreditCardId = cards[1].Id,
            Points = 500,
            Source = "Purchase",
            EarnedDate = new DateTime(2026, 11, 21),
            ExpiryDate = new DateTime(2027, 11, 21),
            Status = RewardPointStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        rewardPoints.Add(new RewardPoint
        {
            Id = SeedGuid(67, 3),
            CustomerId = CustomerOmarId,
            CreditCardId = cards[2].Id,
            Points = 120,
            Source = "Purchase",
            EarnedDate = new DateTime(2026, 11, 22),
            ExpiryDate = null,
            Status = RewardPointStatus.Redeemed,
            CreatedAt = anchor.AddDays(-10)
        });
        rewardPoints.Add(new RewardPoint
        {
            Id = SeedGuid(67, 4),
            CustomerId = CustomerLaylaId,
            CreditCardId = cards[3].Id,
            Points = 800,
            Source = "Signup bonus",
            EarnedDate = new DateTime(2026, 11, 23),
            ExpiryDate = new DateTime(2027, 11, 23),
            Status = RewardPointStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        rewardPoints.Add(new RewardPoint
        {
            Id = SeedGuid(67, 5),
            CustomerId = CustomerMohamedId,
            CreditCardId = cards[4].Id,
            Points = 150,
            Source = "Purchase",
            EarnedDate = new DateTime(2026, 11, 24),
            ExpiryDate = new DateTime(2027, 11, 24),
            Status = RewardPointStatus.Expired,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            DateTime earnedDate = anchor.AddDays(-(i % 180));
            rewardPoints.Add(new RewardPoint
            {
                Id = SeedGuid(67, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                CreditCardId = cards[(i - 1) % cards.Count].Id,
                Points = 10 + ((i * 17) % 990),
                Source = i % 3 == 0 ? "Signup bonus" : "Purchase",
                EarnedDate = earnedDate,
                ExpiryDate = earnedDate.AddYears(1),
                Status = (RewardPointStatus)((i - 1) % 3),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return rewardPoints;
    }

    public static IReadOnlyList<JointAccountPermission> CreateJointAccountPermissions()
    {
        IReadOnlyList<JointAccount> jointAccounts = CreateJointAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<JointAccountPermission> jointAccountPermissions = new();
        jointAccountPermissions.Add(new JointAccountPermission
        {
            Id = SeedGuid(68, 1),
            JointAccountId = jointAccounts[0].Id,
            AppUserId = SeedGuid(AppUserTableCode, 1),
            PermissionLevel = JointPermissionLevel.Full,
            MaxWithdrawal = null,
            RequiresCoApproval = false,
            CreatedAt = anchor.AddDays(-10)
        });
        jointAccountPermissions.Add(new JointAccountPermission
        {
            Id = SeedGuid(68, 2),
            JointAccountId = jointAccounts[1].Id,
            AppUserId = SeedGuid(AppUserTableCode, 2),
            PermissionLevel = JointPermissionLevel.WithdrawUpToLimit,
            MaxWithdrawal = 5000m,
            RequiresCoApproval = true,
            CreatedAt = anchor.AddDays(-10)
        });
        jointAccountPermissions.Add(new JointAccountPermission
        {
            Id = SeedGuid(68, 3),
            JointAccountId = jointAccounts[2].Id,
            AppUserId = SeedGuid(AppUserTableCode, 3),
            PermissionLevel = JointPermissionLevel.ViewOnly,
            MaxWithdrawal = null,
            RequiresCoApproval = false,
            CreatedAt = anchor.AddDays(-10)
        });
        jointAccountPermissions.Add(new JointAccountPermission
        {
            Id = SeedGuid(68, 4),
            JointAccountId = jointAccounts[3].Id,
            AppUserId = SeedGuid(AppUserTableCode, 4),
            PermissionLevel = JointPermissionLevel.WithdrawUpToLimit,
            MaxWithdrawal = 10000m,
            RequiresCoApproval = true,
            CreatedAt = anchor.AddDays(-10)
        });
        jointAccountPermissions.Add(new JointAccountPermission
        {
            Id = SeedGuid(68, 5),
            JointAccountId = jointAccounts[4].Id,
            AppUserId = SeedGuid(AppUserTableCode, 5),
            PermissionLevel = JointPermissionLevel.Full,
            MaxWithdrawal = null,
            RequiresCoApproval = false,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            JointPermissionLevel level = (JointPermissionLevel)((i - 1) % 3);
            jointAccountPermissions.Add(new JointAccountPermission
            {
                Id = SeedGuid(68, i),
                JointAccountId = jointAccounts[(i - 1) % jointAccounts.Count].Id,
                AppUserId = SeedGuid(AppUserTableCode, ((i - 1) % 100) + 1),
                PermissionLevel = level,
                MaxWithdrawal = level == JointPermissionLevel.WithdrawUpToLimit ? (decimal?)(1000 + ((i * 101) % 9000)) : null,
                RequiresCoApproval = i % 2 == 0,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return jointAccountPermissions;
    }

    public static IReadOnlyList<MinorAccount> CreateMinorAccounts()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        IReadOnlyList<Customer> customers = CreateCustomers();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<MinorAccount> minorAccounts = new();
        minorAccounts.Add(new MinorAccount
        {
            Id = SeedGuid(69, 1),
            AccountId = Account1Id,
            GuardianCustomerId = CustomerAhmedId,
            MinorFullName = "Omar Ahmed",
            MinorBirthDate = new DateTime(2015, 5, 10),
            DailyLimit = 500m,
            Status = MinorAccountStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        minorAccounts.Add(new MinorAccount
        {
            Id = SeedGuid(69, 2),
            AccountId = Account2Id,
            GuardianCustomerId = CustomerSaraId,
            MinorFullName = "Layla Sara",
            MinorBirthDate = new DateTime(2016, 8, 20),
            DailyLimit = 300m,
            Status = MinorAccountStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        minorAccounts.Add(new MinorAccount
        {
            Id = SeedGuid(69, 3),
            AccountId = Account3Id,
            GuardianCustomerId = CustomerOmarId,
            MinorFullName = "Karim Omar",
            MinorBirthDate = new DateTime(2014, 2, 15),
            DailyLimit = 1000m,
            Status = MinorAccountStatus.Suspended,
            CreatedAt = anchor.AddDays(-10)
        });
        minorAccounts.Add(new MinorAccount
        {
            Id = SeedGuid(69, 4),
            AccountId = Account4Id,
            GuardianCustomerId = CustomerLaylaId,
            MinorFullName = "Nour Layla",
            MinorBirthDate = new DateTime(2017, 11, 30),
            DailyLimit = 200m,
            Status = MinorAccountStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        minorAccounts.Add(new MinorAccount
        {
            Id = SeedGuid(69, 5),
            AccountId = Account5Id,
            GuardianCustomerId = CustomerMohamedId,
            MinorFullName = "Adam Mohamed",
            MinorBirthDate = new DateTime(2013, 7, 7),
            DailyLimit = 750m,
            Status = MinorAccountStatus.Closed,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            minorAccounts.Add(new MinorAccount
            {
                Id = SeedGuid(69, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                GuardianCustomerId = customers[(i - 1) % customers.Count].Id,
                MinorFullName = FirstNames[(i - 1) % FirstNames.Length] + " " + LastNames[(i * 3) % LastNames.Length],
                MinorBirthDate = anchor.AddYears(-(10 + (i % 8))).AddDays(-(i % 300)),
                DailyLimit = 100 + ((i * 29) % 900),
                Status = (MinorAccountStatus)((i - 1) % 3),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return minorAccounts;
    }

    public static IReadOnlyList<GuardianConsent> CreateGuardianConsents()
    {
        IReadOnlyList<MinorAccount> minorAccounts = CreateMinorAccounts();
        IReadOnlyList<Customer> customers = CreateCustomers();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<GuardianConsent> guardianConsents = new();
        guardianConsents.Add(new GuardianConsent
        {
            Id = SeedGuid(70, 1),
            MinorAccountId = minorAccounts[0].Id,
            GuardianCustomerId = CustomerAhmedId,
            Operation = "Withdraw 2000",
            Amount = 2000m,
            Status = GuardianConsentStatus.Pending,
            RequestedDate = new DateTime(2026, 11, 20, 9, 0, 0),
            DecidedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        guardianConsents.Add(new GuardianConsent
        {
            Id = SeedGuid(70, 2),
            MinorAccountId = minorAccounts[1].Id,
            GuardianCustomerId = CustomerSaraId,
            Operation = "Withdraw 500",
            Amount = 500m,
            Status = GuardianConsentStatus.Approved,
            RequestedDate = new DateTime(2026, 11, 21, 10, 0, 0),
            DecidedDate = new DateTime(2026, 11, 22),
            CreatedAt = anchor.AddDays(-10)
        });
        guardianConsents.Add(new GuardianConsent
        {
            Id = SeedGuid(70, 3),
            MinorAccountId = minorAccounts[2].Id,
            GuardianCustomerId = CustomerOmarId,
            Operation = "Transfer 1000",
            Amount = 1000m,
            Status = GuardianConsentStatus.Pending,
            RequestedDate = new DateTime(2026, 11, 22, 11, 0, 0),
            DecidedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        guardianConsents.Add(new GuardianConsent
        {
            Id = SeedGuid(70, 4),
            MinorAccountId = minorAccounts[3].Id,
            GuardianCustomerId = CustomerLaylaId,
            Operation = "Withdraw 300",
            Amount = 300m,
            Status = GuardianConsentStatus.Rejected,
            RequestedDate = new DateTime(2026, 11, 23, 12, 0, 0),
            DecidedDate = new DateTime(2026, 11, 24),
            CreatedAt = anchor.AddDays(-10)
        });
        guardianConsents.Add(new GuardianConsent
        {
            Id = SeedGuid(70, 5),
            MinorAccountId = minorAccounts[4].Id,
            GuardianCustomerId = CustomerMohamedId,
            Operation = "Withdraw 1500",
            Amount = 1500m,
            Status = GuardianConsentStatus.Pending,
            RequestedDate = new DateTime(2026, 11, 24, 13, 0, 0),
            DecidedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal amount = 500 + ((i * 53) % 4500);
            DateTime requestedDate = anchor.AddDays(-(i % 30));
            GuardianConsentStatus status = (GuardianConsentStatus)((i - 1) % 3);
            guardianConsents.Add(new GuardianConsent
            {
                Id = SeedGuid(70, i),
                MinorAccountId = minorAccounts[(i - 1) % minorAccounts.Count].Id,
                GuardianCustomerId = customers[(i - 1) % customers.Count].Id,
                Operation = "Withdraw " + amount,
                Amount = amount,
                Status = status,
                RequestedDate = requestedDate,
                DecidedDate = status != GuardianConsentStatus.Pending ? requestedDate.AddDays(1) : null,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return guardianConsents;
    }

    public static IReadOnlyList<ConditionalScheduledPayment> CreateConditionalScheduledPayments()
    {
        IReadOnlyList<ScheduledPayment> scheduledPayments = CreateScheduledPayments();
        IReadOnlyList<Account> accounts = CreateAccounts();
        string[] payees = new[] { "Electricity Company", "Internet Provider", "Water Company", "Gas Company", "School Fees", "Mobile Operator" };
        DateTime anchor = new DateTime(2026, 11, 26);
        List<ConditionalScheduledPayment> conditionalScheduledPayments = new();
        conditionalScheduledPayments.Add(new ConditionalScheduledPayment
        {
            Id = SeedGuid(71, 1),
            ScheduledPaymentId = scheduledPayments[0].Id,
            AccountId = Account1Id,
            PayeeName = "Electricity Company",
            Amount = 1500m,
            ConditionType = ConditionalType.BalanceAbove,
            ConditionValue = 5000m,
            NextRunDate = new DateTime(2026, 12, 1),
            Status = ConditionalPaymentStatus.Active,
            LastRunDate = new DateTime(2026, 11, 1),
            LastRunResult = "Paid",
            CreatedAt = anchor.AddDays(-10)
        });
        conditionalScheduledPayments.Add(new ConditionalScheduledPayment
        {
            Id = SeedGuid(71, 2),
            ScheduledPaymentId = scheduledPayments[1].Id,
            AccountId = Account2Id,
            PayeeName = "Internet Provider",
            Amount = 800m,
            ConditionType = ConditionalType.SalaryReceived,
            ConditionValue = 0m,
            NextRunDate = new DateTime(2026, 12, 5),
            Status = ConditionalPaymentStatus.Active,
            LastRunDate = new DateTime(2026, 11, 5),
            LastRunResult = "Paid",
            CreatedAt = anchor.AddDays(-10)
        });
        conditionalScheduledPayments.Add(new ConditionalScheduledPayment
        {
            Id = SeedGuid(71, 3),
            ScheduledPaymentId = null,
            AccountId = Account3Id,
            PayeeName = "Water Company",
            Amount = 600m,
            ConditionType = ConditionalType.BalanceAbove,
            ConditionValue = 3000m,
            NextRunDate = new DateTime(2026, 12, 10),
            Status = ConditionalPaymentStatus.Paused,
            LastRunDate = null,
            LastRunResult = null,
            CreatedAt = anchor.AddDays(-10)
        });
        conditionalScheduledPayments.Add(new ConditionalScheduledPayment
        {
            Id = SeedGuid(71, 4),
            ScheduledPaymentId = scheduledPayments[3].Id,
            AccountId = Account4Id,
            PayeeName = "Gas Company",
            Amount = 450m,
            ConditionType = ConditionalType.BalanceAbove,
            ConditionValue = 2000m,
            NextRunDate = new DateTime(2026, 12, 15),
            Status = ConditionalPaymentStatus.Completed,
            LastRunDate = new DateTime(2026, 11, 15),
            LastRunResult = "Paid",
            CreatedAt = anchor.AddDays(-10)
        });
        conditionalScheduledPayments.Add(new ConditionalScheduledPayment
        {
            Id = SeedGuid(71, 5),
            ScheduledPaymentId = scheduledPayments[4].Id,
            AccountId = Account5Id,
            PayeeName = "School Fees",
            Amount = 5000m,
            ConditionType = ConditionalType.SalaryReceived,
            ConditionValue = 0m,
            NextRunDate = new DateTime(2026, 12, 20),
            Status = ConditionalPaymentStatus.Failed,
            LastRunDate = new DateTime(2026, 11, 20),
            LastRunResult = "Failed: insufficient balance",
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            ConditionalType type = (ConditionalType)((i - 1) % 2);
            ConditionalPaymentStatus status = (ConditionalPaymentStatus)((i - 1) % 4);
            conditionalScheduledPayments.Add(new ConditionalScheduledPayment
            {
                Id = SeedGuid(71, i),
                ScheduledPaymentId = i % 4 == 0 ? null : (Guid?)scheduledPayments[(i - 1) % scheduledPayments.Count].Id,
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                PayeeName = payees[(i - 1) % payees.Length],
                Amount = 200 + ((i * 41) % 4800),
                ConditionType = type,
                ConditionValue = type == ConditionalType.BalanceAbove ? 1000 + ((i * 67) % 9000) : 0,
                NextRunDate = anchor.AddDays(i % 30),
                Status = status,
                LastRunDate = (status == ConditionalPaymentStatus.Active || status == ConditionalPaymentStatus.Completed) ? anchor.AddDays(-(i % 30)) : null,
                LastRunResult = status == ConditionalPaymentStatus.Failed ? "Failed: condition not met" : ((status == ConditionalPaymentStatus.Active || status == ConditionalPaymentStatus.Completed) ? "Paid" : null),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return conditionalScheduledPayments;
    }

    public static IReadOnlyList<InvestmentFund> CreateInvestmentFunds()
    {
        DateTime anchor = new DateTime(2026, 11, 26);
        List<InvestmentFund> investmentFunds = new();
        investmentFunds.Add(new InvestmentFund
        {
            Id = SeedGuid(72, 1),
            FundCode = "FND001",
            Name = "Balanced Growth Fund",
            RiskLevel = FundRiskLevel.Medium,
            UnitPrice = 100m,
            Currency = "EGP",
            Status = FundStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        investmentFunds.Add(new InvestmentFund
        {
            Id = SeedGuid(72, 2),
            FundCode = "FND002",
            Name = "Conservative Income Fund",
            RiskLevel = FundRiskLevel.Low,
            UnitPrice = 50m,
            Currency = "EGP",
            Status = FundStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        investmentFunds.Add(new InvestmentFund
        {
            Id = SeedGuid(72, 3),
            FundCode = "FND003",
            Name = "High Growth Fund",
            RiskLevel = FundRiskLevel.High,
            UnitPrice = 200m,
            Currency = "EGP",
            Status = FundStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        investmentFunds.Add(new InvestmentFund
        {
            Id = SeedGuid(72, 4),
            FundCode = "FND004",
            Name = "Money Market Fund",
            RiskLevel = FundRiskLevel.Low,
            UnitPrice = 25m,
            Currency = "EGP",
            Status = FundStatus.Closed,
            CreatedAt = anchor.AddDays(-10)
        });
        investmentFunds.Add(new InvestmentFund
        {
            Id = SeedGuid(72, 5),
            FundCode = "FND005",
            Name = "Sharia Compliant Fund",
            RiskLevel = FundRiskLevel.Medium,
            UnitPrice = 75m,
            Currency = "EGP",
            Status = FundStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            investmentFunds.Add(new InvestmentFund
            {
                Id = SeedGuid(72, i),
                FundCode = "FND" + i.ToString("D3"),
                Name = "Fund " + i,
                RiskLevel = (FundRiskLevel)((i - 1) % 3),
                UnitPrice = 10 + ((i * 11) % 490),
                Currency = i % 5 == 0 ? "USD" : "EGP",
                Status = i % 10 == 0 ? FundStatus.Closed : FundStatus.Active,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return investmentFunds;
    }

    public static IReadOnlyList<FundHolding> CreateFundHoldings()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<InvestmentFund> funds = CreateInvestmentFunds();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<FundHolding> fundHoldings = new();
        fundHoldings.Add(new FundHolding
        {
            Id = SeedGuid(73, 1),
            CustomerId = CustomerAhmedId,
            FundId = funds[0].Id,
            Units = 100m,
            AverageCost = 100m,
            CurrentValue = 10000m,
            CreatedAt = anchor.AddDays(-10)
        });
        fundHoldings.Add(new FundHolding
        {
            Id = SeedGuid(73, 2),
            CustomerId = CustomerSaraId,
            FundId = funds[1].Id,
            Units = 250m,
            AverageCost = 100m,
            CurrentValue = 25000m,
            CreatedAt = anchor.AddDays(-10)
        });
        fundHoldings.Add(new FundHolding
        {
            Id = SeedGuid(73, 3),
            CustomerId = CustomerOmarId,
            FundId = funds[2].Id,
            Units = 50m,
            AverageCost = 100m,
            CurrentValue = 5000m,
            CreatedAt = anchor.AddDays(-10)
        });
        fundHoldings.Add(new FundHolding
        {
            Id = SeedGuid(73, 4),
            CustomerId = CustomerLaylaId,
            FundId = funds[0].Id,
            Units = 150m,
            AverageCost = 100m,
            CurrentValue = 15000m,
            CreatedAt = anchor.AddDays(-10)
        });
        fundHoldings.Add(new FundHolding
        {
            Id = SeedGuid(73, 5),
            CustomerId = CustomerMohamedId,
            FundId = funds[4].Id,
            Units = 80m,
            AverageCost = 100m,
            CurrentValue = 8000m,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal units = 10 + ((i * 7) % 90);
            decimal averageCost = 50 + ((i * 13) % 150);
            fundHoldings.Add(new FundHolding
            {
                Id = SeedGuid(73, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                FundId = funds[(i - 1) % funds.Count].Id,
                Units = units,
                AverageCost = averageCost,
                CurrentValue = units * averageCost,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return fundHoldings;
    }

    public static IReadOnlyList<FundTransaction> CreateFundTransactions()
    {
        IReadOnlyList<FundHolding> holdings = CreateFundHoldings();
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<InvestmentFund> funds = CreateInvestmentFunds();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<FundTransaction> fundTransactions = new();
        fundTransactions.Add(new FundTransaction
        {
            Id = SeedGuid(74, 1),
            FundHoldingId = holdings[0].Id,
            CustomerId = CustomerAhmedId,
            FundId = funds[0].Id,
            Type = FundTransactionType.Buy,
            Units = 100m,
            UnitPrice = 100m,
            Amount = 10000m,
            TransactionDate = new DateTime(2026, 11, 20),
            Status = FundTransactionStatus.Completed,
            CreatedAt = anchor.AddDays(-10)
        });
        fundTransactions.Add(new FundTransaction
        {
            Id = SeedGuid(74, 2),
            FundHoldingId = holdings[1].Id,
            CustomerId = CustomerSaraId,
            FundId = funds[1].Id,
            Type = FundTransactionType.Buy,
            Units = 250m,
            UnitPrice = 100m,
            Amount = 25000m,
            TransactionDate = new DateTime(2026, 11, 21),
            Status = FundTransactionStatus.Completed,
            CreatedAt = anchor.AddDays(-10)
        });
        fundTransactions.Add(new FundTransaction
        {
            Id = SeedGuid(74, 3),
            FundHoldingId = holdings[2].Id,
            CustomerId = CustomerOmarId,
            FundId = funds[2].Id,
            Type = FundTransactionType.Sell,
            Units = 50m,
            UnitPrice = 100m,
            Amount = 5000m,
            TransactionDate = new DateTime(2026, 11, 22),
            Status = FundTransactionStatus.Completed,
            CreatedAt = anchor.AddDays(-10)
        });
        fundTransactions.Add(new FundTransaction
        {
            Id = SeedGuid(74, 4),
            FundHoldingId = holdings[3].Id,
            CustomerId = CustomerLaylaId,
            FundId = funds[3].Id,
            Type = FundTransactionType.Buy,
            Units = 150m,
            UnitPrice = 100m,
            Amount = 15000m,
            TransactionDate = new DateTime(2026, 11, 23),
            Status = FundTransactionStatus.Failed,
            CreatedAt = anchor.AddDays(-10)
        });
        fundTransactions.Add(new FundTransaction
        {
            Id = SeedGuid(74, 5),
            FundHoldingId = holdings[4].Id,
            CustomerId = CustomerMohamedId,
            FundId = funds[4].Id,
            Type = FundTransactionType.Sell,
            Units = 80m,
            UnitPrice = 100m,
            Amount = 8000m,
            TransactionDate = new DateTime(2026, 11, 24),
            Status = FundTransactionStatus.Completed,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal units = 5 + ((i * 3) % 45);
            decimal unitPrice = 50 + ((i * 7) % 150);
            fundTransactions.Add(new FundTransaction
            {
                Id = SeedGuid(74, i),
                FundHoldingId = holdings[(i - 1) % holdings.Count].Id,
                CustomerId = customers[(i - 1) % customers.Count].Id,
                FundId = funds[(i - 1) % funds.Count].Id,
                Type = (FundTransactionType)((i - 1) % 2),
                Units = units,
                UnitPrice = unitPrice,
                Amount = units * unitPrice,
                TransactionDate = anchor.AddDays(-(i % 60)),
                Status = i % 9 == 0 ? FundTransactionStatus.Failed : FundTransactionStatus.Completed,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return fundTransactions;
    }

    public static IReadOnlyList<InsurancePolicy> CreateInsurancePolicies()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<Loan> loans = CreateLoans();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<InsurancePolicy> insurancePolicies = new();
        insurancePolicies.Add(new InsurancePolicy
        {
            Id = SeedGuid(75, 1),
            CustomerId = CustomerAhmedId,
            LoanId = Loan1Id,
            PolicyNumber = "POL-0001",
            PolicyType = InsurancePolicyType.Life,
            CoverageAmount = 1000000m,
            PremiumAmount = 500m,
            PremiumFrequency = InsurancePremiumFrequency.Monthly,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2027, 1, 1),
            Status = InsurancePolicyStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        insurancePolicies.Add(new InsurancePolicy
        {
            Id = SeedGuid(75, 2),
            CustomerId = CustomerSaraId,
            LoanId = Loan2Id,
            PolicyNumber = "POL-0002",
            PolicyType = InsurancePolicyType.LoanProtection,
            CoverageAmount = 500000m,
            PremiumAmount = 300m,
            PremiumFrequency = InsurancePremiumFrequency.Monthly,
            StartDate = new DateTime(2026, 2, 1),
            EndDate = new DateTime(2027, 2, 1),
            Status = InsurancePolicyStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        insurancePolicies.Add(new InsurancePolicy
        {
            Id = SeedGuid(75, 3),
            CustomerId = CustomerOmarId,
            LoanId = null,
            PolicyNumber = "POL-0003",
            PolicyType = InsurancePolicyType.Property,
            CoverageAmount = 2000000m,
            PremiumAmount = 1200m,
            PremiumFrequency = InsurancePremiumFrequency.Yearly,
            StartDate = new DateTime(2026, 3, 1),
            EndDate = new DateTime(2031, 3, 1),
            Status = InsurancePolicyStatus.Expired,
            CreatedAt = anchor.AddDays(-10)
        });
        insurancePolicies.Add(new InsurancePolicy
        {
            Id = SeedGuid(75, 4),
            CustomerId = CustomerLaylaId,
            LoanId = loans[3].Id,
            PolicyNumber = "POL-0004",
            PolicyType = InsurancePolicyType.Life,
            CoverageAmount = 750000m,
            PremiumAmount = 400m,
            PremiumFrequency = InsurancePremiumFrequency.Quarterly,
            StartDate = new DateTime(2026, 4, 1),
            EndDate = new DateTime(2027, 4, 1),
            Status = InsurancePolicyStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        insurancePolicies.Add(new InsurancePolicy
        {
            Id = SeedGuid(75, 5),
            CustomerId = CustomerMohamedId,
            LoanId = loans[4].Id,
            PolicyNumber = "POL-0005",
            PolicyType = InsurancePolicyType.LoanProtection,
            CoverageAmount = 300000m,
            PremiumAmount = 250m,
            PremiumFrequency = InsurancePremiumFrequency.Monthly,
            StartDate = new DateTime(2026, 5, 1),
            EndDate = new DateTime(2027, 5, 1),
            Status = InsurancePolicyStatus.Cancelled,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            DateTime startDate = anchor.AddDays(-((i * 13) % 365));
            insurancePolicies.Add(new InsurancePolicy
            {
                Id = SeedGuid(75, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                LoanId = i % 3 == 0 ? null : (Guid?)loans[(i - 1) % loans.Count].Id,
                PolicyNumber = "POL-" + i.ToString("D4"),
                PolicyType = (InsurancePolicyType)((i - 1) % 3),
                CoverageAmount = 100000 + ((i * 7919) % 900000),
                PremiumAmount = 100 + ((i * 37) % 900),
                PremiumFrequency = (InsurancePremiumFrequency)(i % 3),
                StartDate = startDate,
                EndDate = startDate.AddYears(1),
                Status = (InsurancePolicyStatus)((i - 1) % 4),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return insurancePolicies;
    }

    public static IReadOnlyList<InsurancePremium> CreateInsurancePremiums()
    {
        IReadOnlyList<InsurancePolicy> policies = CreateInsurancePolicies();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<InsurancePremium> insurancePremiums = new();
        insurancePremiums.Add(new InsurancePremium
        {
            Id = SeedGuid(76, 1),
            PolicyId = policies[0].Id,
            DueDate = new DateTime(2026, 12, 1),
            Amount = 500m,
            PaidDate = new DateTime(2026, 12, 1),
            Status = InsurancePremiumStatus.Paid,
            CreatedAt = anchor.AddDays(-10)
        });
        insurancePremiums.Add(new InsurancePremium
        {
            Id = SeedGuid(76, 2),
            PolicyId = policies[1].Id,
            DueDate = new DateTime(2026, 12, 5),
            Amount = 300m,
            PaidDate = null,
            Status = InsurancePremiumStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        insurancePremiums.Add(new InsurancePremium
        {
            Id = SeedGuid(76, 3),
            PolicyId = policies[2].Id,
            DueDate = new DateTime(2026, 11, 1),
            Amount = 1200m,
            PaidDate = new DateTime(2026, 11, 1),
            Status = InsurancePremiumStatus.Paid,
            CreatedAt = anchor.AddDays(-10)
        });
        insurancePremiums.Add(new InsurancePremium
        {
            Id = SeedGuid(76, 4),
            PolicyId = policies[3].Id,
            DueDate = new DateTime(2026, 12, 10),
            Amount = 400m,
            PaidDate = null,
            Status = InsurancePremiumStatus.Overdue,
            CreatedAt = anchor.AddDays(-10)
        });
        insurancePremiums.Add(new InsurancePremium
        {
            Id = SeedGuid(76, 5),
            PolicyId = policies[4].Id,
            DueDate = new DateTime(2026, 12, 15),
            Amount = 250m,
            PaidDate = null,
            Status = InsurancePremiumStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            DateTime dueDate = anchor.AddDays((i % 60) - 30);
            InsurancePremiumStatus status = (InsurancePremiumStatus)((i - 1) % 3);
            insurancePremiums.Add(new InsurancePremium
            {
                Id = SeedGuid(76, i),
                PolicyId = policies[(i - 1) % policies.Count].Id,
                DueDate = dueDate,
                Amount = 100 + ((i * 23) % 900),
                PaidDate = status == InsurancePremiumStatus.Paid ? dueDate : null,
                Status = status,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return insurancePremiums;
    }

    public static IReadOnlyList<InsuranceClaim> CreateInsuranceClaims()
    {
        IReadOnlyList<InsurancePolicy> policies = CreateInsurancePolicies();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<InsuranceClaim> insuranceClaims = new();
        insuranceClaims.Add(new InsuranceClaim
        {
            Id = SeedGuid(77, 1),
            PolicyId = policies[0].Id,
            ClaimNumber = "CLM-0001",
            ClaimAmount = 50000m,
            ClaimDate = new DateTime(2026, 11, 10),
            Description = "Death benefit claim",
            Status = InsuranceClaimStatus.Pending,
            DecidedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        insuranceClaims.Add(new InsuranceClaim
        {
            Id = SeedGuid(77, 2),
            PolicyId = policies[1].Id,
            ClaimNumber = "CLM-0002",
            ClaimAmount = 25000m,
            ClaimDate = new DateTime(2026, 11, 12),
            Description = "Loan protection claim",
            Status = InsuranceClaimStatus.Approved,
            DecidedDate = new DateTime(2026, 11, 15),
            CreatedAt = anchor.AddDays(-10)
        });
        insuranceClaims.Add(new InsuranceClaim
        {
            Id = SeedGuid(77, 3),
            PolicyId = policies[2].Id,
            ClaimNumber = "CLM-0003",
            ClaimAmount = 100000m,
            ClaimDate = new DateTime(2026, 11, 14),
            Description = "Property damage claim",
            Status = InsuranceClaimStatus.Paid,
            DecidedDate = new DateTime(2026, 11, 17),
            CreatedAt = anchor.AddDays(-10)
        });
        insuranceClaims.Add(new InsuranceClaim
        {
            Id = SeedGuid(77, 4),
            PolicyId = policies[3].Id,
            ClaimNumber = "CLM-0004",
            ClaimAmount = 15000m,
            ClaimDate = new DateTime(2026, 11, 16),
            Description = "Disability claim",
            Status = InsuranceClaimStatus.Rejected,
            DecidedDate = new DateTime(2026, 11, 19),
            CreatedAt = anchor.AddDays(-10)
        });
        insuranceClaims.Add(new InsuranceClaim
        {
            Id = SeedGuid(77, 5),
            PolicyId = policies[4].Id,
            ClaimNumber = "CLM-0005",
            ClaimAmount = 8000m,
            ClaimDate = new DateTime(2026, 11, 18),
            Description = "Hospitalization claim",
            Status = InsuranceClaimStatus.Pending,
            DecidedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            DateTime claimDate = anchor.AddDays(-(i % 90));
            InsuranceClaimStatus status = (InsuranceClaimStatus)((i - 1) % 4);
            insuranceClaims.Add(new InsuranceClaim
            {
                Id = SeedGuid(77, i),
                PolicyId = policies[(i - 1) % policies.Count].Id,
                ClaimNumber = "CLM-" + i.ToString("D4"),
                ClaimAmount = 1000 + ((i * 613) % 99000),
                ClaimDate = claimDate,
                Description = "Claim " + i,
                Status = status,
                DecidedDate = status != InsuranceClaimStatus.Pending ? claimDate.AddDays(3) : null,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return insuranceClaims;
    }

    public static IReadOnlyList<InstantPayment> CreateInstantPayments()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<InstantPayment> payments = new();
        payments.Add(new InstantPayment
        {
            Id = SeedGuid(78, 1),
            FromAccountId = accounts[0].Id,
            ToAccountId = accounts[1].Id,
            Amount = 5000m,
            Fee = 25m,
            Reference = "IP-0001",
            Status = InstantPaymentStatus.Completed,
            PaymentDate = anchor.AddDays(-5),
            CreatedAt = anchor.AddDays(-10)
        });
        payments.Add(new InstantPayment
        {
            Id = SeedGuid(78, 2),
            FromAccountId = accounts[1].Id,
            ToAccountId = accounts[2].Id,
            Amount = 2500m,
            Fee = 12.50m,
            Reference = "IP-0002",
            Status = InstantPaymentStatus.Completed,
            PaymentDate = anchor.AddDays(-3),
            CreatedAt = anchor.AddDays(-10)
        });
        payments.Add(new InstantPayment
        {
            Id = SeedGuid(78, 3),
            FromAccountId = accounts[2].Id,
            ToAccountId = accounts[3].Id,
            Amount = 12000m,
            Fee = 60m,
            Reference = "IP-0003",
            Status = InstantPaymentStatus.Pending,
            PaymentDate = anchor.AddDays(-1),
            CreatedAt = anchor.AddDays(-10)
        });
        payments.Add(new InstantPayment
        {
            Id = SeedGuid(78, 4),
            FromAccountId = accounts[3].Id,
            ToAccountId = accounts[4].Id,
            Amount = 800m,
            Fee = 10m,
            Reference = "IP-0004",
            Status = InstantPaymentStatus.Completed,
            PaymentDate = anchor.AddDays(-7),
            CreatedAt = anchor.AddDays(-10)
        });
        payments.Add(new InstantPayment
        {
            Id = SeedGuid(78, 5),
            FromAccountId = accounts[4].Id,
            ToAccountId = accounts[0].Id,
            Amount = 15000m,
            Fee = 75m,
            Reference = "IP-0005",
            Status = InstantPaymentStatus.Failed,
            PaymentDate = anchor.AddDays(-2),
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal amount = 100 + ((i * 137) % 9000);
            decimal fee = Math.Round(Math.Max(amount * 0.005m, 10m), 2, MidpointRounding.AwayFromZero);
            InstantPaymentStatus status = (i - 1) % 24 == 0 ? InstantPaymentStatus.Failed : i % 4 == 0 ? InstantPaymentStatus.Pending : InstantPaymentStatus.Completed;
            payments.Add(new InstantPayment
            {
                Id = SeedGuid(78, i),
                FromAccountId = accounts[(i - 1) % accounts.Count].Id,
                ToAccountId = accounts[i % accounts.Count].Id,
                Amount = amount,
                Fee = fee,
                Reference = "IP-" + i.ToString("D4"),
                Status = status,
                PaymentDate = anchor.AddDays(-(i % 30)),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return payments;
    }

    public static IReadOnlyList<PaymentLink> CreatePaymentLinks()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<PaymentLink> links = new();
        links.Add(new PaymentLink
        {
            Id = SeedGuid(79, 1),
            AccountId = accounts[0].Id,
            Amount = 1500m,
            Title = "Invoice payment 1",
            LinkCode = "PL-0001",
            ExpiryDate = anchor.AddDays(14),
            Status = PaymentLinkStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        links.Add(new PaymentLink
        {
            Id = SeedGuid(79, 2),
            AccountId = accounts[1].Id,
            Amount = 2500m,
            Title = "Invoice payment 2",
            LinkCode = "PL-0002",
            ExpiryDate = anchor.AddDays(-2),
            Status = PaymentLinkStatus.Paid,
            PaidDate = anchor.AddDays(-1),
            CreatedAt = anchor.AddDays(-10)
        });
        links.Add(new PaymentLink
        {
            Id = SeedGuid(79, 3),
            AccountId = accounts[2].Id,
            Amount = 800m,
            Title = "Invoice payment 3",
            LinkCode = "PL-0003",
            ExpiryDate = anchor.AddDays(-3),
            Status = PaymentLinkStatus.Paid,
            PaidDate = anchor.AddDays(-2),
            CreatedAt = anchor.AddDays(-10)
        });
        links.Add(new PaymentLink
        {
            Id = SeedGuid(79, 4),
            AccountId = accounts[3].Id,
            Amount = 5000m,
            Title = "Invoice payment 4",
            LinkCode = "PL-0004",
            ExpiryDate = anchor.AddDays(-5),
            Status = PaymentLinkStatus.Expired,
            CreatedAt = anchor.AddDays(-10)
        });
        links.Add(new PaymentLink
        {
            Id = SeedGuid(79, 5),
            AccountId = accounts[4].Id,
            Amount = 1200m,
            Title = "Invoice payment 5",
            LinkCode = "PL-0005",
            ExpiryDate = anchor.AddDays(7),
            Status = PaymentLinkStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal amount = 200 + ((i * 53) % 4800);
            PaymentLinkStatus status = i % 7 == 0 ? PaymentLinkStatus.Expired : i % 3 == 0 ? PaymentLinkStatus.Paid : PaymentLinkStatus.Active;
            links.Add(new PaymentLink
            {
                Id = SeedGuid(79, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                Amount = amount,
                Title = "Payment link " + i,
                LinkCode = "PL-" + i.ToString("D4"),
                ExpiryDate = status == PaymentLinkStatus.Active ? anchor.AddDays(10 + (i % 10)) : anchor.AddDays(-(i % 10)),
                Status = status,
                PaidDate = status == PaymentLinkStatus.Paid ? anchor.AddDays(-(i % 5)) : null,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return links;
    }

    public static IReadOnlyList<MerchantDebitMandate> CreateMerchantDebitMandates()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<MerchantDebitMandate> mandates = new();
        mandates.Add(new MerchantDebitMandate
        {
            Id = SeedGuid(80, 1),
            CustomerId = customers[0].Id,
            AccountId = accounts[0].Id,
            MerchantName = "Electricity Company",
            MaxAmount = 2000m,
            Frequency = 1,
            NextDebitDate = anchor.AddDays(5),
            Status = MerchantMandateStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        mandates.Add(new MerchantDebitMandate
        {
            Id = SeedGuid(80, 2),
            CustomerId = customers[1].Id,
            AccountId = accounts[1].Id,
            MerchantName = "Internet Provider",
            MaxAmount = 1500m,
            Frequency = 1,
            NextDebitDate = anchor.AddDays(10),
            Status = MerchantMandateStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        mandates.Add(new MerchantDebitMandate
        {
            Id = SeedGuid(80, 3),
            CustomerId = customers[2].Id,
            AccountId = accounts[2].Id,
            MerchantName = "Streaming Service",
            MaxAmount = 500m,
            Frequency = 1,
            NextDebitDate = anchor.AddDays(3),
            Status = MerchantMandateStatus.Paused,
            CreatedAt = anchor.AddDays(-10)
        });
        mandates.Add(new MerchantDebitMandate
        {
            Id = SeedGuid(80, 4),
            CustomerId = customers[3].Id,
            AccountId = accounts[3].Id,
            MerchantName = "Gym Membership",
            MaxAmount = 800m,
            Frequency = 2,
            NextDebitDate = anchor.AddDays(15),
            Status = MerchantMandateStatus.Active,
            CreatedAt = anchor.AddDays(-10)
        });
        mandates.Add(new MerchantDebitMandate
        {
            Id = SeedGuid(80, 5),
            CustomerId = customers[4].Id,
            AccountId = accounts[4].Id,
            MerchantName = "Water Company",
            MaxAmount = 1000m,
            Frequency = 1,
            NextDebitDate = anchor.AddDays(7),
            Status = MerchantMandateStatus.Cancelled,
            CreatedAt = anchor.AddDays(-10)
        });
        string[] merchants = new[] { "Electricity Company", "Internet Provider", "Streaming Service", "Gym Membership", "Water Company" };
        for (int i = 6; i <= 100; i++)
        {
            decimal maxAmount = 500 + ((i * 97) % 4500);
            MerchantMandateStatus status = i % 7 == 0 ? MerchantMandateStatus.Paused : i % 7 == 1 ? MerchantMandateStatus.Cancelled : MerchantMandateStatus.Active;
            mandates.Add(new MerchantDebitMandate
            {
                Id = SeedGuid(80, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                MerchantName = merchants[(i - 1) % merchants.Length],
                MaxAmount = maxAmount,
                Frequency = 1 + (i % 3),
                NextDebitDate = anchor.AddDays(i % 30),
                Status = status,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return mandates;
    }

    public static IReadOnlyList<BulkPayrollBatch> CreateBulkPayrollBatches()
    {
        IReadOnlyList<Branch> branches = CreateBranches();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<BulkPayrollBatch> batches = new();
        batches.Add(new BulkPayrollBatch
        {
            Id = SeedGuid(81, 1),
            BranchId = branches[0].Id,
            CompanyName = "Alpha Trading Co",
            TotalAmount = 250000m,
            EmployeeCount = 25,
            PayDate = new DateTime(2026, 11, 30),
            Status = BulkPayrollStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        batches.Add(new BulkPayrollBatch
        {
            Id = SeedGuid(81, 2),
            BranchId = branches[1].Id,
            CompanyName = "Beta Services Ltd",
            TotalAmount = 180000m,
            EmployeeCount = 18,
            PayDate = new DateTime(2026, 12, 5),
            Status = BulkPayrollStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        batches.Add(new BulkPayrollBatch
        {
            Id = SeedGuid(81, 3),
            BranchId = branches[0].Id,
            CompanyName = "Gamma Industries",
            TotalAmount = 320000m,
            EmployeeCount = 32,
            PayDate = new DateTime(2026, 11, 28),
            Status = BulkPayrollStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        batches.Add(new BulkPayrollBatch
        {
            Id = SeedGuid(81, 4),
            BranchId = branches[1].Id,
            CompanyName = "Delta Foods",
            TotalAmount = 95000m,
            EmployeeCount = 12,
            PayDate = new DateTime(2026, 12, 1),
            Status = BulkPayrollStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        batches.Add(new BulkPayrollBatch
        {
            Id = SeedGuid(81, 5),
            BranchId = branches[0].Id,
            CompanyName = "Epsilon Tech",
            TotalAmount = 410000m,
            EmployeeCount = 40,
            PayDate = new DateTime(2026, 11, 25),
            Status = BulkPayrollStatus.Processing,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal totalAmount = 50000 + ((i * 991) % 200000);
            BulkPayrollStatus status = i % 7 == 0 ? BulkPayrollStatus.Processing : i % 4 == 0 ? BulkPayrollStatus.Pending : BulkPayrollStatus.Completed;
            batches.Add(new BulkPayrollBatch
            {
                Id = SeedGuid(81, i),
                BranchId = branches[(i - 1) % branches.Count].Id,
                CompanyName = "Company " + i,
                TotalAmount = totalAmount,
                EmployeeCount = 5 + (i % 15),
                PayDate = anchor.AddDays(i % 30),
                Status = status,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return batches;
    }

    public static IReadOnlyList<BulkPayrollItem> CreateBulkPayrollItems()
    {
        IReadOnlyList<BulkPayrollBatch> batches = CreateBulkPayrollBatches();
        IReadOnlyList<Employee> employees = CreateEmployees();
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<BulkPayrollItem> items = new();
        items.Add(new BulkPayrollItem
        {
            Id = SeedGuid(82, 1),
            BatchId = batches[0].Id,
            EmployeeId = employees[0].Id,
            AccountId = accounts[0].Id,
            Amount = 5000m,
            Status = BulkPayrollItemStatus.Paid,
            CreatedAt = anchor.AddDays(-10)
        });
        items.Add(new BulkPayrollItem
        {
            Id = SeedGuid(82, 2),
            BatchId = batches[1].Id,
            EmployeeId = employees[1].Id,
            AccountId = accounts[1].Id,
            Amount = 7500m,
            Status = BulkPayrollItemStatus.Paid,
            CreatedAt = anchor.AddDays(-10)
        });
        items.Add(new BulkPayrollItem
        {
            Id = SeedGuid(82, 3),
            BatchId = batches[2].Id,
            EmployeeId = employees[2].Id,
            AccountId = accounts[2].Id,
            Amount = 6200m,
            Status = BulkPayrollItemStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        items.Add(new BulkPayrollItem
        {
            Id = SeedGuid(82, 4),
            BatchId = batches[3].Id,
            EmployeeId = employees[3].Id,
            AccountId = accounts[3].Id,
            Amount = 4800m,
            Status = BulkPayrollItemStatus.Paid,
            CreatedAt = anchor.AddDays(-10)
        });
        items.Add(new BulkPayrollItem
        {
            Id = SeedGuid(82, 5),
            BatchId = batches[4].Id,
            EmployeeId = employees[4].Id,
            AccountId = accounts[4].Id,
            Amount = 9000m,
            Status = BulkPayrollItemStatus.Failed,
            FailureReason = "Insufficient batch funds.",
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal amount = 3000 + ((i * 173) % 12000);
            BulkPayrollItemStatus status = (i - 1) % 10 == 0 ? BulkPayrollItemStatus.Failed : i % 5 == 0 ? BulkPayrollItemStatus.Pending : BulkPayrollItemStatus.Paid;
            items.Add(new BulkPayrollItem
            {
                Id = SeedGuid(82, i),
                BatchId = batches[(i - 1) % batches.Count].Id,
                EmployeeId = employees[(i - 1) % employees.Count].Id,
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                Amount = amount,
                Status = status,
                FailureReason = status == BulkPayrollItemStatus.Failed ? "Insufficient batch funds." : null,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return items;
    }

    public static IReadOnlyList<TransferTrackingEvent> CreateTransferTrackingEvents()
    {
        IReadOnlyList<InternationalTransfer> transfers = CreateInternationalTransfers();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<TransferTrackingEvent> events = new();
        events.Add(new TransferTrackingEvent
        {
            Id = SeedGuid(83, 1),
            InternationalTransferId = transfers[0].Id,
            EventStatus = TransferTrackingStatus.Sent,
            Location = "Cairo Hub",
            EventDate = anchor.AddDays(-5),
            Notes = "Payment sent from Cairo hub",
            CreatedAt = anchor.AddDays(-10)
        });
        events.Add(new TransferTrackingEvent
        {
            Id = SeedGuid(83, 2),
            InternationalTransferId = transfers[1].Id,
            EventStatus = TransferTrackingStatus.InTransit,
            Location = "SWIFT Network",
            EventDate = anchor.AddDays(-4),
            Notes = "In transit via SWIFT network",
            CreatedAt = anchor.AddDays(-10)
        });
        events.Add(new TransferTrackingEvent
        {
            Id = SeedGuid(83, 3),
            InternationalTransferId = transfers[2].Id,
            EventStatus = TransferTrackingStatus.Delivered,
            Location = "Alexandria Branch",
            EventDate = anchor.AddDays(-3),
            Notes = "Delivered to beneficiary bank",
            CreatedAt = anchor.AddDays(-10)
        });
        events.Add(new TransferTrackingEvent
        {
            Id = SeedGuid(83, 4),
            InternationalTransferId = transfers[3].Id,
            EventStatus = TransferTrackingStatus.Sent,
            Location = "Giza Office",
            EventDate = anchor.AddDays(-2),
            CreatedAt = anchor.AddDays(-10)
        });
        events.Add(new TransferTrackingEvent
        {
            Id = SeedGuid(83, 5),
            InternationalTransferId = transfers[4].Id,
            EventStatus = TransferTrackingStatus.InTransit,
            Location = "Correspondent Bank",
            EventDate = anchor.AddDays(-1),
            Notes = "Held at correspondent bank",
            CreatedAt = anchor.AddDays(-10)
        });
        string[] locations = new[] { "Cairo Hub", "Alexandria Branch", "Giza Office", "SWIFT Network", "Correspondent Bank" };
        for (int i = 6; i <= 100; i++)
        {
            TransferTrackingStatus status = (TransferTrackingStatus)((i - 1) % 3);
            events.Add(new TransferTrackingEvent
            {
                Id = SeedGuid(83, i),
                InternationalTransferId = transfers[(i - 1) % transfers.Count].Id,
                EventStatus = status,
                Location = locations[(i - 1) % locations.Length],
                EventDate = anchor.AddDays(-(i % 20)),
                Notes = i % 4 == 0 ? null : "Tracking event " + i,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return events;
    }

    public static IReadOnlyList<EWallet> CreateEWallets()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<EWallet> wallets = new();
        wallets.Add(new EWallet(SeedGuid(84, 1), customers[0].Id, "WLT-000001", new Money(5000m, "EGP"), 10000m, EWalletStatus.Active)
        {
            CreatedAt = anchor.AddDays(-10)
        });
        wallets.Add(new EWallet(SeedGuid(84, 2), customers[1].Id, "WLT-000002", new Money(12000m, "EGP"), 20000m, EWalletStatus.Active)
        {
            CreatedAt = anchor.AddDays(-10)
        });
        wallets.Add(new EWallet(SeedGuid(84, 3), customers[2].Id, "WLT-000003", new Money(800m, "EGP"), 5000m, EWalletStatus.Active)
        {
            CreatedAt = anchor.AddDays(-10)
        });
        wallets.Add(new EWallet(SeedGuid(84, 4), customers[3].Id, "WLT-000004", new Money(15000m, "EGP"), 25000m, EWalletStatus.Active)
        {
            CreatedAt = anchor.AddDays(-10)
        });
        wallets.Add(new EWallet(SeedGuid(84, 5), customers[4].Id, "WLT-000005", new Money(2500m, "EGP"), 8000m, EWalletStatus.Active)
        {
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal balance = 500 + ((i * 211) % 20000);
            decimal dailyLimit = 5000 + ((i * 37) % 15000);
            EWalletStatus status = i % 10 == 0 ? EWalletStatus.Blocked : EWalletStatus.Active;
            wallets.Add(new EWallet(SeedGuid(84, i), customers[(i - 1) % customers.Count].Id, "WLT-" + i.ToString("D6"), new Money(balance, "EGP"), dailyLimit, status)
            {
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return wallets;
    }

    public static IReadOnlyList<EWalletTransaction> CreateEWalletTransactions()
    {
        IReadOnlyList<EWallet> wallets = CreateEWallets();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<EWalletTransaction> transactions = new();
        transactions.Add(new EWalletTransaction
        {
            Id = SeedGuid(85, 1),
            WalletId = wallets[0].Id,
            Type = EWalletTransactionType.TopUp,
            Amount = 5000m,
            BalanceAfter = 10000m,
            Description = "Top-up from account",
            TransactionDate = anchor.AddDays(-5),
            CreatedAt = anchor.AddDays(-10)
        });
        transactions.Add(new EWalletTransaction
        {
            Id = SeedGuid(85, 2),
            WalletId = wallets[1].Id,
            Type = EWalletTransactionType.Payment,
            Amount = 1200m,
            BalanceAfter = 10800m,
            Description = "Online merchant payment",
            TransactionDate = anchor.AddDays(-4),
            CreatedAt = anchor.AddDays(-10)
        });
        transactions.Add(new EWalletTransaction
        {
            Id = SeedGuid(85, 3),
            WalletId = wallets[2].Id,
            Type = EWalletTransactionType.Transfer,
            Amount = 800m,
            BalanceAfter = 7200m,
            Description = "Transfer to another wallet",
            TransactionDate = anchor.AddDays(-3),
            CreatedAt = anchor.AddDays(-10)
        });
        transactions.Add(new EWalletTransaction
        {
            Id = SeedGuid(85, 4),
            WalletId = wallets[3].Id,
            Type = EWalletTransactionType.Refund,
            Amount = 500m,
            BalanceAfter = 15500m,
            Description = "Refund from merchant",
            TransactionDate = anchor.AddDays(-2),
            CreatedAt = anchor.AddDays(-10)
        });
        transactions.Add(new EWalletTransaction
        {
            Id = SeedGuid(85, 5),
            WalletId = wallets[4].Id,
            Type = EWalletTransactionType.TopUp,
            Amount = 2500m,
            BalanceAfter = 5000m,
            Description = "Top-up from account",
            TransactionDate = anchor.AddDays(-1),
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal amount = 100 + ((i * 67) % 4900);
            EWalletTransactionType type = (EWalletTransactionType)((i - 1) % 4);
            transactions.Add(new EWalletTransaction
            {
                Id = SeedGuid(85, i),
                WalletId = wallets[(i - 1) % wallets.Count].Id,
                Type = type,
                Amount = amount,
                BalanceAfter = 500 + ((i * 211) % 20000),
                Description = "Wallet transaction " + i,
                TransactionDate = anchor.AddDays(-(i % 25)),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return transactions;
    }

    public static IReadOnlyList<CardlessWithdrawal> CreateCardlessWithdrawals()
    {
        IReadOnlyList<Account> accounts = CreateAccounts();
        IReadOnlyList<ATM> atms = CreateATMs();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<CardlessWithdrawal> withdrawals = new();
        withdrawals.Add(new CardlessWithdrawal
        {
            Id = SeedGuid(86, 1),
            AccountId = accounts[0].Id,
            Code = "100007",
            Amount = 1000m,
            ExpiryDate = anchor.AddDays(1),
            Status = CardlessWithdrawalStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        withdrawals.Add(new CardlessWithdrawal
        {
            Id = SeedGuid(86, 2),
            AccountId = accounts[1].Id,
            Code = "100014",
            Amount = 2000m,
            ExpiryDate = anchor.AddDays(2),
            Status = CardlessWithdrawalStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        withdrawals.Add(new CardlessWithdrawal
        {
            Id = SeedGuid(86, 3),
            AccountId = accounts[2].Id,
            Code = "100021",
            Amount = 500m,
            ExpiryDate = anchor.AddDays(1),
            Status = CardlessWithdrawalStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        withdrawals.Add(new CardlessWithdrawal
        {
            Id = SeedGuid(86, 4),
            AccountId = accounts[3].Id,
            Code = "100028",
            Amount = 1500m,
            ExpiryDate = anchor.AddDays(3),
            Status = CardlessWithdrawalStatus.Pending,
            CreatedAt = anchor.AddDays(-10)
        });
        withdrawals.Add(new CardlessWithdrawal
        {
            Id = SeedGuid(86, 5),
            AccountId = accounts[4].Id,
            Code = "100035",
            Amount = 3000m,
            ExpiryDate = anchor.AddDays(-2),
            Status = CardlessWithdrawalStatus.Expired,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal amount = 200 + ((i * 83) % 4800);
            CardlessWithdrawalStatus status = i % 7 == 0 ? CardlessWithdrawalStatus.Expired : i % 4 == 0 ? CardlessWithdrawalStatus.Pending : CardlessWithdrawalStatus.Redeemed;
            withdrawals.Add(new CardlessWithdrawal
            {
                Id = SeedGuid(86, i),
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                AtmId = status == CardlessWithdrawalStatus.Redeemed ? atms[(i - 1) % atms.Count].Id : null,
                Code = (100000 + (i * 7)).ToString(),
                Amount = amount,
                ExpiryDate = status == CardlessWithdrawalStatus.Pending ? anchor.AddDays(1 + (i % 5)) : anchor.AddDays(-(i % 10)),
                Status = status,
                WithdrawnDate = status == CardlessWithdrawalStatus.Redeemed ? anchor.AddDays(-(i % 8)) : null,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return withdrawals;
    }

    public static IReadOnlyList<OtpCode> CreateOtpCodes()
    {
        IReadOnlyList<AppUser> users = CreateAppUsers();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<OtpCode> otpCodes = new();
        otpCodes.Add(new OtpCode
        {
            Id = SeedGuid(87, 1),
            AppUserId = users[0].Id,
            Code = "123456",
            Purpose = "Login",
            ExpiryDate = anchor.AddMinutes(10),
            IsUsed = true,
            Attempts = 1,
            CreatedAt = anchor.AddDays(-((1 * 2) % 120))
        });
        otpCodes.Add(new OtpCode
        {
            Id = SeedGuid(87, 2),
            AppUserId = users[1].Id,
            Code = "654321",
            Purpose = "Transfer",
            ExpiryDate = anchor.AddMinutes(10),
            IsUsed = true,
            Attempts = 2,
            CreatedAt = anchor.AddDays(-((2 * 2) % 120))
        });
        otpCodes.Add(new OtpCode
        {
            Id = SeedGuid(87, 3),
            AppUserId = users[2].Id,
            Code = "111111",
            Purpose = "PasswordReset",
            ExpiryDate = anchor.AddDays(-1),
            IsUsed = false,
            Attempts = 2,
            CreatedAt = anchor.AddDays(-((3 * 2) % 120))
        });
        otpCodes.Add(new OtpCode
        {
            Id = SeedGuid(87, 4),
            AppUserId = users[3].Id,
            Code = "222222",
            Purpose = "Login",
            ExpiryDate = anchor.AddDays(365),
            IsUsed = false,
            Attempts = 0,
            CreatedAt = anchor.AddDays(-((4 * 2) % 120))
        });
        otpCodes.Add(new OtpCode
        {
            Id = SeedGuid(87, 5),
            AppUserId = users[4].Id,
            Code = "333333",
            Purpose = "HighValueTransaction",
            ExpiryDate = anchor.AddMinutes(10),
            IsUsed = true,
            Attempts = 1,
            CreatedAt = anchor.AddDays(-((5 * 2) % 120))
        });
        for (int i = 6; i <= 100; i++)
        {
            string[] purposes = new[] { "Login", "Transfer", "PasswordReset", "HighValueTransaction" };
            bool isUsed = i <= 62;
            DateTime expiryDate = i <= 62 ? anchor.AddMinutes(10) : i <= 86 ? anchor.AddDays(-1) : anchor.AddDays(365);
            int attempts = i >= 87 ? 0 : 1 + (i % 3);
            otpCodes.Add(new OtpCode
            {
                Id = SeedGuid(87, i),
                AppUserId = users[(i - 1) % users.Count].Id,
                Code = (100000 + ((i * 7919) % 900000)).ToString("D6"),
                Purpose = purposes[(i - 1) % purposes.Length],
                ExpiryDate = expiryDate,
                IsUsed = isUsed,
                Attempts = attempts,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return otpCodes;
    }

    public static IReadOnlyList<TrustedDevice> CreateTrustedDevices()
    {
        IReadOnlyList<AppUser> users = CreateAppUsers();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<TrustedDevice> devices = new();
        devices.Add(new TrustedDevice
        {
            Id = SeedGuid(88, 1),
            AppUserId = users[0].Id,
            DeviceName = "Laptop",
            DeviceFingerprint = "FP-1001",
            LastUsedAt = anchor.AddDays(-1),
            IsTrusted = true,
            CreatedAt = anchor.AddDays(-((1 * 2) % 120))
        });
        devices.Add(new TrustedDevice
        {
            Id = SeedGuid(88, 2),
            AppUserId = users[1].Id,
            DeviceName = "Mobile",
            DeviceFingerprint = "FP-1002",
            LastUsedAt = anchor.AddDays(-2),
            IsTrusted = true,
            CreatedAt = anchor.AddDays(-((2 * 2) % 120))
        });
        devices.Add(new TrustedDevice
        {
            Id = SeedGuid(88, 3),
            AppUserId = users[2].Id,
            DeviceName = "Tablet",
            DeviceFingerprint = "FP-1003",
            LastUsedAt = anchor.AddDays(-3),
            IsTrusted = false,
            CreatedAt = anchor.AddDays(-((3 * 2) % 120))
        });
        devices.Add(new TrustedDevice
        {
            Id = SeedGuid(88, 4),
            AppUserId = users[3].Id,
            DeviceName = "Desktop",
            DeviceFingerprint = "FP-1004",
            LastUsedAt = anchor.AddDays(-4),
            IsTrusted = false,
            CreatedAt = anchor.AddDays(-((4 * 2) % 120))
        });
        devices.Add(new TrustedDevice
        {
            Id = SeedGuid(88, 5),
            AppUserId = users[4].Id,
            DeviceName = "Mobile",
            DeviceFingerprint = "FP-1005",
            LastUsedAt = anchor.AddDays(-5),
            IsTrusted = true,
            CreatedAt = anchor.AddDays(-((5 * 2) % 120))
        });
        for (int i = 6; i <= 100; i++)
        {
            devices.Add(new TrustedDevice
            {
                Id = SeedGuid(88, i),
                AppUserId = users[(i - 1) % users.Count].Id,
                DeviceName = "Device " + i,
                DeviceFingerprint = "FP-" + (1000 + i),
                LastUsedAt = anchor.AddDays(-(i % 30)),
                IsTrusted = (i % 10) >= 3,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return devices;
    }

    public static IReadOnlyList<FraudRule> CreateFraudRules()
    {
        DateTime anchor = new DateTime(2026, 11, 26);
        List<FraudRule> rules = new();
        rules.Add(new FraudRule
        {
            Id = SeedGuid(89, 1),
            RuleCode = "FR-0001",
            Name = "Large amount alert",
            RuleType = FraudRuleType.AmountThreshold,
            ThresholdValue = 50000m,
            RiskScore = 40,
            IsActive = true,
            Action = FraudRuleAction.AlertOnly,
            CreatedAt = anchor.AddDays(-((1 * 2) % 120))
        });
        rules.Add(new FraudRule
        {
            Id = SeedGuid(89, 2),
            RuleCode = "FR-0002",
            Name = "Large amount block",
            RuleType = FraudRuleType.AmountThreshold,
            ThresholdValue = 100000m,
            RiskScore = 60,
            IsActive = true,
            Action = FraudRuleAction.Block,
            CreatedAt = anchor.AddDays(-((2 * 2) % 120))
        });
        rules.Add(new FraudRule
        {
            Id = SeedGuid(89, 3),
            RuleCode = "FR-0003",
            Name = "Velocity alert",
            RuleType = FraudRuleType.Velocity,
            ThresholdValue = 5m,
            RiskScore = 30,
            IsActive = true,
            Action = FraudRuleAction.AlertOnly,
            CreatedAt = anchor.AddDays(-((3 * 2) % 120))
        });
        rules.Add(new FraudRule
        {
            Id = SeedGuid(89, 4),
            RuleCode = "FR-0004",
            Name = "Velocity block",
            RuleType = FraudRuleType.Velocity,
            ThresholdValue = 5m,
            RiskScore = 50,
            IsActive = false,
            Action = FraudRuleAction.Block,
            CreatedAt = anchor.AddDays(-((4 * 2) % 120))
        });
        rules.Add(new FraudRule
        {
            Id = SeedGuid(89, 5),
            RuleCode = "FR-0005",
            Name = "New device alert",
            RuleType = FraudRuleType.NewDevice,
            ThresholdValue = 0m,
            RiskScore = 20,
            IsActive = true,
            Action = FraudRuleAction.AlertOnly,
            CreatedAt = anchor.AddDays(-((5 * 2) % 120))
        });
        rules.Add(new FraudRule
        {
            Id = SeedGuid(89, 6),
            RuleCode = "FR-0006",
            Name = "New device watch",
            RuleType = FraudRuleType.NewDevice,
            ThresholdValue = 0m,
            RiskScore = 25,
            IsActive = false,
            Action = FraudRuleAction.AlertOnly,
            CreatedAt = anchor.AddDays(-((6 * 2) % 120))
        });
        rules.Add(new FraudRule
        {
            Id = SeedGuid(89, 7),
            RuleCode = "FR-0007",
            Name = "Unusual hour alert",
            RuleType = FraudRuleType.UnusualHour,
            ThresholdValue = 0m,
            RiskScore = 15,
            IsActive = true,
            Action = FraudRuleAction.AlertOnly,
            CreatedAt = anchor.AddDays(-((7 * 2) % 120))
        });
        rules.Add(new FraudRule
        {
            Id = SeedGuid(89, 8),
            RuleCode = "FR-0008",
            Name = "Unusual hour watch",
            RuleType = FraudRuleType.UnusualHour,
            ThresholdValue = 0m,
            RiskScore = 10,
            IsActive = false,
            Action = FraudRuleAction.AlertOnly,
            CreatedAt = anchor.AddDays(-((8 * 2) % 120))
        });
        for (int i = 9; i <= 100; i++)
        {
            rules.Add(new FraudRule
            {
                Id = SeedGuid(89, i),
                RuleCode = "FR-" + i.ToString("D4"),
                Name = "Rule " + i,
                RuleType = (FraudRuleType)((i - 1) % 4),
                ThresholdValue = 1000 + ((i * 137) % 49000),
                RiskScore = 10 + ((i * 7) % 40),
                IsActive = (i % 10) < 6,
                Action = (i % 3 == 0) ? FraudRuleAction.Block : FraudRuleAction.AlertOnly,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return rules;
    }

    public static IReadOnlyList<FraudRuleEvaluation> CreateFraudRuleEvaluations()
    {
        IReadOnlyList<FraudRule> rules = CreateFraudRules();
        IReadOnlyList<Account> accounts = CreateAccounts();
        IReadOnlyList<Transaction> transactions = CreateTransactions();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<FraudRuleEvaluation> evaluations = new();
        evaluations.Add(new FraudRuleEvaluation
        {
            Id = SeedGuid(90, 1),
            FraudRuleId = rules[0].Id,
            AccountId = accounts[0].Id,
            TransactionId = transactions[0].Id,
            Score = 60,
            Triggered = true,
            EvaluatedAt = anchor.AddDays(-(1 % 20)),
            CreatedAt = anchor.AddDays(-((1 * 2) % 120))
        });
        evaluations.Add(new FraudRuleEvaluation
        {
            Id = SeedGuid(90, 2),
            FraudRuleId = rules[1].Id,
            AccountId = accounts[1].Id,
            TransactionId = transactions[1].Id,
            Score = 75,
            Triggered = true,
            EvaluatedAt = anchor.AddDays(-(2 % 20)),
            CreatedAt = anchor.AddDays(-((2 * 2) % 120))
        });
        evaluations.Add(new FraudRuleEvaluation
        {
            Id = SeedGuid(90, 3),
            FraudRuleId = rules[2].Id,
            AccountId = accounts[2].Id,
            TransactionId = transactions[2].Id,
            Score = 10,
            Triggered = false,
            EvaluatedAt = anchor.AddDays(-(3 % 20)),
            CreatedAt = anchor.AddDays(-((3 * 2) % 120))
        });
        evaluations.Add(new FraudRuleEvaluation
        {
            Id = SeedGuid(90, 4),
            FraudRuleId = rules[3].Id,
            AccountId = accounts[3].Id,
            TransactionId = transactions[3].Id,
            Score = 80,
            Triggered = true,
            EvaluatedAt = anchor.AddDays(-(4 % 20)),
            CreatedAt = anchor.AddDays(-((4 * 2) % 120))
        });
        evaluations.Add(new FraudRuleEvaluation
        {
            Id = SeedGuid(90, 5),
            FraudRuleId = rules[4].Id,
            AccountId = accounts[4].Id,
            TransactionId = transactions[4].Id,
            Score = 20,
            Triggered = false,
            EvaluatedAt = anchor.AddDays(-(5 % 20)),
            CreatedAt = anchor.AddDays(-((5 * 2) % 120))
        });
        for (int i = 6; i <= 100; i++)
        {
            bool triggered = i <= 57;
            int score = triggered ? 60 + ((i * 3) % 40) : 10 + ((i * 3) % 30);
            evaluations.Add(new FraudRuleEvaluation
            {
                Id = SeedGuid(90, i),
                FraudRuleId = rules[(i - 1) % rules.Count].Id,
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                TransactionId = transactions[(i - 1) % transactions.Count].Id,
                Score = score,
                Triggered = triggered,
                EvaluatedAt = anchor.AddDays(-(i % 20)),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return evaluations;
    }

    public static IReadOnlyList<AmlAlert> CreateAmlAlerts()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<AmlAlert> alerts = new();
        alerts.Add(new AmlAlert
        {
            Id = SeedGuid(91, 1),
            CustomerId = customers[0].Id,
            AccountId = accounts[0].Id,
            Amount = 75000m,
            Reason = "Large transaction 1",
            RiskLevel = RiskLevel.High,
            Status = AmlAlertStatus.Open,
            DetectedDate = anchor.AddDays(-(1 % 60)),
            ReviewedDate = null,
            CreatedAt = anchor.AddDays(-((1 * 2) % 120))
        });
        alerts.Add(new AmlAlert
        {
            Id = SeedGuid(91, 2),
            CustomerId = customers[1].Id,
            AccountId = accounts[1].Id,
            Amount = 120000m,
            Reason = "Large transaction 2",
            RiskLevel = RiskLevel.High,
            Status = AmlAlertStatus.Open,
            DetectedDate = anchor.AddDays(-(2 % 60)),
            ReviewedDate = null,
            CreatedAt = anchor.AddDays(-((2 * 2) % 120))
        });
        alerts.Add(new AmlAlert
        {
            Id = SeedGuid(91, 3),
            CustomerId = customers[2].Id,
            AccountId = accounts[2].Id,
            Amount = 60000m,
            Reason = "Large transaction 3",
            RiskLevel = RiskLevel.Medium,
            Status = AmlAlertStatus.UnderReview,
            DetectedDate = anchor.AddDays(-(3 % 60)),
            ReviewedDate = anchor.AddDays(-(3 % 10)),
            CreatedAt = anchor.AddDays(-((3 * 2) % 120))
        });
        alerts.Add(new AmlAlert
        {
            Id = SeedGuid(91, 4),
            CustomerId = customers[3].Id,
            AccountId = accounts[3].Id,
            Amount = 250000m,
            Reason = "Large transaction 4",
            RiskLevel = RiskLevel.High,
            Status = AmlAlertStatus.Reported,
            DetectedDate = anchor.AddDays(-(4 % 60)),
            ReviewedDate = anchor.AddDays(-(4 % 10)),
            CreatedAt = anchor.AddDays(-((4 * 2) % 120))
        });
        alerts.Add(new AmlAlert
        {
            Id = SeedGuid(91, 5),
            CustomerId = customers[4].Id,
            AccountId = accounts[4].Id,
            Amount = 45000m,
            Reason = "Large transaction 5",
            RiskLevel = RiskLevel.Low,
            Status = AmlAlertStatus.Closed,
            DetectedDate = anchor.AddDays(-(5 % 60)),
            ReviewedDate = anchor.AddDays(-(5 % 10)),
            CreatedAt = anchor.AddDays(-((5 * 2) % 120))
        });
        for (int i = 6; i <= 100; i++)
        {
            AmlAlertStatus status = i <= 43 ? AmlAlertStatus.Open : i <= 72 ? AmlAlertStatus.UnderReview : i <= 91 ? AmlAlertStatus.Reported : AmlAlertStatus.Closed;
            alerts.Add(new AmlAlert
            {
                Id = SeedGuid(91, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                AccountId = accounts[(i - 1) % accounts.Count].Id,
                Amount = 10000 + ((i * 733) % 90000),
                Reason = "Large transaction " + i,
                RiskLevel = (RiskLevel)((i - 1) % 3),
                Status = status,
                DetectedDate = anchor.AddDays(-(i % 60)),
                ReviewedDate = status != AmlAlertStatus.Open ? anchor.AddDays(-(i % 10)) : null,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return alerts;
    }

    public static IReadOnlyList<AmlReport> CreateAmlReports()
    {
        DateTime anchor = new DateTime(2026, 11, 26);
        List<AmlReport> reports = new();
        for (int i = 1; i <= 100; i++)
        {
            string reportPeriod = i <= 12 ? "2026-" + i.ToString("D2") : "2026-" + (((i % 12) + 1).ToString("D2"));
            int totalAlerts = i <= 12 ? 5 + i : 3 + ((i * 5) % 40);
            decimal reportedAmount = i <= 12 ? 100000m * i : 50000 + ((i * 1234) % 450000);
            reports.Add(new AmlReport
            {
                Id = SeedGuid(92, i),
                ReportPeriod = reportPeriod,
                TotalAlerts = totalAlerts,
                ReportedAmount = reportedAmount,
                GeneratedDate = anchor.AddDays(-(i % 90)),
                Status = (i - 1) % 2,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return reports;
    }

    public static IReadOnlyList<RiskProfile> CreateRiskProfiles()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<RiskProfile> profiles = new();
        profiles.Add(new RiskProfile
        {
            Id = SeedGuid(93, 1),
            CustomerId = customers[0].Id,
            RiskLevel = RiskLevel.Low,
            DailyWithdrawalLimit = 5000m,
            DailyTransferLimit = 10000m,
            Score = 15,
            ReviewDate = anchor.AddDays(1 % 30),
            CreatedAt = anchor.AddDays(-((1 * 2) % 120))
        });
        profiles.Add(new RiskProfile
        {
            Id = SeedGuid(93, 2),
            CustomerId = customers[1].Id,
            RiskLevel = RiskLevel.Low,
            DailyWithdrawalLimit = 5000m,
            DailyTransferLimit = 10000m,
            Score = 20,
            ReviewDate = anchor.AddDays(2 % 30),
            CreatedAt = anchor.AddDays(-((2 * 2) % 120))
        });
        profiles.Add(new RiskProfile
        {
            Id = SeedGuid(93, 3),
            CustomerId = customers[2].Id,
            RiskLevel = RiskLevel.Medium,
            DailyWithdrawalLimit = 20000m,
            DailyTransferLimit = 50000m,
            Score = 45,
            ReviewDate = anchor.AddDays(3 % 30),
            CreatedAt = anchor.AddDays(-((3 * 2) % 120))
        });
        profiles.Add(new RiskProfile
        {
            Id = SeedGuid(93, 4),
            CustomerId = customers[3].Id,
            RiskLevel = RiskLevel.High,
            DailyWithdrawalLimit = 5000m,
            DailyTransferLimit = 10000m,
            Score = 75,
            ReviewDate = anchor.AddDays(4 % 30),
            CreatedAt = anchor.AddDays(-((4 * 2) % 120))
        });
        profiles.Add(new RiskProfile
        {
            Id = SeedGuid(93, 5),
            CustomerId = customers[4].Id,
            RiskLevel = RiskLevel.Low,
            DailyWithdrawalLimit = 5000m,
            DailyTransferLimit = 10000m,
            Score = 10,
            ReviewDate = anchor.AddDays(5 % 30),
            CreatedAt = anchor.AddDays(-((5 * 2) % 120))
        });
        for (int i = 6; i <= 100; i++)
        {
            RiskLevel riskLevel = i <= 52 ? RiskLevel.Low : i <= 81 ? RiskLevel.Medium : RiskLevel.High;
            int score = riskLevel == RiskLevel.Low ? 10 + (i % 20) : riskLevel == RiskLevel.Medium ? 40 + (i % 20) : 70 + (i % 20);
            decimal withdrawalLimit = riskLevel == RiskLevel.Medium ? 20000m : 5000m;
            decimal transferLimit = riskLevel == RiskLevel.Medium ? 50000m : 10000m;
            profiles.Add(new RiskProfile
            {
                Id = SeedGuid(93, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                RiskLevel = riskLevel,
                DailyWithdrawalLimit = withdrawalLimit,
                DailyTransferLimit = transferLimit,
                Score = score,
                ReviewDate = anchor.AddDays(i % 30),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return profiles;
    }

    public static IReadOnlyList<LoginAlert> CreateLoginAlerts()
    {
        IReadOnlyList<AppUser> users = CreateAppUsers();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<LoginAlert> alerts = new();
        alerts.Add(new LoginAlert
        {
            Id = SeedGuid(94, 1),
            AppUserId = users[0].Id,
            DeviceName = "Laptop",
            LoginAt = anchor.AddDays(-(1 % 30)).AddHours(9),
            IpAddress = "192.168.1.10",
            WasSuccessful = true,
            Status = LoginAlertStatus.New,
            CreatedAt = anchor.AddDays(-((1 * 2) % 120))
        });
        alerts.Add(new LoginAlert
        {
            Id = SeedGuid(94, 2),
            AppUserId = users[1].Id,
            DeviceName = "Mobile",
            LoginAt = anchor.AddDays(-(2 % 30)).AddHours(10),
            IpAddress = "192.168.1.11",
            WasSuccessful = true,
            Status = LoginAlertStatus.New,
            CreatedAt = anchor.AddDays(-((2 * 2) % 120))
        });
        alerts.Add(new LoginAlert
        {
            Id = SeedGuid(94, 3),
            AppUserId = users[2].Id,
            DeviceName = "Tablet",
            LoginAt = anchor.AddDays(-(3 % 30)).AddHours(11),
            IpAddress = "192.168.1.12",
            WasSuccessful = true,
            Status = LoginAlertStatus.Acknowledged,
            CreatedAt = anchor.AddDays(-((3 * 2) % 120))
        });
        alerts.Add(new LoginAlert
        {
            Id = SeedGuid(94, 4),
            AppUserId = users[3].Id,
            DeviceName = "Desktop",
            LoginAt = anchor.AddDays(-(4 % 30)).AddHours(12),
            IpAddress = "10.0.0.5",
            WasSuccessful = false,
            Status = LoginAlertStatus.Suspicious,
            CreatedAt = anchor.AddDays(-((4 * 2) % 120))
        });
        alerts.Add(new LoginAlert
        {
            Id = SeedGuid(94, 5),
            AppUserId = users[4].Id,
            DeviceName = "Mobile",
            LoginAt = anchor.AddDays(-(5 % 30)).AddHours(13),
            IpAddress = "192.168.1.13",
            WasSuccessful = true,
            Status = LoginAlertStatus.New,
            CreatedAt = anchor.AddDays(-((5 * 2) % 120))
        });
        for (int i = 6; i <= 100; i++)
        {
            bool wasSuccessful = (i % 5) != 0;
            LoginAlertStatus status = i <= 62 ? LoginAlertStatus.New : i <= 91 ? LoginAlertStatus.Acknowledged : LoginAlertStatus.Suspicious;
            alerts.Add(new LoginAlert
            {
                Id = SeedGuid(94, i),
                AppUserId = users[(i - 1) % users.Count].Id,
                DeviceName = "Device " + i,
                LoginAt = anchor.AddDays(-(i % 30)).AddHours(i % 24),
                IpAddress = "10.0.0." + ((i % 200) + 1),
                WasSuccessful = wasSuccessful,
                Status = status,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return alerts;
    }


    public static IReadOnlyList<NotificationPreference> CreateNotificationPreferences()
    {
        IReadOnlyList<AppUser> users = CreateAppUsers();
        DateTime anchor = new DateTime(2026, 11, 26);
        string[] eventTypes = new[] { "Login", "Transfer", "Payment", "Loan", "Offer" };
        List<NotificationPreference> preferences = new();
        preferences.Add(new NotificationPreference
        {
            Id = SeedGuid(NotificationPreferenceTableCode, 1),
            AppUserId = users[0].Id,
            EventType = "Login",
            ChannelSms = true,
            ChannelEmail = false,
            ChannelPush = true,
            IsEnabled = true,
            CreatedAt = anchor.AddDays(-2)
        });
        preferences.Add(new NotificationPreference
        {
            Id = SeedGuid(NotificationPreferenceTableCode, 2),
            AppUserId = users[1].Id,
            EventType = "Transfer",
            ChannelSms = true,
            ChannelEmail = true,
            ChannelPush = true,
            IsEnabled = true,
            CreatedAt = anchor.AddDays(-4)
        });
        preferences.Add(new NotificationPreference
        {
            Id = SeedGuid(NotificationPreferenceTableCode, 3),
            AppUserId = users[2].Id,
            EventType = "Payment",
            ChannelSms = false,
            ChannelEmail = false,
            ChannelPush = true,
            IsEnabled = true,
            CreatedAt = anchor.AddDays(-6)
        });
        preferences.Add(new NotificationPreference
        {
            Id = SeedGuid(NotificationPreferenceTableCode, 4),
            AppUserId = users[3].Id,
            EventType = "Loan",
            ChannelSms = true,
            ChannelEmail = true,
            ChannelPush = false,
            IsEnabled = true,
            CreatedAt = anchor.AddDays(-8)
        });
        preferences.Add(new NotificationPreference
        {
            Id = SeedGuid(NotificationPreferenceTableCode, 5),
            AppUserId = users[4].Id,
            EventType = "Offer",
            ChannelSms = true,
            ChannelEmail = false,
            ChannelPush = true,
            IsEnabled = false,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            preferences.Add(new NotificationPreference
            {
                Id = SeedGuid(NotificationPreferenceTableCode, i),
                AppUserId = users[(i - 1) % users.Count].Id,
                EventType = eventTypes[(i - 1) % eventTypes.Length],
                ChannelSms = i % 3 != 0,
                ChannelEmail = i % 2 == 0,
                ChannelPush = i % 4 != 0,
                IsEnabled = i % 5 != 0,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return preferences;
    }

    public static IReadOnlyList<SupportTicket> CreateSupportTickets()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<SupportTicket> tickets = new();
        tickets.Add(new SupportTicket
        {
            Id = SeedGuid(SupportTicketTableCode, 1),
            CustomerId = customers[0].Id,
            Subject = "ATM card not working",
            Category = SupportTicketCategory.Card,
            Priority = SupportTicketPriority.High,
            Status = SupportTicketStatus.Open,
            AssignedTo = "Ahmed Mansour",
            CreatedAt = anchor.AddDays(-2)
        });
        tickets.Add(new SupportTicket
        {
            Id = SeedGuid(SupportTicketTableCode, 2),
            CustomerId = customers[1].Id,
            Subject = "Loan installment question",
            Category = SupportTicketCategory.Loan,
            Priority = SupportTicketPriority.Medium,
            Status = SupportTicketStatus.Open,
            AssignedTo = "Sara Farouk",
            CreatedAt = anchor.AddDays(-4)
        });
        tickets.Add(new SupportTicket
        {
            Id = SeedGuid(SupportTicketTableCode, 3),
            CustomerId = customers[2].Id,
            Subject = "Transfer not received",
            Category = SupportTicketCategory.Transfer,
            Priority = SupportTicketPriority.Urgent,
            Status = SupportTicketStatus.Open,
            AssignedTo = "Ahmed Mansour",
            CreatedAt = anchor.AddDays(-6)
        });
        tickets.Add(new SupportTicket
        {
            Id = SeedGuid(SupportTicketTableCode, 4),
            CustomerId = customers[3].Id,
            Subject = "Account statement request",
            Category = SupportTicketCategory.Account,
            Priority = SupportTicketPriority.Low,
            Status = SupportTicketStatus.Open,
            AssignedTo = null,
            CreatedAt = anchor.AddDays(-8)
        });
        tickets.Add(new SupportTicket
        {
            Id = SeedGuid(SupportTicketTableCode, 5),
            CustomerId = customers[4].Id,
            Subject = "Mobile app login issue",
            Category = SupportTicketCategory.Other,
            Priority = SupportTicketPriority.Medium,
            Status = SupportTicketStatus.Open,
            AssignedTo = "Ahmed Mansour",
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            SupportTicketStatus status = (i - 1) % 20 <= 7 ? SupportTicketStatus.Open
                : (i - 1) % 20 <= 13 ? SupportTicketStatus.InProgress
                : (i - 1) % 20 <= 16 ? SupportTicketStatus.WaitingCustomer
                : SupportTicketStatus.Closed;
            tickets.Add(new SupportTicket
            {
                Id = SeedGuid(SupportTicketTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                Subject = "Support request " + i,
                Category = (SupportTicketCategory)((i - 1) % 5),
                Priority = (SupportTicketPriority)((i - 1) % 4),
                Status = status,
                AssignedTo = i % 4 == 0 ? null : i % 2 == 0 ? "Sara Farouk" : "Ahmed Mansour",
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return tickets;
    }

    public static IReadOnlyList<SupportTicketMessage> CreateSupportTicketMessages()
    {
        IReadOnlyList<SupportTicket> tickets = CreateSupportTickets();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<SupportTicketMessage> messages = new();
        messages.Add(new SupportTicketMessage
        {
            Id = SeedGuid(SupportTicketMessageTableCode, 1),
            TicketId = tickets[0].Id,
            SenderName = "Customer 1",
            MessageText = "My ATM card was declined at the machine.",
            SentAt = anchor.AddDays(-3).AddHours(1),
            IsStaff = false,
            CreatedAt = anchor.AddDays(-2)
        });
        messages.Add(new SupportTicketMessage
        {
            Id = SeedGuid(SupportTicketMessageTableCode, 2),
            TicketId = tickets[1].Id,
            SenderName = "Support Agent",
            MessageText = "Thank you, I will check the card status.",
            SentAt = anchor.AddDays(-6).AddHours(2),
            IsStaff = true,
            CreatedAt = anchor.AddDays(-4)
        });
        messages.Add(new SupportTicketMessage
        {
            Id = SeedGuid(SupportTicketMessageTableCode, 3),
            TicketId = tickets[2].Id,
            SenderName = "Customer 3",
            MessageText = "When is my next installment due?",
            SentAt = anchor.AddDays(-9).AddHours(3),
            IsStaff = false,
            CreatedAt = anchor.AddDays(-6)
        });
        messages.Add(new SupportTicketMessage
        {
            Id = SeedGuid(SupportTicketMessageTableCode, 4),
            TicketId = tickets[3].Id,
            SenderName = "Support Agent",
            MessageText = "Your transfer was received yesterday.",
            SentAt = anchor.AddDays(-12).AddHours(4),
            IsStaff = true,
            CreatedAt = anchor.AddDays(-8)
        });
        messages.Add(new SupportTicketMessage
        {
            Id = SeedGuid(SupportTicketMessageTableCode, 5),
            TicketId = tickets[4].Id,
            SenderName = "Customer 5",
            MessageText = "I cannot log in to the mobile app.",
            SentAt = anchor.AddDays(-15).AddHours(5),
            IsStaff = false,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            int ticketNumber = ((i - 1) % 40) + 1;
            bool isStaff = i % 2 == 0;
            messages.Add(new SupportTicketMessage
            {
                Id = SeedGuid(SupportTicketMessageTableCode, i),
                TicketId = tickets[ticketNumber - 1].Id,
                SenderName = isStaff ? "Support Agent" : "Customer " + ticketNumber,
                MessageText = "Message " + i + " for ticket " + ticketNumber,
                SentAt = anchor.AddDays(-((i * 3) % 90)).AddHours(i % 12),
                IsStaff = isStaff,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return messages;
    }

    public static IReadOnlyList<SmartAlert> CreateSmartAlerts()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<SmartAlert> alerts = new();
        alerts.Add(new SmartAlert
        {
            Id = SeedGuid(SmartAlertTableCode, 1),
            CustomerId = customers[0].Id,
            AccountId = accounts[0].Id,
            AlertType = SmartAlertType.LowBalance,
            Message = "Your balance is below 100 EGP.",
            TriggerValue = 57m,
            IsRead = true,
            CreatedAt = anchor.AddDays(-2)
        });
        alerts.Add(new SmartAlert
        {
            Id = SeedGuid(SmartAlertTableCode, 2),
            CustomerId = customers[1].Id,
            AccountId = null,
            AlertType = SmartAlertType.InstallmentDue,
            Message = "Your loan installment is due in 3 days.",
            TriggerValue = 574m,
            IsRead = false,
            CreatedAt = anchor.AddDays(-4)
        });
        alerts.Add(new SmartAlert
        {
            Id = SeedGuid(SmartAlertTableCode, 3),
            CustomerId = customers[2].Id,
            AccountId = null,
            AlertType = SmartAlertType.DepositMaturing,
            Message = "Your term deposit matures in 7 days.",
            TriggerValue = 10633m,
            IsRead = false,
            CreatedAt = anchor.AddDays(-6)
        });
        alerts.Add(new SmartAlert
        {
            Id = SeedGuid(SmartAlertTableCode, 4),
            CustomerId = customers[3].Id,
            AccountId = null,
            AlertType = SmartAlertType.Offer,
            Message = "A new offer is available for you.",
            TriggerValue = 9m,
            IsRead = false,
            CreatedAt = anchor.AddDays(-8)
        });
        alerts.Add(new SmartAlert
        {
            Id = SeedGuid(SmartAlertTableCode, 5),
            CustomerId = customers[4].Id,
            AccountId = accounts[4].Id,
            AlertType = SmartAlertType.LowBalance,
            Message = "Your balance is below 100 EGP.",
            TriggerValue = 85m,
            IsRead = true,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            SmartAlertType alertType = (SmartAlertType)((i - 1) % 4);
            string message = alertType == SmartAlertType.LowBalance ? "Your balance is below 100 EGP."
                : alertType == SmartAlertType.InstallmentDue ? "Your loan installment is due in 3 days."
                : alertType == SmartAlertType.DepositMaturing ? "Your term deposit matures in 7 days."
                : "A new offer is available for you.";
            decimal triggerValue = alertType == SmartAlertType.LowBalance ? 50 + ((i * 7) % 49)
                : alertType == SmartAlertType.InstallmentDue ? 500 + ((i * 37) % 4500)
                : alertType == SmartAlertType.DepositMaturing ? 10000 + ((i * 211) % 40000)
                : 5 + (i % 20);
            alerts.Add(new SmartAlert
            {
                Id = SeedGuid(SmartAlertTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                AccountId = alertType == SmartAlertType.LowBalance ? accounts[(i - 1) % accounts.Count].Id : null,
                AlertType = alertType,
                Message = message,
                TriggerValue = triggerValue,
                IsRead = i % 5 == 0 || i % 5 == 1,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return alerts;
    }

    public static IReadOnlyList<FinancialStatement> CreateFinancialStatements()
    {
        DateTime anchor = new DateTime(2026, 11, 26);
        List<FinancialStatement> statements = new();
        statements.Add(new FinancialStatement
        {
            Id = SeedGuid(FinancialStatementTableCode, 1),
            StatementType = FinancialStatementType.IncomeStatement,
            Period = "2026-01",
            TotalIncome = 150000m,
            TotalExpenses = 95000m,
            NetResult = 55000m,
            GeneratedDate = new DateTime(2026, 1, 28),
            Status = FinancialStatementStatus.Draft,
            CreatedAt = anchor.AddDays(-2)
        });
        statements.Add(new FinancialStatement
        {
            Id = SeedGuid(FinancialStatementTableCode, 2),
            StatementType = FinancialStatementType.BalanceSheet,
            Period = "2026-02",
            TotalIncome = 162000m,
            TotalExpenses = 101000m,
            NetResult = 61000m,
            GeneratedDate = new DateTime(2026, 2, 28),
            Status = FinancialStatementStatus.Final,
            CreatedAt = anchor.AddDays(-4)
        });
        statements.Add(new FinancialStatement
        {
            Id = SeedGuid(FinancialStatementTableCode, 3),
            StatementType = FinancialStatementType.IncomeStatement,
            Period = "2026-03",
            TotalIncome = 148000m,
            TotalExpenses = 98000m,
            NetResult = 50000m,
            GeneratedDate = new DateTime(2026, 3, 28),
            Status = FinancialStatementStatus.Draft,
            CreatedAt = anchor.AddDays(-6)
        });
        statements.Add(new FinancialStatement
        {
            Id = SeedGuid(FinancialStatementTableCode, 4),
            StatementType = FinancialStatementType.BalanceSheet,
            Period = "2026-04",
            TotalIncome = 175000m,
            TotalExpenses = 110000m,
            NetResult = 65000m,
            GeneratedDate = new DateTime(2026, 4, 28),
            Status = FinancialStatementStatus.Final,
            CreatedAt = anchor.AddDays(-8)
        });
        statements.Add(new FinancialStatement
        {
            Id = SeedGuid(FinancialStatementTableCode, 5),
            StatementType = FinancialStatementType.IncomeStatement,
            Period = "2026-05",
            TotalIncome = 158000m,
            TotalExpenses = 99000m,
            NetResult = 59000m,
            GeneratedDate = new DateTime(2026, 5, 28),
            Status = FinancialStatementStatus.Draft,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            int month = ((i - 1) % 12) + 1;
            decimal totalIncome = 100000 + ((i * 1234) % 50000);
            decimal totalExpenses = 60000 + ((i * 987) % 30000);
            statements.Add(new FinancialStatement
            {
                Id = SeedGuid(FinancialStatementTableCode, i),
                StatementType = (FinancialStatementType)((i - 1) % 2),
                Period = "2026-" + month.ToString("D2"),
                TotalIncome = totalIncome,
                TotalExpenses = totalExpenses,
                NetResult = totalIncome - totalExpenses,
                GeneratedDate = new DateTime(2026, month, 28),
                Status = (FinancialStatementStatus)((i - 1) % 2),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return statements;
    }

    public static IReadOnlyList<CustomerAnalytics> CreateCustomerAnalytics()
    {
        IReadOnlyList<Customer> customers = CreateCustomers();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<CustomerAnalytics> analytics = new();
        analytics.Add(new CustomerAnalytics
        {
            Id = SeedGuid(CustomerAnalyticsTableCode, 1),
            CustomerId = customers[0].Id,
            ActivityScore = 17,
            ProfitabilityScore = 31,
            ChurnRisk = 2,
            TotalTransactions = 18,
            TotalVolume = 1137m,
            CalculatedDate = anchor.AddDays(-2),
            CreatedAt = anchor.AddDays(-2)
        });
        analytics.Add(new CustomerAnalytics
        {
            Id = SeedGuid(CustomerAnalyticsTableCode, 2),
            CustomerId = customers[1].Id,
            ActivityScore = 24,
            ProfitabilityScore = 42,
            ChurnRisk = 2,
            TotalTransactions = 31,
            TotalVolume = 1274m,
            CalculatedDate = anchor.AddDays(-4),
            CreatedAt = anchor.AddDays(-4)
        });
        analytics.Add(new CustomerAnalytics
        {
            Id = SeedGuid(CustomerAnalyticsTableCode, 3),
            CustomerId = customers[2].Id,
            ActivityScore = 31,
            ProfitabilityScore = 53,
            ChurnRisk = 1,
            TotalTransactions = 44,
            TotalVolume = 1411m,
            CalculatedDate = anchor.AddDays(-6),
            CreatedAt = anchor.AddDays(-6)
        });
        analytics.Add(new CustomerAnalytics
        {
            Id = SeedGuid(CustomerAnalyticsTableCode, 4),
            CustomerId = customers[3].Id,
            ActivityScore = 38,
            ProfitabilityScore = 64,
            ChurnRisk = 1,
            TotalTransactions = 57,
            TotalVolume = 1548m,
            CalculatedDate = anchor.AddDays(-8),
            CreatedAt = anchor.AddDays(-8)
        });
        analytics.Add(new CustomerAnalytics
        {
            Id = SeedGuid(CustomerAnalyticsTableCode, 5),
            CustomerId = customers[4].Id,
            ActivityScore = 45,
            ProfitabilityScore = 75,
            ChurnRisk = 1,
            TotalTransactions = 70,
            TotalVolume = 1685m,
            CalculatedDate = anchor.AddDays(-10),
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            int churnRisk = i % 10 <= 2 ? 2 : i % 10 <= 5 ? 1 : 0;
            analytics.Add(new CustomerAnalytics
            {
                Id = SeedGuid(CustomerAnalyticsTableCode, i),
                CustomerId = customers[(i - 1) % customers.Count].Id,
                ActivityScore = 10 + ((i * 7) % 90),
                ProfitabilityScore = 20 + ((i * 11) % 75),
                ChurnRisk = churnRisk,
                TotalTransactions = 5 + ((i * 13) % 195),
                TotalVolume = 1000 + ((i * 137) % 90000),
                CalculatedDate = anchor.AddDays(-((i * 2) % 120)),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return analytics;
    }

    public static IReadOnlyList<LiquidityForecast> CreateLiquidityForecasts()
    {
        IReadOnlyList<Branch> branches = CreateBranches();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<LiquidityForecast> forecasts = new();
        forecasts.Add(new LiquidityForecast
        {
            Id = SeedGuid(LiquidityForecastTableCode, 1),
            BranchId = branches[0].Id,
            ForecastDate = anchor.AddDays(1),
            ExpectedInflows = 51234m,
            ExpectedOutflows = 30987m,
            NetCash = 20247m,
            Status = LiquidityForecastStatus.Draft,
            CreatedAt = anchor.AddDays(-2)
        });
        forecasts.Add(new LiquidityForecast
        {
            Id = SeedGuid(LiquidityForecastTableCode, 2),
            BranchId = branches[1].Id,
            ForecastDate = anchor.AddDays(2),
            ExpectedInflows = 52468m,
            ExpectedOutflows = 31974m,
            NetCash = 20494m,
            Status = LiquidityForecastStatus.Approved,
            CreatedAt = anchor.AddDays(-4)
        });
        forecasts.Add(new LiquidityForecast
        {
            Id = SeedGuid(LiquidityForecastTableCode, 3),
            BranchId = branches[2].Id,
            ForecastDate = anchor.AddDays(3),
            ExpectedInflows = 53702m,
            ExpectedOutflows = 32961m,
            NetCash = 20741m,
            Status = LiquidityForecastStatus.Draft,
            CreatedAt = anchor.AddDays(-6)
        });
        forecasts.Add(new LiquidityForecast
        {
            Id = SeedGuid(LiquidityForecastTableCode, 4),
            BranchId = branches[3].Id,
            ForecastDate = anchor.AddDays(4),
            ExpectedInflows = 54936m,
            ExpectedOutflows = 33948m,
            NetCash = 20988m,
            Status = LiquidityForecastStatus.Approved,
            CreatedAt = anchor.AddDays(-8)
        });
        forecasts.Add(new LiquidityForecast
        {
            Id = SeedGuid(LiquidityForecastTableCode, 5),
            BranchId = branches[4].Id,
            ForecastDate = anchor.AddDays(5),
            ExpectedInflows = 56170m,
            ExpectedOutflows = 34935m,
            NetCash = 21235m,
            Status = LiquidityForecastStatus.Draft,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal expectedInflows = 50000 + ((i * 1234) % 80000);
            decimal expectedOutflows = 30000 + ((i * 987) % 60000);
            forecasts.Add(new LiquidityForecast
            {
                Id = SeedGuid(LiquidityForecastTableCode, i),
                BranchId = branches[(i - 1) % branches.Count].Id,
                ForecastDate = anchor.AddDays(1 + ((i - 1) % 7)),
                ExpectedInflows = expectedInflows,
                ExpectedOutflows = expectedOutflows,
                NetCash = expectedInflows - expectedOutflows,
                Status = (LiquidityForecastStatus)((i - 1) % 2),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return forecasts;
    }

    public static IReadOnlyList<RegulatoryReport> CreateRegulatoryReports()
    {
        DateTime anchor = new DateTime(2026, 11, 26);
        List<RegulatoryReport> reports = new();
        reports.Add(new RegulatoryReport
        {
            Id = SeedGuid(RegulatoryReportTableCode, 1),
            ReportCode = "CBE-AML-01",
            ReportName = "Anti-Money Laundering Report",
            Period = "2026-01",
            TotalAmount = 2500000m,
            RecordCount = 120,
            GeneratedDate = anchor.AddDays(-2),
            Status = RegulatoryReportStatus.Draft,
            CreatedAt = anchor.AddDays(-2)
        });
        reports.Add(new RegulatoryReport
        {
            Id = SeedGuid(RegulatoryReportTableCode, 2),
            ReportCode = "CBE-LIQ-02",
            ReportName = "Liquidity Report",
            Period = "2026-02",
            TotalAmount = 1800000m,
            RecordCount = 85,
            GeneratedDate = anchor.AddDays(-4),
            Status = RegulatoryReportStatus.Draft,
            CreatedAt = anchor.AddDays(-4)
        });
        reports.Add(new RegulatoryReport
        {
            Id = SeedGuid(RegulatoryReportTableCode, 3),
            ReportCode = "CBE-CAP-03",
            ReportName = "Capital Adequacy Report",
            Period = "2026-03",
            TotalAmount = 3200000m,
            RecordCount = 200,
            GeneratedDate = anchor.AddDays(-6),
            Status = RegulatoryReportStatus.Submitted,
            CreatedAt = anchor.AddDays(-6)
        });
        reports.Add(new RegulatoryReport
        {
            Id = SeedGuid(RegulatoryReportTableCode, 4),
            ReportCode = "CBE-DEF-04",
            ReportName = "Defaulted Loans Report",
            Period = "2026-04",
            TotalAmount = 950000m,
            RecordCount = 45,
            GeneratedDate = anchor.AddDays(-8),
            Status = RegulatoryReportStatus.Submitted,
            CreatedAt = anchor.AddDays(-8)
        });
        reports.Add(new RegulatoryReport
        {
            Id = SeedGuid(RegulatoryReportTableCode, 5),
            ReportCode = "CBE-FIN-05",
            ReportName = "Financial Position Report",
            Period = "2026-05",
            TotalAmount = 4100000m,
            RecordCount = 310,
            GeneratedDate = anchor.AddDays(-10),
            Status = RegulatoryReportStatus.Draft,
            CreatedAt = anchor.AddDays(-10)
        });
        reports.Add(new RegulatoryReport
        {
            Id = SeedGuid(RegulatoryReportTableCode, 6),
            ReportCode = "CBE-KYC-06",
            ReportName = "KYC Compliance Report",
            Period = "2026-06",
            TotalAmount = 114070m,
            RecordCount = 202,
            GeneratedDate = anchor.AddDays(-12),
            Status = RegulatoryReportStatus.Draft,
            CreatedAt = anchor.AddDays(-12)
        });
        for (int i = 7; i <= 100; i++)
        {
            int month = ((i - 1) % 12) + 1;
            reports.Add(new RegulatoryReport
            {
                Id = SeedGuid(RegulatoryReportTableCode, i),
                ReportCode = "RPT-" + i.ToString("D4"),
                ReportName = "Regulatory Report " + i,
                Period = "2026-" + month.ToString("D2"),
                TotalAmount = 100000 + ((i * 2345) % 900000),
                RecordCount = 100 + ((i * 17) % 900),
                GeneratedDate = anchor.AddDays(-((i * 2) % 120)),
                Status = i % 5 < 3 ? RegulatoryReportStatus.Draft : RegulatoryReportStatus.Submitted,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return reports;
    }

    public static IReadOnlyList<Permission> CreatePermissions()
    {
        DateTime anchor = new DateTime(2026, 11, 26);
        List<Permission> permissions = new();
        for (int i = 1; i <= 19; i++)
        {
            permissions.Add(new Permission
            {
                Id = SeedGuid(PermissionTableCode, i),
                PermissionCode = "PERM_SECTION_" + i.ToString("D2"),
                Name = "Section " + i + " access",
                SectionKey = i.ToString(),
                Description = "Grants access to section " + i + ".",
                CreatedAt = anchor.AddDays(-10)
            });
        }

        for (int i = 20; i <= 100; i++)
        {
            permissions.Add(new Permission
            {
                Id = SeedGuid(PermissionTableCode, i),
                PermissionCode = "PERM_EXTRA_" + i.ToString("D3"),
                Name = "Extra permission " + i,
                SectionKey = (((i - 1) % 19) + 1).ToString(),
                Description = "Additional permission " + i + ".",
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return permissions;
    }

    public static IReadOnlyList<RolePermission> CreateRolePermissions()
    {
        IReadOnlyList<Permission> permissions = CreatePermissions();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<RolePermission> rolePermissions = new();
        rolePermissions.Add(new RolePermission
        {
            Id = SeedGuid(RolePermissionTableCode, 1),
            PermissionId = permissions[0].Id,
            Role = UserRole.Admin,
            IsGranted = true,
            CreatedAt = anchor.AddDays(-10)
        });
        rolePermissions.Add(new RolePermission
        {
            Id = SeedGuid(RolePermissionTableCode, 2),
            PermissionId = permissions[1].Id,
            Role = UserRole.Admin,
            IsGranted = true,
            CreatedAt = anchor.AddDays(-10)
        });
        rolePermissions.Add(new RolePermission
        {
            Id = SeedGuid(RolePermissionTableCode, 3),
            PermissionId = permissions[2].Id,
            Role = UserRole.Admin,
            IsGranted = true,
            CreatedAt = anchor.AddDays(-10)
        });
        rolePermissions.Add(new RolePermission
        {
            Id = SeedGuid(RolePermissionTableCode, 4),
            PermissionId = permissions[3].Id,
            Role = UserRole.Admin,
            IsGranted = true,
            CreatedAt = anchor.AddDays(-10)
        });
        rolePermissions.Add(new RolePermission
        {
            Id = SeedGuid(RolePermissionTableCode, 5),
            PermissionId = permissions[4].Id,
            Role = UserRole.Admin,
            IsGranted = true,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 95; i++)
        {
            int role = (i - 1) / 19;
            int permissionIndex = ((i - 1) % 19) + 1;
            bool isGranted = role switch
            {
                0 => true,
                1 => permissionIndex is 1 or 2 or 3 or 4 or 5 or 6 or 7 or 9 or 10 or 11 or 12 or 13 or 15 or 16 or 17 or 18,
                2 => permissionIndex is 1 or 2 or 3 or 4 or 5 or 11 or 13 or 15 or 17,
                3 => permissionIndex is 1 or 9 or 10 or 12 or 13 or 15 or 16 or 18,
                _ => false
            };
            rolePermissions.Add(new RolePermission
            {
                Id = SeedGuid(RolePermissionTableCode, i),
                PermissionId = permissions[permissionIndex - 1].Id,
                Role = (UserRole)role,
                IsGranted = isGranted,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        for (int i = 96; i <= 100; i++)
        {
            int permissionIndex = i - 76;
            rolePermissions.Add(new RolePermission
            {
                Id = SeedGuid(RolePermissionTableCode, i),
                PermissionId = permissions[permissionIndex - 1].Id,
                Role = UserRole.Admin,
                IsGranted = true,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return rolePermissions;
    }

    public static IReadOnlyList<ApprovalWorkflow> CreateApprovalWorkflows()
    {
        DateTime anchor = new DateTime(2026, 11, 26);
        List<ApprovalWorkflow> workflows = new();
        workflows.Add(new ApprovalWorkflow
        {
            Id = SeedGuid(ApprovalWorkflowTableCode, 1),
            WorkflowCode = "WF-LARGE-LOAN",
            Name = "Large loan approval",
            OperationType = "LargeLoan",
            RequiredApprovals = 2,
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        workflows.Add(new ApprovalWorkflow
        {
            Id = SeedGuid(ApprovalWorkflowTableCode, 2),
            WorkflowCode = "WF-FEE-WAIVER",
            Name = "Fee waiver approval",
            OperationType = "FeeWaiver",
            RequiredApprovals = 1,
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        workflows.Add(new ApprovalWorkflow
        {
            Id = SeedGuid(ApprovalWorkflowTableCode, 3),
            WorkflowCode = "WF-LIMIT-CHANGE",
            Name = "Limit change approval",
            OperationType = "LimitChange",
            RequiredApprovals = 2,
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        workflows.Add(new ApprovalWorkflow
        {
            Id = SeedGuid(ApprovalWorkflowTableCode, 4),
            WorkflowCode = "WF-ACCOUNT-CLOSURE",
            Name = "Account closure approval",
            OperationType = "AccountClosure",
            RequiredApprovals = 1,
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        workflows.Add(new ApprovalWorkflow
        {
            Id = SeedGuid(ApprovalWorkflowTableCode, 5),
            WorkflowCode = "WF-HIGH-TRANSFER",
            Name = "High value transfer approval",
            OperationType = "HighValueTransfer",
            RequiredApprovals = 2,
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        string[] operationTypes = new[] { "LargeLoan", "FeeWaiver", "LimitChange", "AccountClosure", "HighValueTransfer" };
        for (int i = 6; i <= 100; i++)
        {
            workflows.Add(new ApprovalWorkflow
            {
                Id = SeedGuid(ApprovalWorkflowTableCode, i),
                WorkflowCode = "WF-" + i.ToString("D3"),
                Name = "Workflow " + i,
                OperationType = operationTypes[(i - 1) % operationTypes.Length],
                RequiredApprovals = 1 + (i % 2),
                IsActive = i % 10 != 0,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return workflows;
    }

    public static IReadOnlyList<ApprovalRequest> CreateApprovalRequests()
    {
        IReadOnlyList<ApprovalWorkflow> workflows = CreateApprovalWorkflows();
        IReadOnlyList<Account> accounts = CreateAccounts();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<ApprovalRequest> requests = new();
        string[] entityNames = new[] { "Loan", "Account", "Card", "Fee", "Transfer" };
        requests.Add(new ApprovalRequest
        {
            Id = SeedGuid(ApprovalRequestTableCode, 1),
            WorkflowId = workflows[0].Id,
            RequestedBy = "Employee 1",
            OperationType = "LargeLoan",
            EntityName = "Loan",
            EntityId = accounts[0].Id,
            Amount = 250000m,
            Status = ApprovalRequestStatus.Pending,
            ApprovalsCount = 1,
            RequestedDate = anchor.AddDays(-5),
            DecidedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        requests.Add(new ApprovalRequest
        {
            Id = SeedGuid(ApprovalRequestTableCode, 2),
            WorkflowId = workflows[1].Id,
            RequestedBy = "Employee 2",
            OperationType = "FeeWaiver",
            EntityName = "Fee",
            EntityId = accounts[1].Id,
            Amount = 150m,
            Status = ApprovalRequestStatus.Pending,
            ApprovalsCount = 0,
            RequestedDate = anchor.AddDays(-4),
            DecidedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        requests.Add(new ApprovalRequest
        {
            Id = SeedGuid(ApprovalRequestTableCode, 3),
            WorkflowId = workflows[2].Id,
            RequestedBy = "Employee 3",
            OperationType = "LimitChange",
            EntityName = "Card",
            EntityId = accounts[2].Id,
            Amount = 5000m,
            Status = ApprovalRequestStatus.Pending,
            ApprovalsCount = 1,
            RequestedDate = anchor.AddDays(-3),
            DecidedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        requests.Add(new ApprovalRequest
        {
            Id = SeedGuid(ApprovalRequestTableCode, 4),
            WorkflowId = workflows[3].Id,
            RequestedBy = "Employee 4",
            OperationType = "AccountClosure",
            EntityName = "Account",
            EntityId = accounts[3].Id,
            Amount = null,
            Status = ApprovalRequestStatus.Pending,
            ApprovalsCount = 0,
            RequestedDate = anchor.AddDays(-2),
            DecidedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        requests.Add(new ApprovalRequest
        {
            Id = SeedGuid(ApprovalRequestTableCode, 5),
            WorkflowId = workflows[4].Id,
            RequestedBy = "Employee 5",
            OperationType = "HighValueTransfer",
            EntityName = "Transfer",
            EntityId = accounts[4].Id,
            Amount = 120000m,
            Status = ApprovalRequestStatus.Pending,
            ApprovalsCount = 1,
            RequestedDate = anchor.AddDays(-1),
            DecidedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            ApprovalRequestStatus status = i <= 40 ? ApprovalRequestStatus.Pending : i <= 70 ? ApprovalRequestStatus.Approved : i <= 90 ? ApprovalRequestStatus.Rejected : ApprovalRequestStatus.Pending;
            ApprovalWorkflow workflow = workflows[(i - 1) % workflows.Count];
            DateTime requestedDate = anchor.AddDays(-((i * 3) % 60));
            int approvalsCount = status == ApprovalRequestStatus.Approved ? workflow.RequiredApprovals : status == ApprovalRequestStatus.Pending ? i % 2 : 0;
            requests.Add(new ApprovalRequest
            {
                Id = SeedGuid(ApprovalRequestTableCode, i),
                WorkflowId = workflow.Id,
                RequestedBy = "Employee " + (((i - 1) % 100) + 1),
                OperationType = workflow.OperationType,
                EntityName = entityNames[(i - 1) % entityNames.Length],
                EntityId = accounts[(i - 1) % accounts.Count].Id,
                Amount = 1000m + ((i * 137) % 90000),
                Status = status,
                ApprovalsCount = approvalsCount,
                RequestedDate = requestedDate,
                DecidedDate = status == ApprovalRequestStatus.Pending ? null : requestedDate.AddDays(1 + (i % 3)),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return requests;
    }

    public static IReadOnlyList<BranchShift> CreateBranchShifts()
    {
        IReadOnlyList<Branch> branches = CreateBranches();
        IReadOnlyList<Employee> employees = CreateEmployees();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<BranchShift> shifts = new();
        shifts.Add(new BranchShift
        {
            Id = SeedGuid(BranchShiftTableCode, 1),
            BranchId = branches[0].Id,
            EmployeeId = employees[0].Id,
            ShiftDate = anchor.Date,
            ShiftType = BranchShiftType.Morning,
            StartTime = TimeSpan.FromHours(8),
            EndTime = TimeSpan.FromHours(16),
            Status = BranchShiftStatus.Scheduled,
            CreatedAt = anchor.AddDays(-10)
        });
        shifts.Add(new BranchShift
        {
            Id = SeedGuid(BranchShiftTableCode, 2),
            BranchId = branches[1].Id,
            EmployeeId = employees[1].Id,
            ShiftDate = anchor.Date.AddDays(1),
            ShiftType = BranchShiftType.Evening,
            StartTime = TimeSpan.FromHours(16),
            EndTime = TimeSpan.FromHours(23),
            Status = BranchShiftStatus.Scheduled,
            CreatedAt = anchor.AddDays(-10)
        });
        shifts.Add(new BranchShift
        {
            Id = SeedGuid(BranchShiftTableCode, 3),
            BranchId = branches[0].Id,
            EmployeeId = employees[2].Id,
            ShiftDate = anchor.Date.AddDays(2),
            ShiftType = BranchShiftType.Night,
            StartTime = TimeSpan.FromHours(23),
            EndTime = TimeSpan.FromHours(7),
            Status = BranchShiftStatus.Scheduled,
            CreatedAt = anchor.AddDays(-10)
        });
        shifts.Add(new BranchShift
        {
            Id = SeedGuid(BranchShiftTableCode, 4),
            BranchId = branches[1].Id,
            EmployeeId = employees[0].Id,
            ShiftDate = anchor.Date.AddDays(3),
            ShiftType = BranchShiftType.Morning,
            StartTime = TimeSpan.FromHours(8),
            EndTime = TimeSpan.FromHours(16),
            Status = BranchShiftStatus.Scheduled,
            CreatedAt = anchor.AddDays(-10)
        });
        shifts.Add(new BranchShift
        {
            Id = SeedGuid(BranchShiftTableCode, 5),
            BranchId = branches[0].Id,
            EmployeeId = employees[1].Id,
            ShiftDate = anchor.Date.AddDays(4),
            ShiftType = BranchShiftType.Evening,
            StartTime = TimeSpan.FromHours(16),
            EndTime = TimeSpan.FromHours(23),
            Status = BranchShiftStatus.Scheduled,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            BranchShiftType shiftType = (BranchShiftType)((i - 1) % 3);
            TimeSpan startTime = shiftType switch
            {
                BranchShiftType.Morning => TimeSpan.FromHours(8),
                BranchShiftType.Evening => TimeSpan.FromHours(16),
                _ => TimeSpan.FromHours(23)
            };
            TimeSpan endTime = shiftType switch
            {
                BranchShiftType.Morning => TimeSpan.FromHours(16),
                BranchShiftType.Evening => TimeSpan.FromHours(23),
                _ => TimeSpan.FromHours(7)
            };
            BranchShiftStatus status = i % 7 == 0 ? BranchShiftStatus.Cancelled : i % 5 == 0 ? BranchShiftStatus.Completed : BranchShiftStatus.Scheduled;
            shifts.Add(new BranchShift
            {
                Id = SeedGuid(BranchShiftTableCode, i),
                BranchId = branches[(i - 1) % branches.Count].Id,
                EmployeeId = employees[(i - 1) % employees.Count].Id,
                ShiftDate = anchor.Date.AddDays(i % 14),
                ShiftType = shiftType,
                StartTime = startTime,
                EndTime = endTime,
                Status = status,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return shifts;
    }

    public static IReadOnlyList<BranchCashForecast> CreateBranchCashForecasts()
    {
        IReadOnlyList<Branch> branches = CreateBranches();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<BranchCashForecast> forecasts = new();
        forecasts.Add(new BranchCashForecast
        {
            Id = SeedGuid(BranchCashForecastTableCode, 1),
            BranchId = branches[0].Id,
            ForecastDate = anchor.Date.AddDays(1),
            ExpectedCashIn = 120000m,
            ExpectedCashOut = 150000m,
            RequiredCash = 30000m,
            Status = 0,
            CreatedAt = anchor.AddDays(-10)
        });
        forecasts.Add(new BranchCashForecast
        {
            Id = SeedGuid(BranchCashForecastTableCode, 2),
            BranchId = branches[1].Id,
            ForecastDate = anchor.Date.AddDays(2),
            ExpectedCashIn = 200000m,
            ExpectedCashOut = 180000m,
            RequiredCash = 0,
            Status = 1,
            CreatedAt = anchor.AddDays(-10)
        });
        forecasts.Add(new BranchCashForecast
        {
            Id = SeedGuid(BranchCashForecastTableCode, 3),
            BranchId = branches[0].Id,
            ForecastDate = anchor.Date.AddDays(3),
            ExpectedCashIn = 90000m,
            ExpectedCashOut = 140000m,
            RequiredCash = 50000m,
            Status = 0,
            CreatedAt = anchor.AddDays(-10)
        });
        forecasts.Add(new BranchCashForecast
        {
            Id = SeedGuid(BranchCashForecastTableCode, 4),
            BranchId = branches[1].Id,
            ForecastDate = anchor.Date.AddDays(4),
            ExpectedCashIn = 175000m,
            ExpectedCashOut = 175000m,
            RequiredCash = 0,
            Status = 1,
            CreatedAt = anchor.AddDays(-10)
        });
        forecasts.Add(new BranchCashForecast
        {
            Id = SeedGuid(BranchCashForecastTableCode, 5),
            BranchId = branches[0].Id,
            ForecastDate = anchor.Date.AddDays(5),
            ExpectedCashIn = 80000m,
            ExpectedCashOut = 95000m,
            RequiredCash = 15000m,
            Status = 0,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            decimal expectedCashIn = 50000 + ((i * 733) % 150000);
            decimal expectedCashOut = 40000 + ((i * 911) % 180000);
            forecasts.Add(new BranchCashForecast
            {
                Id = SeedGuid(BranchCashForecastTableCode, i),
                BranchId = branches[(i - 1) % branches.Count].Id,
                ForecastDate = anchor.Date.AddDays(i % 14),
                ExpectedCashIn = expectedCashIn,
                ExpectedCashOut = expectedCashOut,
                RequiredCash = expectedCashOut > expectedCashIn ? expectedCashOut - expectedCashIn : 0,
                Status = (i - 1) % 2,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return forecasts;
    }

    public static IReadOnlyList<ComplaintEscalation> CreateComplaintEscalations()
    {
        IReadOnlyList<CustomerComplaint> complaints = CreateCustomerComplaints();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<ComplaintEscalation> escalations = new();
        string[] reasons = new[] { "SLA breached.", "Customer requested escalation.", "Complex case needs senior review.", "Repeated complaint." };
        escalations.Add(new ComplaintEscalation
        {
            Id = SeedGuid(ComplaintEscalationTableCode, 1),
            ComplaintId = complaints[0].Id,
            FromLevel = 0,
            ToLevel = 1,
            Reason = "SLA breached.",
            EscalatedDate = anchor.AddDays(-1),
            EscalatedBy = "Employee 1",
            CreatedAt = anchor.AddDays(-10)
        });
        escalations.Add(new ComplaintEscalation
        {
            Id = SeedGuid(ComplaintEscalationTableCode, 2),
            ComplaintId = complaints[1].Id,
            FromLevel = 1,
            ToLevel = 2,
            Reason = "Customer requested escalation.",
            EscalatedDate = anchor.AddDays(-2),
            EscalatedBy = "Employee 2",
            CreatedAt = anchor.AddDays(-10)
        });
        escalations.Add(new ComplaintEscalation
        {
            Id = SeedGuid(ComplaintEscalationTableCode, 3),
            ComplaintId = complaints[2].Id,
            FromLevel = 0,
            ToLevel = 1,
            Reason = "Complex case needs senior review.",
            EscalatedDate = anchor.AddDays(-3),
            EscalatedBy = "Employee 3",
            CreatedAt = anchor.AddDays(-10)
        });
        escalations.Add(new ComplaintEscalation
        {
            Id = SeedGuid(ComplaintEscalationTableCode, 4),
            ComplaintId = complaints[3].Id,
            FromLevel = 1,
            ToLevel = 2,
            Reason = "Repeated complaint.",
            EscalatedDate = anchor.AddDays(-4),
            EscalatedBy = "Employee 4",
            CreatedAt = anchor.AddDays(-10)
        });
        escalations.Add(new ComplaintEscalation
        {
            Id = SeedGuid(ComplaintEscalationTableCode, 5),
            ComplaintId = complaints[4].Id,
            FromLevel = 0,
            ToLevel = 1,
            Reason = "SLA breached.",
            EscalatedDate = anchor.AddDays(-5),
            EscalatedBy = "Employee 5",
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            int fromLevel = (i - 1) % 2;
            escalations.Add(new ComplaintEscalation
            {
                Id = SeedGuid(ComplaintEscalationTableCode, i),
                ComplaintId = complaints[(i - 1) % complaints.Count].Id,
                FromLevel = fromLevel,
                ToLevel = fromLevel + 1,
                Reason = reasons[(i - 1) % reasons.Length],
                EscalatedDate = anchor.AddDays(-((i * 2) % 30)),
                EscalatedBy = "Employee " + (((i - 1) % 20) + 1),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return escalations;
    }

    public static IReadOnlyList<DocumentExpiryAlert> CreateDocumentExpiryAlerts()
    {
        IReadOnlyList<CustomerDocument> documents = CreateCustomerDocuments();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<DocumentExpiryAlert> alerts = new();
        alerts.Add(new DocumentExpiryAlert
        {
            Id = SeedGuid(DocumentExpiryAlertTableCode, 1),
            DocumentId = documents[0].Id,
            ExpiryDate = anchor.Date.AddDays(5),
            AlertDaysBefore = 30,
            Status = DocumentExpiryAlertStatus.Pending,
            NotifiedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        alerts.Add(new DocumentExpiryAlert
        {
            Id = SeedGuid(DocumentExpiryAlertTableCode, 2),
            DocumentId = documents[1].Id,
            ExpiryDate = anchor.Date.AddDays(10),
            AlertDaysBefore = 14,
            Status = DocumentExpiryAlertStatus.Pending,
            NotifiedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        alerts.Add(new DocumentExpiryAlert
        {
            Id = SeedGuid(DocumentExpiryAlertTableCode, 3),
            DocumentId = documents[2].Id,
            ExpiryDate = anchor.Date.AddDays(15),
            AlertDaysBefore = 7,
            Status = DocumentExpiryAlertStatus.Pending,
            NotifiedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        alerts.Add(new DocumentExpiryAlert
        {
            Id = SeedGuid(DocumentExpiryAlertTableCode, 4),
            DocumentId = documents[3].Id,
            ExpiryDate = anchor.Date.AddDays(20),
            AlertDaysBefore = 3,
            Status = DocumentExpiryAlertStatus.Pending,
            NotifiedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        alerts.Add(new DocumentExpiryAlert
        {
            Id = SeedGuid(DocumentExpiryAlertTableCode, 5),
            DocumentId = documents[4].Id,
            ExpiryDate = anchor.Date.AddDays(25),
            AlertDaysBefore = 1,
            Status = DocumentExpiryAlertStatus.Pending,
            NotifiedDate = null,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            DateTime expiryDate = i <= 60 ? anchor.Date.AddDays(1 + (i % 30)) : i <= 80 ? anchor.Date.AddDays(-(1 + (i % 20))) : anchor.Date.AddDays(31 + (i % 60));
            DocumentExpiryAlertStatus status = expiryDate < anchor.Date ? DocumentExpiryAlertStatus.Expired : i % 4 == 0 ? DocumentExpiryAlertStatus.Notified : DocumentExpiryAlertStatus.Pending;
            alerts.Add(new DocumentExpiryAlert
            {
                Id = SeedGuid(DocumentExpiryAlertTableCode, i),
                DocumentId = documents[(i - 1) % documents.Count].Id,
                ExpiryDate = expiryDate,
                AlertDaysBefore = 1 + (i % 30),
                Status = status,
                NotifiedDate = status == DocumentExpiryAlertStatus.Notified ? anchor.AddDays(-(i % 10)) : null,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return alerts;
    }

    public static IReadOnlyList<EmployeePerformanceReview> CreateEmployeePerformanceReviews()
    {
        IReadOnlyList<Employee> employees = CreateEmployees();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<EmployeePerformanceReview> reviews = new();
        reviews.Add(new EmployeePerformanceReview
        {
            Id = SeedGuid(EmployeePerformanceReviewTableCode, 1),
            EmployeeId = employees[0].Id,
            ReviewPeriod = "2026-11",
            OperationsCompleted = 45,
            ComplaintsResolved = 8,
            ErrorsCount = 1,
            Score = 85,
            ReviewerName = "Employee 1",
            ReviewDate = anchor.Date.AddDays(-1),
            CreatedAt = anchor.AddDays(-10)
        });
        reviews.Add(new EmployeePerformanceReview
        {
            Id = SeedGuid(EmployeePerformanceReviewTableCode, 2),
            EmployeeId = employees[1].Id,
            ReviewPeriod = "2026-11",
            OperationsCompleted = 60,
            ComplaintsResolved = 12,
            ErrorsCount = 0,
            Score = 92,
            ReviewerName = "Employee 2",
            ReviewDate = anchor.Date.AddDays(-2),
            CreatedAt = anchor.AddDays(-10)
        });
        reviews.Add(new EmployeePerformanceReview
        {
            Id = SeedGuid(EmployeePerformanceReviewTableCode, 3),
            EmployeeId = employees[2].Id,
            ReviewPeriod = "2026-11",
            OperationsCompleted = 38,
            ComplaintsResolved = 5,
            ErrorsCount = 2,
            Score = 78,
            ReviewerName = "Employee 3",
            ReviewDate = anchor.Date.AddDays(-3),
            CreatedAt = anchor.AddDays(-10)
        });
        reviews.Add(new EmployeePerformanceReview
        {
            Id = SeedGuid(EmployeePerformanceReviewTableCode, 4),
            EmployeeId = employees[0].Id,
            ReviewPeriod = "2026-10",
            OperationsCompleted = 52,
            ComplaintsResolved = 9,
            ErrorsCount = 1,
            Score = 88,
            ReviewerName = "Employee 4",
            ReviewDate = anchor.Date.AddDays(-4),
            CreatedAt = anchor.AddDays(-10)
        });
        reviews.Add(new EmployeePerformanceReview
        {
            Id = SeedGuid(EmployeePerformanceReviewTableCode, 5),
            EmployeeId = employees[1].Id,
            ReviewPeriod = "2026-10",
            OperationsCompleted = 70,
            ComplaintsResolved = 14,
            ErrorsCount = 0,
            Score = 95,
            ReviewerName = "Employee 5",
            ReviewDate = anchor.Date.AddDays(-5),
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            reviews.Add(new EmployeePerformanceReview
            {
                Id = SeedGuid(EmployeePerformanceReviewTableCode, i),
                EmployeeId = employees[(i - 1) % employees.Count].Id,
                ReviewPeriod = "2026-" + (10 + (i % 3)).ToString("D2"),
                OperationsCompleted = 20 + ((i * 7) % 80),
                ComplaintsResolved = (i * 3) % 15,
                ErrorsCount = i % 5,
                Score = 60 + ((i * 13) % 40),
                ReviewerName = "Employee " + (((i - 1) % 20) + 1),
                ReviewDate = anchor.Date.AddDays(-(i % 10)),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return reviews;
    }

    public static IReadOnlyList<BackupJob> CreateBackupJobs()
    {
        DateTime anchor = new DateTime(2026, 11, 26);
        List<BackupJob> jobs = new();
        jobs.Add(new BackupJob
        {
            Id = SeedGuid(BackupJobTableCode, 1),
            JobName = "Daily full backup",
            DatabaseName = "BankManagementSystemDb",
            Schedule = "0 2 * * *",
            LastRunDate = anchor.AddDays(-1),
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        jobs.Add(new BackupJob
        {
            Id = SeedGuid(BackupJobTableCode, 2),
            JobName = "Weekly full backup",
            DatabaseName = "BankManagementSystemDb",
            Schedule = "0 3 * * 0",
            LastRunDate = anchor.AddDays(-3),
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        jobs.Add(new BackupJob
        {
            Id = SeedGuid(BackupJobTableCode, 3),
            JobName = "Hourly log backup",
            DatabaseName = "BankManagementSystemDb",
            Schedule = "0 * * * *",
            LastRunDate = anchor.AddHours(-1),
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        jobs.Add(new BackupJob
        {
            Id = SeedGuid(BackupJobTableCode, 4),
            JobName = "Monthly archive backup",
            DatabaseName = "BankManagementSystemDb",
            Schedule = "0 4 1 * *",
            LastRunDate = anchor.AddDays(-15),
            IsActive = true,
            CreatedAt = anchor.AddDays(-10)
        });
        jobs.Add(new BackupJob
        {
            Id = SeedGuid(BackupJobTableCode, 5),
            JobName = "On-demand backup",
            DatabaseName = "BankManagementSystemDb",
            Schedule = "Manual",
            LastRunDate = null,
            IsActive = false,
            CreatedAt = anchor.AddDays(-10)
        });
        for (int i = 6; i <= 100; i++)
        {
            jobs.Add(new BackupJob
            {
                Id = SeedGuid(BackupJobTableCode, i),
                JobName = "Backup job " + i,
                DatabaseName = "BankManagementSystemDb",
                Schedule = "0 " + (i % 24) + " * * *",
                LastRunDate = i % 5 == 0 ? null : anchor.AddDays(-(i % 30)),
                IsActive = i % 5 != 0,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return jobs;
    }

    public static IReadOnlyList<BackupHistory> CreateBackupHistory()
    {
        IReadOnlyList<BackupJob> jobs = CreateBackupJobs();
        DateTime anchor = new DateTime(2026, 11, 26);
        List<BackupHistory> history = new();
        string[] fixedFileBases = new[] { "DailyFull", "WeeklyFull", "HourlyLog", "MonthlyArchive", "OnDemand" };
        long[] fixedSizes = new[] { 52428800L, 104857600L, 78643200L, 62914560L, 5242880L };
        int[] fixedMinutes = new[] { 12, 25, 8, 30, 5 };
        for (int i = 1; i <= 5; i++)
        {
            DateTime startedAt = anchor.AddDays(-i);
            history.Add(new BackupHistory
            {
                Id = SeedGuid(BackupHistoryTableCode, i),
                BackupJobId = jobs[i - 1].Id,
                BackupFile = "data/backups/" + fixedFileBases[i - 1] + "_" + i.ToString("D3") + ".bak",
                SizeBytes = fixedSizes[i - 1],
                Status = BackupStatus.Success,
                StartedAt = startedAt,
                FinishedAt = startedAt.AddMinutes(fixedMinutes[i - 1]),
                CreatedAt = anchor.AddDays(-10)
            });
        }

        for (int i = 6; i <= 100; i++)
        {
            BackupStatus status = i <= 80 ? BackupStatus.Success : i <= 95 ? BackupStatus.Failed : BackupStatus.Running;
            DateTime startedAt = anchor.AddDays(-(i % 30));
            history.Add(new BackupHistory
            {
                Id = SeedGuid(BackupHistoryTableCode, i),
                BackupJobId = jobs[(i - 1) % jobs.Count].Id,
                BackupFile = "data/backups/Backupjob" + i + "_" + i.ToString("D3") + ".bak",
                SizeBytes = 5242880 + (i * 104857),
                Status = status,
                StartedAt = startedAt,
                FinishedAt = status == BackupStatus.Running ? null : startedAt.AddMinutes(5 + (i % 55)),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return history;
    }

    public static IReadOnlyList<SystemLog> CreateSystemLogs()
    {
        DateTime anchor = new DateTime(2026, 11, 26);
        List<SystemLog> logs = new();
        string[] sources = new[] { "AuthService", "AccountService", "TransferService", "LoanService", "BackupService" };
        string[] fixedMessages = new[] { "System started.", "User logged in.", "Database connection established.", "Daily jobs scheduled.", "Cache refreshed." };
        for (int i = 1; i <= 5; i++)
        {
            logs.Add(new SystemLog
            {
                Id = SeedGuid(SystemLogTableCode, i),
                LogLevel = SystemLogLevel.Info,
                Source = sources[i - 1],
                Message = fixedMessages[i - 1],
                LoggedAt = anchor.AddHours(-i),
                CreatedAt = anchor.AddDays(-10)
            });
        }

        for (int i = 6; i <= 100; i++)
        {
            SystemLogLevel level = i <= 60 ? SystemLogLevel.Info : i <= 85 ? SystemLogLevel.Warning : SystemLogLevel.Error;
            string message = level switch
            {
                SystemLogLevel.Info => "Operation completed successfully.",
                SystemLogLevel.Warning => "Operation took longer than expected.",
                _ => "Operation failed with an exception."
            };
            logs.Add(new SystemLog
            {
                Id = SeedGuid(SystemLogTableCode, i),
                LogLevel = level,
                Source = sources[(i - 1) % sources.Length],
                Message = message,
                LoggedAt = anchor.AddDays(-((i * 3) % 60)),
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return logs;
    }

    public static IReadOnlyList<PerformanceMetric> CreatePerformanceMetrics()
    {
        DateTime anchor = new DateTime(2026, 11, 26);
        List<PerformanceMetric> metrics = new();
        string[] operationNames = new[] { "GetAccount", "CreateTransfer", "ListTransactions", "ApproveLoan", "GenerateStatement" };
        long[] fixedDurations = new[] { 120L, 850L, 1450L, 320L, 2100L };
        for (int i = 1; i <= 5; i++)
        {
            long durationMs = fixedDurations[i - 1];
            metrics.Add(new PerformanceMetric
            {
                Id = SeedGuid(PerformanceMetricTableCode, i),
                OperationName = operationNames[i - 1],
                DurationMs = durationMs,
                ExecutedAt = anchor.AddHours(-i),
                WasSlow = durationMs > 1000,
                CreatedAt = anchor.AddDays(-10)
            });
        }

        for (int i = 6; i <= 100; i++)
        {
            long durationMs = 50 + ((i * 37) % 2000);
            metrics.Add(new PerformanceMetric
            {
                Id = SeedGuid(PerformanceMetricTableCode, i),
                OperationName = operationNames[(i - 1) % operationNames.Length],
                DurationMs = durationMs,
                ExecutedAt = anchor.AddDays(-((i * 2) % 120)),
                WasSlow = durationMs > 1000,
                CreatedAt = anchor.AddDays(-((i * 2) % 120))
            });
        }

        return metrics;
    }

}

public sealed class InMemoryStore
{
    public List<Branch> Branches { get; } = SeedData.CreateBranches().ToList();
    public List<Employee> Employees { get; } = SeedData.CreateEmployees().ToList();
    public List<Customer> Customers { get; } = SeedData.CreateCustomers().ToList();
    public List<Account> Accounts { get; } = SeedData.CreateAccounts().ToList();
    public List<Transaction> Transactions { get; } = SeedData.CreateTransactions().ToList();
    public List<Transfer> Transfers { get; } = SeedData.CreateTransfers().ToList();
    public List<Card> Cards { get; } = SeedData.CreateCards().ToList();
    public List<Loan> Loans { get; } = SeedData.CreateLoans().ToList();
    public List<LoanPayment> LoanPayments { get; } = SeedData.CreateLoanPayments().ToList();
    public List<TermDeposit> TermDeposits { get; } = SeedData.CreateTermDeposits().ToList();
    public List<Beneficiary> Beneficiaries { get; } = SeedData.CreateBeneficiaries().ToList();
    public List<StandingOrder> StandingOrders { get; } = SeedData.CreateStandingOrders().ToList();
    public List<Cheque> Cheques { get; } = SeedData.CreateCheques().ToList();
    public List<Fee> Fees { get; } = SeedData.CreateFees().ToList();
    public List<AppUser> AppUsers { get; } = SeedData.CreateAppUsers().ToList();
    public List<CustomerDocument> CustomerDocuments { get; } = SeedData.CreateCustomerDocuments().ToList();
    public List<InterestAccrual> InterestAccruals { get; } = SeedData.CreateInterestAccruals().ToList();
    public List<ExchangeRate> ExchangeRates { get; } = SeedData.CreateExchangeRates().ToList();
    public List<ATM> ATMs { get; } = SeedData.CreateATMs().ToList();
    public List<ATMTransaction> ATMTransactions { get; } = SeedData.CreateATMTransactions().ToList();
    public List<CustomerComplaint> CustomerComplaints { get; } = SeedData.CreateCustomerComplaints().ToList();
    public List<ServiceRequest> ServiceRequests { get; } = SeedData.CreateServiceRequests().ToList();
    public List<VaultTransaction> VaultTransactions { get; } = SeedData.CreateVaultTransactions().ToList();
    public List<StaffLeave> StaffLeaves { get; } = SeedData.CreateStaffLeaves().ToList();
    public List<Payroll> Payrolls { get; } = SeedData.CreatePayrolls().ToList();
    public List<AuditLog> AuditLogs { get; } = SeedData.CreateAuditLogs().ToList();
    public List<Notification> Notifications { get; } = SeedData.CreateNotifications().ToList();
    public List<Message> Messages { get; } = SeedData.CreateMessages().ToList();
    public List<LoanCollateral> LoanCollaterals { get; } = SeedData.CreateLoanCollaterals().ToList();
    public List<CreditScore> CreditScores { get; } = SeedData.CreateCreditScores().ToList();
    public List<JointAccount> JointAccounts { get; } = SeedData.CreateJointAccounts().ToList();
    public List<ScheduledPayment> ScheduledPayments { get; } = SeedData.CreateScheduledPayments().ToList();
    public List<InternationalTransfer> InternationalTransfers { get; } = SeedData.CreateInternationalTransfers().ToList();
    public List<ForeignExchangeTransaction> ForeignExchangeTransactions { get; } = SeedData.CreateForeignExchangeTransactions().ToList();
    public List<BankGuarantee> BankGuarantees { get; } = SeedData.CreateBankGuarantees().ToList();
    public List<SafeDepositBox> SafeDepositBoxes { get; } = SeedData.CreateSafeDepositBoxes().ToList();
    public List<DebitAuthorization> DebitAuthorizations { get; } = SeedData.CreateDebitAuthorizations().ToList();
    public List<KYCReview> KYCReviews { get; } = SeedData.CreateKYCReviews().ToList();
    public List<LoanRestructure> LoanRestructures { get; } = SeedData.CreateLoanRestructures().ToList();
    public List<CardDispute> CardDisputes { get; } = SeedData.CreateCardDisputes().ToList();
    public List<InterestRateTier> InterestRateTiers { get; } = SeedData.CreateInterestRateTiers().ToList();
    public List<BranchCashLimit> BranchCashLimits { get; } = SeedData.CreateBranchCashLimits().ToList();
    public List<CustomerSegment> CustomerSegments { get; } = SeedData.CreateCustomerSegments().ToList();
    public List<CustomerSegmentAssignment> CustomerSegmentAssignments { get; } = SeedData.CreateCustomerSegmentAssignments().ToList();
    public List<AccountStatement> AccountStatements { get; } = SeedData.CreateAccountStatements().ToList();
    public List<DirectDebit> DirectDebits { get; } = SeedData.CreateDirectDebits().ToList();
    public List<OverdraftFacility> OverdraftFacilities { get; } = SeedData.CreateOverdraftFacilities().ToList();
    public List<LoanApplication> LoanApplications { get; } = SeedData.CreateLoanApplications().ToList();
    public List<CardTransaction> CardTransactions { get; } = SeedData.CreateCardTransactions().ToList();
    public List<WireTransfer> WireTransfers { get; } = SeedData.CreateWireTransfers().ToList();
    public List<MobileBankingSession> MobileBankingSessions { get; } = SeedData.CreateMobileBankingSessions().ToList();
    public List<AccountFreeze> AccountFreezes { get; } = SeedData.CreateAccountFreezes().ToList();
    public List<FraudAlert> FraudAlerts { get; } = SeedData.CreateFraudAlerts().ToList();
    public List<InterestRateChange> InterestRateChanges { get; } = SeedData.CreateInterestRateChanges().ToList();
    public List<BranchTarget> BranchTargets { get; } = SeedData.CreateBranchTargets().ToList();
    public List<CustomerNote> CustomerNotes { get; } = SeedData.CreateCustomerNotes().ToList();
    public List<DocumentVerification> DocumentVerifications { get; } = SeedData.CreateDocumentVerifications().ToList();
    public List<SmsLog> SmsLogs { get; } = SeedData.CreateSmsLogs().ToList();
    public List<ChequeBook> ChequeBooks { get; } = SeedData.CreateChequeBooks().ToList();
    public List<TaxDeduction> TaxDeductions { get; } = SeedData.CreateTaxDeductions().ToList();
    public List<TermDepositRateTier> TermDepositRateTiers { get; } = SeedData.CreateTermDepositRateTiers().ToList();
    public List<SalaryDeductionSchedule> SalaryDeductionSchedules { get; } = SeedData.CreateSalaryDeductionSchedules().ToList();
    public List<Mortgage> Mortgages { get; } = SeedData.CreateMortgages().ToList();
    public List<MortgagePayment> MortgagePayments { get; } = SeedData.CreateMortgagePayments().ToList();
    public List<CreditCard> CreditCards { get; } = SeedData.CreateCreditCards().ToList();
    public List<CreditCardTransaction> CreditCardTransactions { get; } = SeedData.CreateCreditCardTransactions().ToList();
    public List<RewardPoint> RewardPoints { get; } = SeedData.CreateRewardPoints().ToList();
    public List<JointAccountPermission> JointAccountPermissions { get; } = SeedData.CreateJointAccountPermissions().ToList();
    public List<MinorAccount> MinorAccounts { get; } = SeedData.CreateMinorAccounts().ToList();
    public List<GuardianConsent> GuardianConsents { get; } = SeedData.CreateGuardianConsents().ToList();
    public List<ConditionalScheduledPayment> ConditionalScheduledPayments { get; } = SeedData.CreateConditionalScheduledPayments().ToList();
    public List<InvestmentFund> InvestmentFunds { get; } = SeedData.CreateInvestmentFunds().ToList();
    public List<FundHolding> FundHoldings { get; } = SeedData.CreateFundHoldings().ToList();
    public List<FundTransaction> FundTransactions { get; } = SeedData.CreateFundTransactions().ToList();
    public List<InsurancePolicy> InsurancePolicies { get; } = SeedData.CreateInsurancePolicies().ToList();
    public List<InsurancePremium> InsurancePremiums { get; } = SeedData.CreateInsurancePremiums().ToList();
    public List<InsuranceClaim> InsuranceClaims { get; } = SeedData.CreateInsuranceClaims().ToList();
    public List<InstantPayment> InstantPayments { get; } = SeedData.CreateInstantPayments().ToList();
    public List<PaymentLink> PaymentLinks { get; } = SeedData.CreatePaymentLinks().ToList();
    public List<MerchantDebitMandate> MerchantDebitMandates { get; } = SeedData.CreateMerchantDebitMandates().ToList();
    public List<BulkPayrollBatch> BulkPayrollBatches { get; } = SeedData.CreateBulkPayrollBatches().ToList();
    public List<BulkPayrollItem> BulkPayrollItems { get; } = SeedData.CreateBulkPayrollItems().ToList();
    public List<TransferTrackingEvent> TransferTrackingEvents { get; } = SeedData.CreateTransferTrackingEvents().ToList();
    public List<EWallet> EWallets { get; } = SeedData.CreateEWallets().ToList();
    public List<EWalletTransaction> EWalletTransactions { get; } = SeedData.CreateEWalletTransactions().ToList();
    public List<CardlessWithdrawal> CardlessWithdrawals { get; } = SeedData.CreateCardlessWithdrawals().ToList();
    public List<OtpCode> OtpCodes { get; } = SeedData.CreateOtpCodes().ToList();
    public List<TrustedDevice> TrustedDevices { get; } = SeedData.CreateTrustedDevices().ToList();
    public List<FraudRule> FraudRules { get; } = SeedData.CreateFraudRules().ToList();
    public List<FraudRuleEvaluation> FraudRuleEvaluations { get; } = SeedData.CreateFraudRuleEvaluations().ToList();
    public List<AmlAlert> AmlAlerts { get; } = SeedData.CreateAmlAlerts().ToList();
    public List<AmlReport> AmlReports { get; } = SeedData.CreateAmlReports().ToList();
    public List<RiskProfile> RiskProfiles { get; } = SeedData.CreateRiskProfiles().ToList();
    public List<LoginAlert> LoginAlerts { get; } = SeedData.CreateLoginAlerts().ToList();
    public List<NotificationPreference> NotificationPreferences { get; } = SeedData.CreateNotificationPreferences().ToList();
    public List<SupportTicket> SupportTickets { get; } = SeedData.CreateSupportTickets().ToList();
    public List<SupportTicketMessage> SupportTicketMessages { get; } = SeedData.CreateSupportTicketMessages().ToList();
    public List<SmartAlert> SmartAlerts { get; } = SeedData.CreateSmartAlerts().ToList();
    public List<FinancialStatement> FinancialStatements { get; } = SeedData.CreateFinancialStatements().ToList();
    public List<CustomerAnalytics> CustomerAnalytics { get; } = SeedData.CreateCustomerAnalytics().ToList();
    public List<LiquidityForecast> LiquidityForecasts { get; } = SeedData.CreateLiquidityForecasts().ToList();
    public List<RegulatoryReport> RegulatoryReports { get; } = SeedData.CreateRegulatoryReports().ToList();
    public List<Permission> Permissions { get; } = SeedData.CreatePermissions().ToList();
    public List<RolePermission> RolePermissions { get; } = SeedData.CreateRolePermissions().ToList();
    public List<ApprovalWorkflow> ApprovalWorkflows { get; } = SeedData.CreateApprovalWorkflows().ToList();
    public List<ApprovalRequest> ApprovalRequests { get; } = SeedData.CreateApprovalRequests().ToList();
    public List<BranchShift> BranchShifts { get; } = SeedData.CreateBranchShifts().ToList();
    public List<BranchCashForecast> BranchCashForecasts { get; } = SeedData.CreateBranchCashForecasts().ToList();
    public List<ComplaintEscalation> ComplaintEscalations { get; } = SeedData.CreateComplaintEscalations().ToList();
    public List<DocumentExpiryAlert> DocumentExpiryAlerts { get; } = SeedData.CreateDocumentExpiryAlerts().ToList();
    public List<EmployeePerformanceReview> EmployeePerformanceReviews { get; } = SeedData.CreateEmployeePerformanceReviews().ToList();
    public List<BackupJob> BackupJobs { get; } = SeedData.CreateBackupJobs().ToList();
    public List<BackupHistory> BackupHistory { get; } = SeedData.CreateBackupHistory().ToList();
    public List<SystemLog> SystemLogs { get; } = SeedData.CreateSystemLogs().ToList();
    public List<PerformanceMetric> PerformanceMetrics { get; } = SeedData.CreatePerformanceMetrics().ToList();

















    public void EnsureSeeded()
    {
        if (Branches.Count == 0)
        {
            Branches.AddRange(SeedData.CreateBranches());
        }

        if (Employees.Count == 0)
        {
            Employees.AddRange(SeedData.CreateEmployees());
        }

        if (Customers.Count == 0)
        {
            Customers.AddRange(SeedData.CreateCustomers());
        }

        if (Accounts.Count == 0)
        {
            Accounts.AddRange(SeedData.CreateAccounts());
        }

        if (Transactions.Count == 0)
        {
            Transactions.AddRange(SeedData.CreateTransactions());
        }

        if (Transfers.Count == 0)
        {
            Transfers.AddRange(SeedData.CreateTransfers());
        }

        if (Cards.Count == 0)
        {
            Cards.AddRange(SeedData.CreateCards());
        }

        if (Loans.Count == 0)
        {
            Loans.AddRange(SeedData.CreateLoans());
        }

        if (LoanPayments.Count == 0)
        {
            LoanPayments.AddRange(SeedData.CreateLoanPayments());
        }

        if (TermDeposits.Count == 0)
        {
            TermDeposits.AddRange(SeedData.CreateTermDeposits());
        }

        if (Beneficiaries.Count == 0)
        {
            Beneficiaries.AddRange(SeedData.CreateBeneficiaries());
        }

        if (StandingOrders.Count == 0)
        {
            StandingOrders.AddRange(SeedData.CreateStandingOrders());
        }

        if (Cheques.Count == 0)
        {
            Cheques.AddRange(SeedData.CreateCheques());
        }

        if (Fees.Count == 0)
        {
            Fees.AddRange(SeedData.CreateFees());
        }

        if (AppUsers.Count == 0)
        {
            AppUsers.AddRange(SeedData.CreateAppUsers());
        }

        if (CustomerDocuments.Count == 0)
        {
            CustomerDocuments.AddRange(SeedData.CreateCustomerDocuments());
        }

        if (InterestAccruals.Count == 0)
        {
            InterestAccruals.AddRange(SeedData.CreateInterestAccruals());
        }

        if (ExchangeRates.Count == 0)
        {
            ExchangeRates.AddRange(SeedData.CreateExchangeRates());
        }

        if (ATMs.Count == 0)
        {
            ATMs.AddRange(SeedData.CreateATMs());
        }

        if (ATMTransactions.Count == 0)
        {
            ATMTransactions.AddRange(SeedData.CreateATMTransactions());
        }

        if (CustomerComplaints.Count == 0)
        {
            CustomerComplaints.AddRange(SeedData.CreateCustomerComplaints());
        }

        if (ServiceRequests.Count == 0)
        {
            ServiceRequests.AddRange(SeedData.CreateServiceRequests());
        }

        if (VaultTransactions.Count == 0)
        {
            VaultTransactions.AddRange(SeedData.CreateVaultTransactions());
        }

        if (StaffLeaves.Count == 0)
        {
            StaffLeaves.AddRange(SeedData.CreateStaffLeaves());
        }

        if (Payrolls.Count == 0)
        {
            Payrolls.AddRange(SeedData.CreatePayrolls());
        }

        if (AuditLogs.Count == 0)
        {
            AuditLogs.AddRange(SeedData.CreateAuditLogs());
        }

        if (Notifications.Count == 0)
        {
            Notifications.AddRange(SeedData.CreateNotifications());
        }

        if (Messages.Count == 0)
        {
            Messages.AddRange(SeedData.CreateMessages());
        }

        if (LoanCollaterals.Count == 0)
        {
            LoanCollaterals.AddRange(SeedData.CreateLoanCollaterals());
        }

        if (CreditScores.Count == 0)
        {
            CreditScores.AddRange(SeedData.CreateCreditScores());
        }

        if (JointAccounts.Count == 0)
        {
            JointAccounts.AddRange(SeedData.CreateJointAccounts());
        }

        if (ScheduledPayments.Count == 0)
        {
            ScheduledPayments.AddRange(SeedData.CreateScheduledPayments());
        }

        if (InternationalTransfers.Count == 0)
        {
            InternationalTransfers.AddRange(SeedData.CreateInternationalTransfers());
        }

        if (ForeignExchangeTransactions.Count == 0)
        {
            ForeignExchangeTransactions.AddRange(SeedData.CreateForeignExchangeTransactions());
        }

        if (BankGuarantees.Count == 0)
        {
            BankGuarantees.AddRange(SeedData.CreateBankGuarantees());
        }

        if (SafeDepositBoxes.Count == 0)
        {
            SafeDepositBoxes.AddRange(SeedData.CreateSafeDepositBoxes());
        }

        if (DebitAuthorizations.Count == 0)
        {
            DebitAuthorizations.AddRange(SeedData.CreateDebitAuthorizations());
        }

        if (KYCReviews.Count == 0)
        {
            KYCReviews.AddRange(SeedData.CreateKYCReviews());
        }

        if (LoanRestructures.Count == 0)
        {
            LoanRestructures.AddRange(SeedData.CreateLoanRestructures());
        }

        if (CardDisputes.Count == 0)
        {
            CardDisputes.AddRange(SeedData.CreateCardDisputes());
        }

        if (InterestRateTiers.Count == 0)
        {
            InterestRateTiers.AddRange(SeedData.CreateInterestRateTiers());
        }

        if (BranchCashLimits.Count == 0)
        {
            BranchCashLimits.AddRange(SeedData.CreateBranchCashLimits());
        }

        if (CustomerSegments.Count == 0)
        {
            CustomerSegments.AddRange(SeedData.CreateCustomerSegments());
        }

        if (CustomerSegmentAssignments.Count == 0)
        {
            CustomerSegmentAssignments.AddRange(SeedData.CreateCustomerSegmentAssignments());
        }

        if (AccountStatements.Count == 0)
        {
            AccountStatements.AddRange(SeedData.CreateAccountStatements());
        }

        if (DirectDebits.Count == 0)
        {
            DirectDebits.AddRange(SeedData.CreateDirectDebits());
        }

        if (OverdraftFacilities.Count == 0)
        {
            OverdraftFacilities.AddRange(SeedData.CreateOverdraftFacilities());
        }

        if (LoanApplications.Count == 0)
        {
            LoanApplications.AddRange(SeedData.CreateLoanApplications());
        }

        if (CardTransactions.Count == 0)
        {
            CardTransactions.AddRange(SeedData.CreateCardTransactions());
        }

        if (WireTransfers.Count == 0)
        {
            WireTransfers.AddRange(SeedData.CreateWireTransfers());
        }

        if (MobileBankingSessions.Count == 0)
        {
            MobileBankingSessions.AddRange(SeedData.CreateMobileBankingSessions());
        }

        if (AccountFreezes.Count == 0)
        {
            AccountFreezes.AddRange(SeedData.CreateAccountFreezes());
        }

        if (FraudAlerts.Count == 0)
        {
            FraudAlerts.AddRange(SeedData.CreateFraudAlerts());
        }

        if (InterestRateChanges.Count == 0)
        {
            InterestRateChanges.AddRange(SeedData.CreateInterestRateChanges());
        }

        if (BranchTargets.Count == 0)
        {
            BranchTargets.AddRange(SeedData.CreateBranchTargets());
        }

        if (CustomerNotes.Count == 0)
        {
            CustomerNotes.AddRange(SeedData.CreateCustomerNotes());
        }

        if (DocumentVerifications.Count == 0)
        {
            DocumentVerifications.AddRange(SeedData.CreateDocumentVerifications());
        }

        if (SmsLogs.Count == 0)
        {
            SmsLogs.AddRange(SeedData.CreateSmsLogs());
        }

        if (ChequeBooks.Count == 0)
        {
            ChequeBooks.AddRange(SeedData.CreateChequeBooks());
        }

        if (TaxDeductions.Count == 0)
        {
            TaxDeductions.AddRange(SeedData.CreateTaxDeductions());

        if (TermDepositRateTiers.Count == 0)
        {
            TermDepositRateTiers.AddRange(SeedData.CreateTermDepositRateTiers());
        }
        if (SalaryDeductionSchedules.Count == 0)
        {
            SalaryDeductionSchedules.AddRange(SeedData.CreateSalaryDeductionSchedules());
        }
        if (Mortgages.Count == 0)
        {
            Mortgages.AddRange(SeedData.CreateMortgages());
        }
        if (MortgagePayments.Count == 0)
        {
            MortgagePayments.AddRange(SeedData.CreateMortgagePayments());
        }
        if (CreditCards.Count == 0)
        {
            CreditCards.AddRange(SeedData.CreateCreditCards());
        }
        if (CreditCardTransactions.Count == 0)
        {
            CreditCardTransactions.AddRange(SeedData.CreateCreditCardTransactions());
        }
        if (RewardPoints.Count == 0)
        {
            RewardPoints.AddRange(SeedData.CreateRewardPoints());
        }
        if (JointAccountPermissions.Count == 0)
        {
            JointAccountPermissions.AddRange(SeedData.CreateJointAccountPermissions());
        }
        if (MinorAccounts.Count == 0)
        {
            MinorAccounts.AddRange(SeedData.CreateMinorAccounts());
        }
        if (GuardianConsents.Count == 0)
        {
            GuardianConsents.AddRange(SeedData.CreateGuardianConsents());
        }
        if (ConditionalScheduledPayments.Count == 0)
        {
            ConditionalScheduledPayments.AddRange(SeedData.CreateConditionalScheduledPayments());
        }
        if (InvestmentFunds.Count == 0)
        {
            InvestmentFunds.AddRange(SeedData.CreateInvestmentFunds());
        }
        if (FundHoldings.Count == 0)
        {
            FundHoldings.AddRange(SeedData.CreateFundHoldings());
        }
        if (FundTransactions.Count == 0)
        {
            FundTransactions.AddRange(SeedData.CreateFundTransactions());
        }
        if (InsurancePolicies.Count == 0)
        {
            InsurancePolicies.AddRange(SeedData.CreateInsurancePolicies());
        }
        if (InsurancePremiums.Count == 0)
        {
            InsurancePremiums.AddRange(SeedData.CreateInsurancePremiums());
        }
        if (InsuranceClaims.Count == 0)
        {
            InsuranceClaims.AddRange(SeedData.CreateInsuranceClaims());
        }
        if (InstantPayments.Count == 0)
        {
            InstantPayments.AddRange(SeedData.CreateInstantPayments());
        }
        if (PaymentLinks.Count == 0)
        {
            PaymentLinks.AddRange(SeedData.CreatePaymentLinks());
        }
        if (MerchantDebitMandates.Count == 0)
        {
            MerchantDebitMandates.AddRange(SeedData.CreateMerchantDebitMandates());
        }
        if (BulkPayrollBatches.Count == 0)
        {
            BulkPayrollBatches.AddRange(SeedData.CreateBulkPayrollBatches());
        }
        if (BulkPayrollItems.Count == 0)
        {
            BulkPayrollItems.AddRange(SeedData.CreateBulkPayrollItems());
        }
        if (TransferTrackingEvents.Count == 0)
        {
            TransferTrackingEvents.AddRange(SeedData.CreateTransferTrackingEvents());
        }
        if (EWallets.Count == 0)
        {
            EWallets.AddRange(SeedData.CreateEWallets());
        }
        if (EWalletTransactions.Count == 0)
        {
            EWalletTransactions.AddRange(SeedData.CreateEWalletTransactions());
        }
        if (CardlessWithdrawals.Count == 0)
        {
            CardlessWithdrawals.AddRange(SeedData.CreateCardlessWithdrawals());
        }
        if (OtpCodes.Count == 0)
        {
            OtpCodes.AddRange(SeedData.CreateOtpCodes());
        }
        if (TrustedDevices.Count == 0)
        {
            TrustedDevices.AddRange(SeedData.CreateTrustedDevices());
        }
        if (FraudRules.Count == 0)
        {
            FraudRules.AddRange(SeedData.CreateFraudRules());
        }
        if (FraudRuleEvaluations.Count == 0)
        {
            FraudRuleEvaluations.AddRange(SeedData.CreateFraudRuleEvaluations());
        }
        if (AmlAlerts.Count == 0)
        {
            AmlAlerts.AddRange(SeedData.CreateAmlAlerts());
        }
        if (AmlReports.Count == 0)
        {
            AmlReports.AddRange(SeedData.CreateAmlReports());
        }
        if (RiskProfiles.Count == 0)
        {
            RiskProfiles.AddRange(SeedData.CreateRiskProfiles());
        }
        if (LoginAlerts.Count == 0)
        {
            LoginAlerts.AddRange(SeedData.CreateLoginAlerts());
        }
        if (NotificationPreferences.Count == 0)
        {
            NotificationPreferences.AddRange(SeedData.CreateNotificationPreferences());
        }
        if (SupportTickets.Count == 0)
        {
            SupportTickets.AddRange(SeedData.CreateSupportTickets());
        }
        if (SupportTicketMessages.Count == 0)
        {
            SupportTicketMessages.AddRange(SeedData.CreateSupportTicketMessages());
        }
        if (SmartAlerts.Count == 0)
        {
            SmartAlerts.AddRange(SeedData.CreateSmartAlerts());
        }
        if (FinancialStatements.Count == 0)
        {
            FinancialStatements.AddRange(SeedData.CreateFinancialStatements());
        }
        if (CustomerAnalytics.Count == 0)
        {
            CustomerAnalytics.AddRange(SeedData.CreateCustomerAnalytics());
        }
        if (LiquidityForecasts.Count == 0)
        {
            LiquidityForecasts.AddRange(SeedData.CreateLiquidityForecasts());
        }
        if (RegulatoryReports.Count == 0)
        {
            RegulatoryReports.AddRange(SeedData.CreateRegulatoryReports());
        }
        if (Permissions.Count == 0)
        {
            Permissions.AddRange(SeedData.CreatePermissions());
        }
        if (RolePermissions.Count == 0)
        {
            RolePermissions.AddRange(SeedData.CreateRolePermissions());
        }
        if (ApprovalWorkflows.Count == 0)
        {
            ApprovalWorkflows.AddRange(SeedData.CreateApprovalWorkflows());
        }
        if (ApprovalRequests.Count == 0)
        {
            ApprovalRequests.AddRange(SeedData.CreateApprovalRequests());
        }
        if (BranchShifts.Count == 0)
        {
            BranchShifts.AddRange(SeedData.CreateBranchShifts());
        }
        if (BranchCashForecasts.Count == 0)
        {
            BranchCashForecasts.AddRange(SeedData.CreateBranchCashForecasts());
        }
        if (ComplaintEscalations.Count == 0)
        {
            ComplaintEscalations.AddRange(SeedData.CreateComplaintEscalations());
        }
        if (DocumentExpiryAlerts.Count == 0)
        {
            DocumentExpiryAlerts.AddRange(SeedData.CreateDocumentExpiryAlerts());
        }
        if (EmployeePerformanceReviews.Count == 0)
        {
            EmployeePerformanceReviews.AddRange(SeedData.CreateEmployeePerformanceReviews());
        }
        if (BackupJobs.Count == 0)
        {
            BackupJobs.AddRange(SeedData.CreateBackupJobs());
        }
        if (BackupHistory.Count == 0)
        {
            BackupHistory.AddRange(SeedData.CreateBackupHistory());
        }
        if (SystemLogs.Count == 0)
        {
            SystemLogs.AddRange(SeedData.CreateSystemLogs());
        }
        if (PerformanceMetrics.Count == 0)
        {
            PerformanceMetrics.AddRange(SeedData.CreatePerformanceMetrics());
        }
        }
    }
}

public class InMemoryRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly List<T> Items;

    public InMemoryRepository(List<T> items)
    {
        Items = items;
    }

    public virtual Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        T? entity = Items.FirstOrDefault(e => e.Id == id && !e.IsDeleted);
        return Task.FromResult(entity);
    }

    public virtual Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<T> result = Items.Where(e => !e.IsDeleted).OrderBy(e => e.CreatedAt).ToList();
        return Task.FromResult(result);
    }

    public virtual Task<IReadOnlyList<T>> FindAsync(Func<T, bool> predicate, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<T> result = Items.Where(e => !e.IsDeleted).Where(predicate).OrderBy(e => e.CreatedAt).ToList();
        return Task.FromResult(result);
    }

    public virtual Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        entity.CreatedAt = DateTime.UtcNow;
        Items.Add(entity);
        return Task.CompletedTask;
    }

    public virtual Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        int index = Items.FindIndex(e => e.Id == entity.Id);
        if (index < 0)
        {
            return Task.CompletedTask;
        }

        entity.UpdatedAt = DateTime.UtcNow;
        Items[index] = entity;
        return Task.CompletedTask;
    }

    public virtual Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        T? entity = Items.FirstOrDefault(e => e.Id == id);
        if (entity is not null)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
        }

        return Task.CompletedTask;
    }

    public virtual Task RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        T? entity = Items.FirstOrDefault(e => e.Id == id);
        if (entity is not null)
        {
            entity.IsDeleted = false;
            entity.UpdatedAt = DateTime.UtcNow;
        }

        return Task.CompletedTask;
    }
}

public sealed class InMemoryCustomerRepository : InMemoryRepository<Customer>, ICustomerRepository
{
    public InMemoryCustomerRepository(List<Customer> items)
        : base(items)
    {
    }

    public Task<Customer?> GetByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default)
    {
        Customer? customer = Items.FirstOrDefault(c => !c.IsDeleted && c.NationalId == nationalId);
        return Task.FromResult(customer);
    }

    public Task<IReadOnlyList<Customer>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Customer> result = Items
            .Where(c => !c.IsDeleted)
            .Where(c => c.FullName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || c.Mobile.Contains(term, StringComparison.OrdinalIgnoreCase)
                || c.NationalId.Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.CreatedAt)
            .ToList();
        return Task.FromResult(result);
    }
}

public sealed class InMemoryAccountRepository : InMemoryRepository<Account>, IAccountRepository
{
    public InMemoryAccountRepository(List<Account> items)
        : base(items)
    {
    }

    public Task<Account?> GetByNumberAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default)
    {
        Account? account = Items.FirstOrDefault(a => !a.IsDeleted && a.AccountNumber == accountNumber);
        return Task.FromResult(account);
    }
}

public sealed class InMemoryInsuranceClaimRepository : InMemoryRepository<InsuranceClaim>, IInsuranceClaimRepository
{
    private int _lastClaimNumber;

    public InMemoryInsuranceClaimRepository(List<InsuranceClaim> items)
        : base(items)
    {
        _lastClaimNumber = ComputeLastClaimNumber(items);
    }

    private static int ComputeLastClaimNumber(List<InsuranceClaim> items)
    {
        int last = 0;
        foreach (InsuranceClaim claim in items)
        {
            if (claim.ClaimNumber.Length > 4 && claim.ClaimNumber.StartsWith("CLM-", StringComparison.Ordinal) && int.TryParse(claim.ClaimNumber.AsSpan(4), out int number) && number > last)
            {
                last = number;
            }
        }
        return last;
    }

    public Task<int> GetNextClaimNumberAsync(CancellationToken cancellationToken = default)
    {
        int next = Interlocked.Increment(ref _lastClaimNumber);
        return Task.FromResult(next);
    }
}

public sealed class InMemoryUnitOfWork : IUnitOfWork
{
    private readonly InMemoryStore _store;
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

















    public InMemoryUnitOfWork()
        : this(new InMemoryStore())
    {
    }

    public InMemoryUnitOfWork(InMemoryStore store)
    {
        _store = store;
        Branches = new InMemoryRepository<Branch>(store.Branches);
        Employees = new InMemoryRepository<Employee>(store.Employees);
        Customers = new InMemoryCustomerRepository(store.Customers);
        Accounts = new InMemoryAccountRepository(store.Accounts);
        Transactions = new InMemoryRepository<Transaction>(store.Transactions);
        Transfers = new InMemoryRepository<Transfer>(store.Transfers);
        Cards = new InMemoryRepository<Card>(store.Cards);
        Loans = new InMemoryRepository<Loan>(store.Loans);
        LoanPayments = new InMemoryRepository<LoanPayment>(store.LoanPayments);
        TermDeposits = new InMemoryRepository<TermDeposit>(store.TermDeposits);
        Beneficiaries = new InMemoryRepository<Beneficiary>(store.Beneficiaries);
        StandingOrders = new InMemoryRepository<StandingOrder>(store.StandingOrders);
        Cheques = new InMemoryRepository<Cheque>(store.Cheques);
        Fees = new InMemoryRepository<Fee>(store.Fees);
        AppUsers = new InMemoryRepository<AppUser>(store.AppUsers);
        CustomerDocuments = new InMemoryRepository<CustomerDocument>(store.CustomerDocuments);
        InterestAccruals = new InMemoryRepository<InterestAccrual>(store.InterestAccruals);
        ExchangeRates = new InMemoryRepository<ExchangeRate>(store.ExchangeRates);
        ATMs = new InMemoryRepository<ATM>(store.ATMs);
        ATMTransactions = new InMemoryRepository<ATMTransaction>(store.ATMTransactions);
        CustomerComplaints = new InMemoryRepository<CustomerComplaint>(store.CustomerComplaints);
        ServiceRequests = new InMemoryRepository<ServiceRequest>(store.ServiceRequests);
        VaultTransactions = new InMemoryRepository<VaultTransaction>(store.VaultTransactions);
        StaffLeaves = new InMemoryRepository<StaffLeave>(store.StaffLeaves);
        Payrolls = new InMemoryRepository<Payroll>(store.Payrolls);
        AuditLogs = new InMemoryRepository<AuditLog>(store.AuditLogs);
        Notifications = new InMemoryRepository<Notification>(store.Notifications);
        Messages = new InMemoryRepository<Message>(store.Messages);
        LoanCollaterals = new InMemoryRepository<LoanCollateral>(store.LoanCollaterals);
        CreditScores = new InMemoryRepository<CreditScore>(store.CreditScores);
        JointAccounts = new InMemoryRepository<JointAccount>(store.JointAccounts);
        ScheduledPayments = new InMemoryRepository<ScheduledPayment>(store.ScheduledPayments);
        InternationalTransfers = new InMemoryRepository<InternationalTransfer>(store.InternationalTransfers);
        ForeignExchangeTransactions = new InMemoryRepository<ForeignExchangeTransaction>(store.ForeignExchangeTransactions);
        BankGuarantees = new InMemoryRepository<BankGuarantee>(store.BankGuarantees);
        SafeDepositBoxes = new InMemoryRepository<SafeDepositBox>(store.SafeDepositBoxes);
        DebitAuthorizations = new InMemoryRepository<DebitAuthorization>(store.DebitAuthorizations);
        KYCReviews = new InMemoryRepository<KYCReview>(store.KYCReviews);
        LoanRestructures = new InMemoryRepository<LoanRestructure>(store.LoanRestructures);
        CardDisputes = new InMemoryRepository<CardDispute>(store.CardDisputes);
        InterestRateTiers = new InMemoryRepository<InterestRateTier>(store.InterestRateTiers);
        BranchCashLimits = new InMemoryRepository<BranchCashLimit>(store.BranchCashLimits);
        CustomerSegments = new InMemoryRepository<CustomerSegment>(store.CustomerSegments);
        CustomerSegmentAssignments = new InMemoryRepository<CustomerSegmentAssignment>(store.CustomerSegmentAssignments);
        AccountStatements = new InMemoryRepository<AccountStatement>(store.AccountStatements);
        DirectDebits = new InMemoryRepository<DirectDebit>(store.DirectDebits);
        OverdraftFacilities = new InMemoryRepository<OverdraftFacility>(store.OverdraftFacilities);
        LoanApplications = new InMemoryRepository<LoanApplication>(store.LoanApplications);
        CardTransactions = new InMemoryRepository<CardTransaction>(store.CardTransactions);
        WireTransfers = new InMemoryRepository<WireTransfer>(store.WireTransfers);
        MobileBankingSessions = new InMemoryRepository<MobileBankingSession>(store.MobileBankingSessions);
        AccountFreezes = new InMemoryRepository<AccountFreeze>(store.AccountFreezes);
        FraudAlerts = new InMemoryRepository<FraudAlert>(store.FraudAlerts);
        InterestRateChanges = new InMemoryRepository<InterestRateChange>(store.InterestRateChanges);
        BranchTargets = new InMemoryRepository<BranchTarget>(store.BranchTargets);
        CustomerNotes = new InMemoryRepository<CustomerNote>(store.CustomerNotes);
        DocumentVerifications = new InMemoryRepository<DocumentVerification>(store.DocumentVerifications);
        SmsLogs = new InMemoryRepository<SmsLog>(store.SmsLogs);
        ChequeBooks = new InMemoryRepository<ChequeBook>(store.ChequeBooks);
        TermDepositRateTiers = new InMemoryRepository<TermDepositRateTier>(store.TermDepositRateTiers);
        SalaryDeductionSchedules = new InMemoryRepository<SalaryDeductionSchedule>(store.SalaryDeductionSchedules);
        Mortgages = new InMemoryRepository<Mortgage>(store.Mortgages);
        MortgagePayments = new InMemoryRepository<MortgagePayment>(store.MortgagePayments);
        CreditCards = new InMemoryRepository<CreditCard>(store.CreditCards);
        CreditCardTransactions = new InMemoryRepository<CreditCardTransaction>(store.CreditCardTransactions);
        RewardPoints = new InMemoryRepository<RewardPoint>(store.RewardPoints);
        JointAccountPermissions = new InMemoryRepository<JointAccountPermission>(store.JointAccountPermissions);
        MinorAccounts = new InMemoryRepository<MinorAccount>(store.MinorAccounts);
        GuardianConsents = new InMemoryRepository<GuardianConsent>(store.GuardianConsents);
        ConditionalScheduledPayments = new InMemoryRepository<ConditionalScheduledPayment>(store.ConditionalScheduledPayments);
        InvestmentFunds = new InMemoryRepository<InvestmentFund>(store.InvestmentFunds);
        FundHoldings = new InMemoryRepository<FundHolding>(store.FundHoldings);
        FundTransactions = new InMemoryRepository<FundTransaction>(store.FundTransactions);
        InsurancePolicies = new InMemoryRepository<InsurancePolicy>(store.InsurancePolicies);
        InsurancePremiums = new InMemoryRepository<InsurancePremium>(store.InsurancePremiums);
        InsuranceClaims = new InMemoryInsuranceClaimRepository(store.InsuranceClaims);
        InstantPayments = new InMemoryRepository<InstantPayment>(store.InstantPayments);
        PaymentLinks = new InMemoryRepository<PaymentLink>(store.PaymentLinks);
        MerchantDebitMandates = new InMemoryRepository<MerchantDebitMandate>(store.MerchantDebitMandates);
        BulkPayrollBatches = new InMemoryRepository<BulkPayrollBatch>(store.BulkPayrollBatches);
        BulkPayrollItems = new InMemoryRepository<BulkPayrollItem>(store.BulkPayrollItems);
        TransferTrackingEvents = new InMemoryRepository<TransferTrackingEvent>(store.TransferTrackingEvents);
        EWallets = new InMemoryRepository<EWallet>(store.EWallets);
        EWalletTransactions = new InMemoryRepository<EWalletTransaction>(store.EWalletTransactions);
        CardlessWithdrawals = new InMemoryRepository<CardlessWithdrawal>(store.CardlessWithdrawals);
        OtpCodes = new InMemoryRepository<OtpCode>(store.OtpCodes);
        TrustedDevices = new InMemoryRepository<TrustedDevice>(store.TrustedDevices);
        FraudRules = new InMemoryRepository<FraudRule>(store.FraudRules);
        FraudRuleEvaluations = new InMemoryRepository<FraudRuleEvaluation>(store.FraudRuleEvaluations);
        AmlAlerts = new InMemoryRepository<AmlAlert>(store.AmlAlerts);
        AmlReports = new InMemoryRepository<AmlReport>(store.AmlReports);
        RiskProfiles = new InMemoryRepository<RiskProfile>(store.RiskProfiles);
        LoginAlerts = new InMemoryRepository<LoginAlert>(store.LoginAlerts);
        NotificationPreferences = new InMemoryRepository<NotificationPreference>(store.NotificationPreferences);
        SupportTickets = new InMemoryRepository<SupportTicket>(store.SupportTickets);
        SupportTicketMessages = new InMemoryRepository<SupportTicketMessage>(store.SupportTicketMessages);
        SmartAlerts = new InMemoryRepository<SmartAlert>(store.SmartAlerts);
        FinancialStatements = new InMemoryRepository<FinancialStatement>(store.FinancialStatements);
        CustomerAnalytics = new InMemoryRepository<CustomerAnalytics>(store.CustomerAnalytics);
        LiquidityForecasts = new InMemoryRepository<LiquidityForecast>(store.LiquidityForecasts);
        RegulatoryReports = new InMemoryRepository<RegulatoryReport>(store.RegulatoryReports);
        Permissions = new InMemoryRepository<Permission>(store.Permissions);
        RolePermissions = new InMemoryRepository<RolePermission>(store.RolePermissions);
        ApprovalWorkflows = new InMemoryRepository<ApprovalWorkflow>(store.ApprovalWorkflows);
        ApprovalRequests = new InMemoryRepository<ApprovalRequest>(store.ApprovalRequests);
        BranchShifts = new InMemoryRepository<BranchShift>(store.BranchShifts);
        BranchCashForecasts = new InMemoryRepository<BranchCashForecast>(store.BranchCashForecasts);
        ComplaintEscalations = new InMemoryRepository<ComplaintEscalation>(store.ComplaintEscalations);
        DocumentExpiryAlerts = new InMemoryRepository<DocumentExpiryAlert>(store.DocumentExpiryAlerts);
        EmployeePerformanceReviews = new InMemoryRepository<EmployeePerformanceReview>(store.EmployeePerformanceReviews);
        BackupJobs = new InMemoryRepository<BackupJob>(store.BackupJobs);
        BackupHistory = new InMemoryRepository<BackupHistory>(store.BackupHistory);
        SystemLogs = new InMemoryRepository<SystemLog>(store.SystemLogs);
        PerformanceMetrics = new InMemoryRepository<PerformanceMetric>(store.PerformanceMetrics);
        TaxDeductions = new InMemoryRepository<TaxDeduction>(store.TaxDeductions);
















    }

    public void EnsureSeeded()
    {
        _store.EnsureSeeded();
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
