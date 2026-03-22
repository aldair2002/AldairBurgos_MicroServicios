var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "CustomerService running");
app.MapGet("/customers", () => new[]
{
    new { Id = 1, Name = "Cliente 1" },
    new { Id = 2, Name = "Cliente 2" }
});

app.Run();