using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class CustomersMenu : SectionMenuBase
{
    private readonly IEmployeeService _employeeService;
    private readonly ICustomerService _customerService;
    private readonly IDocumentService _documentService;
    private readonly IComplaintService _complaintService;
    private readonly IServiceRequestService _serviceRequestService;
    private readonly ICreditScoreService _creditScoreService;
    private readonly IKYCService _kycService;
    private readonly ISegmentService _segmentService;
    private readonly ICustomerNoteService _customerNoteService;

    public CustomersMenu(IAuditService auditService,
        IEmployeeService employeeService,
        ICustomerService customerService,
        IDocumentService documentService,
        IComplaintService complaintService,
        IServiceRequestService serviceRequestService,
        ICreditScoreService creditScoreService,
        IKYCService kycService,
        ISegmentService segmentService,
        ICustomerNoteService customerNoteService) : base(auditService)
    {
        _employeeService = employeeService;
        _customerService = customerService;
        _documentService = documentService;
        _complaintService = complaintService;
        _serviceRequestService = serviceRequestService;
        _creditScoreService = creditScoreService;
        _kycService = kycService;
        _segmentService = segmentService;
        _customerNoteService = customerNoteService;
    }

    internal Menu BuildCustomersMenu()
    {
        return new Menu("Customers", "Main > Customers", new List<MenuItem>
        {
            new("List customers (paged)", () => ShowListAsync("Customers", () => _customerService.ListAsync(), c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}")),
            new("Search customer", SearchCustomerAsync),
            new("Add customer", AddCustomerAsync),
            new("View customer details", () => ViewEntityAsync("View Customer", () => _customerService.ListAsync(), c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer", PrintCustomerDetails)),
            new("Edit customer", EditCustomerAsync),
            new("Verify customer KYC", VerifyCustomerKycAsync),
            new("Reject customer KYC", RejectCustomerKycAsync),
            new("Delete customer", () => DeleteEntityAsync("Delete Customer", () => _customerService.ListAsync(), c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer", id => _customerService.DeleteAsync(id), "Customer")),
            new("Restore customer", () => RestoreEntityAsync("Restore Customer", id => _customerService.RestoreAsync(id), "Customer")),
            new("Customer documents", () => RunSubmenuAsync(BuildDocumentsMenu())),
            new("Customer complaints", () => RunSubmenuAsync(BuildComplaintsMenu())),
            new("Service requests", () => RunSubmenuAsync(BuildServiceRequestsMenu())),
            new("Credit scores", () => RunSubmenuAsync(BuildCreditScoresMenu())),
            new("KYC reviews", () => RunSubmenuAsync(BuildKYCReviewsMenu())),
            new("Customer segments", () => RunSubmenuAsync(BuildSegmentsMenu())),
            new("Customer notes", () => RunSubmenuAsync(BuildCustomerNotesMenu())),
        });
    }

    private static void PrintCustomerDetails(Customer customer)
    {
        System.Console.WriteLine($"Name: {customer.FullName}");
        System.Console.WriteLine($"Type: {customer.CustomerType}");
        System.Console.WriteLine($"National id: {customer.NationalId}");
        System.Console.WriteLine($"Mobile: {customer.Mobile}");
        System.Console.WriteLine($"Email: {customer.Email ?? "-"}");
        System.Console.WriteLine($"Address: {customer.Address}");
        System.Console.WriteLine($"Date of birth: {customer.DateOfBirth:yyyy-MM-dd}");
        System.Console.WriteLine($"KYC status: {customer.KYCStatus}");
        System.Console.WriteLine($"Active: {customer.IsActive}");
    }

    private async Task<bool> SearchCustomerAsync()
    {
        ConsoleHelper.PrintHeader("Search Customer");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<Customer> customers = await _customerService.SearchAsync(term);
        MenuHelper.BrowsePaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "Search results");
        return true;
    }

    private async Task<bool> AddCustomerAsync()
    {
        ConsoleHelper.PrintHeader("Add Customer");
        CustomerType customerType = MenuHelper.ReadEnum<CustomerType>("Customer type");
        string fullName = MenuHelper.ReadRequiredText("Full name");
        string nationalId = MenuHelper.ReadRequiredText("National id");
        string mobile = MenuHelper.ReadRequiredText("Mobile");
        string? email = MenuHelper.ReadOptionalText("Email");
        string address = MenuHelper.ReadRequiredText("Address");
        DateTime? dateOfBirth = MenuHelper.ReadOptionalDate("Date of birth");

        Customer customer = new()
        {
            CustomerType = customerType,
            FullName = fullName,
            NationalId = nationalId,
            Mobile = mobile,
            Email = email,
            Address = address,
            DateOfBirth = dateOfBirth,
            KYCStatus = KYCStatus.Pending,
            IsActive = true
        };
        Result<Customer> result = await _customerService.CreateAsync(customer);
        if (PrintResult(result, "Customer added.", c => $"Name: {c.FullName} - National id: {c.NationalId} - Mobile: {c.Mobile} - Type: {c.CustomerType} - KYC: {c.KYCStatus}"))
        {
            await LogAuditAsync("Customer", result.Value!.Id, "Created", $"Created customer {result.Value.FullName}.");
        }

        return true;
    }

    private async Task<bool> EditCustomerAsync()
    {
        ConsoleHelper.PrintHeader("Edit Customer");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (selected is null)
        {
            return true;
        }

        string? fullName = MenuHelper.ReadOptionalText($"Full name [{selected.FullName}]");
        if (!string.IsNullOrWhiteSpace(fullName))
        {
            selected.FullName = fullName;
        }

        string? mobile = MenuHelper.ReadOptionalText($"Mobile [{selected.Mobile}]");
        if (!string.IsNullOrWhiteSpace(mobile))
        {
            selected.Mobile = mobile;
        }

        string? email = MenuHelper.ReadOptionalText($"Email [{selected.Email ?? string.Empty}]");
        if (email is not null)
        {
            selected.Email = email;
        }

        string? address = MenuHelper.ReadOptionalText($"Address [{selected.Address}]");
        if (!string.IsNullOrWhiteSpace(address))
        {
            selected.Address = address;
        }

        Result<Customer> result = await _customerService.UpdateAsync(selected);
        if (PrintResult(result, "Customer updated.", c => $"Name: {c.FullName} - National id: {c.NationalId} - Mobile: {c.Mobile} - KYC: {c.KYCStatus}"))
        {
            await LogAuditAsync("Customer", selected.Id, "Updated", $"Updated customer {selected.FullName}.");
        }

        return true;
    }

    private async Task<bool> VerifyCustomerKycAsync()
    {
        ConsoleHelper.PrintHeader("Verify Customer KYC");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (selected is null)
        {
            return true;
        }

        Result<Customer> result = await _customerService.VerifyKycAsync(selected.Id);
        PrintResult(result, "Customer KYC verified.", c => $"Name: {c.FullName} - National id: {c.NationalId} - KYC status: {c.KYCStatus}");
        return true;
    }

    private async Task<bool> RejectCustomerKycAsync()
    {
        ConsoleHelper.PrintHeader("Reject Customer KYC");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (selected is null)
        {
            return true;
        }

        Result<Customer> result = await _customerService.RejectKycAsync(selected.Id);
        PrintResult(result, "Customer KYC rejected.", c => $"Name: {c.FullName} - National id: {c.NationalId} - KYC status: {c.KYCStatus}");
        return true;
    }

    internal Menu BuildDocumentsMenu()
    {
        return new Menu("Customer Documents", "Main > Customers > Documents", new List<MenuItem>
        {
            new("List documents (paged)", () => ShowListAsync("Customer Documents", () => _documentService.ListAsync(), d => $"{d.DocumentType} - {d.Status} - {d.FilePath}")),
            new("List documents by customer", ListDocumentsByCustomerAsync),
            new("Add document", AddDocumentAsync),
            new("View document details", () => ViewEntityAsync("View Document", () => _documentService.ListAsync(), d => $"{d.DocumentType} - {d.Status} - {d.FilePath}", "document", d => { System.Console.WriteLine($"Type: {d.DocumentType}"); System.Console.WriteLine($"Status: {d.Status}"); System.Console.WriteLine($"File path: {d.FilePath}"); System.Console.WriteLine($"Verified at: {d.VerifiedAt:yyyy-MM-dd HH:mm}"); })),
            new("Verify document", ChangeDocumentStatusAsync),
            new("Delete document", () => DeleteEntityAsync("Delete Document", () => _documentService.ListAsync(), d => $"{d.DocumentType} - {d.Status} - {d.FilePath}", "document", id => _documentService.DeleteAsync(id), "CustomerDocument")),
            new("Restore document", () => RestoreEntityAsync("Restore Document", id => _documentService.RestoreAsync(id), "CustomerDocument"))
        });
    }

    private async Task<bool> ListDocumentsByCustomerAsync()
    {
        ConsoleHelper.PrintHeader("Documents by Customer");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (selected is null)
        {
            return true;
        }

        IReadOnlyList<CustomerDocument> documents = await _documentService.ListByCustomerAsync(selected.Id);
        MenuHelper.BrowsePaged(documents, d => $"{d.DocumentType} - {d.Status} - {d.FilePath}", "Customer documents");
        return true;
    }

    private async Task<bool> AddDocumentAsync()
    {
        ConsoleHelper.PrintHeader("Add Document");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (selected is null)
        {
            return true;
        }

        DocumentType documentType = MenuHelper.ReadEnum<DocumentType>("Document type");
        string filePath = MenuHelper.ReadRequiredText("File path");
        CustomerDocument document = new()
        {
            CustomerId = selected.Id,
            DocumentType = documentType,
            FilePath = filePath,
            Status = DocumentStatus.Pending
        };
        Result<CustomerDocument> result = await _documentService.CreateAsync(document);
        PrintResult(result, "Document added.", d => $"Customer: {selected.FullName} - Type: {d.DocumentType} - Status: {d.Status} - File path: {d.FilePath}");
        return true;
    }

    private async Task<bool> ChangeDocumentStatusAsync()
    {
        ConsoleHelper.PrintHeader("Verify / Reject Document");
        IReadOnlyList<CustomerDocument> documents = await _documentService.ListAsync();
        CustomerDocument? selected = MenuHelper.PickPaged(documents, d => $"{d.DocumentType} - {d.Status} - {d.FilePath}", "document");
        if (selected is null)
        {
            return true;
        }

        int choice = MenuHelper.ReadInt("Action (1=Verify, 2=Reject)", 1, 2);
        Result<CustomerDocument> result = choice == 1
            ? await _documentService.VerifyAsync(selected.Id)
            : await _documentService.RejectAsync(selected.Id);
        PrintResult(result, choice == 1 ? "Document verified." : "Document rejected.", d => $"Type: {d.DocumentType} - Status: {d.Status} - File path: {d.FilePath}");
        return true;
    }

    internal Menu BuildComplaintsMenu()
    {
        return new Menu("Customer Complaints", "Main > Customers > Complaints", new List<MenuItem>
        {
            new("List complaints (paged)", () => ShowListAsync("Customer Complaints", () => _complaintService.ListAsync(), c => $"{c.Subject} - {c.Status}")),
            new("Add complaint", AddComplaintAsync),
            new("View complaint details", () => ViewEntityAsync("View Complaint", () => _complaintService.ListAsync(), c => $"{c.Subject} - {c.Status}", "complaint", c => { System.Console.WriteLine($"Subject: {c.Subject}"); System.Console.WriteLine($"Description: {c.Description}"); System.Console.WriteLine($"Status: {c.Status}"); System.Console.WriteLine($"Resolved at: {c.ResolvedAt:yyyy-MM-dd HH:mm}"); })),
            new("Edit complaint", EditComplaintAsync),
            new("Investigate complaint", ChangeComplaintStatusAsync),
            new("Delete complaint", () => DeleteEntityAsync("Delete Complaint", () => _complaintService.ListAsync(), c => $"{c.Subject} - {c.Status}", "complaint", id => _complaintService.DeleteAsync(id), "CustomerComplaint")),
            new("Restore complaint", () => RestoreEntityAsync("Restore Complaint", id => _complaintService.RestoreAsync(id), "CustomerComplaint"))
        });
    }

    private async Task<bool> AddComplaintAsync()
    {
        ConsoleHelper.PrintHeader("Add Complaint");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (selected is null)
        {
            return true;
        }

        string subject = MenuHelper.ReadRequiredText("Subject");
        string description = MenuHelper.ReadRequiredText("Description");
        CustomerComplaint complaint = new()
        {
            CustomerId = selected.Id,
            Subject = subject,
            Description = description,
            Status = ComplaintStatus.Open
        };
        Result<CustomerComplaint> result = await _complaintService.CreateAsync(complaint);
        PrintResult(result, "Complaint added.", c => $"Customer: {selected.FullName} - Subject: {c.Subject} - Status: {c.Status}");
        return true;
    }

    private async Task<bool> EditComplaintAsync()
    {
        ConsoleHelper.PrintHeader("Edit Complaint");
        IReadOnlyList<CustomerComplaint> complaints = await _complaintService.ListAsync();
        CustomerComplaint? selected = MenuHelper.PickPaged(complaints, c => $"{c.Subject} - {c.Status}", "complaint");
        if (selected is null)
        {
            return true;
        }

        string? subject = MenuHelper.ReadOptionalText($"Subject [{selected.Subject}]");
        if (!string.IsNullOrWhiteSpace(subject))
        {
            selected.Subject = subject;
        }

        string? description = MenuHelper.ReadOptionalText($"Description [{selected.Description}]");
        if (!string.IsNullOrWhiteSpace(description))
        {
            selected.Description = description;
        }

        Result<CustomerComplaint> result = await _complaintService.UpdateAsync(selected);
        PrintResult(result, "Complaint updated.", c => $"Subject: {c.Subject} - Status: {c.Status}");
        return true;
    }

    private async Task<bool> ChangeComplaintStatusAsync()
    {
        ConsoleHelper.PrintHeader("Change Complaint Status");
        IReadOnlyList<CustomerComplaint> complaints = await _complaintService.ListAsync();
        CustomerComplaint? selected = MenuHelper.PickPaged(complaints, c => $"{c.Subject} - {c.Status}", "complaint");
        if (selected is null)
        {
            return true;
        }

        int choice = MenuHelper.ReadInt("Action (1=Investigate, 2=Resolve, 3=Close)", 1, 3);
        Result<CustomerComplaint> result = choice switch
        {
            1 => await _complaintService.InvestigateAsync(selected.Id),
            2 => await _complaintService.ResolveAsync(selected.Id),
            _ => await _complaintService.CloseAsync(selected.Id)
        };
        string successMessage = choice switch
        {
            1 => "Complaint investigated.",
            2 => "Complaint resolved.",
            _ => "Complaint closed."
        };
        PrintResult(result, successMessage, c => $"Subject: {c.Subject} - Status: {c.Status}");
        return true;
    }

    internal Menu BuildServiceRequestsMenu()
    {
        return new Menu("Service Requests", "Main > Customers > Service Requests", new List<MenuItem>
        {
            new("List service requests (paged)", () => ShowListAsync("Service Requests", () => _serviceRequestService.ListAsync(), r => $"{r.RequestType} - {r.Status} - {r.RequestDate:yyyy-MM-dd}")),
            new("Add service request", AddServiceRequestAsync),
            new("View service request details", () => ViewEntityAsync("View Service Request", () => _serviceRequestService.ListAsync(), r => $"{r.RequestType} - {r.Status} - {r.RequestDate:yyyy-MM-dd}", "service request", r => { System.Console.WriteLine($"Type: {r.RequestType}"); System.Console.WriteLine($"Status: {r.Status}"); System.Console.WriteLine($"Request date: {r.RequestDate:yyyy-MM-dd}"); })),
            new("Approve service request", () => ChangeServiceRequestStatusAsync(1)),
            new("Reject service request", () => ChangeServiceRequestStatusAsync(2)),
            new("Complete service request", () => ChangeServiceRequestStatusAsync(3)),
            new("Delete service request", () => DeleteEntityAsync("Delete Service Request", () => _serviceRequestService.ListAsync(), r => $"{r.RequestType} - {r.Status} - {r.RequestDate:yyyy-MM-dd}", "service request", id => _serviceRequestService.DeleteAsync(id), "ServiceRequest")),
            new("Restore service request", () => RestoreEntityAsync("Restore Service Request", id => _serviceRequestService.RestoreAsync(id), "ServiceRequest"))
        });
    }

    private async Task<bool> AddServiceRequestAsync()
    {
        ConsoleHelper.PrintHeader("Add Service Request");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (selected is null)
        {
            return true;
        }

        ServiceRequestType requestType = MenuHelper.ReadEnum<ServiceRequestType>("Request type");
        ServiceRequest request = new()
        {
            CustomerId = selected.Id,
            RequestType = requestType,
            Status = ServiceRequestStatus.Pending,
            RequestDate = DateTime.Today
        };
        Result<ServiceRequest> result = await _serviceRequestService.CreateAsync(request);
        PrintResult(result, "Service request added.", r => $"Customer: {selected.FullName} - Type: {r.RequestType} - Status: {r.Status} - Request date: {r.RequestDate:yyyy-MM-dd}");
        return true;
    }

    private async Task<bool> ChangeServiceRequestStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Service Request Status");
        IReadOnlyList<ServiceRequest> requests = await _serviceRequestService.ListAsync();
        ServiceRequest? selected = MenuHelper.PickPaged(requests, r => $"{r.RequestType} - {r.Status} - {r.RequestDate:yyyy-MM-dd}", "service request");
        if (selected is null)
        {
            return true;
        }

        Result<ServiceRequest> result = action switch
        {
            1 => await _serviceRequestService.ApproveAsync(selected.Id),
            2 => await _serviceRequestService.RejectAsync(selected.Id),
            _ => await _serviceRequestService.CompleteAsync(selected.Id)
        };
        string successMessage = action switch
        {
            1 => "Service request approved.",
            2 => "Service request rejected.",
            _ => "Service request completed."
        };
        PrintResult(result, successMessage, r => $"Type: {r.RequestType} - Status: {r.Status} - Request date: {r.RequestDate:yyyy-MM-dd}");
        return true;
    }

    internal Menu BuildCreditScoresMenu()
    {
        return new Menu("Credit Scores", "Main > Customers > Credit Scores", new List<MenuItem>
        {
            new("List credit scores (paged)", () => ShowListAsync("Credit Scores", () => _creditScoreService.ListAsync(), s => $"{s.Score} - {s.Provider} - checked {s.CheckedAt:yyyy-MM-dd}")),
            new("Search credit scores", SearchCreditScoreAsync),
            new("Add credit score", AddCreditScoreAsync),
            new("View credit score details", () => ViewEntityAsync("View Credit Score", () => _creditScoreService.ListAsync(), s => $"{s.Score} - {s.Provider} - checked {s.CheckedAt:yyyy-MM-dd}", "credit score", s => { System.Console.WriteLine($"Score: {s.Score}"); System.Console.WriteLine($"Provider: {s.Provider}"); System.Console.WriteLine($"Checked at: {s.CheckedAt:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Notes: {s.Notes ?? "-"}"); })),
            new("Edit credit score", EditCreditScoreAsync),
            new("Delete credit score", () => DeleteEntityAsync("Delete Credit Score", () => _creditScoreService.ListAsync(), s => $"{s.Score} - {s.Provider} - checked {s.CheckedAt:yyyy-MM-dd}", "credit score", id => _creditScoreService.DeleteAsync(id), "CreditScore")),
            new("Restore credit score", () => RestoreEntityAsync("Restore Credit Score", id => _creditScoreService.RestoreAsync(id), "CreditScore"))
        });
    }

    private async Task<bool> SearchCreditScoreAsync()
    {
        ConsoleHelper.PrintHeader("Search Credit Scores");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<CreditScore> scores = await _creditScoreService.SearchAsync(term);
        MenuHelper.BrowsePaged(scores, s => $"{s.Score} - {s.Provider} - checked {s.CheckedAt:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddCreditScoreAsync()
    {
        ConsoleHelper.PrintHeader("Add Credit Score");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (selected is null)
        {
            return true;
        }

        int score = MenuHelper.ReadInt("Score (300-850)", 300, 850);
        CreditScoreProvider provider = MenuHelper.ReadEnum<CreditScoreProvider>("Provider");
        string? notes = MenuHelper.ReadOptionalText("Notes");
        CreditScore creditScore = new()
        {
            CustomerId = selected.Id,
            Score = score,
            Provider = provider,
            CheckedAt = DateTime.UtcNow,
            Notes = notes
        };
        Result<CreditScore> result = await _creditScoreService.CreateAsync(creditScore);
        PrintResult(result, "Credit score added.", s => $"Customer: {selected.FullName} - Score: {s.Score} - Provider: {s.Provider} - Checked at: {s.CheckedAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> EditCreditScoreAsync()
    {
        ConsoleHelper.PrintHeader("Edit Credit Score");
        IReadOnlyList<CreditScore> scores = await _creditScoreService.ListAsync();
        CreditScore? selected = MenuHelper.PickPaged(scores, s => $"{s.Score} - {s.Provider}", "credit score");
        if (selected is null)
        {
            return true;
        }

        string? scoreText = MenuHelper.ReadOptionalText($"Score [{selected.Score}]");
        if (int.TryParse(scoreText, out int score) && score >= 300 && score <= 850)
        {
            selected.Score = score;
        }

        string? notes = MenuHelper.ReadOptionalText($"Notes [{selected.Notes ?? string.Empty}]");
        if (notes is not null)
        {
            selected.Notes = notes;
        }

        Result<CreditScore> result = await _creditScoreService.UpdateAsync(selected);
        PrintResult(result, "Credit score updated.");
        return true;
    }

    internal Menu BuildKYCReviewsMenu()
    {
        return new Menu("KYC Reviews", "Main > Customers > KYC Reviews", new List<MenuItem>
        {
            new("List KYC reviews (paged)", () => ShowListAsync("KYC Reviews", () => _kycService.ListAsync(), r => $"{r.ReviewType} - {r.Status} - {r.ReviewDate:yyyy-MM-dd}")),
            new("Search KYC reviews", SearchKYCReviewAsync),
            new("Add KYC review", AddKYCReviewAsync),
            new("View KYC review details", () => ViewEntityAsync("View KYC Review", () => _kycService.ListAsync(), r => $"{r.ReviewType} - {r.Status} - {r.ReviewDate:yyyy-MM-dd}", "KYC review", r => { System.Console.WriteLine($"Type: {r.ReviewType}"); System.Console.WriteLine($"Status: {r.Status}"); System.Console.WriteLine($"Reviewed by: {r.ReviewedBy ?? "-"}"); System.Console.WriteLine($"Review date: {r.ReviewDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Notes: {r.Notes ?? "-"}"); })),
            new("Edit KYC review", EditKYCReviewAsync),
            new("Approve KYC review", () => ChangeKYCReviewStatusAsync(1)),
            new("Reject KYC review", () => ChangeKYCReviewStatusAsync(2)),
            new("Delete KYC review", () => DeleteEntityAsync("Delete KYC Review", () => _kycService.ListAsync(), r => $"{r.ReviewType} - {r.Status} - {r.ReviewDate:yyyy-MM-dd}", "KYC review", id => _kycService.DeleteAsync(id), "KYCReview")),
            new("Restore KYC review", () => RestoreEntityAsync("Restore KYC Review", id => _kycService.RestoreAsync(id), "KYCReview"))
        });
    }

    private async Task<bool> SearchKYCReviewAsync()
    {
        ConsoleHelper.PrintHeader("Search KYC Reviews");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<KYCReview> reviews = await _kycService.SearchAsync(term);
        MenuHelper.BrowsePaged(reviews, r => $"{r.ReviewType} - {r.Status} - {r.ReviewDate:yyyy-MM-dd}", "Search results");
        return true;
    }

    private async Task<bool> AddKYCReviewAsync()
    {
        ConsoleHelper.PrintHeader("Add KYC Review");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? selected = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (selected is null)
        {
            return true;
        }

        KYCReviewType reviewType = MenuHelper.ReadEnum<KYCReviewType>("Review type");
        string? notes = MenuHelper.ReadOptionalText("Notes");
        KYCReview review = new()
        {
            CustomerId = selected.Id,
            ReviewType = reviewType,
            Status = KYCReviewStatus.Pending,
            Notes = notes
        };
        Result<KYCReview> result = await _kycService.CreateAsync(review);
        PrintResult(result, "KYC review added.", r => $"Customer: {selected.FullName} - Type: {r.ReviewType} - Status: {r.Status}");
        return true;
    }

    private async Task<bool> EditKYCReviewAsync()
    {
        ConsoleHelper.PrintHeader("Edit KYC Review");
        IReadOnlyList<KYCReview> reviews = await _kycService.ListAsync();
        KYCReview? selected = MenuHelper.PickPaged(reviews, r => $"{r.ReviewType} - {r.Status} - {r.ReviewDate:yyyy-MM-dd}", "KYC review");
        if (selected is null)
        {
            return true;
        }

        string? notes = MenuHelper.ReadOptionalText($"Notes [{selected.Notes ?? string.Empty}]");
        if (notes is not null)
        {
            selected.Notes = notes;
        }

        Result<KYCReview> result = await _kycService.UpdateAsync(selected);
        PrintResult(result, "KYC review updated.", r => $"Type: {r.ReviewType} - Status: {r.Status} - Notes: {r.Notes ?? "-"}");
        return true;
    }

    private async Task<bool> ChangeKYCReviewStatusAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change KYC Review Status");
        IReadOnlyList<KYCReview> reviews = await _kycService.ListAsync();
        KYCReview? selected = MenuHelper.PickPaged(reviews, r => $"{r.ReviewType} - {r.Status} - {r.ReviewDate:yyyy-MM-dd}", "KYC review");
        if (selected is null)
        {
            return true;
        }

        Result<KYCReview> result = action == 1
            ? await _kycService.ApproveAsync(selected.Id)
            : await _kycService.RejectAsync(selected.Id);
        PrintResult(result, action == 1 ? "KYC review approved." : "KYC review rejected.", r => $"Type: {r.ReviewType} - Status: {r.Status}");
        return true;
    }

    internal Menu BuildSegmentsMenu()
    {
        return new Menu("Customer Segments", "Main > Customers > Customer Segments", new List<MenuItem>
        {
            new("List segments (paged)", () => ShowListAsync("Customer Segments", () => _segmentService.ListAsync(), s => $"{s.SegmentCode} - {s.Name} - min balance {s.MinBalance:0.00}")),
            new("Search segments", SearchSegmentAsync),
            new("Add segment", AddSegmentAsync),
            new("View segment details", () => ViewEntityAsync("View Segment", () => _segmentService.ListAsync(), s => $"{s.SegmentCode} - {s.Name} - min balance {s.MinBalance:0.00}", "segment", s => { System.Console.WriteLine($"Code: {s.SegmentCode}"); System.Console.WriteLine($"Name: {s.Name}"); System.Console.WriteLine($"Min balance: {s.MinBalance:0.00}"); System.Console.WriteLine($"Description: {s.Description ?? "-"}"); })),
            new("Edit segment", EditSegmentAsync),
            new("Assign segment to customer", AssignSegmentAsync),
            new("Unassign customer segment", UnassignSegmentAsync),
            new("View customer segment", ViewCustomerSegmentAsync),
            new("List segment assignments", ListSegmentAssignmentsAsync),
            new("Delete segment", () => DeleteEntityAsync("Delete Segment", () => _segmentService.ListAsync(), s => $"{s.SegmentCode} - {s.Name} - min balance {s.MinBalance:0.00}", "segment", id => _segmentService.DeleteAsync(id), "CustomerSegment")),
            new("Restore segment", () => RestoreEntityAsync("Restore Segment", id => _segmentService.RestoreAsync(id), "CustomerSegment"))
        });
    }

    private async Task<bool> SearchSegmentAsync()
    {
        ConsoleHelper.PrintHeader("Search Segments");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<CustomerSegment> segments = await _segmentService.SearchAsync(term);
        MenuHelper.BrowsePaged(segments, s => $"{s.SegmentCode} - {s.Name} - min balance {s.MinBalance:0.00}", "Search results");
        return true;
    }

    private async Task<bool> AddSegmentAsync()
    {
        ConsoleHelper.PrintHeader("Add Segment");
        string segmentCode = MenuHelper.ReadRequiredText("Segment code");
        string name = MenuHelper.ReadRequiredText("Name");
        decimal minBalance = MenuHelper.ReadDecimal("Min balance");
        string? description = MenuHelper.ReadOptionalText("Description");
        CustomerSegment segment = new()
        {
            SegmentCode = segmentCode,
            Name = name,
            MinBalance = minBalance,
            Description = description
        };
        Result<CustomerSegment> result = await _segmentService.CreateAsync(segment);
        PrintResult(result, "Segment added.", s => $"Code: {s.SegmentCode} - Name: {s.Name} - Min balance: {s.MinBalance:0.00}");
        return true;
    }

    private async Task<bool> EditSegmentAsync()
    {
        ConsoleHelper.PrintHeader("Edit Segment");
        IReadOnlyList<CustomerSegment> segments = await _segmentService.ListAsync();
        CustomerSegment? selected = MenuHelper.PickPaged(segments, s => $"{s.SegmentCode} - {s.Name} - min balance {s.MinBalance:0.00}", "segment");
        if (selected is null)
        {
            return true;
        }

        string? name = MenuHelper.ReadOptionalText($"Name [{selected.Name}]");
        if (!string.IsNullOrWhiteSpace(name))
        {
            selected.Name = name;
        }

        decimal minBalance = MenuHelper.ReadDecimalOrDefault("Min balance", selected.MinBalance);
        selected.MinBalance = minBalance;
        string? description = MenuHelper.ReadOptionalText($"Description [{selected.Description ?? string.Empty}]");
        if (description is not null)
        {
            selected.Description = description;
        }

        Result<CustomerSegment> result = await _segmentService.UpdateAsync(selected);
        PrintResult(result, "Segment updated.", s => $"Code: {s.SegmentCode} - Name: {s.Name} - Min balance: {s.MinBalance:0.00}");
        return true;
    }

    private async Task<bool> AssignSegmentAsync()
    {
        ConsoleHelper.PrintHeader("Assign Segment to Customer");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (customer is null)
        {
            return true;
        }

        IReadOnlyList<CustomerSegment> segments = await _segmentService.ListAsync();
        CustomerSegment? segment = MenuHelper.PickPaged(segments, s => $"{s.SegmentCode} - {s.Name} - min balance {s.MinBalance:0.00}", "segment");
        if (segment is null)
        {
            return true;
        }

        Result<CustomerSegmentAssignment> result = await _segmentService.AssignAsync(customer.Id, segment.Id);
        PrintResult(result, $"Segment {segment.Name} assigned to {customer.FullName}.", a => $"Customer: {customer.FullName} - Segment: {segment.Name} - Segment code: {segment.SegmentCode} - Assigned at: {a.AssignedAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> UnassignSegmentAsync()
    {
        ConsoleHelper.PrintHeader("Unassign Customer Segment");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (customer is null)
        {
            return true;
        }

        Result<CustomerSegment> segmentResult = await _segmentService.GetSegmentForCustomerAsync(customer.Id);
        string segmentDetails = segmentResult.IsSuccess && segmentResult.Value is not null
            ? $"Segment: {segmentResult.Value.Name} - Segment code: {segmentResult.Value.SegmentCode}"
            : "Segment: not assigned";
        Result result = await _segmentService.UnassignAsync(customer.Id);
        PrintResult(result, $"Segment unassigned from {customer.FullName}.", segmentDetails);
        return true;
    }

    private async Task<bool> ViewCustomerSegmentAsync()
    {
        ConsoleHelper.PrintHeader("Customer Segment");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (customer is null)
        {
            return true;
        }

        Result<CustomerSegment> result = await _segmentService.GetSegmentForCustomerAsync(customer.Id);
        if (result.IsSuccess && result.Value is not null)
        {
            System.Console.WriteLine($"Customer: {customer.FullName}");
            System.Console.WriteLine($"Segment code: {result.Value.SegmentCode}");
            System.Console.WriteLine($"Segment name: {result.Value.Name}");
            System.Console.WriteLine($"Min balance: {result.Value.MinBalance:0.00}");
            System.Console.WriteLine($"Description: {result.Value.Description ?? "-"}");
        }
        else
        {
            ConsoleHelper.PrintError(result.Error ?? "No segment assigned to this customer.");
        }

        MenuHelper.Pause();
        return true;
    }

    private async Task<bool> ListSegmentAssignmentsAsync()
    {
        ConsoleHelper.PrintHeader("Segment Assignments");
        IReadOnlyList<CustomerSegmentAssignment> assignments = await _segmentService.ListAssignmentsAsync();
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        IReadOnlyList<CustomerSegment> segments = await _segmentService.ListAsync();
        MenuHelper.BrowsePaged(assignments, a => $"{customers.FirstOrDefault(c => c.Id == a.CustomerId)?.FullName ?? "-"} - {segments.FirstOrDefault(s => s.Id == a.SegmentId)?.Name ?? "-"} ({segments.FirstOrDefault(s => s.Id == a.SegmentId)?.SegmentCode ?? "-"}) - {a.AssignedAt:yyyy-MM-dd}", "Segment assignments");
        return true;
    }

    internal Menu BuildCustomerNotesMenu()
    {
        return new Menu("Customer Notes", "Main > Customers > Customer Notes", new List<MenuItem>
        {
            new("List customer notes (paged)", () => ShowListAsync("Customer Notes", () => _customerNoteService.ListAsync(), n => $"{n.Category} - {(n.IsPinned ? "pinned" : "not pinned")} - {n.CreatedDate:yyyy-MM-dd} - {n.Note}")),
            new("Search customer notes", SearchCustomerNoteAsync),
            new("Add customer note", AddCustomerNoteAsync),
            new("View customer note details", () => ViewEntityAsync("View Customer Note", () => _customerNoteService.ListAsync(), n => $"{n.Category} - {(n.IsPinned ? "pinned" : "not pinned")} - {n.CreatedDate:yyyy-MM-dd} - {n.Note}", "customer note", n => { System.Console.WriteLine($"Customer id: {n.CustomerId}"); System.Console.WriteLine($"Employee id: {n.EmployeeId}"); System.Console.WriteLine($"Note: {n.Note}"); System.Console.WriteLine($"Category: {n.Category}"); System.Console.WriteLine($"Created date: {n.CreatedDate:yyyy-MM-dd HH:mm}"); System.Console.WriteLine($"Pinned: {n.IsPinned}"); })),
            new("Edit customer note", EditCustomerNoteAsync),
            new("Delete customer note", () => DeleteEntityAsync("Delete Customer Note", () => _customerNoteService.ListAsync(), n => $"{n.Category} - {(n.IsPinned ? "pinned" : "not pinned")} - {n.CreatedDate:yyyy-MM-dd} - {n.Note}", "customer note", id => _customerNoteService.DeleteAsync(id), "CustomerNote")),
            new("Restore customer note", () => RestoreEntityAsync("Restore Customer Note", id => _customerNoteService.RestoreAsync(id), "CustomerNote")),
            new("Pin customer note", () => ChangeCustomerNotePinAsync(1)),
            new("Unpin customer note", () => ChangeCustomerNotePinAsync(2))
        });
    }

    private async Task<bool> SearchCustomerNoteAsync()
    {
        ConsoleHelper.PrintHeader("Search Customer Notes");
        string term = MenuHelper.ReadRequiredText("Search term");
        IReadOnlyList<CustomerNote> notes = await _customerNoteService.SearchAsync(term);
        MenuHelper.BrowsePaged(notes, n => $"{n.Category} - {(n.IsPinned ? "pinned" : "not pinned")} - {n.CreatedDate:yyyy-MM-dd} - {n.Note}", "Search results");
        return true;
    }

    private async Task<bool> AddCustomerNoteAsync()
    {
        ConsoleHelper.PrintHeader("Add Customer Note");
        IReadOnlyList<Customer> customers = await _customerService.ListAsync();
        Customer? customer = MenuHelper.PickPaged(customers, c => $"{c.FullName} ({c.Mobile}) - {c.NationalId} - {c.CustomerType} - KYC: {c.KYCStatus} - active: {c.IsActive}", "customer");
        if (customer is null)
        {
            return true;
        }

        IReadOnlyList<Employee> employees = await _employeeService.ListAsync();
        Employee? employee = MenuHelper.PickPaged(employees, e => $"{e.FullName} ({e.Mobile})", "employee");
        if (employee is null)
        {
            return true;
        }

        string noteText = MenuHelper.ReadRequiredText("Note");
        CustomerNoteCategory category = MenuHelper.ReadEnum<CustomerNoteCategory>("Category");
        CustomerNote note = new()
        {
            CustomerId = customer.Id,
            EmployeeId = employee.Id,
            Note = noteText,
            Category = category,
            CreatedDate = DateTime.UtcNow,
            IsPinned = false
        };
        Result<CustomerNote> result = await _customerNoteService.CreateAsync(note);
        PrintResult(result, "Customer note added.", n => $"Customer: {customer.FullName} - Category: {n.Category} - Note: {n.Note}");
        return true;
    }

    private async Task<bool> EditCustomerNoteAsync()
    {
        ConsoleHelper.PrintHeader("Edit Customer Note");
        IReadOnlyList<CustomerNote> notes = await _customerNoteService.ListAsync();
        CustomerNote? selected = MenuHelper.PickPaged(notes, n => $"{n.Category} - {(n.IsPinned ? "pinned" : "not pinned")} - {n.CreatedDate:yyyy-MM-dd} - {n.Note}", "customer note");
        if (selected is null)
        {
            return true;
        }

        string? noteText = MenuHelper.ReadOptionalText($"Note [{selected.Note}]");
        if (!string.IsNullOrWhiteSpace(noteText))
        {
            selected.Note = noteText;
        }

        CustomerNoteCategory category = MenuHelper.ReadEnum<CustomerNoteCategory>("Category");
        selected.Category = category;
        Result<CustomerNote> result = await _customerNoteService.UpdateAsync(selected);
        PrintResult(result, "Customer note updated.", n => $"Category: {n.Category} - Pinned: {(n.IsPinned ? "pinned" : "not pinned")} - Note: {n.Note}");
        return true;
    }

    private async Task<bool> ChangeCustomerNotePinAsync(int action)
    {
        ConsoleHelper.PrintHeader("Change Customer Note Pin");
        IReadOnlyList<CustomerNote> notes = await _customerNoteService.ListAsync();
        CustomerNote? selected = MenuHelper.PickPaged(notes, n => $"{n.Category} - {(n.IsPinned ? "pinned" : "not pinned")} - {n.CreatedDate:yyyy-MM-dd} - {n.Note}", "customer note");
        if (selected is null)
        {
            return true;
        }

        Result<CustomerNote> result = action switch
        {
            1 => await _customerNoteService.PinAsync(selected.Id),
            _ => await _customerNoteService.UnpinAsync(selected.Id)
        };
        PrintResult(result, action == 1 ? "Customer note pinned." : "Customer note unpinned.", n => $"Category: {n.Category} - Note: {n.Note}");
        return true;
    }
}
