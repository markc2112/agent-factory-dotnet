var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

// Lets the BDD tests host the API in memory with WebApplicationFactory<Program>.
public partial class Program;
