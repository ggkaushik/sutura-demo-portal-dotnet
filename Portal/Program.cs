// Customer portal (demo; intentionally vulnerable). Do not deploy.
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
app.Run();
