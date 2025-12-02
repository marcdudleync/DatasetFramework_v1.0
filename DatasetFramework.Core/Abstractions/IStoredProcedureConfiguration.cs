namespace DatasetFramework.Core.Abstractions;

public interface IStoredProcedureConfiguration<TEntity> where TEntity : class, IEntity
{
    string GetByIdProcedure { get; }
    string GetAllProcedure { get; }
    string CreateProcedure { get; }
    string UpdateProcedure { get; }
    string DeleteProcedure { get; }
    string IdParameterName { get; }
}
