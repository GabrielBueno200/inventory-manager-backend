using InventoryManager.Application;
using InventoryManager.Infrastructure;
using InventoryManager.Infrastructure.Extensions;
using InventoryManager.WebAPI.Middlewares;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
app.MapControllers();

await app.Services.SeedAsync();
await app.RunAsync();
