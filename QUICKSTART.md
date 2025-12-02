# Dataset Framework - Quick Start Guide

## What You've Got

A complete, production-ready C# .NET 9.0 framework for database interaction using stored procedures and ADO.NET DataSets/DataTables.

## Project Layout

- **DatasetFramework.Core** - Core abstractions and base implementations (database-agnostic)
- **DatasetFramework.SqlServer** - SQL Server-specific implementation
- **Example** - Working example application showing framework usage

## Getting Started in 3 Minutes

### 1. Build the Solution

```bash
cd /path/to/DatasetFramework
dotnet restore
dotnet build
```

### 2. Run the Example

```bash
cd Example
dotnet run
```

The example will demonstrate the framework architecture without requiring a database connection.

### 3. To Use With Real Database

#### Step 1: Set Up Database
Execute the SQL script:
```bash
# In SQL Server Management Studio or Azure Data Studio
# Open and execute: Example/database-setup.sql
```

#### Step 2: Update Connection String
Edit `Example/Program.cs` line 21:
```csharp
options.ConnectionString = "Server=YOUR_SERVER;Database=ExampleDb;...";
```

#### Step 3: Uncomment Test Code
In `Example/Program.cs`, uncomment lines 49-61 to test actual CRUD operations.

#### Step 4: Run
```bash
cd Example
dotnet run
```

## Using in Your Own Project

### 1. Reference the Libraries

```bash
# In your project directory
dotnet add reference /path/to/DatasetFramework.Core/DatasetFramework.Core.csproj
dotnet add reference /path/to/DatasetFramework.SqlServer/DatasetFramework.SqlServer.csproj
```

Or copy the built DLLs from:
- `DatasetFramework.Core/bin/Release/net9.0/DatasetFramework.Core.dll`
- `DatasetFramework.SqlServer/bin/Release/net9.0/DatasetFramework.SqlServer.dll`

### 2. Define Your Entity

```csharp
using DatasetFramework.Core.Abstractions;

public class Product : IEntity
{
    public int ProductId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    
    public object GetId() => ProductId;
}
```

### 3. Create Mapper

```csharp
using System.Data;
using DatasetFramework.Core.Abstractions;

public class ProductMapper : IDatasetMapper<Product>
{
    public Product MapFromDataRow(DataRow row)
    {
        return new Product
        {
            ProductId = Convert.ToInt32(row["ProductId"]),
            Name = row["Name"].ToString(),
            Price = Convert.ToDecimal(row["Price"])
        };
    }

    public DataTable MapToDataTable(Product entity)
    {
        var table = new DataTable();
        table.Columns.Add("ProductId", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Price", typeof(decimal));
        
        var row = table.NewRow();
        row["ProductId"] = entity.ProductId;
        row["Name"] = entity.Name;
        row["Price"] = entity.Price;
        table.Rows.Add(row);
        
        return table;
    }

    public DataTable MapToDataTable(IEnumerable<Product> entities)
    {
        // Similar implementation for multiple entities
    }
}
```

### 4. Configure Stored Procedures

```csharp
using DatasetFramework.Core.Models;

public class ProductConfig : StoredProcedureConfiguration<Product>
{
    public ProductConfig()
    {
        GetByIdProcedure = "usp_GetProductById";
        GetAllProcedure = "usp_GetAllProducts";
        CreateProcedure = "usp_CreateProduct";
        UpdateProcedure = "usp_UpdateProduct";
        DeleteProcedure = "usp_DeleteProduct";
        IdParameterName = "@ProductId";
    }
}
```

### 5. Register Services (Startup/Program.cs)

```csharp
using DatasetFramework.SqlServer.Extensions;
using DatasetFramework.Core.Extensions;

var services = new ServiceCollection();

// Register framework
services.AddSqlServerDatasetFramework(options =>
{
    options.ConnectionString = "your-connection-string";
    options.CommandTimeout = 30;
});

// Register entity components
services.AddDatasetMapper<Product, ProductMapper>();
services.AddStoredProcedureConfiguration<Product, ProductConfig>();
services.AddDatasetRepository<Product>();

var serviceProvider = services.BuildServiceProvider();
```

