using Moq;
using Xunit;
using StudentManagement.Models;
using StudentManagement.DTOs.Products;
using StudentManagement.Repositories;
using StudentManagement.Services;

namespace StudentManagement.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repository = new Mock<IProductRepository>();
        _service = new ProductService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProducts()
    {
        _repository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Product>
            {
                new()
                {
                    ProductId = 1,
                    ProductName = "Mouse",
                    Price = 599,
                    StockQuantity = 10,
                    CategoryId = 1,
                    Category = new Category
                    {
                        CategoryId = 1,
                        CategoryName = "Electronics"
                    }
                }
            });

        var result = await _service.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("Mouse", result[0].ProductName);
        Assert.Equal("Electronics", result[0].CategoryName);
    }

    [Fact]
    public async Task CreateAsync_ValidProduct_ReturnsProduct()
    {
        var dto = new ProductCreateDto
        {
            ProductName = "Mouse",
            Description = "Wireless mouse",
            Price = 599,
            StockQuantity = 10,
            CategoryId = 1
        };

        _repository.Setup(r => r.CategoryExistsAsync(1))
            .ReturnsAsync(true);

        _repository.Setup(r => r.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(p =>
            {
                p.ProductId = 1;
                p.Category = new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                };
            })
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(dto);

        Assert.Equal(1, result.ProductId);
        Assert.Equal("Mouse", result.ProductName);
        Assert.Equal(599, result.Price);
    }

    [Fact]
    public async Task CreateAsync_InvalidCategory_ThrowsException()
    {
        var dto = new ProductCreateDto
        {
            ProductName = "Mouse",
            Price = 599,
            StockQuantity = 10,
            CategoryId = 99
        };

        _repository.Setup(r => r.CategoryExistsAsync(99))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task GetByIdAsync_ProductNotFound_ReturnsNull()
    {
        _repository.Setup(r => r.GetByIdAsync(10))
            .ReturnsAsync((Product?)null);

        var result = await _service.GetByIdAsync(10);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ProductNotFound_ReturnsFalse()
    {
        _repository.Setup(r => r.GetByIdAsync(10))
            .ReturnsAsync((Product?)null);

        var result = await _service.DeleteAsync(10);

        Assert.False(result);
    }
}