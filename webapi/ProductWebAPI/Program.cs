using ProductsWebAPI.Repositories;
using ProductsWebAPI.Repositories.Interfaces;
using ProductsWebAPI.Services;
using ProductsWebAPI.Services.Interfaces;


var builder = WebApplication.CreateBuilder(args);

// 1. Register MVC Controllers
builder.Services.AddControllers();

// 2. Register Repository
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// 3. Register Service
builder.Services.AddScoped<IProductService,ProductService>();

var app= builder.Build();

// 4. Configure HTTP Pipeline
app.UseHttpsRedirection();

//5. Map Controller routes
app.MapControllers();

app.Run();