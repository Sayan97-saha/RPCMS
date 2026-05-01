using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using RPCMS.Automation.Tests.Configuration;

namespace RPCMS.Automation.Tests.Clients;

public sealed class DatabaseClient
{
    private readonly DatabaseSettings _databaseSettings;

    public DatabaseClient(DatabaseSettings databaseSettings)
    {
        _databaseSettings = databaseSettings;
    }

    public async Task<object?> ExecuteScalarAsync(string sql)
    {
        if (string.IsNullOrWhiteSpace(_databaseSettings.ConnectionString))
        {
            Assert.Inconclusive("Database connection string is not set in appsettings.json.");
            return null;
        }

        await using var connection = CreateConnection();
        await connection.OpenAsync().ConfigureAwait(false);
        return await connection.ExecuteScalarAsync(sql).ConfigureAwait(false);
    }

    private SqlConnection CreateConnection()
    {
        if (!_databaseSettings.Provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException(
                $"Unsupported database provider '{_databaseSettings.Provider}'. Supported: SqlServer.");
        }

        return new SqlConnection(_databaseSettings.ConnectionString);
    }
}
