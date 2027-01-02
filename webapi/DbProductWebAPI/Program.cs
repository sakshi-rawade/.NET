using ProductsWebAPI.Repositories;
using ProductsWebAPI.Repositories.Interfaces;
using ProductsWebAPI.Services;
using ProductsWebAPI.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Register Repository
builder.Services.AddScoped<IProductRepository, ProductDbRepository>();

// Register Service
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();