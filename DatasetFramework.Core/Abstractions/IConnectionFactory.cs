using System.Data;
using System.Data.Common;

namespace DatasetFramework.Core.Abstractions;

public interface IConnectionFactory
{
    DbConnection CreateConnection();
    Task<DbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default);
}
