using Microsoft.AspNetCore.Http.HttpResults;

namespace OrderFlow.Api.Products;

public static class ProductEndpoints
{
    public static void Map(WebApplication app)
    {
        var products = app.MapGroup("/products")
            .WithTags("Products");

        products.MapGet("/", (IProductCatalog catalog, decimal? maxPrice) => catalog.GetAll(maxPrice));
        products.MapGet("/{sku}", GetProductBySku);
        products.MapPost("/", CreateProduct)
            .ProducesValidationProblem();
    }

    private static Results<Ok<Product>, NotFound> GetProductBySku(string sku, IProductCatalog catalog)
    {
        var product = catalog.FindBySku(sku);

        if (product is null)
            return TypedResults.NotFound();

        return TypedResults.Ok(product);
    }

    // Validation rules live on CreateProductRequest; invalid requests never reach this method.
    private static Created<Product> CreateProduct(CreateProductRequest request, IProductCatalog catalog)
    {
        var product = catalog.Add(request.Name, request.Price);
        return TypedResults.Created($"/products/{product.Sku}", product);
    }
}