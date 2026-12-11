using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Repositories;
using StudentManagement.Services.Orders;
using StudentManagement.DTOs.Orders;
using Xunit;

namespace StudentManagement.Tests.Orders;

public class OrderServiceTests
{
    [Fact]
    public async Task CreateOrderAsync_EmptyCart_ThrowsException()
    {
        // Arrange: create an in-memory SQLite database
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        // Create a customer
        var user = new User
        {
            FullName = "Test Customer",
            Email = "customer@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        // Create an empty cart for the customer
        var cart = new Cart
        {
            UserId = user.UserId,
            CreatedAt = DateTime.UtcNow
        };

        context.Carts.Add(cart);
        await context.SaveChangesAsync();

        // Mock the repository
        var mockRepository = new Mock<IOrderRepository>();

        var service = new OrderService(
            context,
            mockRepository.Object);

        var dto = new CreateOrderDto
        {
            ShippingAddress = "Test Address",
            PaymentMethod = PaymentMethod.CashOnDelivery
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<
            InvalidOperationException>(
            () => service.CreateOrderAsync(user.UserId, dto));

        Assert.Equal("Your cart is empty.", exception.Message);

        // Verify that no order was created
        Assert.Empty(await context.Orders.ToListAsync());

        // Repository should not receive an order
        mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Order>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateOrderAsync_InsufficientStock_ThrowsException()
    {
        // Arrange: create SQLite in-memory database
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        // Create customer
        var user = new User
        {
            FullName = "Test Customer",
            Email = "stock@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        context.Users.Add(user);

        // Create category
        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);

        await context.SaveChangesAsync();

        // Create product with stock = 5
        var product = new Product
        {
            ProductName = "Keyboard",
            Price = 1000,
            StockQuantity = 5,
            CategoryId = category.CategoryId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        // Create customer cart
        var cart = new Cart
        {
            UserId = user.UserId,
            CreatedAt = DateTime.UtcNow
        };

        context.Carts.Add(cart);
        await context.SaveChangesAsync();

        // Add 8 keyboards to cart
        context.CartItems.Add(new CartItem
        {
            CartId = cart.CartId,
            ProductId = product.ProductId,
            Quantity = 8,
            AddedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        // Create service
        var mockRepository = new Mock<IOrderRepository>();

        var service = new OrderService(
            context,
            mockRepository.Object);

        var dto = new CreateOrderDto
        {
            ShippingAddress = "Test Address",
            PaymentMethod = PaymentMethod.CashOnDelivery
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<
            InvalidOperationException>(
            () => service.CreateOrderAsync(user.UserId, dto));

        Assert.Contains("Insufficient stock", exception.Message);

        // Verify stock is unchanged
        var updatedProduct = await context.Products
            .FindAsync(product.ProductId);

        Assert.Equal(5, updatedProduct!.StockQuantity);

        // Verify no order was created
        Assert.Empty(await context.Orders.ToListAsync());

        mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Order>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateOrderAsync_ValidCart_CreatesOrderAndCalculatesTotal()
    {
        // Arrange
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        // Create customer
        var user = new User
        {
            FullName = "Test Customer",
            Email = "success@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        context.Users.Add(user);

        // Create category
        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);

        await context.SaveChangesAsync();

        // Create products
        var keyboard = new Product
        {
            ProductName = "Keyboard",
            Price = 1000,
            StockQuantity = 10,
            CategoryId = category.CategoryId
        };

        var mouse = new Product
        {
            ProductName = "Mouse",
            Price = 500,
            StockQuantity = 10,
            CategoryId = category.CategoryId
        };

        context.Products.AddRange(keyboard, mouse);

        await context.SaveChangesAsync();

        // Create cart
        var cart = new Cart
        {
            UserId = user.UserId,
            CreatedAt = DateTime.UtcNow
        };

        context.Carts.Add(cart);

        await context.SaveChangesAsync();

        // Add cart items
        context.CartItems.AddRange(
            new CartItem
            {
                CartId = cart.CartId,
                ProductId = keyboard.ProductId,
                Quantity = 2,
                AddedAt = DateTime.UtcNow
            },
            new CartItem
            {
                CartId = cart.CartId,
                ProductId = mouse.ProductId,
                Quantity = 3,
                AddedAt = DateTime.UtcNow
            });

        await context.SaveChangesAsync();

        //var mockRepository = new Mock<IOrderRepository>();

        // Use the real repository because it adds the order to this context
        var repository = new OrderRepository(context);

        var service = new OrderService(context, repository);

        var dto = new CreateOrderDto
        {
            ShippingAddress = "Chennai, Tamil Nadu",
            PaymentMethod = PaymentMethod.CashOnDelivery
        };

        // Act
        var result = await service.CreateOrderAsync(user.UserId, dto);

        // Assert: order total
        Assert.Equal(3500m, result.TotalAmount);

        // Assert: order status and payment status
        Assert.Equal(OrderStatus.Pending, result.Status);
        Assert.Equal(PaymentStatus.Pending, result.PaymentStatus);

        // Assert: order items
        Assert.Equal(2, result.Items.Count);

        // Assert: database order
        var savedOrder = await context.Orders
            .Include(o => o.OrderItems)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.OrderId == result.OrderId);

        Assert.NotNull(savedOrder);
        Assert.Equal(3500m, savedOrder.TotalAmount);
        Assert.Equal(2, savedOrder.OrderItems.Count);

        // Assert: stock reduced
        var updatedKeyboard = await context.Products
            .FindAsync(keyboard.ProductId);

        var updatedMouse = await context.Products
            .FindAsync(mouse.ProductId);

        Assert.Equal(8, updatedKeyboard!.StockQuantity);
        Assert.Equal(7, updatedMouse!.StockQuantity);

        // Assert: cart cleared
        var remainingCartItems = await context.CartItems
            .Where(ci => ci.CartId == cart.CartId)
            .ToListAsync();

        Assert.Empty(remainingCartItems);
    }

    [Fact]
    public async Task CreateOrderAsync_CardPayment_MarksPaymentSuccessful()
    {
        // Arrange: create SQLite database
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        var user = new User
        {
            FullName = "Payment Customer",
            Email = "payment@test.com",
            PasswordHash = "hashed-password",
            Role = UserRole.Customer
        };

        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Users.Add(user);
        context.Categories.Add(category);

        await context.SaveChangesAsync();

        var product = new Product
        {
            ProductName = "Headphones",
            Price = 2000,
            StockQuantity = 10,
            CategoryId = category.CategoryId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var cart = new Cart
        {
            UserId = user.UserId,
            CreatedAt = DateTime.UtcNow
        };

        context.Carts.Add(cart);
        await context.SaveChangesAsync();

        context.CartItems.Add(new CartItem
        {
            CartId = cart.CartId,
            ProductId = product.ProductId,
            Quantity = 1,
            AddedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        var repository = new OrderRepository(context);

        var service = new OrderService(context, repository);

        var dto = new CreateOrderDto
        {
            ShippingAddress = "Chennai",
            PaymentMethod = PaymentMethod.Card
        };

        // Act
        var result = await service.CreateOrderAsync(user.UserId, dto);

        // Assert
        Assert.Equal(2000m, result.TotalAmount);
        Assert.Equal(OrderStatus.Confirmed, result.Status);
        Assert.Equal(PaymentStatus.Successful, result.PaymentStatus);
        Assert.Equal(PaymentMethod.Card, result.PaymentMethod);

        Assert.NotNull(result.TransactionReference);
        Assert.StartsWith("SIM-", result.TransactionReference);

        var savedPayment = await context.Payments
            .FirstOrDefaultAsync(p => p.OrderId == result.OrderId);

        Assert.NotNull(savedPayment);
        Assert.Equal(2000m, savedPayment.Amount);
        Assert.NotNull(savedPayment.PaymentDate);
    }



}