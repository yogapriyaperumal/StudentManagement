using Moq;
using Xunit;
using StudentManagement.Models;
using StudentManagement.DTOs.Categories;
using StudentManagement.Repositories;
using StudentManagement.Services;

namespace StudentManagement.Tests.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repository;
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _repository = new Mock<ICategoryRepository>();
        _service = new CategoryService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsCategories()
    {
        _repository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Category>
            {
                new() { CategoryId = 1, CategoryName = "Electronics" }
            });

        var result = await _service.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("Electronics", result[0].CategoryName);
    }

    [Fact]
    public async Task CreateAsync_ValidCategory_ReturnsCategory()
    {
        var dto = new CategoryCreateDto
        {
            CategoryName = "Electronics"
        };

        _repository.Setup(r => r.ExistsByNameAsync("Electronics", null))
            .ReturnsAsync(false);

        _repository.Setup(r => r.AddAsync(It.IsAny<Category>()))
            .Callback<Category>(c => c.CategoryId = 1)
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(dto);

        Assert.Equal(1, result.CategoryId);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task CreateAsync_DuplicateCategory_ThrowsException()
    {
        var dto = new CategoryCreateDto
        {
            CategoryName = "Electronics"
        };

        _repository.Setup(r => r.ExistsByNameAsync("Electronics", null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task DeleteAsync_CategoryNotFound_ReturnsFalse()
    {
        _repository.Setup(r => r.GetByIdAsync(10))
            .ReturnsAsync((Category?)null);

        var result = await _service.DeleteAsync(10);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_CategoryHasProducts_ThrowsException()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics",
            Products = new List<Product>
            {
                new() { ProductId = 1, ProductName = "Mouse" }
            }
        };

        _repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteAsync(1));
    }
}