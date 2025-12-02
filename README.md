# Dataset Framework

A Dataset-based framework for interacting with databases using stored procedures and ADO.NET DataSets/DataTables.

## Overview

The Dataset Framework is a toolkit that can be used to manage database interactions. It abstracts away the database and allows developers to become more focused on application architecture, design, implementation, and testing. Stored Procedures are the major gateway of database interaction, allowing development teams and database teams to use their particular area of expertise in an effective and efficient manner.

## Features

- **Entity-Based System**: Performs data operations on entities on behalf of the application developer
- **Stored Procedure Integration**: Uses stored procedures as the primary method of database interaction
- **ADO.NET Foundation**: Built on DataSets and DataTables for robust data handling
- **Dependency Injection**: Fully supports modern .NET dependency injection patterns
- **CRUD Abstraction**: Abstracts away standard CRUD operations
- **Extensible**: Easy to extend for custom database providers

## Architecture

The framework consists of two main projects:

### DatasetFramework.Core
Core abstractions and base implementations that are database-agnostic.

**Key Abstractions:**
- `IEntity` - Marker interface for entities
- `IDatasetRepository<TEntity>` - Repository pattern for CRUD operations
- `IDataAdapter` - Database adapter for executing stored procedures
- `IDatasetMapper<TEntity>` - Maps between DataRows and entities
- `IStoredProcedureConfiguration<TEntity>` - Configures stored procedure names
- `IConnectionFactory` - Factory for creating database connections

### DatasetFramework.SqlServer
SQL Server-specific implementation.

**Key Classes:**
- `SqlServerConnectionFactory` - Creates SQL Server connections
- `SqlServerDataAdapter` - SQL Server implementation of IDataAdapter

## Installation

```bash
dotnet add package DatasetFramework.Core
dotnet add package DatasetFramework.SqlServer
```

## Quick Start

### 1. Define Your Entity

```csharp
using DatasetFramework.Core.Abstractions;

public class Customer : IEntity
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }

    public object GetId() => CustomerId;
}
```

### 2. Create a Mapper

```csharp
using System.Data;
using DatasetFramework.Core.Abstractions;

public class CustomerMapper : IDatasetMapper<Customer>
{
    public Customer MapFromDataRow(DataRow row)
    {
        return new Customer
        {
            CustomerId = Convert.ToInt32(row["CustomerId"]),
            Name = row["Name"].ToString(),
            Email = row["Email"].ToString()
        };
    }

    public DataTable MapToDataTable(Customer entity)
    {
        var table = new DataTable();
        table.Columns.Add("CustomerId", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Email", typeof(string));

        var row = table.NewRow();
        row["CustomerId"] = entity.CustomerId;
        row["Name"] = entity.Name;
        row["Email"] = entity.Email;
        table.Rows.Add(row);

        return table;
    }

    public DataTable MapToDataTable(IEnumerable<Customer> entities)
    {
        var table = new DataTable();
        table.Columns.Add("CustomerId", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Email", typeof(string));

        foreach (var entity in entities)
        {
            var row = table.NewRow();
            row["CustomerId"] = entity.CustomerId;
            row["Name"] = entity.Name;
            row["Email"] = entity.Email;
            table.Rows.Add(row);
        }

        return table;
    }
}
```

### 3. Configure Stored Procedures

```csharp
using DatasetFramework.Core.Models;

public class CustomerStoredProcedureConfiguration : StoredProcedureConfiguration<Customer>
{
    public CustomerStoredProcedureConfiguration()
    {
        GetByIdProcedure = "usp_GetCustomerById";
        GetAllProcedure = "usp_GetAllCustomers";
        CreateProcedure = "usp_CreateCustomer";
        UpdateProcedure = "usp_UpdateCustomer";
        DeleteProcedure = "usp_DeleteCustomer";
        IdParameterName = "@CustomerId";
    }
}
```

### 4. Register Services

```csharp
using DatasetFramework.SqlServer.Extensions;
using DatasetFramework.Core.Extensions;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

// Configure the framework
services.AddSqlServerDatasetFramework(options =>
{
    options.ConnectionString = "Server=localhost;Database=MyDb;Integrated Security=true;";
    options.CommandTimeout = 30;
    options.EnableLogging = true;
});

// Register entity-specific services
services.AddDatasetMapper<Customer, CustomerMapper>();
services.AddStoredProcedureConfiguration<Customer, CustomerStoredProcedureConfiguration>();
services.AddDatasetRepository<Customer>();

var serviceProvider = services.BuildServiceProvider();
```

