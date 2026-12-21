using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OrderFlow.Api.Customers;
using OrderFlow.Api.Data;
using OrderFlow.Api.Payment;
using OrderFlow.Api.Products;
using OrderFlow.Api.Store;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------

builder.Services.AddSingleton<IProductCatalog, InMemoryProductCatalog>();
builder.Services.AddSingleton<ICustomerDirectory, InMemoryCustomerDirectory>();
builder.Services.Configure<StoreOptions>(builder.Configuration.GetSection("Store"));
builder.Services.Configure<PaymentOptions>(builder.Configuration.GetSection("Payment"));
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddValidation();

var connectionString = builder.Configuration.GetConnectionString("OrderFlow")
    ?? throw new InvalidOperationException("Connection string 'OrderFlow' not found.");

builder.Services.AddDbContext<OrderFlowDbContext>(options => options.UseSqlServer(connectionString));  // C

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

// Client mistakes (bad request body) keep their 4xx code; everything else is our fault: 500.
static int SelectStatusCode(Exception exception)
{
    if (exception is BadHttpRequestException badRequest)
        return badRequest.StatusCode;

    return StatusCodes.Status500InternalServerError;
}

// ---------- Pipeline ----------

app.Use(RequestTimingMiddleware);     // outermost: measures everything, sees the final status code
app.UseExceptionHandler(new ExceptionHandlerOptions
{
    StatusCodeSelector = SelectStatusCode
});                                   // unhandled exception → problem+json, no internal details
app.UseStatusCodePages(); 
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}            // empty error responses (like 404) → problem+json
app.MapGet("/", () => "Hello World!");
ProductEndpoints.Map(app);
app.MapGet("/customers", (ICustomerDirectory directory) => directory.GetAll());
app.MapGet("/store", (IOptions<StoreOptions> options) => options.Value);

// Reports only whether the key is set; never returns the key itself.
app.MapGet("/payment/status", (IOptions<PaymentOptions> options) =>
    new PaymentStatus(!string.IsNullOrEmpty(options.Value.ApiKey)));

app.Run();