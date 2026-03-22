var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "OrderService running");

app.MapGet("/orders", () =>
{
    return Results.Ok(new[]
    {
        new { Id = 1, Customer = "Juan", Total = 300.00 },
        new { Id = 2, Customer = "Maria", Total = 450.00 }
    });
});

app.Run();