var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "ProductService running");

app.MapGet("/products", () =>
{
    return Results.Ok(new[]
    {
        new { Id = 1, Name = "Producto 1", Price = 100.00 },
        new { Id = 2, Name = "Producto 2", Price = 250.00 }
    });
});

app.Run();