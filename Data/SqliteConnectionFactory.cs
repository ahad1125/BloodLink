using System.Data.Common;
using Microsoft.Data.Sqlite;

namespace Web_Project.Data;

public sealed class SqliteConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    public DbConnection CreateConnection()
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Connection string 'DefaultConnection' was not configured.");

        return new SqliteConnection(connectionString);
    }
}
