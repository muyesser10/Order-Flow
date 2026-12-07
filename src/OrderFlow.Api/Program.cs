using System.Diagnostics;
using Microsoft.Extensions.Options;
using OrderFlow.Api.Customers;
using OrderFlow.Api.Payment;
using OrderFlow.Api.Products;
using OrderFlow.Api.Store;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------

builder.Services.AddSingleton<IProductCatalog, InMemoryProductCatalog>();
builder.Services.AddSingleton<ICustomerDirectory, InMemoryCustomerDirectory>();
builder.Services.Configure<StoreOptions>(builder.Configuration.GetSection("Store"));
builder.Services.Configure<PaymentOptions>(builder.Configuration.GetSection("Payment"));

var app = builder.Build();

// ---------- Middleware ----------

// Measures how long each request takes and logs it.
async Task RequestTimingMiddleware(HttpContext context, RequestDelegate next)
{
    var stopwatch = Stopwatch.StartNew();
    await next(context);              // run the rest of the pipeline
    stopwatch.Stop();

    app.Logger.LogInformation(
        "{Method} {Path} responded {StatusCode} in {ElapsedMs} ms",
        context.Request.Method,
        context.Request.Path,
        context.Response.StatusCode,
        stopwatch.ElapsedMilliseconds);
}

// ---------- Pipeline ----------

app.Use(RequestTimingMiddleware);     // first, so every request is measured

app.MapGet("/", () => "Hello World!");
app.MapGet("/products", (IProductCatalog catalog) => catalog.GetAll());
app.MapGet("/products/{sku}", GetProductBySku);
app.MapGet("/customers", (ICustomerDirectory directory) => directory.GetAll());
app.MapGet("/store", (IOptions<StoreOptions> options) => options.Value);

// Reports only whether the key is set; never returns the key itself.
app.MapGet("/payment/status", (IOptions<PaymentOptions> options) =>
    new PaymentStatus(!string.IsNullOrEmpty(options.Value.ApiKey)));

app.Run();


// ---------- Endpoint handlers ----------

static IResult GetProductBySku(string sku, IProductCatalog catalog)
{
    var product = catalog.FindBySku(sku);

    if (product is null)
        return Results.NotFound();

    return Results.Ok(product);
}