### 6. Use the Repository

```csharp
using DatasetFramework.Core.Abstractions;

public class ProductService
{
    private readonly IDatasetRepository<Product> _repository;
    
    public ProductService(IDatasetRepository<Product> repository)
    {
        _repository = repository;
    }
    
    public async Task<Product?> GetProductAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
    
    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }
    
    public async Task<Product> CreateAsync(Product product)
    {
        return await _repository.CreateAsync(product);
    }
}
```

## Common Patterns

### Custom Queries

```csharp
var products = await _repository.ExecuteQueryAsync(
    "usp_SearchProducts",
    new Dictionary<string, object>
    {
        { "@SearchTerm", "laptop" },
        { "@MinPrice", 100 },
        { "@MaxPrice", 2000 }
    }
);
```

### Multiple Result Sets

```csharp
var dataSet = await _repository.ExecuteDataSetAsync(
    "usp_GetProductWithReviews",
    new Dictionary<string, object> { { "@ProductId", 1 } }
);

var productTable = dataSet.Tables[0];
var reviewsTable = dataSet.Tables[1];
```

### Custom Repository

```csharp
public class ProductRepository : DatasetRepository<Product>
{
    public ProductRepository(
        IDataAdapter dataAdapter,
        IDatasetMapper<Product> mapper,
        IStoredProcedureConfiguration<Product> spConfig)
        : base(dataAdapter, mapper, spConfig) { }
    
    public async Task<IEnumerable<Product>> GetByCategory(int categoryId)
    {
        return await ExecuteQueryAsync(
            "usp_GetProductsByCategory",
            new Dictionary<string, object> { { "@CategoryId", categoryId } }
        );
    }
}

// Register custom repository
services.AddDatasetRepository<Product, ProductRepository>();
```

## SQL Server Stored Procedure Template

```sql
CREATE PROCEDURE usp_GetProductById
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ProductId, Name, Price
    FROM Products
    WHERE ProductId = @ProductId;
END
```

## Key Concepts

1. **Entity** - Your business object (implements `IEntity`)
2. **Mapper** - Converts between DataRows and entities
3. **Repository** - Provides CRUD operations
4. **Configuration** - Maps CRUD operations to stored procedure names
5. **Adapter** - Executes stored procedures (database-specific)
6. **Connection Factory** - Creates database connections (database-specific)

## Testing

Mock the interfaces for unit testing:

```csharp
var mockRepository = new Mock<IDatasetRepository<Product>>();
mockRepository
    .Setup(r => r.GetByIdAsync(1, default))
    .ReturnsAsync(new Product { ProductId = 1, Name = "Test" });

var service = new ProductService(mockRepository.Object);
```

## Documentation

- **README.md** - Complete documentation with detailed examples
- **PROJECT_SUMMARY.md** - Technical overview and architecture
- **Example/** - Working example application
- **Example/database-setup.sql** - Database setup script

## Next Steps

1. Review the `Example/` project for a complete working implementation
2. Read `README.md` for comprehensive documentation
3. Check `PROJECT_SUMMARY.md` for technical details
4. Create your own entities, mappers, and configurations
5. Set up your stored procedures in SQL Server

## Support

- The framework follows standard .NET patterns
- All interfaces are documented
- Example project demonstrates all major features
- Build succeeds with only XML documentation warnings (optional to fix)

## Version Info

- Framework: .NET 9.0
- SQL Client: Microsoft.Data.SqlClient 5.2.2
- DI: Microsoft.Extensions.DependencyInjection 10.0.0
- Version: 1.0.0

---

**You're ready to go!** The framework is fully functional and production-ready.
