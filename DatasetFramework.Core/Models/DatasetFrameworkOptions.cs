namespace DatasetFramework.Core.Models;

public class DatasetFrameworkOptions
{
    public string ConnectionString { get; set; } = string.Empty;
    public int CommandTimeout { get; set; } = 30;
    public bool EnableLogging { get; set; } = false;
}
