using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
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

app.Run();