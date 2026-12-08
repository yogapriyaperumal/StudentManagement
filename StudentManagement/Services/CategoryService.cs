using StudentManagement.DTOs.Categories;
using StudentManagement.Models;
using StudentManagement.Repositories;

namespace StudentManagement.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();

        return categories.Select(c => new CategoryResponseDto
        {
            CategoryId = c.CategoryId,
            CategoryName = c.CategoryName
        }).ToList();
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        var c = await _repository.GetByIdAsync(id);
        if (c == null) return null;

        return new CategoryResponseDto
        {
            CategoryId = c.CategoryId,
            CategoryName = c.CategoryName
        };
    }

    public async Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto)
    {
        var name = dto.CategoryName.Trim();

        if (await _repository.ExistsByNameAsync(name))
            throw new InvalidOperationException("Category already exists.");

        var category = new Category { CategoryName = name };
        await _repository.AddAsync(category);

        return new CategoryResponseDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName
        };
    }

    public async Task<bool> UpdateAsync(int id, CategoryCreateDto dto)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null) return false;

        var name = dto.CategoryName.Trim();

        if (await _repository.ExistsByNameAsync(name, id))
            throw new InvalidOperationException("Category already exists.");

        category.CategoryName = name;
        await _repository.UpdateAsync(category);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null) return false;

        if (category.Products.Any())
            throw new InvalidOperationException(
                "Cannot delete a category that has products.");

        await _repository.DeleteAsync(category);
        return true;
    }
}