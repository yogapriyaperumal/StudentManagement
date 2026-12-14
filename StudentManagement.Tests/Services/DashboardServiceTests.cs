
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Services.Dashboard;
using Xunit;

namespace StudentManagement.Tests.Services;

public class DashboardServiceTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetDashboardAsync_ShouldReturnCorrectSummary()
    {
        // Arrange
        await using var context = CreateContext();

        await SeedDashboardDataAsync(context);

        var service = new DashboardService(context);

        // Act
        var result = await service.GetDashboardAsync();

        // Assert
        Assert.Equal(4, result.Summary.TotalProducts);
        Assert.Equal(33, result.Summary.TotalStockUnits);
        Assert.Equal(1, result.Summary.LowStockProducts);
        Assert.Equal(1, result.Summary.OutOfStockProducts);

        Assert.Equal(3, result.Summary.TotalOrders);
        Assert.Equal(1, result.Summary.PendingOrders);
        Assert.Equal(1, result.Summary.ConfirmedOrders);

        Assert.Equal(1500m, result.Summary.TotalRevenue);
    }

    [Fact]
    public async Task GetDashboardAsync_ShouldReturnCategoryInventorySummary()
    {
        // Arrange
        await using var context = CreateContext();

        await SeedDashboardDataAsync(context);

        var service = new DashboardService(context);

        // Act
        var result = await service.GetDashboardAsync();

        // Assert
        Assert.Equal(2, result.CategoryInventory.Count);

        var electronics = result.CategoryInventory
            .First(c => c.CategoryName == "Electronics");

        Assert.Equal(3, electronics.ProductCount);
        Assert.Equal(13, electronics.TotalStockUnits);

        var books = result.CategoryInventory
            .First(c => c.CategoryName == "Books");

        Assert.Equal(1, books.ProductCount);
        Assert.Equal(20, books.TotalStockUnits);
    }

    [Fact]
    public async Task GetDashboardAsync_WhenDatabaseIsEmpty_ShouldReturnZeroValues()
    {
        // Arrange
        await using var context = CreateContext();

        var service = new DashboardService(context);

        // Act
        var result = await service.GetDashboardAsync();

        // Assert
        Assert.Equal(0, result.Summary.TotalProducts);
        Assert.Equal(0, result.Summary.TotalStockUnits);
        Assert.Equal(0, result.Summary.LowStockProducts);
        Assert.Equal(0, result.Summary.OutOfStockProducts);

        Assert.Equal(0, result.Summary.TotalOrders);
        Assert.Equal(0, result.Summary.PendingOrders);
        Assert.Equal(0, result.Summary.ConfirmedOrders);

        Assert.Equal(0m, result.Summary.TotalRevenue);

        Assert.Empty(result.CategoryInventory);
    }

    private static async Task SeedDashboardDataAsync(
        AppDbContext context)
    {
        // Categories
        var electronics = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        var books = new Category
        {
            CategoryId = 2,
            CategoryName = "Books"
        };

        context.Categories.AddRange(electronics, books);

        await context.SaveChangesAsync();

        // Products
        var products = new List<Product>
        {
            new()
            {
                ProductName = "Laptop",
                Price = 50000m,
                StockQuantity = 10,
                CategoryId = electronics.CategoryId
            },
            new()
            {
                ProductName = "Mouse",
                Price = 500m,
                StockQuantity = 3,
                CategoryId = electronics.CategoryId
            },
            new()
            {
                ProductName = "Keyboard",
                Price = 1000m,
                StockQuantity = 0,
                CategoryId = electronics.CategoryId
            },
            new()
            {
                ProductName = "C# Book",
                Price = 800m,
                StockQuantity = 20,
                CategoryId = books.CategoryId
            }
        };

        context.Products.AddRange(products);

        // User
        var user = new User
        {
            FullName = "Test Customer",
            Email = "customer@test.com",
            PasswordHash = "test-hash",
            Role = UserRole.Customer,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        context.Users.Add(user);

        await context.SaveChangesAsync();

        // Orders
        var pendingOrder = new Order
        {
            UserId = user.UserId,
            User = user,
            TotalAmount = 1000m,
            ShippingAddress = "Test Address",
            Status = OrderStatus.Pending
        };

        var confirmedOrder = new Order
        {
            UserId = user.UserId,
            User = user,
            TotalAmount = 500m,
            ShippingAddress = "Test Address",
            Status = OrderStatus.Confirmed
        };

        var cancelledOrder = new Order
        {
            UserId = user.UserId,
            User = user,
            TotalAmount = 200m,
            ShippingAddress = "Test Address",
            Status = OrderStatus.Cancelled
        };

        context.Orders.AddRange(
            pendingOrder,
            confirmedOrder,
            cancelledOrder);

        await context.SaveChangesAsync();

        // Payments
        var payments = new List<Payment>
        {
            new()
            {
                OrderId = pendingOrder.OrderId,
                Order = pendingOrder,
                Amount = 1000m,
                PaymentMethod = PaymentMethod.Card,
                Status = PaymentStatus.Successful
            },
            new()
            {
                OrderId = confirmedOrder.OrderId,
                Order = confirmedOrder,
                Amount = 500m,
                PaymentMethod = PaymentMethod.UPI,
                Status = PaymentStatus.Successful
            },
            new()
            {
                OrderId = cancelledOrder.OrderId,
                Order = cancelledOrder,
                Amount = 200m,
                PaymentMethod = PaymentMethod.Card,
                Status = PaymentStatus.Pending
            }
        };

        context.Payments.AddRange(payments);

        await context.SaveChangesAsync();
    }
}
