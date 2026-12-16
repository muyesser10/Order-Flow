namespace OrderFlow.Api.Products;

public class InMemoryProductCatalog : IProductCatalog
{
    private readonly List<Product> _products = new List<Product>
    {
        new Product("PEN-001", "Pen", 12.50m),
        new Product("NTB-001", "Notebook", 45.00m),
        new Product("BAG-001", "Backpack", 750.00m)
    };
    private int _lastNumber = 0;

    private readonly ILogger<InMemoryProductCatalog> _logger;

    public InMemoryProductCatalog(ILogger<InMemoryProductCatalog> logger)
    {
        _logger = logger;
    }

    public IReadOnlyList<Product> GetAll()
    {
        _logger.LogInformation("Returning {Count} products", _products.Count);
        return _products;
    }

    public Product? FindBySku(string sku)
    {
        return _products.FirstOrDefault(product =>
            string.Equals(product.Sku, sku, StringComparison.OrdinalIgnoreCase));
    }

    public Product Add(string name, decimal price)
    {
        _lastNumber++;
        var sku = $"PRD-{_lastNumber:D4}";
        var product = new Product(sku, name, price);
        _products.Add(product);
        return product;
    }
}