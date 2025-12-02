using System.Data;
using System.Data.Common;
using DatasetFramework.Core.Models;
using Microsoft.Extensions.Options;

namespace DatasetFramework.Core.Abstractions;

public interface IDataAdapter
{
    Task<DataSet> ExecuteDataSetAsync(string storedProcedureName, IDictionary<string, object>? parameters = null, CancellationToken cancellationToken = default);
    Task<DataTable> ExecuteDataTableAsync(string storedProcedureName, IDictionary<string, object>? parameters = null, CancellationToken cancellationToken = default);
    Task<int> ExecuteNonQueryAsync(string storedProcedureName, IDictionary<string, object>? parameters = null, CancellationToken cancellationToken = default);
    Task<object?> ExecuteScalarAsync(string storedProcedureName, IDictionary<string, object>? parameters = null, CancellationToken cancellationToken = default);
}
