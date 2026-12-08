using StudentManagement.DTOs.Categories;

namespace StudentManagement.Services;

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetAllAsync();
    Task<CategoryResponseDto?> GetByIdAsync(int id);
    Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto);
    Task<bool> UpdateAsync(int id, CategoryCreateDto dto);
    Task<bool> DeleteAsync(int id);
}