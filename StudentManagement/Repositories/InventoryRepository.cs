using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly AppDbContext _context;

    public InventoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Product?> GetProductByIdAsync(int productId)
    {
        return _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }

    public Task<List<Product>> GetAllProductsAsync()
    {
        return _context.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .OrderBy(p => p.ProductName)
            .ToListAsync();
    }

    public Task<List<InventoryTransaction>> GetTransactionsByProductIdAsync(
        int productId)
    {
        return _context.InventoryTransactions
            .Include(t => t.Product)
            .AsNoTracking()
            .Where(t => t.ProductId == productId)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
    }

    public Task<List<InventoryTransaction>> GetAllTransactionsAsync()
    {
        return _context.InventoryTransactions
            .Include(t => t.Product)
            .AsNoTracking()
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
    }

    public async Task AddTransactionAsync(InventoryTransaction transaction)
    {
        await _context.InventoryTransactions.AddAsync(transaction);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}