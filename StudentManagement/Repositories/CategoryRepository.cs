using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Category>> GetAllAsync() =>
        _context.Categories.AsNoTracking().ToListAsync();

    public Task<Category?> GetByIdAsync(int id) =>
        _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.CategoryId == id);

    public Task<bool> ExistsByNameAsync(string name, int? excludeId = null) =>
        _context.Categories.AnyAsync(c =>
            c.CategoryName.ToLower() == name.ToLower() &&
            (!excludeId.HasValue || c.CategoryId != excludeId.Value));

    public async Task AddAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
    }
}
