using Microsoft.Data.SqlClient;
using System.Configuration;

namespace FleetManagement.Core.Data;

public class DbConnectionFactory
{
    public const string DefaultConnectionString =
        @"Server=.\SQLEXPRESS;Database=FleetManagementDb;Trusted_Connection=True;TrustServerCertificate=True;";

    public DbConnectionFactory()
        : this(ConfigurationManager.AppSettings["ConnectionString"] ?? DefaultConnectionString)
    {
    }

    public DbConnectionFactory(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("A kapcsolati sztring nem lehet üres.", nameof(connectionString));
        }

        ConnectionString = connectionString;
    }

    public string ConnectionString { get; }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(ConnectionString);
    }
}
