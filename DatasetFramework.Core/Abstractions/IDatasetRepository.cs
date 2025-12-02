using System.Data;

namespace DatasetFramework.Core.Abstractions;

public interface IDatasetRepository<TEntity> where TEntity : class, IEntity
{
    Task<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(object id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TEntity>> ExecuteQueryAsync(string storedProcedureName, IDictionary<string, object>? parameters = null, CancellationToken cancellationToken = default);
    Task<DataSet> ExecuteDataSetAsync(string storedProcedureName, IDictionary<string, object>? parameters = null, CancellationToken cancellationToken = default);
}
