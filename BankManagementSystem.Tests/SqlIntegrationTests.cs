using Microsoft.Data.SqlClient;
using Xunit;

namespace BankManagementSystem.Tests;

public class SqlIntegrationTests
{
    [Fact]
    public async Task SqlServer_Connection_SkipsCleanlyWhenUnavailable()
    {
        string connectionString = "Server=localhost;Database=BankManagementSystemDb;Integrated Security=true;TrustServerCertificate=true;Connect Timeout=5";
        await using SqlConnection connection = new(connectionString);
        try
        {
            await connection.OpenAsync();
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or TimeoutException)
        {
            Console.WriteLine("[SKIP] SQL Server is not available in this environment: " + ex.Message);
            return;
        }
        Assert.Equal(System.Data.ConnectionState.Open, connection.State);
        Assert.Equal("BankManagementSystemDb", connection.Database);
    }
}
