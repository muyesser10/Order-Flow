using Microsoft.EntityFrameworkCore;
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

    public async Task<IReadOnlyList<Product>> GetAllAsync(decimal? maxPrice = null)
    {
        IQueryable<Product> query = _db.Products.AsNoTracking().Where(p => p.IsActive);

        if (maxPrice is not null)
        {
            query = query.Where(p => p.Price <= maxPrice);
        }

        var products = await query.ToListAsync();
        _logger.LogInformation("Returning {Count} products", products.Count);
        return products;
    }

    public async Task<Product?> FindBySkuAsync(string sku)
    {
        return await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Sku == sku && p.IsActive);
    }

    public async Task<Product> AddAsync(string name, decimal price)
    {
        var lastId = await _db.Products.AnyAsync() ? await _db.Products.MaxAsync(p => p.Id) : 0;
        var nextNumber = lastId + 1;
        var sku = $"PRD-{nextNumber:D4}";
        var product = new Product(sku, name, price);
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeactivateAsync(string sku)
    {
        // Tracked on purpose (no AsNoTracking): the change below must be saved.
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Sku == sku && p.IsActive);
        if (product is null)
        {
            return false;
        }

        product.IsActive = false;
        await _db.SaveChangesAsync();
        return true;
    }
}