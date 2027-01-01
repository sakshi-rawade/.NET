using System.Text.Json;
using ProductsWebAPI.Models;
using ProductsWebAPI.Repositories.Interfaces;

namespace ProductsWebAPI.Repositories;

public class ProductRepository :IProductRepository
{
    private readonly string _filePath;
    private static readonly SemaphoreSlim _lock =new(1, 1);

    private readonly JsonSerializerOptions _options=new (JsonSerializerDefaults.Web)
    {
        WriteIndented =true
    };

public ProductRepository(IWebHostEnvironment environment)
{
    _filePath =Path.Combine(environment.ContentRootPath,"Data","products.json");
}

//Read JSON file and convert into C# objects 
private async Task<List<Product>> LoadProductsAsync()
{
    if(!File.Exists(_filePath))
       return new List<Product>();
    
    string json =await File.ReadAllTextAsync(_filePath);
    return JsonSerializer.Deserialize<List<Product>>(json,_options) ?? new List<Product>();
}


//Convert C# objects into JSON and save
private async Task SaveProductsAsync(List<Product> products)
{
    string json =JsonSerializer.Serialize(products ,_options);
    await File.WriteAllTextAsync(_filePath,json);
}


//Get All
public async Task<List<Product>>GetAllAsync()
{
    await _lock.WaitAsync();

    try
    {
        return await LoadProductsAsync();
    }
    
    finally 
    {
        _lock.Release();
    }
}

//Get By ID
public async Task<Product?> GetByIdAsync(int id)
{
    await _lock.WaitAsync();

    try
    {
        var products =await LoadProductsAsync();
        return products.FirstOrDefault(p=>p.Id == id);
    }
    finally
    {
        _lock.Release();
    }
}

//Add Product
public async Task<Product> AddAsync(Product product)
{
    await _lock.WaitAsync();

    try
    {
        var products =await LoadProductsAsync();
        product.Id=products.Count ==0 ? 1: products.Max(p=>p.Id) + 1;
        products.Add(product);
        await SaveProductsAsync(products);
        return product;
    }
    finally
    {
        _lock.Release();
    }
}

//Update Product
public async Task<bool>UpdatedAsync(int id ,Product updatedProduct)
{
    await _lock.WaitAsync();

    try
    {
        var products =await LoadProductsAsync();
        var product =products.FirstOrDefault(p=>p.Id ==id);
        if (product==null)
           return false;
        
        product.Name =updatedProduct.Name;
        product.Price=updatedProduct.Price;
        product.Category =updatedProduct.Category;

        await SaveProductsAsync(products);
        return true;
    }
    finally
    {
        _lock.Release();
    }
}

//Delete Product
public async Task<bool> DeleteAsync(int id)
{
    await _lock.WaitAsync();

    try
    {
        var products=await LoadProductsAsync();
        var product =products.FirstOrDefault(p=>p.Id ==id);

        if(product==null)
           return false;

        products.Remove(product);
        await SaveProductsAsync(products);
        return true;
    }
    finally
    {
        _lock.Release();
    }
}
}