namespace OrderFlow.Api.Customers;

public class InMemoryCustomerDirectory : ICustomerDirectory
{
    private readonly List<Customer> _customers = new List<Customer>
    {
        new Customer("CUS-001", "Alice Example", "alice@example.com"),
        new Customer("CUS-002", "Bob Sample", "bob@example.com"),
        new Customer("CUS-003", "Carol Demo", "carol@example.com")
    };

    private readonly ILogger<InMemoryCustomerDirectory> _logger;

    public InMemoryCustomerDirectory(ILogger<InMemoryCustomerDirectory> logger)
    {
        _logger = logger;
    }

    public IReadOnlyList<Customer> GetAll()
    {
        _logger.LogInformation("Returning {Count} customers", _customers.Count);
        return _customers;
    }
}
