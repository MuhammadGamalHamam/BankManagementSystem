using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class SecurityMenu : SectionMenuBase
{
    private readonly IOtpService _otpService;
    private readonly ITrustedDeviceService _trustedDeviceService;
    private readonly IFraudRuleService _fraudRuleService;
    private readonly IAmlService _amlService;
    private readonly IRiskProfileService _riskProfileService;
    private readonly ILoginAlertService _loginAlertService;
    private readonly IPermissionService _permissionService;
    private readonly IApprovalService _approvalService;

    public SecurityMenu(IAuditService auditService,
        IOtpService otpService,
        ITrustedDeviceService trustedDeviceService,
        IFraudRuleService fraudRuleService,
        IAmlService amlService,
        IRiskProfileService riskProfileService,
        ILoginAlertService loginAlertService,
        IPermissionService permissionService,
        IApprovalService approvalService) : base(auditService)
    {
        _otpService = otpService;
        _trustedDeviceService = trustedDeviceService;
        _fraudRuleService = fraudRuleService;
        _amlService = amlService;
        _riskProfileService = riskProfileService;
        _loginAlertService = loginAlertService;
        _permissionService = permissionService;
        _approvalService = approvalService;
    }

    internal Menu BuildSecurityMenu()
    {
        return new Menu("Security", "Main > Security", new List<MenuItem>
        {
            new("OTP codes", () => RunSubmenuAsync(BuildOtpCodesMenu())),
            new("Trusted devices", () => RunSubmenuAsync(BuildTrustedDevicesMenu())),
            new("Fraud rules", () => RunSubmenuAsync(BuildFraudRulesMenu())),
            new("AML alerts & reports", () => RunSubmenuAsync(BuildAmlMenu())),
            new("Risk profiles", () => RunSubmenuAsync(BuildRiskProfilesMenu())),
            new("Login alerts", () => RunSubmenuAsync(BuildLoginAlertsMenu())),
            new("Permissions", () => RunSubmenuAsync(BuildPermissionsMenu())),
            new("Approval requests", () => RunSubmenuAsync(BuildApprovalsMenu())),
            new("Verify audit chain", VerifyAuditChainAsync)
        });
    }

    internal Menu BuildOtpCodesMenu()
    {
        return new Menu("OTP Codes", "Main > Security > OTP Codes", new List<MenuItem>
        {
            new("List OTP codes (paged)", () => ShowListAsync("OTP Codes", () => _otpService.ListAsync(), o => $"{o.Code} - {o.Purpose} - Used: {o.IsUsed} - Expires {o.ExpiryDate:yyyy-MM-dd HH:mm}")),
            new("Search OTP codes", SearchOtpCodeAsync),
            new("Add OTP code", AddOtpCodeAsync),
            new("View OTP code details", () => ViewEntityAsync("View OTP Code", () => _otpService.ListAsync(), o => $"{o.Code} - {o.Purpose} - Used: {o.IsUsed} - Expires {o.ExpiryDate:yyyy-MM-dd HH:mm}", "OTP code", o => { System.Console.WriteLine($"Code: {o.Code}"); System.Console.WriteLine($"Purpose: {o.Purpose}"); System.Console.WriteLine($"User id: {o.AppUserId}"); System.Console.WriteLine($"Expiry date: {o.ExpiryDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Is used: {o.IsUsed}"); System.Console.WriteLine($"Attempts: {o.Attempts}"); System.Console.WriteLine($"Created date: {o.CreatedAt:yyyy-MM-dd}"); })),
            new("Edit OTP code", EditOtpCodeAsync),
            new("Delete OTP code", () => DeleteEntityAsync("Delete OTP Code", () => _otpService.ListAsync(), o => $"{o.Code} - {o.Purpose} - Used: {o.IsUsed} - Expires {o.ExpiryDate:yyyy-MM-dd HH:mm}", "OTP code", id => _otpService.DeleteAsync(id), "OtpCode")),
            new("Restore OTP code", () => RestoreEntityAsync("Restore OTP Code", id => _otpService.RestoreAsync(id), "OtpCode")),
            new("Generate OTP code", GenerateOtpCodeAsync),
            new("Verify OTP code", VerifyOtpCodeAsync)
        });
    }

    private async Task<bool> SearchOtpCodeAsync()
    {
        ConsoleHelper.PrintHeader("Search OTP Codes");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<OtpCode> codes = await _otpService.ListAsync();
        IReadOnlyList<OtpCode> found = codes.Where(c => c.Code.Contains(term) || c.Purpose.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(found, c => $"{c.Code} - {c.Purpose} - Used: {c.IsUsed} - Expires {c.ExpiryDate:yyyy-MM-dd HH:mm}", "Search results");
        return true;
    }

    private async Task<bool> AddOtpCodeAsync()
    {
        ConsoleHelper.PrintHeader("Add OTP Code");
        Guid? userId = ReadId("User id");
        if (userId is null)
        {
            return true;
        }

        string code = MenuHelper.ReadRequiredText("Code");
        string purpose = MenuHelper.ReadRequiredText("Purpose");
        DateTime expiry = MenuHelper.ReadDateTime("Expiry date");
        OtpCode otpCode = new()
        {
            AppUserId = userId.Value,
            Code = code,
            Purpose = purpose,
            ExpiryDate = expiry,
            IsUsed = false,
            Attempts = 0
        };
        Result<OtpCode> result = await _otpService.CreateAsync(otpCode);
        if (PrintResult(result, "OTP code added.", o => $"Code: {o.Code} - Purpose: {o.Purpose} - Expires: {o.ExpiryDate:yyyy-MM-dd HH:mm}"))
        {
            await LogAuditAsync("OtpCode", otpCode.Id, "Created", $"Created OTP code for purpose {purpose}.");
        }

        return true;
    }

    private async Task<bool> EditOtpCodeAsync()
    {
        ConsoleHelper.PrintHeader("Edit OTP Code");
        IReadOnlyList<OtpCode> codes = await _otpService.ListAsync();
        OtpCode? selected = MenuHelper.PickPaged(codes, c => $"{c.Code} - {c.Purpose} - Used: {c.IsUsed} - Expires {c.ExpiryDate:yyyy-MM-dd HH:mm}", "OTP code");
        if (selected is null)
        {
            return true;
        }

        string? code = MenuHelper.ReadOptionalText("Code");
        string? purpose = MenuHelper.ReadOptionalText("Purpose");
        if (!string.IsNullOrWhiteSpace(code))
        {
            selected.Code = code;
        }

        if (!string.IsNullOrWhiteSpace(purpose))
        {
            selected.Purpose = purpose;
        }

        Result<OtpCode> result = await _otpService.UpdateAsync(selected);
        if (PrintResult(result, "OTP code updated.", o => $"Code: {o.Code} - Purpose: {o.Purpose} - Expires: {o.ExpiryDate:yyyy-MM-dd HH:mm}"))
        {
            await LogAuditAsync("OtpCode", selected.Id, "Updated", $"Updated OTP code {selected.Code}.");
        }

        return true;
    }

    private async Task<bool> GenerateOtpCodeAsync()
    {
        ConsoleHelper.PrintHeader("Generate OTP Code");
        Guid? userId = ReadId("User id");
        if (userId is null)
        {
            return true;
        }

        string purpose = MenuHelper.ReadRequiredText("Purpose");
        Result<OtpCode> result = await _otpService.GenerateAsync(userId.Value, purpose);
        if (PrintResult(result, "OTP code generated."))
        {
            System.Console.WriteLine($"Generated code: {result.Value!.Code}");
            System.Console.WriteLine($"Expires at: {result.Value.ExpiryDate:yyyy-MM-dd HH:mm}");
        }

        return true;
    }

    private async Task<bool> VerifyOtpCodeAsync()
    {
        ConsoleHelper.PrintHeader("Verify OTP Code");
        Guid? userId = ReadId("User id");
        if (userId is null)
        {
            return true;
        }

        string code = MenuHelper.ReadRequiredText("Code");
        string purpose = MenuHelper.ReadRequiredText("Purpose");
        Result<bool> result = await _otpService.VerifyAsync(userId.Value, code, purpose);
        PrintResult(result, "OTP code verified.", _ => $"Purpose: {purpose}");
        return true;
    }

    internal Menu BuildTrustedDevicesMenu()
    {
        return new Menu("Trusted Devices", "Main > Security > Trusted Devices", new List<MenuItem>
        {
            new("List trusted devices (paged)", () => ShowListAsync("Trusted Devices", () => _trustedDeviceService.ListAsync(), d => $"{d.DeviceName} - {d.DeviceFingerprint} - Trusted: {d.IsTrusted} - Last used {d.LastUsedAt:yyyy-MM-dd}")),
            new("Search trusted devices", SearchTrustedDeviceAsync),
            new("Add trusted device", AddTrustedDeviceAsync),
            new("View trusted device details", () => ViewEntityAsync("View Trusted Device", () => _trustedDeviceService.ListAsync(), d => $"{d.DeviceName} - {d.DeviceFingerprint} - Trusted: {d.IsTrusted} - Last used {d.LastUsedAt:yyyy-MM-dd}", "trusted device", d => { System.Console.WriteLine($"Device name: {d.DeviceName}"); System.Console.WriteLine($"Fingerprint: {d.DeviceFingerprint}"); System.Console.WriteLine($"User id: {d.AppUserId}"); System.Console.WriteLine($"Last used at: {d.LastUsedAt:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Is trusted: {d.IsTrusted}"); System.Console.WriteLine($"Created date: {d.CreatedAt:yyyy-MM-dd}"); })),
            new("Edit trusted device", EditTrustedDeviceAsync),
            new("Delete trusted device", () => DeleteEntityAsync("Delete Trusted Device", () => _trustedDeviceService.ListAsync(), d => $"{d.DeviceName} - {d.DeviceFingerprint} - Trusted: {d.IsTrusted} - Last used {d.LastUsedAt:yyyy-MM-dd}", "trusted device", id => _trustedDeviceService.DeleteAsync(id), "TrustedDevice")),
            new("Restore trusted device", () => RestoreEntityAsync("Restore Trusted Device", id => _trustedDeviceService.RestoreAsync(id), "TrustedDevice")),
            new("Register device", RegisterTrustedDeviceAsync),
            new("Trust device", () => ChangeDeviceTrustAsync(true)),
            new("Untrust device", () => ChangeDeviceTrustAsync(false))
        });
    }

    private async Task<bool> SearchTrustedDeviceAsync()
    {
        ConsoleHelper.PrintHeader("Search Trusted Devices");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<TrustedDevice> devices = await _trustedDeviceService.ListAsync();
        IReadOnlyList<TrustedDevice> found = devices.Where(d => d.DeviceName.Contains(term, StringComparison.OrdinalIgnoreCase) || d.DeviceFingerprint.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(found, d => $"{d.DeviceName} - {d.DeviceFingerprint} - Trusted: {d.IsTrusted} - Last used {d.LastUsedAt:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddTrustedDeviceAsync()
    {
        ConsoleHelper.PrintHeader("Add Trusted Device");
        Guid? userId = ReadId("User id");
        if (userId is null)
        {
            return true;
        }

        string deviceName = MenuHelper.ReadRequiredText("Device name");
        string fingerprint = MenuHelper.ReadRequiredText("Device fingerprint");
        bool isTrusted = MenuHelper.ReadInt("Is trusted (1 = yes, 0 = no)", 0, 1) == 1;
        TrustedDevice device = new()
        {
            AppUserId = userId.Value,
            DeviceName = deviceName,
            DeviceFingerprint = fingerprint,
            LastUsedAt = DateTime.UtcNow,
            IsTrusted = isTrusted
        };
        Result<TrustedDevice> result = await _trustedDeviceService.CreateAsync(device);
        if (PrintResult(result, "Trusted device added.", d => $"Device: {d.DeviceName} - Fingerprint: {d.DeviceFingerprint} - Trusted: {d.IsTrusted} - Last used: {d.LastUsedAt:yyyy-MM-dd HH:mm}"))
        {
            await LogAuditAsync("TrustedDevice", device.Id, "Created", $"Created trusted device {deviceName}.");
        }

        return true;
    }

    private async Task<bool> EditTrustedDeviceAsync()
    {
        ConsoleHelper.PrintHeader("Edit Trusted Device");
        IReadOnlyList<TrustedDevice> devices = await _trustedDeviceService.ListAsync();
        TrustedDevice? selected = MenuHelper.PickPaged(devices, d => $"{d.DeviceName} - {d.DeviceFingerprint} - Trusted: {d.IsTrusted} - Last used {d.LastUsedAt:yyyy-MM-dd}", "trusted device");
        if (selected is null)
        {
            return true;
        }

        string? deviceName = MenuHelper.ReadOptionalText("Device name");
        if (!string.IsNullOrWhiteSpace(deviceName))
        {
            selected.DeviceName = deviceName;
        }

        Result<TrustedDevice> result = await _trustedDeviceService.UpdateAsync(selected);
        if (PrintResult(result, "Trusted device updated.", d => $"Device: {d.DeviceName} - Fingerprint: {d.DeviceFingerprint} - Trusted: {d.IsTrusted} - Last used: {d.LastUsedAt:yyyy-MM-dd HH:mm}"))
        {
            await LogAuditAsync("TrustedDevice", selected.Id, "Updated", $"Updated trusted device {selected.DeviceName}.");
        }

        return true;
    }

    private async Task<bool> RegisterTrustedDeviceAsync()
    {
        ConsoleHelper.PrintHeader("Register Device");
        Guid? userId = ReadId("User id");
        if (userId is null)
        {
            return true;
        }

        string deviceName = MenuHelper.ReadRequiredText("Device name");
        string fingerprint = MenuHelper.ReadRequiredText("Device fingerprint");
        Result<TrustedDevice> result = await _trustedDeviceService.RegisterAsync(userId.Value, deviceName, fingerprint);
        PrintResult(result, "Device registered as untrusted.", d => $"Device: {d.DeviceName} - Fingerprint: {d.DeviceFingerprint} - Trusted: {d.IsTrusted} - Last used: {d.LastUsedAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> ChangeDeviceTrustAsync(bool trust)
    {
        ConsoleHelper.PrintHeader(trust ? "Trust Device" : "Untrust Device");
        IReadOnlyList<TrustedDevice> devices = await _trustedDeviceService.ListAsync();
        TrustedDevice? selected = MenuHelper.PickPaged(devices, d => $"{d.DeviceName} - {d.DeviceFingerprint} - Trusted: {d.IsTrusted} - Last used {d.LastUsedAt:yyyy-MM-dd}", "trusted device");
        if (selected is null)
        {
            return true;
        }

        Result result = trust ? await _trustedDeviceService.TrustAsync(selected.Id) : await _trustedDeviceService.UntrustAsync(selected.Id);
        PrintResult(result, trust ? "Device trusted." : "Device untrusted.", $"Device: {selected.DeviceName} - Fingerprint: {selected.DeviceFingerprint}");
        return true;
    }

    private async Task<bool> VerifyAuditChainAsync()
    {
        ConsoleHelper.PrintHeader("Verify Audit Chain");
        (bool isValid, int checkedCount, Guid? brokenAtId) = await _auditService.VerifyChainAsync();
        System.Console.WriteLine($"Checked rows: {checkedCount}");
        if (isValid)
        {
            ConsoleHelper.PrintSuccess("Audit chain is valid.");
        }
        else
        {
            ConsoleHelper.PrintError($"Audit chain is broken at {brokenAtId}.");
        }

        MenuHelper.Pause();
        return true;
    }

    internal Menu BuildFraudRulesMenu()
    {
        return new Menu("Fraud Rules", "Main > Security > Fraud Rules", new List<MenuItem>
        {
            new("List fraud rules (paged)", () => ShowListAsync("Fraud Rules", () => _fraudRuleService.ListAsync(), r => $"{r.RuleCode} - {r.Name} - {r.RuleType} - Active: {r.IsActive} - {r.Action}")),
            new("Search fraud rules", SearchFraudRuleAsync),
            new("Add fraud rule", AddFraudRuleAsync),
            new("View fraud rule details", () => ViewEntityAsync("View Fraud Rule", () => _fraudRuleService.ListAsync(), r => $"{r.RuleCode} - {r.Name} - {r.RuleType} - Active: {r.IsActive} - {r.Action}", "fraud rule", r => { System.Console.WriteLine($"Rule code: {r.RuleCode}"); System.Console.WriteLine($"Name: {r.Name}"); System.Console.WriteLine($"Rule type: {r.RuleType}"); System.Console.WriteLine($"Threshold value: {r.ThresholdValue:0.00}"); System.Console.WriteLine($"Risk score: {r.RiskScore}"); System.Console.WriteLine($"Is active: {r.IsActive}"); System.Console.WriteLine($"Action: {r.Action}"); System.Console.WriteLine($"Created date: {r.CreatedAt:yyyy-MM-dd}"); })),
            new("Edit fraud rule", EditFraudRuleAsync),
            new("Delete fraud rule", () => DeleteEntityAsync("Delete Fraud Rule", () => _fraudRuleService.ListAsync(), r => $"{r.RuleCode} - {r.Name} - {r.RuleType} - Active: {r.IsActive} - {r.Action}", "fraud rule", id => _fraudRuleService.DeleteAsync(id), "FraudRule")),
            new("Restore fraud rule", () => RestoreEntityAsync("Restore Fraud Rule", id => _fraudRuleService.RestoreAsync(id), "FraudRule")),
            new("Evaluate transaction", EvaluateFraudRuleAsync)
        });
    }

    private async Task<bool> SearchFraudRuleAsync()
    {
        ConsoleHelper.PrintHeader("Search Fraud Rules");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<FraudRule> rules = await _fraudRuleService.ListAsync();
        IReadOnlyList<FraudRule> found = rules.Where(r => r.RuleCode.Contains(term, StringComparison.OrdinalIgnoreCase) || r.Name.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(found, r => $"{r.RuleCode} - {r.Name} - {r.RuleType} - Active: {r.IsActive} - {r.Action}", "Search results");
        return true;
    }

    private async Task<bool> AddFraudRuleAsync()
    {
        ConsoleHelper.PrintHeader("Add Fraud Rule");
        string ruleCode = MenuHelper.ReadRequiredText("Rule code");
        string name = MenuHelper.ReadRequiredText("Name");
        FraudRuleType ruleType = MenuHelper.ReadEnum<FraudRuleType>("Rule type");
        decimal threshold = MenuHelper.ReadDecimal("Threshold value");
        int riskScore = MenuHelper.ReadInt("Risk score (0-100)", 0, 100);
        bool isActive = MenuHelper.ReadInt("Is active (1 = yes, 0 = no)", 0, 1) == 1;
        FraudRuleAction action = MenuHelper.ReadEnum<FraudRuleAction>("Action");
        FraudRule rule = new()
        {
            RuleCode = ruleCode,
            Name = name,
            RuleType = ruleType,
            ThresholdValue = threshold,
            RiskScore = riskScore,
            IsActive = isActive,
            Action = action
        };
        Result<FraudRule> result = await _fraudRuleService.CreateAsync(rule);
        if (PrintResult(result, "Fraud rule added.", r => $"Rule: {r.RuleCode} - {r.Name} - Type: {r.RuleType} - Threshold: {r.ThresholdValue:0.00} - Risk score: {r.RiskScore} - Active: {r.IsActive} - Action: {r.Action}"))
        {
            await LogAuditAsync("FraudRule", rule.Id, "Created", $"Created fraud rule {ruleCode}.");
        }

        return true;
    }

    private async Task<bool> EditFraudRuleAsync()
    {
        ConsoleHelper.PrintHeader("Edit Fraud Rule");
        IReadOnlyList<FraudRule> rules = await _fraudRuleService.ListAsync();
        FraudRule? selected = MenuHelper.PickPaged(rules, r => $"{r.RuleCode} - {r.Name} - {r.RuleType} - Active: {r.IsActive} - {r.Action}", "fraud rule");
        if (selected is null)
        {
            return true;
        }

        string? name = MenuHelper.ReadOptionalText("Name");
        if (!string.IsNullOrWhiteSpace(name))
        {
            selected.Name = name;
        }

        selected.ThresholdValue = MenuHelper.ReadDecimalOrDefault("Threshold value", selected.ThresholdValue);
        selected.RiskScore = MenuHelper.ReadInt("Risk score (0-100)", 0, 100);
        Result<FraudRule> result = await _fraudRuleService.UpdateAsync(selected);
        if (PrintResult(result, "Fraud rule updated.", r => $"Rule: {r.RuleCode} - {r.Name} - Type: {r.RuleType} - Threshold: {r.ThresholdValue:0.00} - Risk score: {r.RiskScore} - Active: {r.IsActive} - Action: {r.Action}"))
        {
            await LogAuditAsync("FraudRule", selected.Id, "Updated", $"Updated fraud rule {selected.RuleCode}.");
        }

        return true;
    }

    private async Task<bool> EvaluateFraudRuleAsync()
    {
        ConsoleHelper.PrintHeader("Evaluate Transaction");
        Guid? accountId = ReadId("Account id");
        if (accountId is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        TransactionType transactionType = MenuHelper.ReadEnum<TransactionType>("Transaction type");
        (int score, bool shouldBlock) = await _fraudRuleService.EvaluateAsync(accountId.Value, amount, transactionType);
        System.Console.WriteLine($"Risk score: {score}");
        System.Console.WriteLine($"Should block: {shouldBlock}");
        MenuHelper.Pause();
        return true;
    }

    internal Menu BuildAmlMenu()
    {
        return new Menu("AML Alerts & Reports", "Main > Security > AML Alerts & Reports", new List<MenuItem>
        {
            new("List AML alerts (paged)", () => ShowListAsync("AML Alerts", () => _amlService.ListAsync(), a => $"{a.Amount:0.00} - {a.Reason} - {a.RiskLevel} - {a.Status} - {a.DetectedDate:yyyy-MM-dd}")),
            new("Search AML alerts", SearchAmlAlertAsync),
            new("Add AML alert", AddAmlAlertAsync),
            new("View AML alert details", () => ViewEntityAsync("View AML Alert", () => _amlService.ListAsync(), a => $"{a.Amount:0.00} - {a.Reason} - {a.RiskLevel} - {a.Status} - {a.DetectedDate:yyyy-MM-dd}", "AML alert", a => { System.Console.WriteLine($"Customer id: {a.CustomerId}"); System.Console.WriteLine($"Account id: {a.AccountId}"); System.Console.WriteLine($"Amount: {a.Amount:0.00}"); System.Console.WriteLine($"Reason: {a.Reason}"); System.Console.WriteLine($"Risk level: {a.RiskLevel}"); System.Console.WriteLine($"Status: {a.Status}"); System.Console.WriteLine($"Detected date: {a.DetectedDate:yyyy-MM-dd}"); System.Console.WriteLine($"Reviewed date: {a.ReviewedDate:yyyy-MM-dd}"); System.Console.WriteLine($"Created date: {a.CreatedAt:yyyy-MM-dd}"); })),
            new("Edit AML alert", EditAmlAlertAsync),
            new("Delete AML alert", () => DeleteEntityAsync("Delete AML Alert", () => _amlService.ListAsync(), a => $"{a.Amount:0.00} - {a.Reason} - {a.RiskLevel} - {a.Status} - {a.DetectedDate:yyyy-MM-dd}", "AML alert", id => _amlService.DeleteAsync(id), "AmlAlert")),
            new("Restore AML alert", () => RestoreEntityAsync("Restore AML Alert", id => _amlService.RestoreAsync(id), "AmlAlert")),
            new("Scan transactions for AML", ScanAmlAsync),
            new("Generate AML report", GenerateAmlReportAsync),
            new("List AML reports", () => ShowListAsync("AML Reports", () => _amlService.ListReportsAsync(), r => $"{r.ReportPeriod} - Alerts: {r.TotalAlerts} - Amount: {r.ReportedAmount:0.00} - Status: {r.Status}"))
        });
    }

    private async Task<bool> SearchAmlAlertAsync()
    {
        ConsoleHelper.PrintHeader("Search AML Alerts");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<AmlAlert> alerts = await _amlService.ListAsync();
        IReadOnlyList<AmlAlert> found = alerts.Where(a => a.Reason.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(found, a => $"{a.Amount:0.00} - {a.Reason} - {a.RiskLevel} - {a.Status} - {a.DetectedDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddAmlAlertAsync()
    {
        ConsoleHelper.PrintHeader("Add AML Alert");
        Guid? customerId = ReadId("Customer id");
        if (customerId is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimal("Amount");
        string reason = MenuHelper.ReadRequiredText("Reason");
        RiskLevel riskLevel = MenuHelper.ReadEnum<RiskLevel>("Risk level");
        AmlAlertStatus status = MenuHelper.ReadEnum<AmlAlertStatus>("Status");
        AmlAlert alert = new()
        {
            CustomerId = customerId.Value,
            AccountId = null,
            Amount = amount,
            Reason = reason,
            RiskLevel = riskLevel,
            Status = status,
            DetectedDate = DateTime.UtcNow,
            ReviewedDate = null
        };
        Result<AmlAlert> result = await _amlService.CreateAsync(alert);
        if (PrintResult(result, "AML alert added.", a => $"Amount: {a.Amount:0.00} - Reason: {a.Reason} - Risk level: {a.RiskLevel} - Status: {a.Status} - Detected: {a.DetectedDate:yyyy-MM-dd}"))
        {
            await LogAuditAsync("AmlAlert", alert.Id, "Created", $"Created AML alert for customer {customerId}.");
        }

        return true;
    }

    private async Task<bool> EditAmlAlertAsync()
    {
        ConsoleHelper.PrintHeader("Edit AML Alert");
        IReadOnlyList<AmlAlert> alerts = await _amlService.ListAsync();
        AmlAlert? selected = MenuHelper.PickPaged(alerts, a => $"{a.Amount:0.00} - {a.Reason} - {a.RiskLevel} - {a.Status} - {a.DetectedDate:yyyy-MM-dd}", "AML alert");
        if (selected is null)
        {
            return true;
        }

        selected.Status = MenuHelper.ReadEnum<AmlAlertStatus>("Status");
        selected.ReviewedDate = DateTime.UtcNow;
        Result<AmlAlert> result = await _amlService.UpdateAsync(selected);
        if (PrintResult(result, "AML alert updated.", a => $"Amount: {a.Amount:0.00} - Reason: {a.Reason} - Risk level: {a.RiskLevel} - Status: {a.Status} - Reviewed: {a.ReviewedDate:yyyy-MM-dd}"))
        {
            await LogAuditAsync("AmlAlert", selected.Id, "Updated", $"Updated AML alert {selected.Id}.");
        }

        return true;
    }

    private async Task<bool> ScanAmlAsync()
    {
        ConsoleHelper.PrintHeader("Scan Transactions for AML");
        int created = await _amlService.ScanAsync();
        System.Console.WriteLine($"New AML alerts created: {created}");
        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> GenerateAmlReportAsync()
    {
        ConsoleHelper.PrintHeader("Generate AML Report");
        string period = MenuHelper.ReadRequiredText("Report period (yyyy-MM)");
        Result<AmlReport> result = await _amlService.GenerateReportAsync(period);
        if (PrintResult(result, "AML report generated."))
        {
            System.Console.WriteLine($"Period: {result.Value!.ReportPeriod}");
            System.Console.WriteLine($"Total alerts: {result.Value.TotalAlerts}");
            System.Console.WriteLine($"Reported amount: {result.Value.ReportedAmount:0.00}");
        }

        return true;
    }

    internal Menu BuildRiskProfilesMenu()
    {
        return new Menu("Risk Profiles", "Main > Security > Risk Profiles", new List<MenuItem>
        {
            new("List risk profiles (paged)", () => ShowListAsync("Risk Profiles", () => _riskProfileService.ListAsync(), p => $"{p.RiskLevel} - Score {p.Score} - Withdraw {p.DailyWithdrawalLimit:0.00} - Transfer {p.DailyTransferLimit:0.00}")),
            new("Search risk profiles", SearchRiskProfileAsync),
            new("Add risk profile", AddRiskProfileAsync),
            new("View risk profile details", () => ViewEntityAsync("View Risk Profile", () => _riskProfileService.ListAsync(), p => $"{p.RiskLevel} - Score {p.Score} - Withdraw {p.DailyWithdrawalLimit:0.00} - Transfer {p.DailyTransferLimit:0.00}", "risk profile", p => { System.Console.WriteLine($"Customer id: {p.CustomerId}"); System.Console.WriteLine($"Risk level: {p.RiskLevel}"); System.Console.WriteLine($"Score: {p.Score}"); System.Console.WriteLine($"Daily withdrawal limit: {p.DailyWithdrawalLimit:0.00}"); System.Console.WriteLine($"Daily transfer limit: {p.DailyTransferLimit:0.00}"); System.Console.WriteLine($"Review date: {p.ReviewDate:yyyy-MM-dd}"); System.Console.WriteLine($"Created date: {p.CreatedAt:yyyy-MM-dd}"); })),
            new("Edit risk profile", EditRiskProfileAsync),
            new("Delete risk profile", () => DeleteEntityAsync("Delete Risk Profile", () => _riskProfileService.ListAsync(), p => $"{p.RiskLevel} - Score {p.Score} - Withdraw {p.DailyWithdrawalLimit:0.00} - Transfer {p.DailyTransferLimit:0.00}", "risk profile", id => _riskProfileService.DeleteAsync(id), "RiskProfile")),
            new("Restore risk profile", () => RestoreEntityAsync("Restore Risk Profile", id => _riskProfileService.RestoreAsync(id), "RiskProfile")),
            new("Assess customer risk", AssessRiskProfileAsync)
        });
    }

    private async Task<bool> SearchRiskProfileAsync()
    {
        ConsoleHelper.PrintHeader("Search Risk Profiles");
        string term = MenuHelper.ReadRequiredText("Search term (customer id)");
        IReadOnlyList<RiskProfile> profiles = await _riskProfileService.ListAsync();
        IReadOnlyList<RiskProfile> found = profiles.Where(p => p.CustomerId.ToString().Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(found, p => $"{p.RiskLevel} - Score {p.Score} - Withdraw {p.DailyWithdrawalLimit:0.00} - Transfer {p.DailyTransferLimit:0.00}", "Search results");
        return true;
    }

    private async Task<bool> AddRiskProfileAsync()
    {
        ConsoleHelper.PrintHeader("Add Risk Profile");
        Guid? customerId = ReadId("Customer id");
        if (customerId is null)
        {
            return true;
        }

        RiskLevel riskLevel = MenuHelper.ReadEnum<RiskLevel>("Risk level");
        decimal withdrawalLimit = MenuHelper.ReadDecimal("Daily withdrawal limit");
        decimal transferLimit = MenuHelper.ReadDecimal("Daily transfer limit");
        int score = MenuHelper.ReadInt("Score (0-100)", 0, 100);
        RiskProfile profile = new()
        {
            CustomerId = customerId.Value,
            RiskLevel = riskLevel,
            DailyWithdrawalLimit = withdrawalLimit,
            DailyTransferLimit = transferLimit,
            Score = score,
            ReviewDate = DateTime.Today
        };
        Result<RiskProfile> result = await _riskProfileService.CreateAsync(profile);
        if (PrintResult(result, "Risk profile added.", p => $"Risk level: {p.RiskLevel} - Score: {p.Score} - Daily withdrawal limit: {p.DailyWithdrawalLimit:0.00} - Daily transfer limit: {p.DailyTransferLimit:0.00}"))
        {
            await LogAuditAsync("RiskProfile", profile.Id, "Created", $"Created risk profile for customer {customerId}.");
        }

        return true;
    }

    private async Task<bool> EditRiskProfileAsync()
    {
        ConsoleHelper.PrintHeader("Edit Risk Profile");
        IReadOnlyList<RiskProfile> profiles = await _riskProfileService.ListAsync();
        RiskProfile? selected = MenuHelper.PickPaged(profiles, p => $"{p.RiskLevel} - Score {p.Score} - Withdraw {p.DailyWithdrawalLimit:0.00} - Transfer {p.DailyTransferLimit:0.00}", "risk profile");
        if (selected is null)
        {
            return true;
        }

        selected.RiskLevel = MenuHelper.ReadEnum<RiskLevel>("Risk level");
        selected.DailyWithdrawalLimit = MenuHelper.ReadDecimalOrDefault("Daily withdrawal limit", selected.DailyWithdrawalLimit);
        selected.DailyTransferLimit = MenuHelper.ReadDecimalOrDefault("Daily transfer limit", selected.DailyTransferLimit);
        Result<RiskProfile> result = await _riskProfileService.UpdateAsync(selected);
        if (PrintResult(result, "Risk profile updated.", p => $"Risk level: {p.RiskLevel} - Score: {p.Score} - Daily withdrawal limit: {p.DailyWithdrawalLimit:0.00} - Daily transfer limit: {p.DailyTransferLimit:0.00}"))
        {
            await LogAuditAsync("RiskProfile", selected.Id, "Updated", $"Updated risk profile for customer {selected.CustomerId}.");
        }

        return true;
    }

    private async Task<bool> AssessRiskProfileAsync()
    {
        ConsoleHelper.PrintHeader("Assess Customer Risk");
        Guid? customerId = ReadId("Customer id");
        if (customerId is null)
        {
            return true;
        }

        Result<RiskProfile> result = await _riskProfileService.AssessAsync(customerId.Value);
        if (PrintResult(result, "Customer risk assessed."))
        {
            System.Console.WriteLine($"Risk level: {result.Value!.RiskLevel}");
            System.Console.WriteLine($"Score: {result.Value.Score}");
            System.Console.WriteLine($"Daily withdrawal limit: {result.Value.DailyWithdrawalLimit:0.00}");
            System.Console.WriteLine($"Daily transfer limit: {result.Value.DailyTransferLimit:0.00}");
        }

        return true;
    }

    internal Menu BuildLoginAlertsMenu()
    {
        return new Menu("Login Alerts", "Main > Security > Login Alerts", new List<MenuItem>
        {
            new("List login alerts (paged)", () => ShowListAsync("Login Alerts", () => _loginAlertService.ListAsync(), a => $"{a.DeviceName} - {a.IpAddress} - Successful: {a.WasSuccessful} - {a.Status} - {a.LoginAt:yyyy-MM-dd HH:mm}")),
            new("Search login alerts", SearchLoginAlertAsync),
            new("Add login alert", AddLoginAlertAsync),
            new("View login alert details", () => ViewEntityAsync("View Login Alert", () => _loginAlertService.ListAsync(), a => $"{a.DeviceName} - {a.IpAddress} - Successful: {a.WasSuccessful} - {a.Status} - {a.LoginAt:yyyy-MM-dd HH:mm}", "login alert", a => { System.Console.WriteLine($"User id: {a.AppUserId}"); System.Console.WriteLine($"Device name: {a.DeviceName}"); System.Console.WriteLine($"Login at: {a.LoginAt:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"IP address: {a.IpAddress}"); System.Console.WriteLine($"Was successful: {a.WasSuccessful}"); System.Console.WriteLine($"Status: {a.Status}"); System.Console.WriteLine($"Created date: {a.CreatedAt:yyyy-MM-dd}"); })),
            new("Edit login alert", EditLoginAlertAsync),
            new("Delete login alert", () => DeleteEntityAsync("Delete Login Alert", () => _loginAlertService.ListAsync(), a => $"{a.DeviceName} - {a.IpAddress} - Successful: {a.WasSuccessful} - {a.Status} - {a.LoginAt:yyyy-MM-dd HH:mm}", "login alert", id => _loginAlertService.DeleteAsync(id), "LoginAlert")),
            new("Restore login alert", () => RestoreEntityAsync("Restore Login Alert", id => _loginAlertService.RestoreAsync(id), "LoginAlert")),
            new("Record login attempt", RecordLoginAlertAsync),
            new("Acknowledge login alert", AcknowledgeLoginAlertAsync)
        });
    }

    private async Task<bool> SearchLoginAlertAsync()
    {
        ConsoleHelper.PrintHeader("Search Login Alerts");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<LoginAlert> alerts = await _loginAlertService.ListAsync();
        IReadOnlyList<LoginAlert> found = alerts.Where(a => a.DeviceName.Contains(term, StringComparison.OrdinalIgnoreCase) || a.IpAddress.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(found, a => $"{a.DeviceName} - {a.IpAddress} - Successful: {a.WasSuccessful} - {a.Status} - {a.LoginAt:yyyy-MM-dd HH:mm}", "Search results");
        return true;
    }

    private async Task<bool> AddLoginAlertAsync()
    {
        ConsoleHelper.PrintHeader("Add Login Alert");
        Guid? userId = ReadId("User id");
        if (userId is null)
        {
            return true;
        }

        string deviceName = MenuHelper.ReadRequiredText("Device name");
        string ipAddress = MenuHelper.ReadRequiredText("IP address");
        bool wasSuccessful = MenuHelper.ReadInt("Was successful (1 = yes, 0 = no)", 0, 1) == 1;
        LoginAlertStatus status = MenuHelper.ReadEnum<LoginAlertStatus>("Status");
        LoginAlert alert = new()
        {
            AppUserId = userId.Value,
            DeviceName = deviceName,
            LoginAt = DateTime.UtcNow,
            IpAddress = ipAddress,
            WasSuccessful = wasSuccessful,
            Status = status
        };
        Result<LoginAlert> result = await _loginAlertService.CreateAsync(alert);
        if (PrintResult(result, "Login alert added.", a => $"Device: {a.DeviceName} - IP: {a.IpAddress} - Successful: {a.WasSuccessful} - Status: {a.Status} - Login at: {a.LoginAt:yyyy-MM-dd HH:mm}"))
        {
            await LogAuditAsync("LoginAlert", alert.Id, "Created", $"Created login alert for device {deviceName}.");
        }

        return true;
    }

    private async Task<bool> EditLoginAlertAsync()
    {
        ConsoleHelper.PrintHeader("Edit Login Alert");
        IReadOnlyList<LoginAlert> alerts = await _loginAlertService.ListAsync();
        LoginAlert? selected = MenuHelper.PickPaged(alerts, a => $"{a.DeviceName} - {a.IpAddress} - Successful: {a.WasSuccessful} - {a.Status} - {a.LoginAt:yyyy-MM-dd HH:mm}", "login alert");
        if (selected is null)
        {
            return true;
        }

        selected.Status = MenuHelper.ReadEnum<LoginAlertStatus>("Status");
        Result<LoginAlert> result = await _loginAlertService.UpdateAsync(selected);
        if (PrintResult(result, "Login alert updated.", a => $"Device: {a.DeviceName} - IP: {a.IpAddress} - Successful: {a.WasSuccessful} - Status: {a.Status} - Login at: {a.LoginAt:yyyy-MM-dd HH:mm}"))
        {
            await LogAuditAsync("LoginAlert", selected.Id, "Updated", $"Updated login alert {selected.Id}.");
        }

        return true;
    }

    private async Task<bool> RecordLoginAlertAsync()
    {
        ConsoleHelper.PrintHeader("Record Login Attempt");
        Guid? userId = ReadId("User id");
        if (userId is null)
        {
            return true;
        }

        string deviceName = MenuHelper.ReadRequiredText("Device name");
        string ipAddress = MenuHelper.ReadRequiredText("IP address");
        bool wasSuccessful = MenuHelper.ReadInt("Was successful (1 = yes, 0 = no)", 0, 1) == 1;
        Result<LoginAlert> result = await _loginAlertService.RecordAsync(userId.Value, deviceName, ipAddress, wasSuccessful);
        PrintResult(result, "Login attempt recorded.", a => $"Device: {a.DeviceName} - IP: {a.IpAddress} - Successful: {a.WasSuccessful} - Status: {a.Status} - Login at: {a.LoginAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> AcknowledgeLoginAlertAsync()
    {
        ConsoleHelper.PrintHeader("Acknowledge Login Alert");
        IReadOnlyList<LoginAlert> alerts = await _loginAlertService.ListAsync();
        LoginAlert? selected = MenuHelper.PickPaged(alerts, a => $"{a.DeviceName} - {a.IpAddress} - Successful: {a.WasSuccessful} - {a.Status} - {a.LoginAt:yyyy-MM-dd HH:mm}", "login alert");
        if (selected is null)
        {
            return true;
        }

        Result result = await _loginAlertService.AcknowledgeAsync(selected.Id);
        PrintResult(result, "Login alert acknowledged.", $"Device: {selected.DeviceName} - IP: {selected.IpAddress} - Successful: {selected.WasSuccessful} - Login at: {selected.LoginAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    internal Menu BuildPermissionsMenu()
    {
        return new Menu("Permissions", "Main > Security > Permissions", new List<MenuItem>
        {
            new("List permissions (paged)", () => ShowListAsync("Permissions", () => _permissionService.ListAsync(), p => $"{p.PermissionCode} - {p.Name} - Section {p.SectionKey}")),
            new("Search permissions", SearchPermissionAsync),
            new("Add permission", AddPermissionAsync),
            new("View permission details", () => ViewEntityAsync("View Permission", () => _permissionService.ListAsync(), p => $"{p.PermissionCode} - {p.Name} - Section {p.SectionKey}", "permission", p => { System.Console.WriteLine($"Permission code: {p.PermissionCode}"); System.Console.WriteLine($"Name: {p.Name}"); System.Console.WriteLine($"Section key: {p.SectionKey}"); System.Console.WriteLine($"Description: {p.Description}"); System.Console.WriteLine($"Created date: {p.CreatedAt:yyyy-MM-dd}"); })),
            new("Delete permission", () => DeleteEntityAsync("Delete Permission", () => _permissionService.ListAsync(), p => $"{p.PermissionCode} - {p.Name} - Section {p.SectionKey}", "permission", id => _permissionService.DeleteAsync(id), "Permission")),
            new("Restore permission", () => RestoreEntityAsync("Restore Permission", id => _permissionService.RestoreAsync(id), "Permission")),
            new("Check permission grant", CheckPermissionGrantAsync),
            new("Grant permission to role", GrantPermissionAsync),
            new("Revoke permission from role", RevokePermissionAsync),
            new("List permissions by role", ListPermissionsByRoleAsync)
        });
    }

    private async Task<bool> SearchPermissionAsync()
    {
        ConsoleHelper.PrintHeader("Search Permissions");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<Permission> permissions = await _permissionService.ListAsync();
        IReadOnlyList<Permission> found = permissions.Where(p => p.PermissionCode.Contains(term, StringComparison.OrdinalIgnoreCase) || p.Name.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        MenuHelper.BrowsePaged(found, p => $"{p.PermissionCode} - {p.Name} - Section {p.SectionKey}", "Search results");
        return true;
    }

    private async Task<bool> AddPermissionAsync()
    {
        ConsoleHelper.PrintHeader("Add Permission");
        string permissionCode = MenuHelper.ReadRequiredText("Permission code");
        string name = MenuHelper.ReadRequiredText("Name");
        string sectionKey = MenuHelper.ReadRequiredText("Section key");
        string? description = MenuHelper.ReadOptionalText("Description");
        Permission permission = new()
        {
            PermissionCode = permissionCode,
            Name = name,
            SectionKey = sectionKey,
            Description = description
        };
        Result<Permission> result = await _permissionService.CreateAsync(permission);
        if (PrintResult(result, "Permission added.", p => $"Permission: {p.PermissionCode} - {p.Name} - Section: {p.SectionKey}"))
        {
            await LogAuditAsync("Permission", permission.Id, "Created", $"Created permission {permissionCode}.");
        }

        return true;
    }

    private async Task<bool> CheckPermissionGrantAsync()
    {
        ConsoleHelper.PrintHeader("Check Permission Grant");
        UserRole role = MenuHelper.ReadEnum<UserRole>("Role");
        string permissionCode = MenuHelper.ReadRequiredText("Permission code");
        bool granted = await _permissionService.IsGrantedAsync(role, permissionCode);
        System.Console.WriteLine(granted ? "Permission is granted." : "Permission is not granted.");
        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> GrantPermissionAsync()
    {
        ConsoleHelper.PrintHeader("Grant Permission to Role");
        UserRole role = MenuHelper.ReadEnum<UserRole>("Role");
        Guid? permissionId = ReadId("Permission id");
        if (permissionId is null)
        {
            return true;
        }

        IReadOnlyList<Permission> permissions = await _permissionService.ListAsync();
        Permission? permission = permissions.FirstOrDefault(p => p.Id == permissionId.Value);
        Result<RolePermission> result = await _permissionService.GrantAsync(role, permissionId.Value);
        PrintResult(result, "Permission granted.", _ => $"Role: {role} - Permission: {permission?.PermissionCode ?? "-"} - {permission?.Name ?? "-"}");
        return true;
    }

    private async Task<bool> RevokePermissionAsync()
    {
        ConsoleHelper.PrintHeader("Revoke Permission from Role");
        UserRole role = MenuHelper.ReadEnum<UserRole>("Role");
        Guid? permissionId = ReadId("Permission id");
        if (permissionId is null)
        {
            return true;
        }

        IReadOnlyList<Permission> permissions = await _permissionService.ListAsync();
        Permission? permission = permissions.FirstOrDefault(p => p.Id == permissionId.Value);
        Result<RolePermission> result = await _permissionService.RevokeAsync(role, permissionId.Value);
        PrintResult(result, "Permission revoked.", _ => $"Role: {role} - Permission: {permission?.PermissionCode ?? "-"} - {permission?.Name ?? "-"}");
        return true;
    }

    private async Task<bool> ListPermissionsByRoleAsync()
    {
        ConsoleHelper.PrintHeader("Permissions by Role");
        UserRole role = MenuHelper.ReadEnum<UserRole>("Role");
        IReadOnlyList<RolePermission> grants = await _permissionService.ListByRoleAsync(role);
        IReadOnlyList<Permission> allPermissions = await _permissionService.ListAsync();
        IReadOnlyList<Permission> permissions = grants.Where(g => g.IsGranted).Select(g => allPermissions.FirstOrDefault(p => p.Id == g.PermissionId)).Where(p => p is not null).Cast<Permission>().ToList();
        MenuHelper.BrowsePaged(permissions, p => $"{p.PermissionCode} - {p.Name} - Section {p.SectionKey}", "Permissions");
        return true;
    }

    internal Menu BuildApprovalsMenu()
    {
        return new Menu("Approval Requests", "Main > Security > Approval Requests", new List<MenuItem>
        {
            new("List approval workflows", () => ShowListAsync("Approval Workflows", () => _approvalService.ListWorkflowsAsync(), w => $"{w.WorkflowCode} - {w.Name} - {w.OperationType} - Approvals: {w.RequiredApprovals} - Active: {w.IsActive}")),
            new("Add approval workflow", AddApprovalWorkflowAsync),
            new("List approval requests (paged)", () => ShowListAsync("Approval Requests", () => _approvalService.ListRequestsAsync(), r => $"{r.RequestedBy} - {r.OperationType} - {r.EntityName} - Status: {r.Status} - Amount: {r.Amount:0.00}")),
            new("List pending approval requests", () => ShowListAsync("Pending Approval Requests", () => _approvalService.ListPendingRequestsAsync(), r => $"{r.RequestedBy} - {r.OperationType} - {r.EntityName} - Amount: {r.Amount:0.00}")),
            new("View approval request details", ViewApprovalRequestAsync),
            new("Submit approval request", SubmitApprovalRequestAsync),
            new("Approve request", () => DecideApprovalRequestAsync(true)),
            new("Reject request", () => DecideApprovalRequestAsync(false))
        });
    }

    private async Task<bool> AddApprovalWorkflowAsync()
    {
        ConsoleHelper.PrintHeader("Add Approval Workflow");
        string workflowCode = MenuHelper.ReadRequiredText("Workflow code");
        string name = MenuHelper.ReadRequiredText("Name");
        string operationType = MenuHelper.ReadRequiredText("Operation type");
        int requiredApprovals = MenuHelper.ReadInt("Required approvals", 1, 10);
        bool isActive = MenuHelper.ReadInt("Is active (1 = yes, 0 = no)", 0, 1) == 1;
        ApprovalWorkflow workflow = new()
        {
            WorkflowCode = workflowCode,
            Name = name,
            OperationType = operationType,
            RequiredApprovals = requiredApprovals,
            IsActive = isActive
        };
        Result<ApprovalWorkflow> result = await _approvalService.CreateWorkflowAsync(workflow);
        if (PrintResult(result, "Approval workflow added.", w => $"Workflow: {w.WorkflowCode} - {w.Name} - Operation: {w.OperationType} - Required approvals: {w.RequiredApprovals} - Active: {w.IsActive}"))
        {
            await LogAuditAsync("ApprovalWorkflow", workflow.Id, "Created", $"Created approval workflow {workflowCode}.");
        }

        return true;
    }

    private async Task<bool> ViewApprovalRequestAsync()
    {
        ConsoleHelper.PrintHeader("View Approval Request");
        Guid? requestId = ReadId("Request id");
        if (requestId is null)
        {
            return true;
        }

        Result<ApprovalRequest> result = await _approvalService.GetRequestAsync(requestId.Value);
        if (result.IsFailure || result.Value is null)
        {
            ConsoleHelper.PrintError(result.Error ?? "Approval request not found.");
            return true;
        }

        ApprovalRequest request = result.Value;
        System.Console.WriteLine($"Requested by: {request.RequestedBy}");
        System.Console.WriteLine($"Operation type: {request.OperationType}");
        System.Console.WriteLine($"Entity name: {request.EntityName}");
        System.Console.WriteLine($"Entity id: {request.EntityId}");
        System.Console.WriteLine($"Amount: {request.Amount:0.00}");
        System.Console.WriteLine($"Status: {request.Status}");
        System.Console.WriteLine($"Approvals count: {request.ApprovalsCount}");
        System.Console.WriteLine($"Requested date: {request.RequestedDate:yyyy-MM-dd}");
        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> SubmitApprovalRequestAsync()
    {
        ConsoleHelper.PrintHeader("Submit Approval Request");
        Guid? workflowId = ReadId("Workflow id");
        if (workflowId is null)
        {
            return true;
        }

        string operationType = MenuHelper.ReadRequiredText("Operation type");
        string entityName = MenuHelper.ReadRequiredText("Entity name");
        Guid? entityId = ReadId("Entity id");
        if (entityId is null)
        {
            return true;
        }

        decimal amount = MenuHelper.ReadDecimalOrDefault("Amount", 0m);
        ApprovalRequest request = new()
        {
            WorkflowId = workflowId.Value,
            RequestedBy = CurrentUser.FullName,
            OperationType = operationType,
            EntityName = entityName,
            EntityId = entityId.Value,
            Amount = amount == 0m ? null : amount,
            ApprovalsCount = 0,
            RequestedDate = DateTime.UtcNow,
            DecidedDate = null
        };
        Result<ApprovalRequest> result = await _approvalService.SubmitRequestAsync(request);
        if (PrintResult(result, "Approval request submitted.", r => $"Operation: {r.OperationType} - Entity: {r.EntityName} - Requested by: {r.RequestedBy} - Amount: {r.Amount:0.00} - Status: {r.Status}"))
        {
            await LogAuditAsync("ApprovalRequest", request.Id, "Created", $"Submitted approval request for {entityName}.");
        }

        return true;
    }

    private async Task<bool> DecideApprovalRequestAsync(bool approve)
    {
        ConsoleHelper.PrintHeader(approve ? "Approve Request" : "Reject Request");
        Guid? requestId = ReadId("Request id");
        if (requestId is null)
        {
            return true;
        }

        Result<ApprovalRequest> result = approve ? await _approvalService.ApproveRequestAsync(requestId.Value, CurrentUser.FullName) : await _approvalService.RejectRequestAsync(requestId.Value, CurrentUser.FullName);
        int? requiredApprovals = null;
        if (result.IsSuccess && result.Value is not null)
        {
            Guid workflowId = result.Value.WorkflowId;
            IReadOnlyList<ApprovalWorkflow> workflows = await _approvalService.ListWorkflowsAsync();
            requiredApprovals = workflows.FirstOrDefault(w => w.Id == workflowId)?.RequiredApprovals;
        }
        PrintResult(result, approve ? "Request approved." : "Request rejected.", r => $"Operation: {r.OperationType} - Entity: {r.EntityName} - Amount: {r.Amount:0.00} - Approvals: {r.ApprovalsCount} of {(requiredApprovals.HasValue ? requiredApprovals.Value.ToString() : "-")} - Status: {r.Status}");
        return true;
    }
}
