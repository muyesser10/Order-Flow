using System.Diagnostics;
using Microsoft.Extensions.Options;
using OrderFlow.Api.Products;
using OrderFlow.Api.Store;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------

builder.Services.AddSingleton<IProductCatalog, InMemoryProductCatalog>();
builder.Services.Configure<StoreOptions>(builder.Configuration.GetSection("Store"));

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
app.MapGet("/store", (IOptions<StoreOptions> options) => options.Value);

app.Run();