### 5. Use the Repository

```csharp
using DatasetFramework.Core.Abstractions;

public class CustomerService
{
    private readonly IDatasetRepository<Customer> _repository;

    public CustomerService(IDatasetRepository<Customer> repository)
    {
        _repository = repository;
    }

    public async Task<Customer?> GetCustomerAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        return await _repository.CreateAsync(customer);
    }

    public async Task<Customer> UpdateCustomerAsync(Customer customer)
    {
        return await _repository.UpdateAsync(customer);
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    // Execute custom stored procedures
    public async Task<IEnumerable<Customer>> SearchCustomersAsync(string searchTerm)
    {
        var parameters = new Dictionary<string, object>
        {
            { "@SearchTerm", searchTerm }
        };

        return await _repository.ExecuteQueryAsync("usp_SearchCustomers", parameters);
    }
}
```

## Advanced Usage

### Custom Repository Implementation

```csharp
using DatasetFramework.Core.Services;
using DatasetFramework.Core.Abstractions;

public class CustomerRepository : DatasetRepository<Customer>
{
    public CustomerRepository(
        IDataAdapter dataAdapter,
        IDatasetMapper<Customer> mapper,
        IStoredProcedureConfiguration<Customer> spConfig)
        : base(dataAdapter, mapper, spConfig)
    {
    }

    public async Task<IEnumerable<Customer>> GetActiveCustomersAsync(CancellationToken cancellationToken = default)
    {
        return await ExecuteQueryAsync("usp_GetActiveCustomers", null, cancellationToken);
    }
}

// Register the custom repository
services.AddDatasetRepository<Customer, CustomerRepository>();
```

### Working with Multiple Result Sets

```csharp
var dataSet = await _repository.ExecuteDataSetAsync("usp_GetCustomerWithOrders", parameters);

// Process multiple tables
var customerTable = dataSet.Tables[0];
var ordersTable = dataSet.Tables[1];
```

## Database Requirements

Your stored procedures should follow these conventions:

### GetById Stored Procedure
```sql
CREATE PROCEDURE usp_GetCustomerById
    @CustomerId INT
AS
BEGIN
    SELECT CustomerId, Name, Email
    FROM Customers
    WHERE CustomerId = @CustomerId;
END
```

### GetAll Stored Procedure
```sql
CREATE PROCEDURE usp_GetAllCustomers
AS
BEGIN
    SELECT CustomerId, Name, Email
    FROM Customers;
END
```

### Create Stored Procedure
```sql
CREATE PROCEDURE usp_CreateCustomer
    @Name NVARCHAR(100),
    @Email NVARCHAR(100)
AS
BEGIN
    INSERT INTO Customers (Name, Email)
    VALUES (@Name, @Email);
    
    SELECT CustomerId, Name, Email
    FROM Customers
    WHERE CustomerId = SCOPE_IDENTITY();
END
```

### Update Stored Procedure
```sql
CREATE PROCEDURE usp_UpdateCustomer
    @CustomerId INT,
    @Name NVARCHAR(100),
    @Email NVARCHAR(100)
AS
BEGIN
    UPDATE Customers
    SET Name = @Name, Email = @Email
    WHERE CustomerId = @CustomerId;
    
    SELECT CustomerId, Name, Email
    FROM Customers
    WHERE CustomerId = @CustomerId;
END
```

### Delete Stored Procedure
```sql
CREATE PROCEDURE usp_DeleteCustomer
    @CustomerId INT
AS
BEGIN
    DELETE FROM Customers
    WHERE CustomerId = @CustomerId;
END
```

## Extension Points

The framework is designed to be extended for:

- **Other Database Providers**: Implement `IConnectionFactory` and extend `BaseDataAdapter`
- **Custom Mapping Logic**: Implement `IDatasetMapper<TEntity>`
- **Custom Repository Behavior**: Extend `DatasetRepository<TEntity>`
- **Complex Stored Procedure Patterns**: Use `ExecuteDataSetAsync` for advanced scenarios

## Benefits

- **Separation of Concerns**: Database team handles stored procedures, development team handles application logic
- **Type Safety**: Strong typing through entities and generics
- **Testability**: All abstractions are interface-based for easy mocking
- **Performance**: Leverages compiled stored procedures for optimal performance
- **Flexibility**: Works with complex stored procedures and multiple result sets
- **Modern .NET**: Built for .NET Core with async/await and dependency injection

## License

MIT License

## Contributing

Contributions are welcome! Please feel free to submit pull requests or open issues.
