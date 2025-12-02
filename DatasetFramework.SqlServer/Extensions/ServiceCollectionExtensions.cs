using DatasetFramework.Core.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace DatasetFramework.SqlServer.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSqlServerDatasetFramework(
        this IServiceCollection services,
        Action<Core.Models.DatasetFrameworkOptions> configureOptions)
    {
        services.AddDatasetFramework(configureOptions);
        services.AddConnectionFactory<SqlServerConnectionFactory>();
        services.AddDataAdapter<SqlServerDataAdapter>();
        
        return services;
    }
}
