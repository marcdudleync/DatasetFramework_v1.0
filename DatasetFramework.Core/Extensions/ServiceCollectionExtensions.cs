using DatasetFramework.Core.Abstractions;
using DatasetFramework.Core.Models;
using DatasetFramework.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DatasetFramework.Core.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatasetFramework(
        this IServiceCollection services, 
        Action<DatasetFrameworkOptions> configureOptions)
    {
        if (services == null)
            throw new ArgumentNullException(nameof(services));

        if (configureOptions == null)
            throw new ArgumentNullException(nameof(configureOptions));

        services.Configure(configureOptions);
        
        return services;
    }

    public static IServiceCollection AddDatasetRepository<TEntity, TRepository>(
        this IServiceCollection services)
        where TEntity : class, IEntity
        where TRepository : class, IDatasetRepository<TEntity>
    {
        services.TryAddScoped<IDatasetRepository<TEntity>, TRepository>();
        return services;
    }

    public static IServiceCollection AddDatasetRepository<TEntity>(
        this IServiceCollection services)
        where TEntity : class, IEntity
    {
        services.TryAddScoped<IDatasetRepository<TEntity>, DatasetRepository<TEntity>>();
        return services;
    }

    public static IServiceCollection AddDatasetMapper<TEntity, TMapper>(
        this IServiceCollection services)
        where TEntity : class, IEntity
        where TMapper : class, IDatasetMapper<TEntity>
    {
        services.TryAddScoped<IDatasetMapper<TEntity>, TMapper>();
        return services;
    }

    public static IServiceCollection AddStoredProcedureConfiguration<TEntity, TConfiguration>(
        this IServiceCollection services)
        where TEntity : class, IEntity
        where TConfiguration : class, IStoredProcedureConfiguration<TEntity>
    {
        services.TryAddSingleton<IStoredProcedureConfiguration<TEntity>, TConfiguration>();
        return services;
    }

    public static IServiceCollection AddConnectionFactory<TFactory>(
        this IServiceCollection services)
        where TFactory : class, IConnectionFactory
    {
        services.TryAddScoped<IConnectionFactory, TFactory>();
        return services;
    }

    public static IServiceCollection AddDataAdapter<TAdapter>(
        this IServiceCollection services)
        where TAdapter : class, IDataAdapter
    {
        services.TryAddScoped<IDataAdapter, TAdapter>();
        return services;
    }
}
