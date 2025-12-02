using System.Data;

namespace DatasetFramework.Core.Abstractions;

public interface IDatasetMapper<TEntity> where TEntity : class, IEntity
{
    TEntity MapFromDataRow(DataRow row);
    DataTable MapToDataTable(TEntity entity);
    DataTable MapToDataTable(IEnumerable<TEntity> entities);
}
