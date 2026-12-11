using StudentManagement.DTOs.Products;

namespace StudentManagement.Services;

public interface IProductService
{
    Task<List<ProductResponseDto>> GetAllAsync();
    Task<ProductResponseDto?> GetByIdAsync(int id);
    Task<ProductResponseDto> CreateAsync(ProductCreateDto dto);
    Task<bool> UpdateAsync(int id, ProductCreateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<PagedProductResponseDto> SearchAsync(ProductSearchDto dto);
}