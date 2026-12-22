namespace OrderFlow.Api.Products;

public interface IProductCatalog
{
    IReadOnlyList<Product> GetAll(decimal? maxPrice = null);

    Product? FindBySku(string sku);

    Product Add(string name, decimal price);
}