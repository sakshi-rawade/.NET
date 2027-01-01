using ProductsWebAPI.Models;

namespace ProductsWebAPI.Services.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> AddAsync (Product product);
    Task<bool> UpdatedAsync(int id,Product product);
    Task<bool> DeleteAsync(int id);
}