using Microsoft.AspNetCore.Http.HttpResults;

namespace OrderFlow.Api.Products;

public static class ProductEndpoints
{
    public static void Map(WebApplication app)
    {
        var products = app.MapGroup("/products")
            .WithTags("Products");

        products.MapGet("/", async (IProductCatalog catalog, decimal? maxPrice) => await catalog.GetAllAsync(maxPrice));
        products.MapGet("/{sku}", GetProductBySku);
        products.MapDelete("/{sku}", DeactivateProduct).RequireAuthorization();  
        products.MapPost("/", CreateProduct)
            .ProducesValidationProblem().RequireAuthorization();
    }

    private static async Task<Results<Ok<Product>, NotFound>> GetProductBySku(string sku, IProductCatalog catalog)
    {
        var product = await catalog.FindBySkuAsync(sku);

        if (product is null)
            return TypedResults.NotFound();

        return TypedResults.Ok(product);
    }

    private static async Task<Results<NoContent, NotFound>> DeactivateProduct(string sku, IProductCatalog catalog)
    {
        var deactivated = await catalog.DeactivateAsync(sku);            
        if (!deactivated)                                                 
        {
            return TypedResults.NotFound();                               
        }

        return TypedResults.NoContent();                                  
    }

    // Validation rules live on CreateProductRequest; invalid requests never reach this method.
    private static async Task<Created<Product>> CreateProduct(CreateProductRequest request, IProductCatalog catalog)
    {
        var product = await catalog.AddAsync(request.Name, request.Price);
        return TypedResults.Created($"/products/{product.Sku}", product);
    }
}