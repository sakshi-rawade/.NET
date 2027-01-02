using ProductsWebAPI.Models;
using ProductsWebAPI.Repositories.Interfaces;
using ProductsWebAPI.Services.Interfaces;

namespace ProductsWebAPI.Services;

public class ProductService: IProductService
{
    private readonly IProductRepository _repository;
    public ProductService(IProductRepository repository)
    {
        _repository =repository;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Product?>GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
    public async Task<Product> AddAsync(Product product)
    {
        ValidateProduct(product);
        return await _repository.AddAsync(product);
    }

    public async  Task<bool> UpdatedAsync(int id,Product product)
    {
        ValidateProduct(product);
        return await _repository.UpdatedAsync(id,product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    private void ValidateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
           throw new ArgumentException("Product name is required.");

        if (product.Price <0)
            throw new ArgumentException("Price cannot be negative.");
    }
}