using OrderFlow.Api.Data;

namespace OrderFlow.Api.Products;

public class DatabaseProductCatalog : IProductCatalog
{
    private readonly OrderFlowDbContext _db;
    private readonly ILogger<DatabaseProductCatalog> _logger;

    public DatabaseProductCatalog(OrderFlowDbContext db, ILogger<DatabaseProductCatalog> logger)
    {
        _db = db;
        _logger = logger;
    }

    public IReadOnlyList<Product> GetAll(decimal? maxPrice = null)
{
    IQueryable<Product> query = _db.Products;                  

    if (maxPrice is not null)                                  
    {
        query = query.Where(p => p.Price <= maxPrice);         
    }

    var products = query.ToList();                             
    _logger.LogInformation("Returning {Count} products", products.Count);   
    return products;                                           
}

    public Product? FindBySku(string sku)
    {
        return _db.Products.FirstOrDefault(p => p.Sku == sku);
    }

    public Product Add(string name, decimal price)
    {
        var lastId = _db.Products.Any() ? _db.Products.Max(p => p.Id) : 0;
        var nextNumber = lastId + 1;
        var sku = $"PRD-{nextNumber:D4}";
        var product = new Product(sku, name, price);
        _db.Products.Add(product);
        _db.SaveChanges();
        return product;
    }
}