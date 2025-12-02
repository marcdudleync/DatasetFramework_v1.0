using DatasetFramework.Core.Extensions;
using DatasetFramework.Example.Configuration;
using DatasetFramework.Example.Entities;
using DatasetFramework.Example.Mappers;
using DatasetFramework.Example.Services;
using DatasetFramework.SqlServer.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace DatasetFramework.Example;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Dataset Framework Example ===\n");

        // Setup dependency injection
        var services = new ServiceCollection();

        // Configure the Dataset Framework for SQL Server
        services.AddSqlServerDatasetFramework(options =>
        {
            // Use a connection string that would typically come from configuration
            options.ConnectionString = "Server=localhost;Database=ExampleDb;Integrated Security=true;TrustServerCertificate=true;";
            options.CommandTimeout = 30;
            options.EnableLogging = true;
        });

        // Register entity-specific components for Customer
        services.AddDatasetMapper<Customer, CustomerMapper>();
        services.AddStoredProcedureConfiguration<Customer, CustomerStoredProcedureConfiguration>();
        services.AddDatasetRepository<Customer>();

        // Register application services
        services.AddScoped<CustomerService>();

        // Build service provider
        var serviceProvider = services.BuildServiceProvider();

        // Example usage
        Console.WriteLine("This example demonstrates the Dataset Framework architecture.");
        Console.WriteLine("\nTo use this example:");
        Console.WriteLine("1. Create a SQL Server database named 'ExampleDb'");
        Console.WriteLine("2. Create the Customers table");
        Console.WriteLine("3. Create the required stored procedures");
        Console.WriteLine("\nRefer to the README.md for SQL scripts.\n");

        // Demonstrate service retrieval (would fail without database)
        try
        {
            var customerService = serviceProvider.GetRequiredService<CustomerService>();
            Console.WriteLine("✓ CustomerService successfully registered");
            Console.WriteLine("✓ All dependencies resolved correctly");
            
            // Uncomment the following to test actual database operations:
            /*
            var newCustomer = new Customer
            {
                Name = "John Doe",
                Email = "john.doe@example.com",
                CreatedDate = DateTime.Now
            };
            
            var created = await customerService.CreateCustomerAsync(newCustomer);
            Console.WriteLine($"Created customer with ID: {created.CustomerId}");
            
            var retrieved = await customerService.GetCustomerAsync(created.CustomerId);
            Console.WriteLine($"Retrieved customer: {retrieved?.Name}");
            
            var all = await customerService.GetAllCustomersAsync();
            Console.WriteLine($"Total customers: {all.Count()}");
            */
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine("Note: This is expected if the database is not configured.");
        }

        Console.WriteLine("\n=== Example Complete ===");
    }
}
