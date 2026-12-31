using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OrderFlow.Api.Customers;
using OrderFlow.Api.Data;
using OrderFlow.Api.Payment;
using OrderFlow.Api.Products;
using OrderFlow.Api.Store;
using OrderFlow.Api.Users;

using StoreOptions = OrderFlow.Api.Store.StoreOptions;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------

builder.Services.AddScoped<IProductCatalog, DatabaseProductCatalog>();
builder.Services.AddSingleton<ICustomerDirectory, InMemoryCustomerDirectory>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.Configure<StoreOptions>(builder.Configuration.GetSection("Store"));
builder.Services.Configure<PaymentOptions>(builder.Configuration.GetSection("Payment"));
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddValidation();

var connectionString = builder.Configuration.GetConnectionString("OrderFlow")
    ?? throw new InvalidOperationException("Connection string 'OrderFlow' not found.");

builder.Services.AddDbContext<OrderFlowDbContext>(options => options.UseSqlServer(connectionString)); 

builder.Services.AddAuthentication()   
    .AddJwtBearer();                   
builder.Services.AddAuthorization();   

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

// Maps an unhandled exception to the status code the client should see.
static int SelectStatusCode(Exception exception)
{
    // Bad request body: the exception already carries its own 4xx code.
    if (exception is BadHttpRequestException badRequest)
        return badRequest.StatusCode;

    // The same value already exists: unique index (2601) or unique constraint (2627).
    if (exception is DbUpdateException
        && exception.InnerException is SqlException sql
        && (sql.Number == 2601 || sql.Number == 2627))
        return StatusCodes.Status409Conflict;
    // The database cannot be reached: severity 20 or higher means the connection itself failed.
    if (exception is SqlException connectionError
        && connectionError.Class >= 20)
        return StatusCodes.Status503ServiceUnavailable;

    // Anything we do not recognize is our fault.
    return StatusCodes.Status500InternalServerError;
}

// ---------- Pipeline ----------

app.Use(RequestTimingMiddleware);     // outermost: measures everything, sees the final status code
app.UseExceptionHandler(new ExceptionHandlerOptions
{
    StatusCodeSelector = SelectStatusCode
});                                   // unhandled exception → problem+json, no internal details
app.UseStatusCodePages();             // empty error responses (like 404) → problem+json

// Order matters: authentication sets the user, authorization reads it.
app.UseAuthentication();   
app.UseAuthorization();    

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => "Hello World!");
ProductEndpoints.Map(app);
AuthEndpoints.Map(app);
app.MapGet("/customers", (ICustomerDirectory directory) => directory.GetAll()).RequireAuthorization();
app.MapGet("/store", (IOptions<StoreOptions> options) => options.Value);

// Reports only whether the key is set; never returns the key itself.
app.MapGet("/payment/status", (IOptions<PaymentOptions> options) =>
    new PaymentStatus(!string.IsNullOrEmpty(options.Value.ApiKey))).RequireAuthorization();

app.Run();