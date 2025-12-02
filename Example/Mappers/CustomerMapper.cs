using System.Data;
using DatasetFramework.Core.Abstractions;
using DatasetFramework.Example.Entities;

namespace DatasetFramework.Example.Mappers;

public class CustomerMapper : IDatasetMapper<Customer>
{
    public Customer MapFromDataRow(DataRow row)
    {
        return new Customer
        {
            CustomerId = Convert.ToInt32(row["CustomerId"]),
            Name = row["Name"]?.ToString() ?? string.Empty,
            Email = row["Email"]?.ToString() ?? string.Empty,
            CreatedDate = row["CreatedDate"] != DBNull.Value 
                ? Convert.ToDateTime(row["CreatedDate"]) 
                : DateTime.MinValue
        };
    }

    public DataTable MapToDataTable(Customer entity)
    {
        var table = CreateCustomerDataTable();
        AddCustomerRow(table, entity);
        return table;
    }

    public DataTable MapToDataTable(IEnumerable<Customer> entities)
    {
        var table = CreateCustomerDataTable();
        foreach (var entity in entities)
        {
            AddCustomerRow(table, entity);
        }
        return table;
    }

    private static DataTable CreateCustomerDataTable()
    {
        var table = new DataTable();
        table.Columns.Add("CustomerId", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Email", typeof(string));
        table.Columns.Add("CreatedDate", typeof(DateTime));
        return table;
    }

    private static void AddCustomerRow(DataTable table, Customer entity)
    {
        var row = table.NewRow();
        row["CustomerId"] = entity.CustomerId;
        row["Name"] = entity.Name;
        row["Email"] = entity.Email;
        row["CreatedDate"] = entity.CreatedDate;
        table.Rows.Add(row);
    }
}
