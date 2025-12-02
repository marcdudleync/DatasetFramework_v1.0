using System.Data.Common;
using Microsoft.Data.SqlClient;
using DatasetFramework.Core.Abstractions;
using DatasetFramework.Core.Services;
using Microsoft.Extensions.Options;
using DatasetFramework.Core.Models;

namespace DatasetFramework.SqlServer;

public class SqlServerDataAdapter : BaseDataAdapter
{
    public SqlServerDataAdapter(IConnectionFactory connectionFactory, IOptions<DatasetFrameworkOptions> options) 
        : base(connectionFactory, options)
    {
    }

    protected override DbDataAdapter CreateDataAdapter(DbCommand command)
    {
        if (command is SqlCommand sqlCommand)
        {
            return new SqlDataAdapter(sqlCommand);
        }
        
        throw new InvalidOperationException("Command must be a SqlCommand for SqlServerDataAdapter");
    }
}
