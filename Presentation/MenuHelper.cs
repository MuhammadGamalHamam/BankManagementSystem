
namespace BankManagementSystem.Presentation;

public static class MenuHelper
{
    public const int DefaultPageSize = 5;

    public static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            System.Console.Write($"{prompt}: ");
            string? input = System.Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            System.Console.WriteLine("[ERROR] This field is required. Please enter a value.");
        }
    }

    public static string? ReadOptionalText(string prompt)
    {
        System.Console.Write($"{prompt} (optional, Enter to skip): ");
        string? input = System.Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        return input.Trim();
    }

    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            System.Console.Write($"{prompt}: ");
            string? input = System.Console.ReadLine();
            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            System.Console.WriteLine($"[ERROR] Please enter a whole number between {min} and {max}.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            System.Console.Write($"{prompt}: ");
            string? input = System.Console.ReadLine();
            if (decimal.TryParse(input, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal value))
            {
                return value;
            }

            System.Console.WriteLine("[ERROR] Please enter a valid number (e.g. 150.50).");
        }
    }

    public static decimal ReadDecimalOrDefault(string prompt, decimal defaultValue)
    {
        System.Console.Write($"{prompt} [{defaultValue:0.00}]: ");
        string? input = System.Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            return defaultValue;
        }

        if (decimal.TryParse(input, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal value))
        {
            return value;
        }

        System.Console.WriteLine("[WARNING] Invalid number, using the default value.");
        return defaultValue;
    }

    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            System.Console.Write($"{prompt} (yyyy-MM-dd): ");
            string? input = System.Console.ReadLine();
            if (DateTime.TryParseExact(input, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime value))
            {
                return value;
            }

            System.Console.WriteLine("[ERROR] Please enter a valid date like 2026-11-25.");
        }
    }

    public static DateTime ReadDateTime(string prompt)
    {
        while (true)
        {
            System.Console.Write($"{prompt} (yyyy-MM-dd HH:mm): ");
            string? input = System.Console.ReadLine();
            if (DateTime.TryParseExact(input, "yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime value))
            {
                return value;
            }

            System.Console.WriteLine("[ERROR] Please enter a valid date and time like 2026-11-25 10:30.");
        }
    }

    public static DateTime? ReadOptionalDate(string prompt)
    {
        System.Console.Write($"{prompt} (yyyy-MM-dd, optional): ");
        string? input = System.Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        if (DateTime.TryParseExact(input, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime value))
        {
            return value;
        }

        System.Console.WriteLine("[WARNING] Invalid date, skipping.");
        return null;
    }

    public static T ReadEnum<T>(string prompt) where T : struct, Enum
    {
        string[] names = Enum.GetNames(typeof(T));
        T[] values = Enum.GetValues<T>();
        System.Console.WriteLine($"{prompt}:");
        for (int i = 0; i < names.Length; i++)
        {
            System.Console.WriteLine($" {i + 1}. {names[i]}");
        }

        int choice = ReadInt("Select", 1, names.Length);
        return values[choice - 1];
    }

    public static bool Confirm(string prompt)
    {
        System.Console.Write($"{prompt} (y/n): ");
        string? input = System.Console.ReadLine()?.Trim().ToLowerInvariant();
        return input is "y" or "yes";
    }

    public static int ReadChoice(int max)
    {
        while (true)
        {
            System.Console.Write("Enter your choice: ");
            string? input = System.Console.ReadLine();
            if (int.TryParse(input, out int choice) && choice >= 0 && choice <= max)
            {
                return choice;
            }

            System.Console.WriteLine($"[ERROR] Please enter a number between 0 and {max}.");
        }
    }

    public static void Pause()
    {
        System.Console.WriteLine("Press Enter to continue...");
        System.Console.ReadLine();
    }

    public static void BrowsePaged<T>(IReadOnlyList<T> items, Func<T, string> display, string title, int pageSize = DefaultPageSize)
    {
        if (items.Count == 0)
        {
            System.Console.WriteLine("No items found.");
            return;
        }

        int totalPages = (items.Count + pageSize - 1) / pageSize;
        int page = 0;
        while (true)
        {
            System.Console.WriteLine($"--- {title} (page {page + 1}/{totalPages}, total {items.Count}) ---");
            IEnumerable<T> pageItems = items.Skip(page * pageSize).Take(pageSize);
            foreach ((T item, int index) in pageItems.Select((item, i) => (item, page * pageSize + i)))
            {
                System.Console.WriteLine($" {index + 1}. {display(item)}");
            }

            if (totalPages == 1)
            {
                return;
            }

            System.Console.WriteLine("[N] Next page | [P] Previous page | [0] Back");
            System.Console.Write("Enter your choice: ");
            string? input = System.Console.ReadLine()?.Trim().ToLowerInvariant();
            if (input is "0")
            {
                return;
            }

            if (input is "n" && page < totalPages - 1)
            {
                page++;
            }
            else if (input is "p" && page > 0)
            {
                page--;
            }
            else
            {
                System.Console.WriteLine("[ERROR] Invalid choice. Use N, P, or 0.");
            }
        }
    }

    public static T? PickPaged<T>(IReadOnlyList<T> items, Func<T, string> display, string label, int pageSize = DefaultPageSize) where T : class
    {
        if (items.Count == 0)
        {
            System.Console.WriteLine($"No {label}s available.");
            return null;
        }

        int totalPages = (items.Count + pageSize - 1) / pageSize;
        int page = 0;
        while (true)
        {
            System.Console.WriteLine($"--- Select {label} (page {page + 1}/{totalPages}, total {items.Count}) ---");
            IReadOnlyList<T> pageItems = items.Skip(page * pageSize).Take(pageSize).ToList();
            for (int i = 0; i < pageItems.Count; i++)
            {
                System.Console.WriteLine($" {page * pageSize + i + 1}. {display(pageItems[i])}");
            }

            System.Console.WriteLine("[number] Select | [N] Next page | [P] Previous page | [0] Cancel");
            System.Console.Write("Enter your choice: ");
            string? input = System.Console.ReadLine()?.Trim().ToLowerInvariant();
            if (input is "0")
            {
                System.Console.WriteLine("Cancelled.");
                return null;
            }

            if (input is "n")
            {
                if (page < totalPages - 1)
                {
                    page++;
                }

                continue;
            }

            if (input is "p")
            {
                if (page > 0)
                {
                    page--;
                }

                continue;
            }

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= items.Count)
            {
                return items[choice - 1];
            }

            System.Console.WriteLine("[ERROR] Invalid choice. Enter a number, N, P, or 0.");
        }
    }
}
