using StudentManagement.Models;
using StudentManagement.DTOs.Products;

namespace StudentManagement.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Product product);
    Task<bool> CategoryExistsAsync(int categoryId);
    Task<(List<Product> Products, int TotalCount)> SearchAsync(
    ProductSearchDto dto);
}