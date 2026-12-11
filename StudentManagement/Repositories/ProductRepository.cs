
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.DTOs.Products;
using StudentManagement.Models;

namespace StudentManagement.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    // Get all products
    public Task<List<Product>> GetAllAsync() =>
        _context.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .ToListAsync();

    // Get product by ID
    public Task<Product?> GetByIdAsync(int id) =>
        _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);

    // Search, filter, sort and paginate products
    public async Task<(List<Product> Products, int TotalCount)>
        SearchAsync(ProductSearchDto dto)
    {
        IQueryable<Product> query = _context.Products
            .Include(p => p.Category)
            .AsNoTracking();

        // 1. Search by product name
        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
        {
            var searchTerm = dto.SearchTerm.Trim();

            query = query.Where(p =>
                p.ProductName.Contains(searchTerm));
        }

        // 2. Filter by category
        if (dto.CategoryId.HasValue)
        {
            query = query.Where(p =>
                p.CategoryId == dto.CategoryId.Value);
        }

        // 3. Filter by minimum price
        if (dto.MinPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price >= dto.MinPrice.Value);
        }

        // 4. Filter by maximum price
        if (dto.MaxPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price <= dto.MaxPrice.Value);
        }

        // 5. Count results before pagination
        var totalCount = await query.CountAsync();

        // 6. Sorting
        var sortBy = (dto.SortBy ?? "name")
            .Trim()
            .ToLowerInvariant();

        var sortOrder = (dto.SortOrder ?? "asc")
            .Trim()
            .ToLowerInvariant();

        IOrderedQueryable<Product> orderedQuery =
            (sortBy, sortOrder) switch
            {
                ("price", "asc") =>
                    query.OrderBy(p => p.Price),

                ("price", "desc") =>
                    query.OrderByDescending(p => p.Price),

                ("name", "desc") =>
                    query.OrderByDescending(p => p.ProductName),

                ("name", "asc") =>
                    query.OrderBy(p => p.ProductName),

                _ =>
                    query.OrderBy(p => p.ProductName)
            };

        // 7. Stable secondary sorting
        orderedQuery = orderedQuery.ThenBy(
            p => p.ProductId);

        // 8. Pagination
        var products = await orderedQuery
            .Skip((dto.PageNumber - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ToListAsync();

        return (products, totalCount);
    }

    // Add product
    public async Task AddAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
    }

    // Update product
    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    // Delete product
    public async Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }

    // Check whether category exists
    public Task<bool> CategoryExistsAsync(int categoryId) =>
        _context.Categories.AnyAsync(
            c => c.CategoryId == categoryId);
}
