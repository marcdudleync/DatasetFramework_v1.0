using System.Data.Common;
using Microsoft.Data.SqlClient;
using DatasetFramework.Core.Abstractions;
using Microsoft.Extensions.Options;
using DatasetFramework.Core.Models;

namespace DatasetFramework.SqlServer;

public class SqlServerConnectionFactory : IConnectionFactory
{
    private readonly DatasetFrameworkOptions _options;

    public SqlServerConnectionFactory(IOptions<DatasetFrameworkOptions> options)
    {
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        
        if (string.IsNullOrWhiteSpace(_options.ConnectionString))
            throw new InvalidOperationException("ConnectionString must be configured in DatasetFrameworkOptions");
    }

    public DbConnection CreateConnection()
    {
        return new SqlConnection(_options.ConnectionString);
    }

    public async Task<DbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
