using Microsoft.AspNetCore.Http.HttpResults;

namespace OrderFlow.Api.Products;

public static class ProductEndpoints
{
    private const int MaxNameLength = 100;
    private const decimal MaxPrice = 1_000_000m;

    public static void Map(WebApplication app)
    {
        var products = app.MapGroup("/products")
            .WithTags("Products");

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

    private static Results<Created<Product>, ValidationProblem> CreateProduct(CreateProductRequest request, IProductCatalog catalog)
    {
        var errors = ValidateProduct(request);

        if (errors.Count > 0)
            return TypedResults.ValidationProblem(errors);

        var product = catalog.Add(request.Name, request.Price);
        return TypedResults.Created($"/products/{product.Sku}", product);
    }

    private static Dictionary<string, string[]> ValidateProduct(CreateProductRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
            errors["Name"] = new[] { "Name is required." };
        else if (request.Name.Length > MaxNameLength)
            errors["Name"] = new[] { $"Name must be at most {MaxNameLength} characters." };

        if (request.Price <= 0)
            errors["Price"] = new[] { "Price must be greater than zero." };
        else if (request.Price > MaxPrice)
            errors["Price"] = new[] { "Price must be at most 1,000,000." };

        return errors;
    }
}