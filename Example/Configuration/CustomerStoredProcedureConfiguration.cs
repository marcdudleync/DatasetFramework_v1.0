using DatasetFramework.Core.Models;
using DatasetFramework.Example.Entities;

namespace DatasetFramework.Example.Configuration;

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
