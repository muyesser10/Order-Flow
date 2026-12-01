namespace OrderFlow.Api.Products;

public interface IProductCatalog
{
    IReadOnlyList<Product> GetAll();
}