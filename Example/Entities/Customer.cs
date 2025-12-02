using DatasetFramework.Core.Abstractions;

namespace DatasetFramework.Example.Entities;

public class Customer : IEntity
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }

    public object GetId() => CustomerId;
}
