using System.Data;
using DatasetFramework.Core.Models;

namespace DatasetFramework.Core.Services;

public class DatasetRepository<TEntity> : Abstractions.IDatasetRepository<TEntity> 
    where TEntity : class, Abstractions.IEntity
{
    protected readonly Abstractions.IDataAdapter _dataAdapter;
    protected readonly Abstractions.IDatasetMapper<TEntity> _mapper;
    protected readonly Abstractions.IStoredProcedureConfiguration<TEntity> _spConfig;

    public DatasetRepository(
        Abstractions.IDataAdapter dataAdapter, 
        Abstractions.IDatasetMapper<TEntity> mapper,
        Abstractions.IStoredProcedureConfiguration<TEntity> spConfig)
    {
        _dataAdapter = dataAdapter ?? throw new ArgumentNullException(nameof(dataAdapter));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _spConfig = spConfig ?? throw new ArgumentNullException(nameof(spConfig));
    }

    public virtual async Task<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_spConfig.GetByIdProcedure))
            throw new InvalidOperationException($"GetByIdProcedure is not configured for {typeof(TEntity).Name}");

        var parameters = new Dictionary<string, object>
        {
            { _spConfig.IdParameterName, id }
        };

        var dataTable = await _dataAdapter.ExecuteDataTableAsync(_spConfig.GetByIdProcedure, parameters, cancellationToken);
        
        if (dataTable.Rows.Count == 0)
            return null;

        return _mapper.MapFromDataRow(dataTable.Rows[0]);
    }

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_spConfig.GetAllProcedure))
            throw new InvalidOperationException($"GetAllProcedure is not configured for {typeof(TEntity).Name}");

        var dataTable = await _dataAdapter.ExecuteDataTableAsync(_spConfig.GetAllProcedure, null, cancellationToken);
        
        var entities = new List<TEntity>();
        foreach (DataRow row in dataTable.Rows)
        {
            entities.Add(_mapper.MapFromDataRow(row));
        }

        return entities;
    }

    public virtual async Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        if (string.IsNullOrWhiteSpace(_spConfig.CreateProcedure))
            throw new InvalidOperationException($"CreateProcedure is not configured for {typeof(TEntity).Name}");

        var dataTable = _mapper.MapToDataTable(entity);
        var parameters = ConvertDataTableToParameters(dataTable);

        var result = await _dataAdapter.ExecuteDataTableAsync(_spConfig.CreateProcedure, parameters, cancellationToken);
        
        if (result.Rows.Count > 0)
            return _mapper.MapFromDataRow(result.Rows[0]);

        return entity;
    }

    public virtual async Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        if (string.IsNullOrWhiteSpace(_spConfig.UpdateProcedure))
            throw new InvalidOperationException($"UpdateProcedure is not configured for {typeof(TEntity).Name}");

        var dataTable = _mapper.MapToDataTable(entity);
        var parameters = ConvertDataTableToParameters(dataTable);

        var result = await _dataAdapter.ExecuteDataTableAsync(_spConfig.UpdateProcedure, parameters, cancellationToken);
        
        if (result.Rows.Count > 0)
            return _mapper.MapFromDataRow(result.Rows[0]);

        return entity;
    }

    public virtual async Task<bool> DeleteAsync(object id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_spConfig.DeleteProcedure))
            throw new InvalidOperationException($"DeleteProcedure is not configured for {typeof(TEntity).Name}");

        var parameters = new Dictionary<string, object>
        {
            { _spConfig.IdParameterName, id }
        };

        var rowsAffected = await _dataAdapter.ExecuteNonQueryAsync(_spConfig.DeleteProcedure, parameters, cancellationToken);
        return rowsAffected > 0;
    }

    public virtual async Task<IEnumerable<TEntity>> ExecuteQueryAsync(string storedProcedureName, IDictionary<string, object>? parameters = null, CancellationToken cancellationToken = default)
    {
        var dataTable = await _dataAdapter.ExecuteDataTableAsync(storedProcedureName, parameters, cancellationToken);
        
        var entities = new List<TEntity>();
        foreach (DataRow row in dataTable.Rows)
        {
            entities.Add(_mapper.MapFromDataRow(row));
        }

        return entities;
    }

    public virtual async Task<DataSet> ExecuteDataSetAsync(string storedProcedureName, IDictionary<string, object>? parameters = null, CancellationToken cancellationToken = default)
    {
        return await _dataAdapter.ExecuteDataSetAsync(storedProcedureName, parameters, cancellationToken);
    }

    protected virtual Dictionary<string, object> ConvertDataTableToParameters(DataTable dataTable)
    {
        var parameters = new Dictionary<string, object>();
        
        if (dataTable.Rows.Count > 0)
        {
            var row = dataTable.Rows[0];
            foreach (DataColumn column in dataTable.Columns)
            {
                parameters[$"@{column.ColumnName}"] = row[column] ?? DBNull.Value;
            }
        }

        return parameters;
    }
}
