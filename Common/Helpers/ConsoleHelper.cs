
namespace BankManagementSystem.Common.Helpers;

public static class ConsoleHelper
{
    public static void PrintHeader(string title)
    {
        System.Console.WriteLine();
        System.Console.WriteLine($"=== {title} ===");
    }

    public static void PrintSuccess(string message)
    {
        System.Console.WriteLine($"[OK] {message}");
    }

    public static void PrintError(string message)
    {
        System.Console.WriteLine($"[ERROR] {message}");
    }

    public static void PrintDetails(string details)
    {
        System.Console.WriteLine(details);
    }

    public static string ReadString(string prompt)
    {
        System.Console.Write($"{prompt}: ");
        return System.Console.ReadLine() ?? string.Empty;
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            string input = ReadString(prompt);
            if (int.TryParse(input, out int value))
            {
                return value;
            }

            PrintError("Please enter a valid whole number.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            string input = ReadString(prompt);
            if (decimal.TryParse(input, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal value))
            {
                return value;
            }

            PrintError("Please enter a valid number (e.g. 150.50).");
        }
    }

    public static DateTime ReadDateTime(string prompt)
    {
        while (true)
        {
            string input = ReadString(prompt + " (yyyy-MM-dd HH:mm)");
            if (DateTime.TryParseExact(input, "yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime value))
            {
                return value;
            }

            PrintError("Please enter a valid date like 2026-11-25 10:30.");
        }
    }

    public static int ReadMenuChoice(int min, int max)
    {
        int choice = ReadInt("Enter your choice");
        if (choice < min || choice > max)
        {
            PrintError($"Please enter a number between {min} and {max}.");
            return -1;
        }

        return choice;
    }

    public static void Pause()
    {
        System.Console.WriteLine("Press Enter to continue...");
        System.Console.ReadLine();
    }
}
