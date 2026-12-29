namespace OrderFlow.Api.Customers;

public class InMemoryCustomerDirectory : ICustomerDirectory
{
    private readonly List<Customer> _customers = new List<Customer>
{
    new Customer("Alice Example", "alice@example.com"),
    new Customer("Bob Sample", "bob@example.com"),
    new Customer("Carol Demo", "carol@example.com")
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
