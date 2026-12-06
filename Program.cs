using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BankManagementSystem.Application;
using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Infrastructure;
using BankManagementSystem.Infrastructure.Repositories;
using BankManagementSystem.Presentation;
namespace BankManagementSystem;
public static class Program
{
    private const string DefaultConnectionString = "Server=localhost;Database=BankManagementSystemDb;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=5";

    private static string ReadPassword(string prompt)
    {
        if (System.Console.IsInputRedirected)
        {
            System.Console.Write($"{prompt}: ");
            return System.Console.ReadLine() ?? string.Empty;
        }

        System.Console.Write($"{prompt}: ");
        StringBuilder password = new();
        while (true)
        {
            ConsoleKeyInfo key = System.Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                System.Console.WriteLine();
                break;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Remove(password.Length - 1, 1);
                    System.Console.Write("\b \b");
                }

                continue;
            }

            password.Append(key.KeyChar);
            System.Console.Write("*");
        }

        return password.ToString();
    }

    public static async Task Main(string[] args)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();

        string connectionString = configuration.GetConnectionString("BankManagementSystemDb") ?? DefaultConnectionString;
        bool preferSqlServer = true;
        if (bool.TryParse(configuration["App:UseSqlServerIfAvailable"], out bool parsedPreferSql))
        {
            preferSqlServer = parsedPreferSql;
        }

        (IUnitOfWork unitOfWork, bool isSqlServer) = await RepositoryFactory.CreateAsync(connectionString, preferSqlServer);
        using (unitOfWork)
        {
            ServiceProvider provider = DependencyInjection.BuildServiceProvider(unitOfWork, connectionString);
            using (provider)
            {
                IAuthService authService = provider.GetRequiredService<IAuthService>();
                AppEvents.TransactionPosted += (_, e) =>
                {
                    System.Console.WriteLine($"[EVENT] Transaction posted: account {e.Transaction.AccountId} amount {e.Transaction.Amount.Amount:0.00}.");
                };

                if (args.Contains("--demo"))
                {
                    await DemoRunner.RunAsync(
                        provider.GetRequiredService<ICustomerService>(),
                        provider.GetRequiredService<IAccountService>(),
                        provider.GetRequiredService<ITransactionService>(),
                        provider.GetRequiredService<ILoanService>(),
                        provider.GetRequiredService<IDashboardService>(),
                        provider.GetRequiredService<IReportingService>(),
                        provider.GetRequiredService<IAuditService>(),
                        provider.GetRequiredService<INotificationService>(),
                        unitOfWork,
                        isSqlServer);
                    return;
                }

                while (true)
                {
                    AppUser? currentUser = null;
                    for (int attempt = 1; attempt <= 3; attempt++)
                    {
                        System.Console.WriteLine("=== Login ===");
                        string loginUsername = MenuHelper.ReadRequiredText("Username");
                        string loginPassword = ReadPassword("Password");
                        Result<AppUser> login = await authService.LoginAsync(loginUsername, loginPassword);
                        if (login.IsSuccess)
                        {
                            currentUser = login.Value;
                            System.Console.WriteLine($"Welcome, {currentUser!.FullName} ({currentUser.Role}).");
                            break;
                        }

                        System.Console.WriteLine($"[ERROR] {login.Error}");
                        if (attempt == 3)
                        {
                            System.Console.WriteLine("Too many failed login attempts. Exiting.");
                            return;
                        }
                    }

                    Presentation.Menus.MainMenu menu = ActivatorUtilities.CreateInstance<Presentation.Menus.MainMenu>(
                        provider, currentUser!, isSqlServer ? "SQL Server" : "In-Memory");
                    bool logout = await menu.RunAsync();
                    if (!logout)
                    {
                        break;
                    }

                    System.Console.WriteLine("Logged out.");
                }
            }
        }
    }
}
