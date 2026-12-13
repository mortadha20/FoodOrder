var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.Headers.TryAdd("X-Content-Type-Options", "nosniff");
    context.Response.Headers.TryAdd("X-Frame-Options", "DENY");
    context.Response.Headers.TryAdd("Referrer-Policy", "no-referrer");

    // Blazor loads _framework assets with fetch cache: "force-cache"; a cached
    // error/empty response would then be replayed forever. Never store them.
    if (context.Request.Path.StartsWithSegments("/_framework"))
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["Cache-Control"] = "no-store";
            return Task.CompletedTask;
        });
    }

    await next();
});

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.MapFallbackToFile("index.html");

await app.RunAsync();
