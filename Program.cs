var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => System.Environment.Version.ToString());
app.Run();
