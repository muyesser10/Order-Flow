namespace OrderFlow.Api.Products;

public static class ProductEndpoints
{
    public static void Map(WebApplication app)
    {
        var products = app.MapGroup("/products");

        products.MapGet("/", (IProductCatalog catalog) => catalog.GetAll());
        products.MapGet("/{sku}", GetProductBySku);
    }

    private static IResult GetProductBySku(string sku, IProductCatalog catalog)
    {
        var product = catalog.FindBySku(sku);

        if (product is null)
            return Results.NotFound();

        return Results.Ok(product);
    }
}