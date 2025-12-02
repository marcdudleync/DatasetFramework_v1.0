using System.Data;
using System.Data.Common;
using DatasetFramework.Core.Models;
using Microsoft.Extensions.Options;

namespace DatasetFramework.Core.Abstractions;

public abstract class BaseDataAdapter : Abstractions.IDataAdapter
{
    protected readonly IConnectionFactory _connectionFactory;
    protected readonly DatasetFrameworkOptions _options;

    protected BaseDataAdapter(IConnectionFactory connectionFactory, IOptions<DatasetFrameworkOptions> options)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }

    public virtual async Task<DataSet> ExecuteDataSetAsync(string storedProcedureName, IDictionary<string, object>? parameters = null, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = CreateCommand(connection, storedProcedureName, parameters);
        
        var dataSet = new DataSet();
        using var adapter = CreateDataAdapter(command);
        await Task.Run(() => adapter.Fill(dataSet), cancellationToken);
        
        return dataSet;
    }

    public virtual async Task<DataTable> ExecuteDataTableAsync(string storedProcedureName, IDictionary<string, object>? parameters = null, CancellationToken cancellationToken = default)
    {
        var dataSet = await ExecuteDataSetAsync(storedProcedureName, parameters, cancellationToken);
        return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : new DataTable();
    }

    public virtual async Task<int> ExecuteNonQueryAsync(string storedProcedureName, IDictionary<string, object>? parameters = null, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = CreateCommand(connection, storedProcedureName, parameters);
        
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public virtual async Task<object?> ExecuteScalarAsync(string storedProcedureName, IDictionary<string, object>? parameters = null, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var command = CreateCommand(connection, storedProcedureName, parameters);
        
        return await command.ExecuteScalarAsync(cancellationToken);
    }

    protected virtual DbCommand CreateCommand(DbConnection connection, string storedProcedureName, IDictionary<string, object>? parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = storedProcedureName;
        command.CommandType = CommandType.StoredProcedure;
        command.CommandTimeout = _options.CommandTimeout;

        if (parameters != null)
        {
            foreach (var param in parameters)
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = param.Key;
                parameter.Value = param.Value ?? DBNull.Value;
                command.Parameters.Add(parameter);
            }
        }

        return command;
    }

    protected abstract DbDataAdapter CreateDataAdapter(DbCommand command);
}
