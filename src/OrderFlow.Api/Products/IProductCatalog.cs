namespace OrderFlow.Api.Products;

public interface IProductCatalog
{
    Task<IReadOnlyList<Product>> GetAllAsync(decimal? maxPrice = null);

    Task<Product?> FindBySkuAsync(string sku);

    Task<Product> AddAsync(string name, decimal price);

    Task<bool> DeactivateAsync(string sku);
}