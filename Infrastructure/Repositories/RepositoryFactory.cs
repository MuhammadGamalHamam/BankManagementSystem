using Microsoft.Data.SqlClient;
using BankManagementSystem.Domain.Interfaces;
using BankManagementSystem.Infrastructure.Data;

namespace BankManagementSystem.Infrastructure.Repositories;

public static class RepositoryFactory
{
    public static async Task<(IUnitOfWork UnitOfWork, bool IsSqlServer)> CreateAsync(string connectionString, bool preferSqlServer, CancellationToken cancellationToken = default)
    {
        if (preferSqlServer)
        {
            try
            {
                SqlConnectionFactory factory = new(connectionString);
                DatabaseInitializer initializer = new(factory);
                await initializer.EnsureDatabaseAsync(cancellationToken);
                await using SqlConnection connection = factory.CreateConnection();
                await connection.OpenAsync(cancellationToken);
                await initializer.InitializeAsync(cancellationToken);
                System.Console.WriteLine("[INFO] Connected to SQL Server. Using SQL Server mode.");
                return (new SqlUnitOfWork(connectionString), true);
            }
            catch (Exception ex) when (ex is SqlException or InvalidOperationException or TimeoutException)
            {
                System.Console.WriteLine($"[WARNING] SQL Server is not available ({ex.Message}). Falling back to in-memory mode.");
            }
        }

        System.Console.WriteLine("[INFO] Using in-memory mode with seeded demo data.");
        return (new InMemoryUnitOfWork(), false);
    }
}
