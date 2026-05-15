using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Pintacaritas.WebApi.Catalog;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.Seq(ctx.Configuration["Seq:ServerUrl"] ?? "http://localhost:5341"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new() { Title = "Pintacaritas API", Version = "v1" });
});

builder.Services.AddHealthChecks();

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins("http://localhost:5173")
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/swagger/v1/swagger.json", "Pintacaritas API v1");
        o.RoutePrefix = "swagger";
    });
}

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false,
});

app.MapHealthChecks("/health/ready");

app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapGet("/api/ping", () => Results.Ok(new
{
    service = "pintacaritas-api",
    sprint = 1,
    status = "ok",
    timestamp = DateTimeOffset.UtcNow,
}));

app.MapGet("/api/catalog/products", (string? category) =>
{
    IReadOnlyList<Product> items = CatalogSeed.Products;
    if (!string.IsNullOrWhiteSpace(category))
    {
        items = [.. items.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))];
    }
    return Results.Ok(new { items, total = items.Count });
});

app.MapGet("/api/catalog/categories", () => Results.Ok(CatalogSeed.Categories));

app.Run();

public partial class Program;

public partial class Program;
