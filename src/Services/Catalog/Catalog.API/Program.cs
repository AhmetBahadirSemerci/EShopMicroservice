var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Ok("Catalog.API"));
app.MapGet("/health", () => Results.Ok("Catalog.API is running"));

app.Run();
