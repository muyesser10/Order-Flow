using Microsoft.AspNetCore.Http.HttpResults;

namespace OrderFlow.Api.Products;

public static class ProductEndpoints
{
    public static void Map(WebApplication app)
    {
        var products = app.MapGroup("/products");

        products.MapGet("/", (IProductCatalog catalog) => catalog.GetAll());
        products.MapGet("/{sku}", GetProductBySku);
        products.MapPost("/", CreateProduct);
    }

    private static Results<Ok<Product>, NotFound> GetProductBySku(string sku, IProductCatalog catalog)
    {
        var product = catalog.FindBySku(sku);

        if (product is null)
            return TypedResults.NotFound();

        return TypedResults.Ok(product);
    }

    private static Created<Product> CreateProduct(CreateProductRequest request, IProductCatalog catalog)
    {
        var product = catalog.Add(request.Name, request.Price);

        return TypedResults.Created($"/products/{product.Sku}", product);
    }
}