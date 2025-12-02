using DatasetFramework.Core.Abstractions;
using DatasetFramework.Example.Entities;

namespace DatasetFramework.Example.Services;

public class CustomerService
{
    private readonly IDatasetRepository<Customer> _repository;

    public CustomerService(IDatasetRepository<Customer> repository)
    {
        _repository = repository;
    }

    public async Task<Customer?> GetCustomerAsync(int id)
    {
        Console.WriteLine($"Fetching customer with ID: {id}");
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
        Console.WriteLine("Fetching all customers");
        return await _repository.GetAllAsync();
    }

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        Console.WriteLine($"Creating customer: {customer.Name}");
        return await _repository.CreateAsync(customer);
    }

    public async Task<Customer> UpdateCustomerAsync(Customer customer)
    {
        Console.WriteLine($"Updating customer ID: {customer.CustomerId}");
        return await _repository.UpdateAsync(customer);
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        Console.WriteLine($"Deleting customer with ID: {id}");
        return await _repository.DeleteAsync(id);
    }

    public async Task<IEnumerable<Customer>> SearchCustomersAsync(string searchTerm)
    {
        Console.WriteLine($"Searching for customers matching: {searchTerm}");
        var parameters = new Dictionary<string, object>
        {
            { "@SearchTerm", searchTerm }
        };
        return await _repository.ExecuteQueryAsync("usp_SearchCustomers", parameters);
    }
}
