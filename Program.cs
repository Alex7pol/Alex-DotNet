var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello from Alex-DotNet!");
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
