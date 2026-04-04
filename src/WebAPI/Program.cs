using InventoryManager.Application;
using InventoryManager.Infrastructure;
using InventoryManager.Infrastructure.Extensions;
using InventoryManager.WebAPI.Middlewares;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info = new()
        {
            Title = "Inventory Manager API",
            Version = "v1",
            Description = "REST API for managing product inventory across e-commerce sub-accounts.",
        };
        return Task.CompletedTask;
    });
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseCors();
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
app.MapControllers();

await app.Services.SeedAsync();
await app.RunAsync();
