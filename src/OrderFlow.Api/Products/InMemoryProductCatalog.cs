namespace OrderFlow.Api.Products;

public class InMemoryProductCatalog : IProductCatalog
{
    private readonly List<Product> _products = new List<Product>
    {
        new Product("PEN-001", "Pen", 12.50m),
        new Product("NTB-001", "Notebook", 45.00m),
        new Product("BAG-001", "Backpack", 750.00m)
    };

    public IReadOnlyList<Product> GetAll() => _products;
}