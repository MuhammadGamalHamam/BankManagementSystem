using BankManagementSystem.Application.Interfaces;

namespace BankManagementSystem.Application.Services;

public sealed class LocalizationService : ILocalizationService
{
    private static readonly Dictionary<string, string> English = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Dashboard"] = "Dashboard",
        ["Customers"] = "Customers",
        ["Accounts"] = "Accounts",
        ["Transactions"] = "Transactions",
        ["Cards & ATMs"] = "Cards & ATMs",
        ["Loans"] = "Loans",
        ["Branches & Staff"] = "Branches & Staff",
        ["Users & Messages"] = "Users & Messages",
        ["Treasury & International"] = "Treasury & International",
        ["Statements & Compliance"] = "Statements & Compliance",
        ["Digital Banking"] = "Digital Banking",
        ["Reports & Analytics"] = "Reports & Analytics",
        ["Reminders & Notifications"] = "Reminders & Notifications",
        ["Data & Admin"] = "Data & Admin",
        ["Investment & Insurance"] = "Investment & Insurance",
        ["Digital Payments"] = "Digital Payments",
        ["Security & Compliance"] = "Security & Compliance",
        ["Logout & Switch User"] = "Logout & Switch User",
        ["Exit"] = "Exit",
        ["Welcome"] = "Welcome",
        ["Goodbye"] = "Goodbye",
        ["Logged out"] = "Logged out",
        ["Access denied for your role"] = "Access denied for your role.",
        ["Invalid id format"] = "Invalid id format.",
        ["Cancelled"] = "Cancelled",
        ["Operation failed"] = "Operation failed."
    };
    private static readonly Dictionary<string, string> Arabic = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Dashboard"] = "لوحة المعلومات",
        ["Customers"] = "العملاء",
        ["Accounts"] = "الحسابات",
        ["Transactions"] = "المعاملات",
        ["Cards & ATMs"] = "البطاقات وأجهزة الصراف",
        ["Loans"] = "القروض",
        ["Branches & Staff"] = "الفروع والموظفون",
        ["Users & Messages"] = "المستخدمون والرسائل",
        ["Treasury & International"] = "الخزينة والتحويلات الدولية",
        ["Statements & Compliance"] = "الكشوف والامتثال",
        ["Digital Banking"] = "الخدمات المصرفية الرقمية",
        ["Reports & Analytics"] = "التقارير والتحليلات",
        ["Reminders & Notifications"] = "التذكيرات والإشعارات",
        ["Data & Admin"] = "البيانات والإدارة",
        ["Investment & Insurance"] = "الاستثمار والتأمين",
        ["Digital Payments"] = "المدفوعات الرقمية",
        ["Security & Compliance"] = "الأمان والامتثال",
        ["Logout & Switch User"] = "تسجيل الخروج وتبديل المستخدم",
        ["Exit"] = "خروج",
        ["Welcome"] = "أهلا بك",
        ["Goodbye"] = "إلى اللقاء",
        ["Logged out"] = "تم تسجيل الخروج",
        ["Access denied for your role"] = "الصلاحية مرفوضة لدورك.",
        ["Invalid id format"] = "صيغة المعرف غير صحيحة.",
        ["Cancelled"] = "تم الإلغاء",
        ["Operation failed"] = "فشلت العملية."
    };

    private string _language = "en";

    public string CurrentLanguage => _language;

    public string T(string key)
    {
        if (_language == "ar" && Arabic.TryGetValue(key, out string? arabic))
        {
            return arabic;
        }

        if (English.TryGetValue(key, out string? english))
        {
            return english;
        }

        return key;
    }

    public void SetLanguage(string language)
    {
        _language = language == "ar" ? "ar" : "en";
    }
}
