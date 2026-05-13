using tareas_backend.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Inyectar DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DevConnection")));

builder.Services.AddCors(options => options.AddPolicy("AllowWebApp", builder =>
{
    builder.AllowAnyOrigin()
           .AllowAnyMethod()
           .AllowAnyHeader();
}));

builder.Services.AddControllers();

var app = builder.Build();

app.UseCors("AllowWebApp");

app.UseRouting();

app.MapControllers();

app.MapGet("/", () => "Hello World!");

app.Run();

app.MapGet("/", () => "Hello World!");

app.Run();
