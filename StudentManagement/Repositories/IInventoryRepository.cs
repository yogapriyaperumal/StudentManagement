using StudentManagement.Models;

namespace StudentManagement.Repositories;

public interface IInventoryRepository
{
    Task<Product?> GetProductByIdAsync(int productId);

    Task<List<Product>> GetAllProductsAsync();

    Task<List<InventoryTransaction>> GetTransactionsByProductIdAsync(
        int productId);

    Task<List<InventoryTransaction>> GetAllTransactionsAsync();

    Task AddTransactionAsync(InventoryTransaction transaction);

    Task SaveChangesAsync();
}