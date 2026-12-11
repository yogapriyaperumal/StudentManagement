using StudentManagement.DTOs.Products;
using StudentManagement.Models;
using StudentManagement.Repositories;
using System;
using System.Linq;

namespace StudentManagement.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    private static ProductResponseDto Map(Product p) => new()
    {
        ProductId = p.ProductId,
        ProductName = p.ProductName,
        Description = p.Description,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        CategoryId = p.CategoryId,
        CategoryName = p.Category?.CategoryName ?? ""
    };

    public async Task<List<ProductResponseDto>> GetAllAsync() =>
        (await _repository.GetAllAsync()).Select(Map).ToList();

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        return product == null ? null : Map(product);
    }

    public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto)
    {
        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
            throw new InvalidOperationException("Category not found.");

        var product = new Product
        {
            ProductName = dto.ProductName.Trim(),
            Description = dto.Description?.Trim(),
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId
        };

        await _repository.AddAsync(product);

        return Map(product);
    }

    public async Task<bool> UpdateAsync(int id, ProductCreateDto dto)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null) return false;

        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
            throw new InvalidOperationException("Category not found.");

        product.ProductName = dto.ProductName.Trim();
        product.Description = dto.Description?.Trim();
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.CategoryId = dto.CategoryId;

        await _repository.UpdateAsync(product);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null) return false;

        await _repository.DeleteAsync(product);
        return true;
    }
    public async Task<PagedProductResponseDto> SearchAsync(
    ProductSearchDto dto)
    {
        if (dto.MinPrice.HasValue &&
            dto.MaxPrice.HasValue &&
            dto.MinPrice > dto.MaxPrice)
        {
            throw new InvalidOperationException(
                "Minimum price cannot exceed maximum price.");
        }

        if (dto.PageNumber < 1)
            throw new InvalidOperationException(
                "Page number must be at least 1.");

        if (dto.PageSize < 1 || dto.PageSize > 100)
            throw new InvalidOperationException(
                "Page size must be between 1 and 100.");

        var allowedSortColumns = new[] { "name", "price" };
        var allowedSortOrders = new[] { "asc", "desc" };

        if (!allowedSortColumns.Contains(
            dto.SortBy.Trim().ToLowerInvariant()))
        {
            throw new InvalidOperationException(
                "SortBy must be name or price.");
        }

        if (!allowedSortOrders.Contains(
            dto.SortOrder.Trim().ToLowerInvariant()))
        {
            throw new InvalidOperationException(
                "SortOrder must be asc or desc.");
        }

        var (products, totalCount) =
            await _repository.SearchAsync(dto);

        var totalPages = (int)Math.Ceiling(
            totalCount / (double)dto.PageSize);

        return new PagedProductResponseDto
        {
            Products = products.Select(Map).ToList(),
            TotalCount = totalCount,
            PageNumber = dto.PageNumber,
            PageSize = dto.PageSize,
            TotalPages = totalPages
        };
    }
}