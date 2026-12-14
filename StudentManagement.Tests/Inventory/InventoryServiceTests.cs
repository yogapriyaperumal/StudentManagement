
using Moq;
using StudentManagement.DTOs.Inventory;
using StudentManagement.Models;
using StudentManagement.Repositories;
using StudentManagement.Services.Inventory;
using Xunit;

namespace StudentManagement.Tests.Inventory;

public class InventoryServiceTests
{
    private readonly Mock<IInventoryRepository> _repositoryMock;
    private readonly InventoryService _service;

    public InventoryServiceTests()
    {
        _repositoryMock = new Mock<IInventoryRepository>();

        _service = new InventoryService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetInventoryAsync_ReturnsAllProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new()
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 50000,
                StockQuantity = 20
            },
            new()
            {
                ProductId = 2,
                ProductName = "Mouse",
                Price = 500,
                StockQuantity = 3
            }
        };

        _repositoryMock
            .Setup(r => r.GetAllProductsAsync())
            .ReturnsAsync(products);

        // Act
        var result = await _service.GetInventoryAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Laptop", result[0].ProductName);
        Assert.Equal(20, result[0].StockQuantity);
        Assert.False(result[0].IsLowStock);

        Assert.Equal("Mouse", result[1].ProductName);
        Assert.True(result[1].IsLowStock);
    }

    [Fact]
    public async Task AdjustStockAsync_StockIn_IncreasesStock()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            StockQuantity = 10
        };

        _repositoryMock
            .Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        var request = new StockAdjustmentRequestDto
        {
            Quantity = 5,
            TransactionType = "StockIn",
            Notes = "New stock received"
        };

        // Act
        var result = await _service.AdjustStockAsync(1, request);

        // Assert
        Assert.Equal(15, product.StockQuantity);
        Assert.Equal(15, result.StockQuantity);

        _repositoryMock.Verify(
            r => r.AddTransactionAsync(
                It.Is<InventoryTransaction>(t =>
                    t.ProductId == 1 &&
                    t.QuantityChanged == 5 &&
                    t.StockAfterTransaction == 15 &&
                    t.TransactionType == "StockIn")),
            Times.Once);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task AdjustStockAsync_StockOut_DecreasesStock()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            StockQuantity = 10
        };

        _repositoryMock
            .Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        var request = new StockAdjustmentRequestDto
        {
            Quantity = 3,
            TransactionType = "StockOut"
        };

        // Act
        var result = await _service.AdjustStockAsync(1, request);

        // Assert
        Assert.Equal(7, product.StockQuantity);
        Assert.Equal(7, result.StockQuantity);

        _repositoryMock.Verify(
            r => r.AddTransactionAsync(
                It.Is<InventoryTransaction>(t =>
                    t.QuantityChanged == -3 &&
                    t.StockAfterTransaction == 7)),
            Times.Once);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task AdjustStockAsync_ZeroQuantity_ThrowsException()
    {
        // Arrange
        var request = new StockAdjustmentRequestDto
        {
            Quantity = 0,
            TransactionType = "StockIn"
        };

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AdjustStockAsync(1, request));

        // Assert
        Assert.Contains("greater than zero", exception.Message);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task AdjustStockAsync_NegativeQuantity_ThrowsException()
    {
        // Arrange
        var request = new StockAdjustmentRequestDto
        {
            Quantity = -5,
            TransactionType = "StockIn"
        };

        // Act
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AdjustStockAsync(1, request));

        // Assert
        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task AdjustStockAsync_InvalidTransactionType_ThrowsException()
    {
        // Arrange
        var request = new StockAdjustmentRequestDto
        {
            Quantity = 5,
            TransactionType = "Invalid"
        };

        // Act
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AdjustStockAsync(1, request));

        // Assert
        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task AdjustStockAsync_ProductNotFound_ThrowsException()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetProductByIdAsync(99))
            .ReturnsAsync((Product?)null);

        var request = new StockAdjustmentRequestDto
        {
            Quantity = 5,
            TransactionType = "StockIn"
        };

        // Act
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.AdjustStockAsync(99, request));

        // Assert
        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task AdjustStockAsync_InsufficientStock_ThrowsException()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            StockQuantity = 2
        };

        _repositoryMock
            .Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        var request = new StockAdjustmentRequestDto
        {
            Quantity = 5,
            TransactionType = "StockOut"
        };

        // Act
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AdjustStockAsync(1, request));

        // Assert
        Assert.Equal(2, product.StockQuantity);

        _repositoryMock.Verify(
            r => r.AddTransactionAsync(
                It.IsAny<InventoryTransaction>()),
            Times.Never);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task GetTransactionHistoryAsync_ReturnsHistory()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            StockQuantity = 15
        };

        var transactions = new List<InventoryTransaction>
        {
            new()
            {
                InventoryTransactionId = 1,
                ProductId = 1,
                Product = product,
                QuantityChanged = 5,
                StockAfterTransaction = 15,
                TransactionType = "StockIn",
                Notes = "New stock"
            }
        };

        _repositoryMock
            .Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);

        _repositoryMock
            .Setup(r => r.GetTransactionsByProductIdAsync(1))
            .ReturnsAsync(transactions);

        // Act
        var result =
            await _service.GetTransactionHistoryAsync(1);

        // Assert
        Assert.Single(result);
        Assert.Equal("Laptop", result[0].ProductName);
        Assert.Equal(5, result[0].QuantityChanged);
        Assert.Equal(15, result[0].StockAfterTransaction);
    }

    [Fact]
    public async Task GetTransactionHistoryAsync_ProductNotFound_ThrowsException()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetProductByIdAsync(99))
            .ReturnsAsync((Product?)null);

        // Act
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.GetTransactionHistoryAsync(99));

        // Assert
        _repositoryMock.Verify(
            r => r.GetTransactionsByProductIdAsync(99),
            Times.Never);
    }
}
