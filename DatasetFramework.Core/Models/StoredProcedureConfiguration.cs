using DatasetFramework.Core.Abstractions;

namespace DatasetFramework.Core.Models;

public abstract class StoredProcedureConfiguration<TEntity> : IStoredProcedureConfiguration<TEntity> 
    where TEntity : class, IEntity
{
    public virtual string GetByIdProcedure { get; protected set; } = string.Empty;
    public virtual string GetAllProcedure { get; protected set; } = string.Empty;
    public virtual string CreateProcedure { get; protected set; } = string.Empty;
    public virtual string UpdateProcedure { get; protected set; } = string.Empty;
    public virtual string DeleteProcedure { get; protected set; } = string.Empty;
    public virtual string IdParameterName { get; protected set; } = "@Id";
}
