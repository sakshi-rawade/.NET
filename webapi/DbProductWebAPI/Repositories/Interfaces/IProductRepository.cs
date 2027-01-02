using ProductsWebAPI.Models;

namespace ProductsWebAPI.Repositories.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> AddAsync(Product product);
    Task<bool> UpdatedAsync(int id,Product product);
    Task<bool> DeleteAsync(int id);
}