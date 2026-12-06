using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Domain.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class RegulatoryReportService : IRegulatoryReportService
{
    private readonly IRepository<RegulatoryReport> _reports;
    private readonly IRepository<Transaction> _transactions;

    public RegulatoryReportService(IRepository<RegulatoryReport> reports, IRepository<Transaction> transactions)
    {
        _reports = reports;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<RegulatoryReport>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<RegulatoryReport> reports = await _reports.GetAllAsync(cancellationToken);
        return reports.OrderByDescending(r => r.CreatedAt).ToList();
    }

    public async Task<Result<RegulatoryReport>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        RegulatoryReport? report = await _reports.GetByIdAsync(id, cancellationToken);
        if (report is null)
        {
            return Result<RegulatoryReport>.Failure("Regulatory report not found.");
        }

        return Result<RegulatoryReport>.Success(report);
    }

    public async Task<Result<RegulatoryReport>> CreateAsync(RegulatoryReport report, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(report.ReportCode))
        {
            return Result<RegulatoryReport>.Failure("Report code is required.");
        }

        if (string.IsNullOrWhiteSpace(report.ReportName))
        {
            return Result<RegulatoryReport>.Failure("Report name is required.");
        }

        IReadOnlyList<RegulatoryReport> duplicates = await _reports.FindAsync(
            r => r.ReportCode.Equals(report.ReportCode, StringComparison.OrdinalIgnoreCase), cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<RegulatoryReport>.Failure("A regulatory report with this code already exists.");
        }

        if (report.GeneratedDate == default)
        {
            report.GeneratedDate = DateTime.UtcNow;
        }

        await _reports.AddAsync(report, cancellationToken);
        return Result<RegulatoryReport>.Success(report);
    }

    public async Task<Result<RegulatoryReport>> GenerateAsync(string reportCode, string period, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(reportCode))
        {
            return Result<RegulatoryReport>.Failure("Report code is required.");
        }

        if (string.IsNullOrWhiteSpace(period))
        {
            return Result<RegulatoryReport>.Failure("Period is required.");
        }

        IReadOnlyList<RegulatoryReport> duplicates = await _reports.FindAsync(
            r => r.ReportCode.Equals(reportCode, StringComparison.OrdinalIgnoreCase), cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<RegulatoryReport>.Failure("A regulatory report with this code already exists.");
        }

        int year = 0;
        int month = 0;
        bool parsed = period.Length == 7
            && int.TryParse(period.AsSpan(0, 4), out year)
            && int.TryParse(period.AsSpan(5, 2), out month)
            && month >= 1 && month <= 12;
        IReadOnlyList<Transaction> transactions = parsed
            ? await _transactions.FindAsync(t => t.TransactionDate.Year == year && t.TransactionDate.Month == month, cancellationToken)
            : await _transactions.GetAllAsync(cancellationToken);
        RegulatoryReport report = new()
        {
            ReportCode = reportCode,
            ReportName = ReportNameForCode(reportCode),
            Period = period,
            TotalAmount = transactions.Sum(t => t.Amount.Amount),
            RecordCount = transactions.Count,
            GeneratedDate = DateTime.UtcNow,
            Status = RegulatoryReportStatus.Draft
        };
        await _reports.AddAsync(report, cancellationToken);
        return Result<RegulatoryReport>.Success(report);
    }

    public async Task<Result<RegulatoryReport>> SubmitAsync(Guid id, CancellationToken cancellationToken = default)
    {
        RegulatoryReport? report = await _reports.GetByIdAsync(id, cancellationToken);
        if (report is null)
        {
            return Result<RegulatoryReport>.Failure("Regulatory report not found.");
        }

        if (report.Status != RegulatoryReportStatus.Draft)
        {
            return Result<RegulatoryReport>.Failure("Only a draft regulatory report can be submitted.");
        }

        report.Status = RegulatoryReportStatus.Submitted;
        await _reports.UpdateAsync(report, cancellationToken);
        return Result<RegulatoryReport>.Success(report);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        RegulatoryReport? report = await _reports.GetByIdAsync(id, cancellationToken);
        if (report is null)
        {
            return Result.Failure("Regulatory report not found.");
        }

        await _reports.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _reports.RestoreAsync(id, cancellationToken);
        return Result.Success();
    }

    private static string ReportNameForCode(string reportCode)
    {
        return reportCode switch
        {
            "CBE-AML-01" => "Anti-Money Laundering Report",
            "CBE-LIQ-02" => "Liquidity Report",
            "CBE-CAP-03" => "Capital Adequacy Report",
            "CBE-DEF-04" => "Defaulted Loans Report",
            "CBE-FIN-05" => "Financial Position Report",
            "CBE-KYC-06" => "KYC Compliance Report",
            _ => reportCode + " Report"
        };
    }
}
